-- 40 confirmations in each of 8 sessions (320 in all) for 100 pieces. All 8 sessions use the same 40 charge keys.
set nocount on; set xact_abort off;
exec sp_set_session_context N'TenantId', 1;
declare @i int = 0, @n int, @balance decimal(19,4);
while @i < 40
begin
  set @i += 1;
  update inv.StockBalance set Reserved += 1 where TenantId = 1 and VariantId = 40 and LocationId = 50 and OnHand - Reserved >= 1;
  set @n = @@rowcount; if @n = 1 insert dbo.Won values (@@spid, 'stock');
  begin try
    begin tran;
    update bil.Wallet set @balance = Balance = Balance - 5 where TenantId = 1 and Id = 60;
    insert bil.WalletEntry (TenantId, Id, WalletId, Type, Amount, BalanceAfter, ChargeKey, RefKind, RefId, IsAutomatic, At)
      values (1, @@spid * 100000 + @i, 60, 'OrderFee', -5, @balance, concat('order_fee:', @i), 'order', @i, 1, sysutcdatetime());
    commit; insert dbo.Won values (@@spid, 'fee');
  end try begin catch if @@trancount > 0 rollback; end catch
end
