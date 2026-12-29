-- Trial 5, part 2: wrong data must be refused by the database itself. Run after schema.sql.
set nocount on; set xact_abort off;
use ErpTrial_Slice;
go
exec dbo.BuildWall;
go
create table #r (n int identity, rule_ varchar(90), want varchar(10), got varchar(10), error_ int);
go
create or alter procedure #try @rule varchar(90), @want varchar(10), @sql nvarchar(max) as
begin
  declare @got varchar(10) = 'accepted', @e int;
  begin try exec (@sql); end try begin catch select @got = 'refused', @e = error_number(); if @@trancount > 0 rollback; end catch
  insert #r values (@rule, @want, @got, @e);
end
go
exec sp_set_session_context N'TenantId', 1;
declare @now nvarchar(40) = N'sysutcdatetime()';
insert cat.Product (TenantId, Id, Kind, Status, NameAr, Slug, Details, Custom, SortOrder, CreatedAt) values (1, 10, 'Goods', 'Visible', N'قميص', 'shirt', '{}', '{}', 1, sysutcdatetime()), (1, 11, 'Goods', 'Visible', N'بنطلون', 'pants', '{}', '{}', 2, sysutcdatetime());
insert cat.ProductOption (TenantId, Id, ProductId, Kind, NameAr, SortOrder, CreatedAt) values (1, 20, 10, 'Size', N'المقاس', 1, sysutcdatetime()), (1, 21, 11, 'Size', N'المقاس', 1, sysutcdatetime());
insert cat.ProductOptionValue (TenantId, Id, OptionId, NameAr, SortOrder, State, CreatedAt) values (1, 30, 20, 'M', 1, 'Active', sysutcdatetime()), (1, 31, 21, '32', 1, 'Active', sysutcdatetime());
insert cat.Variant (TenantId, Id, ProductId, ChoiceKey, Sku, Price, Currency, State, SortOrder, CreatedAt) values (1, 40, 10, '30', 'SH-M', 799, 'EGP', 'Active', 1, sysutcdatetime());
insert inv.StockLocation (TenantId, Id, WarehouseId, Kind, State, CreatedAt) values (1, 50, 500, 'Warehouse', 'Active', sysutcdatetime());
insert inv.StockBalance (TenantId, VariantId, LocationId, OnHand, Reserved, CreatedAt) values (1, 40, 50, 100, 0, sysutcdatetime());
insert bil.Wallet (TenantId, Id, Currency, Balance, State, CreatedAt) values (1, 60, 'EGP', 500, 'Active', sysutcdatetime());
go
create or alter procedure #order @id int, @state varchar(40) = 'WaitingConfirmation', @storefront int = 5, @number int = null, @charged varchar(40) = 'null', @moment varchar(40) = 'null', @confirmed varchar(40) = 'null',
  @customer varchar(20) = 'null', @cancelled varchar(40) = 'null', @by varchar(20) = 'null', @discount int = 0, @channel varchar(20) = 'Storefront', @ref varchar(40) = 'null', @out nvarchar(max) output as
  set @out = concat('insert ord.[Order] (TenantId, Id, LegalEntityId, BranchId, StorefrontId, Number, Channel, SourceKind, SourceRef, CustomerId, State, StateAt, PlacedAt, NeedsConfirmation, ConfirmedAt, ChargeMoment, ChargedAt, CancelledAt, CancelledByKind, ItemsHash, PlaceCode, Currency, ProductsTotal, DiscountTotal, ShippingPrice, ChargesTotal, TaxTotal, PaymentMethod, PaymentState, PaidAmount, ReturnedAmount, StockState, DataMode, OpenFields, Language, Voice, TrackingKey, ConfigAt, Custom, CreatedAt) values (1, ',
    @id, ', 1, 1, ', @storefront, ', ', coalesce(@number, @id), ', ''', @channel, ''', ', case when @ref = 'null' then 'null' else '''woo''' end, ', ', @ref, ', ', @customer, ', ''', @state, ''', sysutcdatetime(), sysutcdatetime(), 1, ', @confirmed, ', ', @moment, ', ', @charged, ', ', @cancelled, ', ', @by, ', 0x01, ''EG-C'', ''EGP'', 799, ', @discount, ', 50, 0, 0, ''Cash'', ''Unpaid'', 0, 0, ''None'', ''Hidden'', '''', ''ar'', ''Friendly'', ''k', @id, ''', sysutcdatetime(), ''{}'', sysutcdatetime())');
go
declare @q nvarchar(max);
exec #order 100, @out = @q output; exec #try 'a waiting order', 'accepted', @q;
exec #order 101, @number = 100, @out = @q output; exec #try 'the same order number in one storefront', 'refused', @q;
exec #order 102, @number = 100, @storefront = 6, @out = @q output; exec #try 'the same order number in another storefront', 'accepted', @q;
exec #order 103, @state = 'Confirmed', @out = @q output; exec #try 'a confirmed order with no charge', 'refused', @q;
exec #order 104, @state = 'Confirmed', @charged = 'sysutcdatetime()', @moment = '''Customer''', @confirmed = 'sysutcdatetime()', @out = @q output; exec #try 'a confirmed and charged order', 'accepted', @q;
exec #order 105, @customer = '9', @out = @q output; exec #try 'a customer linked while the data is hidden', 'refused', @q;
exec #order 106, @state = 'Cancelled', @out = @q output; exec #try 'a cancelled order that does not say who', 'refused', @q;
exec #try 'an edit after the charge, with the old fee kept', 'accepted', 'update ord.[Order] set ProductsTotal = 300 where TenantId = 1 and Id = 104';
exec #order 108, @discount = 900, @out = @q output; exec #try 'a discount larger than the products', 'refused', @q;
exec #order 111, @state = 'Draft', @out = @q output; set @q = replace(replace(@q, '5, 111,', '5, null,'), '''EG-C''', 'null'); exec #try 'a draft with no number and no governorate', 'accepted', @q;
exec #order 112, @state = 'Draft', @out = @q output; set @q = replace(replace(@q, '5, 112,', '5, null,'), '''EG-C''', 'null'); exec #try 'a second draft with no number', 'accepted', @q;
exec #try 'a draft that is placed with no number', 'refused', 'update ord.[Order] set State = ''WaitingConfirmation'' where TenantId = 1 and Id = 111';
exec #order 109, @ref = '''W-1''', @channel = 'Marketplace', @out = @q output; exec #try 'an order from a connected store', 'accepted', @q;
exec #order 110, @ref = '''W-1''', @channel = 'Marketplace', @out = @q output; exec #try 'the same order from it twice', 'refused', @q;
exec #try 'a contact marked erased that still has a phone', 'refused', 'insert ord.OrderContact (TenantId, OrderId, Phone, ErasedAt, CreatedAt) values (1, 100, ''x'', sysutcdatetime(), sysutcdatetime())';
exec #try 'a held message with a running timer', 'refused', 'insert ord.OrderConfirmation (TenantId, OrderId, State, HoldReason, NextStep, NextStepAt, Sends, CreatedAt) values (1, 100, ''Held'', ''Balance'', ''Cancel'', sysutcdatetime(), 0, sysutcdatetime())';
exec #try 'a reveal time before the message arrived', 'refused', 'insert ord.OrderConfirmation (TenantId, OrderId, State, RevealFrom, Sends, CreatedAt) values (1, 100, ''Sent'', sysutcdatetime(), 1, sysutcdatetime())';
exec #try 'an answer on an order whose message never arrived', 'accepted', 'insert ord.OrderConfirmation (TenantId, OrderId, State, RevealFrom, Sends, CreatedAt) values (1, 102, ''Ended'', sysutcdatetime(), 1, sysutcdatetime())';
exec #try 'a held message with no timer', 'accepted', 'insert ord.OrderConfirmation (TenantId, OrderId, State, HoldReason, Sends, CreatedAt) values (1, 100, ''Held'', ''Balance'', 0, sysutcdatetime())';
exec #try 'an order over the limits with no end', 'refused', 'update ord.OrderConfirmation set HoldReason = ''OrderReview'' where TenantId = 1 and OrderId = 100';
exec #try 'an order over the limits with a reminder', 'refused', 'update ord.OrderConfirmation set HoldReason = ''OrderReview'', NextStep = ''Remind'', NextStepAt = sysutcdatetime() where TenantId = 1 and OrderId = 100';
exec #try 'an order over the limits that ends by itself', 'accepted', 'update ord.OrderConfirmation set HoldReason = ''OrderReview'', NextStep = ''Cancel'', NextStepAt = sysutcdatetime() where TenantId = 1 and OrderId = 100';
exec #try 'one fee on an order', 'accepted', 'insert ord.OrderFee (TenantId, OrderId, Moment, Schedule, ScheduleVersion, Kind, Base, Amount, Currency, WalletEntryId, At) values (1, 104, ''Customer'', ''EG'', 1, ''Fixed'', 799, 5, ''EGP'', 1, sysutcdatetime())';
exec #try 'a second fee on the same order', 'refused', 'insert ord.OrderFee (TenantId, OrderId, Moment, Schedule, ScheduleVersion, Kind, Base, Amount, Currency, WalletEntryId, At) values (1, 104, ''Reveal'', ''EG'', 1, ''Fixed'', 799, 5, ''EGP'', 2, sysutcdatetime())';
exec #try 'a size of another product', 'refused', 'insert cat.VariantChoice values (1, 40, 21, 10, 31)';
exec #try 'a value of another option', 'refused', 'insert cat.VariantChoice values (1, 40, 20, 10, 31)';
exec #try 'the right size', 'accepted', 'insert cat.VariantChoice values (1, 40, 20, 10, 30)';
exec #try 'two variants with the same choices', 'refused', 'insert cat.Variant (TenantId, Id, ProductId, ChoiceKey, Price, Currency, State, SortOrder, CreatedAt) values (1, 41, 10, ''30'', 799, ''EGP'', ''Active'', 1, sysutcdatetime())';
exec #try 'the same SKU twice', 'refused', 'insert cat.Variant (TenantId, Id, ProductId, ChoiceKey, Sku, Price, Currency, State, SortOrder, CreatedAt) values (1, 42, 11, ''31'', ''SH-M'', 799, ''EGP'', ''Active'', 1, sysutcdatetime())';
exec #try 'an old price under the price', 'refused', 'update cat.Variant set CompareAtPrice = 500 where TenantId = 1 and Id = 40';
exec #try 'reserved under zero', 'refused', 'update inv.StockBalance set Reserved = -1 where TenantId = 1 and VariantId = 40';
exec #try 'one waiting line in the stock queue', 'accepted', 'insert inv.StockReservation (TenantId, Id, VariantId, LocationId, Quantity, State, SourceKind, SourceId, SourceLineId, CreatedAt) values (1, 1, 40, 50, 1, ''Waiting'', ''order'', 104, 1, sysutcdatetime())';
exec #try 'the same line reserved twice', 'refused', 'insert inv.StockReservation (TenantId, Id, VariantId, LocationId, Quantity, State, SourceKind, SourceId, SourceLineId, CreatedAt) values (1, 2, 40, 50, 1, ''Reserved'', ''order'', 104, 1, sysutcdatetime())';
exec #try 'a zone price for a place that is not served', 'refused', 'insert web.ShippingZonePlace (TenantId, Id, PlaceCode, ZoneId, Price, CreatedAt) values (1, 1, ''EG-C'', null, 50, sysutcdatetime())';
exec #try 'a governorate once', 'accepted', 'insert web.ShippingZonePlace (TenantId, Id, PlaceCode, CreatedAt) values (1, 2, ''EG-C'', sysutcdatetime())';
exec #try 'a governorate twice', 'refused', 'insert web.ShippingZonePlace (TenantId, Id, PlaceCode, CreatedAt) values (1, 3, ''EG-C'', sysutcdatetime())';
exec #try 'a paid top-up with no wallet line', 'refused', 'insert bil.TopUp (TenantId, Id, WalletId, Reference, Method, Amount, PaymentFee, Currency, State, PaidAt, RequestedBy, CreatedAt) values (1, 1, 60, ''TP-1'', ''Card'', 200, 5, ''EGP'', ''Paid'', sysutcdatetime(), 1, sysutcdatetime())';
exec #try 'two people with one phone', 'refused', 'insert cus.Customer (TenantId, Id, Type, Name, PhoneHash, Language, State, Custom, CreatedAt) values (1, 1, ''Person'', ''a'', 0x02, ''ar'', ''Active'', ''{}'', sysutcdatetime()), (1, 2, ''Person'', ''b'', 0x02, ''ar'', ''Active'', ''{}'', sysutcdatetime())';
exec #try 'two businesses with one phone', 'accepted', 'insert cus.Customer (TenantId, Id, Type, Name, PhoneHash, Language, State, Custom, CreatedAt) values (1, 3, ''Business'', ''a'', 0x02, ''ar'', ''Active'', ''{}'', sysutcdatetime()), (1, 4, ''Business'', ''b'', 0x02, ''ar'', ''Active'', ''{}'', sysutcdatetime())';
exec #try 'a row of another company', 'refused', 'insert bil.Wallet (TenantId, Id, Currency, Balance, State, CreatedAt) values (2, 61, ''EGP'', 0, ''Active'', sysutcdatetime())';
exec #try 'a wallet line of another company''s wallet', 'refused', 'insert bil.WalletEntry (TenantId, Id, WalletId, Type, Amount, BalanceAfter, ChargeKey, RefKind, RefId, IsAutomatic, At) values (1, 1, 999, ''OrderFee'', -5, 495, ''k'', ''order'', 1, 1, sysutcdatetime())';
exec sp_set_session_context N'TenantId', 2;
insert #r select 'orders that company 2 sees', '0', cast(count(*) as varchar), null from ord.[Order];
select case when want = got then 'ok  ' else 'BAD ' end ok, rule_, want, got, error_ from #r order by n;
select concat(sum(iif(want = got, 1, 0)), ' of ', count(*), ' as expected') from #r;
go
