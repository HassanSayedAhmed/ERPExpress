set nocount on;
exec sp_set_session_context N'TenantId', 1;
select concat('stock: ', (select count(*) from dbo.Won where Kind = 'stock'), ' won, reserved ', cast(Reserved as int), ' of ', cast(OnHand as int)) from inv.StockBalance where TenantId = 1 and VariantId = 40;
select concat('fees: ', count(*), ' lines for 40 orders, balance ', (select cast(Balance as int) from bil.Wallet where TenantId = 1 and Id = 60), ' (expected 300), sum of lines ', cast(sum(Amount) as int)) from bil.WalletEntry where TenantId = 1;
select concat('lines whose balance does not follow the line before: ', count(*)) from (select BalanceAfter, Amount, lag(BalanceAfter, 1, 500) over (order by BalanceAfter desc) Before from bil.WalletEntry where TenantId = 1) x where BalanceAfter <> Before + Amount;
