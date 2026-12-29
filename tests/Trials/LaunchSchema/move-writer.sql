-- One writer of the company while it moves. Each write reads the gate with a lock that it keeps to the end (N-19).
set nocount on; set xact_abort on; set lock_timeout 30000;
exec sp_set_session_context N'TenantId', 1;
declare @i int = 0, @gate varchar(40), @id bigint, @stop datetime2 = dateadd(second, 6, sysutcdatetime());
while sysutcdatetime() < @stop
begin
  set @i += 1; set @id = $(n) * cast(10000000 as bigint) + @i;
  begin tran;
  select @gate = State from cfg.StoreGate with (holdlock, rowlock) where TenantId = 1;
  if @gate = 'Open' begin insert dbo.OldPlace (Id, Value) values (@id, 1); update dbo.OldPlace set Value += 1 where Id = 1 + abs(checksum(newid())) % 100000; insert dbo.Wrote values (@id, 'old'); end
  else if @gate = 'Moved' begin insert dbo.NewPlace (Id, Value) values (@id, 1); update dbo.NewPlace set Value += 1 where Id = 1 + abs(checksum(newid())) % 100000; insert dbo.Wrote values (@id, 'new'); end
  commit;
  waitfor delay '00:00:00.002';
end
