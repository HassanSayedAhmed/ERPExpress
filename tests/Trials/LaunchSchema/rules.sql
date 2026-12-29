-- Trial 6, part 2: wrong data must be refused by the database itself. Run after schema.sql.
set nocount on; set xact_abort off;
go
create table #r (n int identity, rule_ varchar(110), want varchar(10), got varchar(10), error_ int);
go
create or alter procedure #try @rule varchar(110), @want varchar(10), @sql nvarchar(max) as
begin
  declare @got varchar(10) = 'accepted', @e int;
  begin try exec (@sql); end try begin catch select @got = 'refused', @e = error_number(); if @@trancount > 0 rollback; end catch
  insert #r values (@rule, @want, @got, @e);
end
go
-- An order as in trial 5. @moment 'null' = not charged.
create or alter procedure #order @id int, @moment varchar(40) = 'null', @test int = 0, @channel varchar(20) = 'Storefront', @state varchar(40) = 'WaitingConfirmation', @out nvarchar(max) output as
  set @out = concat('insert ord.[Order] (TenantId, Id, LegalEntityId, BranchId, StorefrontId, Number, Channel, State, StateAt, PlacedAt, NeedsConfirmation, ConfirmedAt, ChargeMoment, ChargedAt, ItemsHash, PlaceCode, Currency, ProductsTotal, DiscountTotal, ShippingPrice, ChargesTotal, TaxTotal, PaymentMethod, PaymentState, PaidAmount, ReturnedAmount, StockState, DataMode, OpenFields, Language, Voice, TrackingKey, ConfigAt, Custom, CreatedAt, IsTest) values (1, ',
    @id, ', 1, 1, 5, ', @id, ', ''', @channel, ''', ''', @state, ''', sysutcdatetime(), sysutcdatetime(), 0, ', iif(@moment = 'null', 'null', 'sysutcdatetime()'), ', ', iif(@moment = 'null', 'null', concat('''', @moment, '''')), ', ', iif(@moment = 'null', 'null', 'sysutcdatetime()'),
    ', 0x01, ''EG-C'', ''EGP'', 749, 75, 50, 0, 0, ''Card'', ''Waiting'', 0, 0, ''None'', ''Hidden'', '''', ''ar'', ''Neutral'', ''k', @id, ''', sysutcdatetime(), ''{}'', sysutcdatetime(), ', @test, ')');
go
declare @q nvarchar(max), @t nvarchar(40) = N'sysutcdatetime()';
-- ── sign-up, link, domain
exec #try 'a sign-up', 'accepted', 'insert plat.SignUp (Id, MarketCode, Name, Phone, PhoneHash, Email, PasswordHash, TermsValueId, State, Approval) values (1, ''EG'', ''x'', ''x'', 0x01, ''x'', ''x'', 9, ''Proved'', ''NotNeeded'')';
exec #try 'a finished sign-up that still has the phone', 'refused', 'update plat.SignUp set State = ''Done'', UserId = 1, TenantId = 1 where Id = 1';
exec #try 'a finished sign-up with nothing personal', 'accepted', 'update plat.SignUp set State = ''Done'', UserId = 1, TenantId = 1, Phone = null, Email = null, PasswordHash = null, Name = null where Id = 1';
exec #try 'two sign-ups for one company', 'refused', 'insert plat.SignUp (Id, MarketCode, PhoneHash, TermsValueId, State, Approval, UserId, TenantId) values (2, ''EG'', 0x02, 9, ''Done'', ''NotNeeded'', 2, 1)';
exec #try 'a refused approval with no reason', 'refused', 'update plat.SignUp set Approval = ''Refused'', DecidedBy = 7 where Id = 1';
exec #try 'the terms agreed twice by one person', 'refused', 'insert plat.TermsAcceptance (Id, UserId, TenantId, TermsValueId, At) values (1, 1, 1, 9, sysutcdatetime()), (2, 1, 1, 9, sysutcdatetime())';
exec #try 'a link', 'accepted', 'insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State) values (1, ''lamsa.example.com'', 1, 5, ''Free'', 1, ''Active'')';
exec #try 'the same link for another store', 'refused', 'insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State) values (2, ''lamsa.example.com'', 2, 6, ''Free'', 1, ''Reserved'')';
exec #try 'two main hosts in one store', 'refused', 'insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State) values (3, ''lamsa.com'', 1, 5, ''Own'', 1, ''Active'')';
exec #try 'an old link that redirects with no end', 'refused', 'insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State) values (4, ''old.example.com'', 1, 5, ''Free'', 0, ''Redirect'')';
exec #try 'an old link that redirects until a date', 'accepted', 'insert plat.StorefrontHost (Id, Host, TenantId, StorefrontId, Kind, IsPrimary, State, RedirectUntil) values (4, ''old.example.com'', 1, 5, ''Free'', 0, ''Redirect'', ''2027-03-01'')';
exec #try 'two stores claim one domain', 'accepted', 'insert plat.DomainClaim (Id, Host, TenantId, StorefrontId, Token, PointsToUs, HasToken, State) values (1, ''lamsa.com'', 1, 5, ''a'', ''No'', ''No'', ''Waiting''), (2, ''lamsa.com'', 2, 6, ''b'', ''No'', ''No'', ''Waiting'')';
exec #try 'a domain verified with one record of two', 'refused', 'update plat.DomainClaim set State = ''Verified'', PointsToUs = ''Yes'' where Id = 1';
exec #try 'a refused document with no reason', 'refused', 'insert plat.MerchantDocument (Id, TenantId, KindItemId, StorageKey, State) values (1, 1, 1, ''k'', ''Refused'')';
-- ── numbers
exec #try 'the number that sends', 'accepted', 'insert plat.SenderNumber (Id, PhoneNumberRef, AccountRef, PortfolioRef, Role, State, IsSending) values (1, ''p1'', ''a1'', ''f1'', ''Main'', ''Active'', 1), (2, ''p2'', ''a2'', ''f2'', ''Standby'', ''Active'', 0)';
exec #try 'two numbers that send', 'refused', 'update plat.SenderNumber set IsSending = 1 where Id = 2';
exec #try 'a stopped number that sends', 'refused', 'update plat.SenderNumber set State = ''Stopped'', StoppedAt = sysutcdatetime(), StoppedReason = ''x'' where Id = 1';
-- ── reports, adjustments, cases, erasure, moves
exec #try 'a report', 'accepted', 'insert plat.OrderReport (Id, TenantId, OrderId, OrderNumber, ReasonItemId, State, DueAt) values (1, 1, 100, 100, 1, ''Open'', sysutcdatetime())';
exec #try 'a second open report on one order', 'refused', 'insert plat.OrderReport (Id, TenantId, OrderId, OrderNumber, ReasonItemId, State, DueAt) values (2, 1, 100, 100, 1, ''Open'', sysutcdatetime())';
exec #try 'a report that ends with no answer', 'refused', 'update plat.OrderReport set State = ''Refused'' where Id = 1';
exec #try 'an adjustment that waits', 'accepted', 'insert plat.WalletAdjustment (Id, TenantId, WalletId, Kind, Amount, Currency, Reason, OrderReportId, RequestedBy, NeedsSecond, State) values (1, 1, 60, ''Adjustment'', 15, ''EGP'', ''x'', 1, 7, 1, ''Waiting'')';
exec #try 'the same person asks and approves', 'refused', 'update plat.WalletAdjustment set State = ''Approved'', DecidedBy = 7 where Id = 1';
exec #try 'approved by nobody', 'refused', 'update plat.WalletAdjustment set State = ''Approved'' where Id = 1';
exec #try 'approved by another person', 'accepted', 'update plat.WalletAdjustment set State = ''Approved'', DecidedBy = 8 where Id = 1';
exec #try 'done with no wallet line', 'refused', 'update plat.WalletAdjustment set State = ''Done'' where Id = 1';
exec #try 'one person, while the second approval is off', 'accepted', 'insert plat.WalletAdjustment (Id, TenantId, WalletId, Kind, Amount, Currency, Reason, RequestedBy, NeedsSecond, State, WalletEntryId) values (2, 1, 60, ''Gift'', 50, ''EGP'', ''x'', 7, 0, ''Done'', 5)';
exec #try 'a case', 'accepted', 'insert plat.[Case] (Id, TenantId, Kind, State, Score, Evidence, OpenedAt) values (1, 1, ''RevealThenCancel'', ''Open'', 60, ''{}'', sysutcdatetime())';
exec #try 'a second open case of one kind', 'refused', 'insert plat.[Case] (Id, TenantId, Kind, State, Score, Evidence, OpenedAt) values (2, 1, ''RevealThenCancel'', ''Open'', 60, ''{}'', sysutcdatetime())';
exec #try 'a case closed with no reason', 'refused', 'update plat.[Case] set State = ''Closed'', ClosedAt = sysutcdatetime() where Id = 1';
exec #try 'a deletion request', 'accepted', 'insert plat.ErasureRequest (Id, PhoneHash, Phone, Language, ProvedBy, RequestedAt, DueAt, State) values (1, 0x05, ''x'', ''ar'', ''Notice'', sysutcdatetime(), sysutcdatetime(), ''Received'')';
exec #try 'a second open request of one phone', 'refused', 'insert plat.ErasureRequest (Id, PhoneHash, Phone, Language, ProvedBy, RequestedAt, DueAt, State) values (2, 0x05, ''x'', ''ar'', ''Notice'', sysutcdatetime(), sysutcdatetime(), ''Received'')';
exec #try 'a finished request that still has the phone', 'refused', 'update plat.ErasureRequest set State = ''Done'', DoneAt = sysutcdatetime() where Id = 1';
exec #try 'a move to the same database', 'refused', 'insert plat.StoreMove (Id, TenantId, FromStoreId, ToStoreId, State, Reason, RequestedBy, SizeBytes) values (1, 1, 1, 1, ''Planned'', ''x'', 7, 0)';
exec #try 'two moves of one company', 'refused', 'insert plat.StoreMove (Id, TenantId, FromStoreId, ToStoreId, State, Reason, RequestedBy, SizeBytes) values (1, 1, 1, 2, ''Copying'', ''x'', 7, 0), (2, 1, 1, 3, ''Planned'', ''x'', 7, 0)';
-- ── orders and cards
exec sp_set_session_context N'TenantId', 1;
insert bil.Wallet (TenantId, Id, Currency, Balance, State, CreatedAt) values (1, 60, 'EGP', 500, 'Active', sysutcdatetime());
exec #order 100, @out = @q output; exec #try 'a card order that is not paid', 'accepted', @q;
exec #order 101, @moment = 'Card', @state = 'Confirmed', @out = @q output; exec #try 'a paid card order', 'accepted', @q;
exec #order 102, @moment = 'Card', @state = 'Confirmed', @test = 1, @out = @q output; exec #try 'a test order charged like a real one', 'refused', @q;
exec #order 103, @moment = 'Test', @state = 'Confirmed', @test = 0, @out = @q output; exec #try 'a real order confirmed as a test', 'refused', @q;
exec #order 104, @moment = 'Test', @state = 'Confirmed', @test = 1, @out = @q output; exec #try 'a test order', 'accepted', @q;
exec #order 105, @out = @q output; exec #try 'an order from a blocked number', 'accepted', @q;
exec #try 'a blocked order that ends by itself', 'accepted', 'insert ord.OrderConfirmation (TenantId, OrderId, State, HoldReason, NextStep, NextStepAt, Sends, CreatedAt) values (1, 105, ''Held'', ''BlockedNumber'', ''Cancel'', sysutcdatetime(), 0, sysutcdatetime())';
exec #try 'a blocked order with a reminder', 'refused', 'update ord.OrderConfirmation set NextStep = ''Remind'' where TenantId = 1 and OrderId = 105';
exec #try 'another held order with a timer', 'refused', 'update ord.OrderConfirmation set HoldReason = ''Balance'' where TenantId = 1 and OrderId = 105';
exec #try 'a card payment', 'accepted', 'insert ord.CardPayment (TenantId, Id, OrderId, ConnectionId, Gateway, IsTest, Amount, Currency, State, ExpiresAt) values (1, 1, 100, 3, ''kashier'', 0, 724, ''EGP'', ''Waiting'', sysutcdatetime())';
exec #try 'two open payments on one order', 'refused', 'insert ord.CardPayment (TenantId, Id, OrderId, ConnectionId, Gateway, IsTest, Amount, Currency, State, ExpiresAt) values (1, 2, 100, 3, ''kashier'', 0, 724, ''EGP'', ''Waiting'', sysutcdatetime())';
exec #try 'paid with no reference of the gateway', 'refused', 'update ord.CardPayment set State = ''Paid'', PaidAt = sysutcdatetime() where TenantId = 1 and Id = 1';
exec #try 'paid', 'accepted', 'update ord.CardPayment set State = ''Paid'', PaidAt = sysutcdatetime(), GatewayPaymentRef = ''G1'' where TenantId = 1 and Id = 1';
exec #try 'one gateway payment on two orders', 'refused', 'insert ord.CardPayment (TenantId, Id, OrderId, ConnectionId, Gateway, IsTest, Amount, Currency, State, ExpiresAt, PaidAt, GatewayPaymentRef) values (1, 3, 101, 3, ''kashier'', 0, 724, ''EGP'', ''Paid'', sysutcdatetime(), sysutcdatetime(), ''G1'')';
exec #try 'more money back than was paid', 'refused', 'update ord.CardPayment set ReturnedAmount = 725 where TenantId = 1 and Id = 1';
exec #try 'the same refund notice twice', 'refused', 'insert ord.CardPaymentEvent (TenantId, Id, PaymentId, Kind, GatewayRef, Amount, At) values (1, 1, 1, ''Refund'', ''R1'', 100, sysutcdatetime()), (1, 2, 1, ''Refund'', ''R1'', 100, sysutcdatetime())';
exec #try 'a return request', 'accepted', 'insert ord.ReturnRequest (TenantId, Id, OrderId, Kind, AskedBy, State, ReasonItemId, ShippingPaidBy) values (1, 1, 101, ''Return'', ''Shopper'', ''New'', 1, ''Shopper'')';
exec #try 'a second open request on one order', 'refused', 'insert ord.ReturnRequest (TenantId, Id, OrderId, Kind, AskedBy, State, ReasonItemId, ShippingPaidBy) values (1, 2, 101, ''Exchange'', ''Shopper'', ''New'', 1, ''Shopper'')';
exec #try 'refused with no reason', 'refused', 'update ord.ReturnRequest set State = ''Refused'' where TenantId = 1 and Id = 1';
exec #try 'more pieces came back than were asked', 'refused', 'insert ord.ReturnLine (TenantId, RequestId, OrderLineId, Quantity, GoodQuantity, DamagedQuantity) values (1, 1, 1, 1, 1, 1)';
-- ── store
exec #try 'the privacy page as a draft', 'refused', 'insert web.Page (TenantId, Id, StorefrontId, Kind, Slug, State, SortOrder) values (1, 1, 5, ''Privacy'', ''privacy'', ''Draft'', 1)';
exec #try 'the privacy page', 'accepted', 'insert web.Page (TenantId, Id, StorefrontId, Kind, Slug, State, SortOrder) values (1, 1, 5, ''Privacy'', ''privacy'', ''Published'', 1)';
exec #try 'a menu item with a link that is not https', 'refused', 'insert web.MenuItem (TenantId, Id, StorefrontId, Place, Kind, Url, SortOrder) values (1, 1, 5, ''Top'', ''Outside'', ''javascript:x'', 1)';
exec #try 'a menu item with no target', 'refused', 'insert web.MenuItem (TenantId, Id, StorefrontId, Place, Kind, SortOrder) values (1, 1, 5, ''Top'', ''Page'', 1)';
exec #try 'a code', 'accepted', 'insert web.Discount (TenantId, Id, Code, Kind, Value, StartsAt, MaxUses, OncePerPhone, State) values (1, 1, ''EID10'', ''Percent'', 10, sysutcdatetime(), 1, 1, ''Active'')';
exec #try 'the same code twice while active', 'refused', 'insert web.Discount (TenantId, Id, Code, Kind, Value, StartsAt, OncePerPhone, State) values (1, 2, ''EID10'', ''Amount'', 10, sysutcdatetime(), 0, ''Active'')';
exec #try 'a discount of 120%', 'refused', 'insert web.Discount (TenantId, Id, Code, Kind, Value, StartsAt, OncePerPhone, State) values (1, 3, ''X'', ''Percent'', 120, sysutcdatetime(), 0, ''Active'')';
exec #try 'more uses than allowed', 'refused', 'update web.Discount set UsedCount = 2 where TenantId = 1 and Id = 1';
exec #try 'a use', 'accepted', 'insert web.DiscountUse (TenantId, DiscountId, OrderId, PhoneHash, OncePerPhone, Amount, State) values (1, 1, 100, 0x07, 1, 75, ''Used'')';
exec #try 'a second use by the same phone', 'refused', 'insert web.DiscountUse (TenantId, DiscountId, OrderId, PhoneHash, OncePerPhone, Amount, State) values (1, 1, 101, 0x07, 1, 75, ''Used'')';
exec #try 'a use after the first was given back', 'accepted', 'update web.DiscountUse set State = ''GivenBack'' where TenantId = 1 and OrderId = 100; insert web.DiscountUse (TenantId, DiscountId, OrderId, PhoneHash, OncePerPhone, Amount, State) values (1, 1, 101, 0x07, 1, 75, ''Used'')';
exec #try 'a product rated twice from one order', 'refused', 'insert web.Review (TenantId, Id, ProductId, OrderId, OrderLineId, Stars, State) values (1, 1, 10, 101, 1, 5, ''Waiting''), (1, 2, 10, 101, 1, 1, ''Waiting'')';
exec #try 'six stars', 'refused', 'insert web.Review (TenantId, Id, ProductId, OrderId, OrderLineId, Stars, State) values (1, 3, 10, 101, 1, 6, ''Waiting'')';
exec #try 'an alert that was sent and keeps the phone', 'refused', 'insert web.StockAlert (TenantId, Id, VariantId, StorefrontId, Phone, PhoneHash, Language, AgreedAt, State, ExpiresAt) values (1, 1, 40, 5, ''x'', 0x07, ''ar'', sysutcdatetime(), ''Sent'', sysutcdatetime())';
-- ── delivery, blocks, gifts
exec #try 'a shipment by hand', 'accepted', 'insert dlv.Shipment (TenantId, Id, SourceKind, SourceId, OrderId, Kind, Carrier, CarrierName, Status, StatusAt, CashToCollect, Currency, Pieces) values (1, 1, ''Order'', 101, 101, ''Full'', ''ByHand'', ''x'', 10, sysutcdatetime(), 0, ''EGP'', 2)';
exec #try 'a second open shipment of one order', 'refused', 'insert dlv.Shipment (TenantId, Id, SourceKind, SourceId, OrderId, Kind, Carrier, CarrierName, Status, StatusAt, CashToCollect, Currency, Pieces) values (1, 2, ''Order'', 101, 101, ''Full'', ''ByHand'', ''x'', 10, sysutcdatetime(), 0, ''EGP'', 2)';
exec #try 'a status that 009 does not have', 'refused', 'update dlv.Shipment set Status = 20 where TenantId = 1 and Id = 1';
exec #try 'more delivered and returned than sent', 'refused', 'insert dlv.ShipmentLine (TenantId, ShipmentId, OrderLineId, Quantity, Delivered, GoodBack) values (1, 1, 1, 2, 2, 1)';
exec #try 'one kept and one back', 'accepted', 'insert dlv.ShipmentLine (TenantId, ShipmentId, OrderLineId, Quantity, Delivered, GoodBack) values (1, 1, 1, 2, 1, 1)';
exec #try 'not delivered, with no reason', 'refused', 'insert dlv.ShipmentEvent (TenantId, Id, ShipmentId, FromStatus, ToStatus, ActorId, Source, At, SavedAt) values (1, 1, 1, 10, 12, 7, ''Person'', sysutcdatetime(), sysutcdatetime())';
exec #try 'a step by hand that names nobody', 'refused', 'insert dlv.ShipmentEvent (TenantId, Id, ShipmentId, FromStatus, ToStatus, Source, At, SavedAt) values (1, 1, 1, 10, 11, ''Person'', sysutcdatetime(), sysutcdatetime())';
exec #try 'a number blocked twice', 'refused', 'insert cus.BlockedNumber (TenantId, Id, PhoneHash, OrderId, OrderNumber, ReasonItemId, BlockedBy, At) values (1, 1, 0x07, 100, 100, 1, 7, sysutcdatetime()), (1, 2, 0x07, 101, 101, 1, 7, sysutcdatetime())';
exec #try 'a gift', 'accepted', 'insert bil.GiftGrant (TenantId, Id, WalletId, Amount, [Left], Currency, Reason, GivenBy, StartsAt, State, WalletEntryId) values (1, 1, 60, 50, 50, ''EGP'', ''x'', 7, sysutcdatetime(), ''Open'', 5)';
exec #try 'more of a gift spent than it has', 'refused', 'update bil.GiftGrant set [Left] = -1 where TenantId = 1 and Id = 1';
exec #try 'a discount row of another company', 'refused', 'insert web.Discount (TenantId, Id, Kind, Value, StartsAt, OncePerPhone, State) values (2, 9, ''Amount'', 10, sysutcdatetime(), 0, ''Active'')';
exec sp_set_session_context N'TenantId', 2;
insert #r select 'shipments that company 2 sees', '0', cast(count(*) as varchar), null from dlv.Shipment;
select case when want = got then 'ok  ' else 'BAD ' end ok, rule_, want, got, error_ from #r order by n;
select concat('rules: ', sum(iif(want = got, 1, 0)), ' of ', count(*), ' as expected') from #r;
select concat('new tables: ', sum(iif(s.name = 'plat', 1, 0)), ' in the platform store, ', sum(iif(s.name <> 'plat', 1, 0)), ' in the company store') from sys.tables t join sys.schemas s on s.schema_id = t.schema_id
 where t.create_date > (select max(create_date) from sys.tables where name in ('WalletEntry', 'TopUp')) and t.name <> 'StorefrontHost' and s.name <> 'dbo';
