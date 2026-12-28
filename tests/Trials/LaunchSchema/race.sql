-- 20 sessions at once: 5 orders each with one code that has 50 uses, and one link that all of them want.
set nocount on; set xact_abort off;
exec sp_set_session_context N'TenantId', 1;
declare @i int = 0, @n int;
begin try insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State) values (1000 + $(n), 'nour.example.com', $(n), $(n), 'Free', 1, 'Reserved'); insert dbo.Won values (@@spid, 'link'); end try begin catch end catch;
while @i < 5
begin
  set @i += 1;
  begin try
    begin tran;
    update web.Discount set UsedCount += 1 where TenantId = 1 and Id = 50 and State = 'Active' and (MaxUses is null or UsedCount < MaxUses);
    set @n = @@rowcount;
    if @n = 1 begin insert web.DiscountUse (TenantId, DiscountId, OrderId, OncePerPhone, Amount, State) values (1, 50, $(n) * 1000 + @i, 0, 112, 'Used'); insert dbo.Won values (@@spid, 'code'); end
    commit;
  end try begin catch if @@trancount > 0 rollback; end catch
end
