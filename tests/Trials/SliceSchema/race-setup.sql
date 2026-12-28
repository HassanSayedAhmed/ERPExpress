set nocount on;
exec sp_set_session_context N'TenantId', 1;
update inv.StockBalance set OnHand = 100, Reserved = 0 where TenantId = 1 and VariantId = 40;
update bil.Wallet set Balance = 500 where TenantId = 1 and Id = 60;
drop table if exists dbo.Won; create table dbo.Won (Spid int, Kind varchar(10));
