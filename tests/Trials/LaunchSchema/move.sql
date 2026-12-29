-- The move: copy, catch up, pause, compare, switch (N-19).
set nocount on; set xact_abort on;
exec sp_set_session_context N'TenantId', 1;
waitfor delay '00:00:02';
declare @from binary(8) = 0x0, @to binary(8), @n int = 1000000, @round int = 0, @t datetime2, @a bigint, @b bigint;
while @n > 200 and @round < 20
begin
  -- Rows of transactions that still run are newer than this mark, so the next round takes them.
  set @to = min_active_rowversion(); set @round += 1;
  merge dbo.NewPlace n using (select Id, Value from dbo.OldPlace where V >= @from and V < @to) o on n.Id = o.Id when matched then update set Value = o.Value when not matched then insert (Id, Value) values (o.Id, o.Value);
  set @n = @@rowcount; set @from = @to; insert dbo.MoveLog values (concat('round ', @round), @n);
end
set @t = sysutcdatetime();
begin tran;
  update cfg.StoreGate set State = 'Moved' where TenantId = 1;   -- waits for the writes that run, and stops the new ones
  merge dbo.NewPlace n using (select Id, Value from dbo.OldPlace where V >= @from) o on n.Id = o.Id when matched then update set Value = o.Value when not matched then insert (Id, Value) values (o.Id, o.Value);
  insert dbo.MoveLog values ('last rows', @@rowcount);
  select @a = count_big(*) * 1000003 + sum(cast(Value as bigint)) from dbo.OldPlace; select @b = count_big(*) * 1000003 + sum(cast(Value as bigint)) from dbo.NewPlace;
  if @a <> @b begin rollback; throw 50000, 'the two places differ', 1; end
commit;
insert dbo.MoveLog values ('pause in ms', datediff(millisecond, @t, sysutcdatetime()));
