-- Trial 5 (feature 013, P-15): do the tables of specs/013-first-slice/data-model.md hold their rules in the database?
-- This is a trial, not the product. The real tables come from EF migrations. If the two differ, data-model.md is right.
-- The base columns (CreatedBy, ChangedAt, ChangedBy) are left out; CreatedAt and the row version are here because of their size.
set nocount on;
use master;
if db_id('ErpTrial_Slice') is not null begin alter database ErpTrial_Slice set single_user with rollback immediate; drop database ErpTrial_Slice; end
create database ErpTrial_Slice;
go
alter database ErpTrial_Slice set recovery simple;
alter database ErpTrial_Slice set read_committed_snapshot on;
go
use ErpTrial_Slice;
go
create schema cat; 
go
create schema inv;
go
create schema cus;
go
create schema ord;
go
create schema msg;
go
create schema bil;
go
create schema web;
go
create schema plat;
go
-- ───────────── platform store ─────────────
create table plat.Place (
  Code varchar(20) not null primary key, MarketCode varchar(20) not null, ParentCode varchar(20) null references plat.Place (Code),
  Level tinyint not null, NameAr nvarchar(100) not null, NameEn nvarchar(100) not null, SearchText nvarchar(200) not null,
  SortOrder int not null, State varchar(40) not null, constraint CK_Place_Level check ((Level = 1 and ParentCode is null) or (Level > 1 and ParentCode is not null)));
create index IX_Place_Parent on plat.Place (MarketCode, ParentCode, SortOrder);
create table plat.TopUpRoute (GatewayOrderRef varchar(100) not null primary key, TenantId int not null, CreatedAt datetime2(3) not null);
create table plat.WhatsAppRoute (ProviderMessageId varchar(200) not null primary key, TenantId int not null, MessageId bigint not null, SentAt datetime2(3) not null);
create index IX_WhatsAppRoute_Sent on plat.WhatsAppRoute (SentAt);
create table plat.WebhookInbox (
  Id bigint not null primary key, Source varchar(40) not null, ProviderEventId varchar(200) not null, Body varchar(max) null,
  State varchar(40) not null, Tries int not null, NextTryAt datetime2(3) not null, ReceivedAt datetime2(3) not null, Error varchar(100) null,
  constraint UX_WebhookInbox_Event unique (Source, ProviderEventId),
  constraint CK_WebhookInbox_Body check ((State = 'Done' and Body is null) or State <> 'Done'));
create index IX_WebhookInbox_Next on plat.WebhookInbox (NextTryAt) where State = 'Waiting';
go
-- ───────────── catalogue ─────────────
create table cat.Category (
  TenantId int not null, Id bigint not null, NameAr nvarchar(200) not null, NameEn nvarchar(200) null, Slug varchar(150) not null,
  ImageKey varchar(200) null, IsVisible bit not null, SortOrder int not null, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_Category primary key (TenantId, Id));
create unique index UX_Category_Slug on cat.Category (TenantId, Slug);
create table cat.SizeGuide (
  TenantId int not null, Id bigint not null, NameAr nvarchar(200) not null, NameEn nvarchar(200) null, Body json not null, State varchar(40) not null,
  CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_SizeGuide primary key (TenantId, Id));
create table cat.Product (
  TenantId int not null, Id bigint not null, Kind varchar(40) not null, Status varchar(40) not null, SellWhenOut bit not null default 0, NameAr nvarchar(200) not null, NameEn nvarchar(200) null,
  Slug varchar(150) not null, CategoryId bigint null, SizeGuideId bigint null, UnitItemId bigint null, SearchWords nvarchar(400) null,
  Details json not null, Custom json not null, SortOrder int not null, PublishedAt datetime2(3) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_Product primary key (TenantId, Id),
  constraint FK_Product_Category foreign key (TenantId, CategoryId) references cat.Category (TenantId, Id),
  constraint FK_Product_SizeGuide foreign key (TenantId, SizeGuideId) references cat.SizeGuide (TenantId, Id));
create unique index UX_Product_Slug on cat.Product (TenantId, Slug);
create index IX_Product_List on cat.Product (TenantId, Status, CategoryId, SortOrder);
create table cat.ProductText (
  TenantId int not null, ProductId bigint not null, Language char(2) not null, Description nvarchar(max) null, SeoTitle nvarchar(120) null, SeoDescription nvarchar(320) null,
  CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_ProductText primary key (TenantId, ProductId, Language),
  constraint FK_ProductText_Product foreign key (TenantId, ProductId) references cat.Product (TenantId, Id));
create table cat.ProductOption (
  TenantId int not null, Id bigint not null, ProductId bigint not null, Kind varchar(40) not null, NameAr nvarchar(100) not null, NameEn nvarchar(100) null, SortOrder int not null,
  CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_ProductOption primary key (TenantId, Id),
  constraint UX_ProductOption_Product unique (TenantId, ProductId, Id),
  constraint FK_ProductOption_Product foreign key (TenantId, ProductId) references cat.Product (TenantId, Id));
create table cat.ProductOptionValue (
  TenantId int not null, Id bigint not null, OptionId bigint not null, NameAr nvarchar(100) not null, NameEn nvarchar(100) null, Color char(7) null, SortOrder int not null, State varchar(40) not null,
  CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_ProductOptionValue primary key (TenantId, Id),
  constraint UX_ProductOptionValue_Option unique (TenantId, OptionId, Id),
  constraint FK_ProductOptionValue_Option foreign key (TenantId, OptionId) references cat.ProductOption (TenantId, Id));
create table cat.Variant (
  TenantId int not null, Id bigint not null, ProductId bigint not null, ChoiceKey varchar(200) not null, Sku varchar(80) null, Barcode varchar(50) null,
  Price decimal(19,4) not null, CompareAtPrice decimal(19,4) null, Currency char(3) not null, WeightGrams int null, State varchar(40) not null, SortOrder int not null,
  CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_Variant primary key (TenantId, Id),
  constraint UX_Variant_Product unique (TenantId, ProductId, Id),
  constraint CK_Variant_Price check (Price >= 0 and (CompareAtPrice is null or CompareAtPrice > Price)), constraint CK_Variant_Weight check (WeightGrams is null or WeightGrams >= 0),
  constraint FK_Variant_Product foreign key (TenantId, ProductId) references cat.Product (TenantId, Id));
create unique index UX_Variant_Choice on cat.Variant (TenantId, ProductId, ChoiceKey) where State <> 'Archived';
create unique index UX_Variant_Sku on cat.Variant (TenantId, Sku) where Sku is not null and State <> 'Archived';
create unique index UX_Variant_Barcode on cat.Variant (TenantId, Barcode) where Barcode is not null and State <> 'Archived';
-- The product is repeated so the database itself refuses a size of another product.
create table cat.VariantChoice (
  TenantId int not null, VariantId bigint not null, OptionId bigint not null, ProductId bigint not null, ValueId bigint not null,
  constraint PK_VariantChoice primary key (TenantId, VariantId, OptionId),
  constraint FK_VariantChoice_Variant foreign key (TenantId, ProductId, VariantId) references cat.Variant (TenantId, ProductId, Id),
  constraint FK_VariantChoice_Option foreign key (TenantId, ProductId, OptionId) references cat.ProductOption (TenantId, ProductId, Id),
  constraint FK_VariantChoice_Value foreign key (TenantId, OptionId, ValueId) references cat.ProductOptionValue (TenantId, OptionId, Id));
create table cat.ProductImage (
  TenantId int not null, Id bigint not null, ProductId bigint not null, OptionValueId bigint null, StorageKey varchar(200) not null, AltAr nvarchar(200) null, AltEn nvarchar(200) null,
  Width int not null, Height int not null, SortOrder int not null, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_ProductImage primary key (TenantId, Id), constraint FK_ProductImage_Product foreign key (TenantId, ProductId) references cat.Product (TenantId, Id));
create index IX_ProductImage_Product on cat.ProductImage (TenantId, ProductId, SortOrder);
go
-- ───────────── stock ─────────────
create table inv.StockLocation (
  TenantId int not null, Id bigint not null, WarehouseId bigint not null, Kind varchar(40) not null, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_StockLocation primary key (TenantId, Id));
create unique index UX_StockLocation_Main on inv.StockLocation (TenantId, WarehouseId) where Kind = 'Warehouse';
create table inv.StockBalance (
  TenantId int not null, VariantId bigint not null, LocationId bigint not null, OnHand decimal(19,4) not null, Reserved decimal(19,4) not null,
  Available as (OnHand - Reserved) persisted, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_StockBalance primary key (TenantId, VariantId, LocationId), constraint CK_StockBalance_Reserved check (Reserved >= 0),
  constraint FK_StockBalance_Location foreign key (TenantId, LocationId) references inv.StockLocation (TenantId, Id));
create table inv.StockMovement (
  TenantId int not null, Id bigint not null, VariantId bigint not null, LocationId bigint not null, Type varchar(40) not null, Quantity decimal(19,4) not null, OnHandAfter decimal(19,4) not null,
  UnitCost decimal(19,4) null, Currency char(3) null, ReasonItemId bigint null, SourceKind varchar(60) null, SourceId bigint null, ActorId bigint null, At datetime2(3) not null,
  constraint PK_StockMovement primary key (TenantId, Id), constraint CK_StockMovement_Quantity check (Quantity <> 0));
create index IX_StockMovement_Variant on inv.StockMovement (TenantId, VariantId, Id);
create table inv.StockReservation (
  TenantId int not null, Id bigint not null, VariantId bigint not null, LocationId bigint not null, Quantity decimal(19,4) not null, State varchar(40) not null,
  SourceKind varchar(60) not null, SourceId bigint not null, SourceLineId bigint not null, EndedAt datetime2(3) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_StockReservation primary key (TenantId, Id), constraint CK_StockReservation_Quantity check (Quantity > 0));
create unique index UX_StockReservation_Open on inv.StockReservation (TenantId, SourceKind, SourceId, SourceLineId) where State in ('Waiting', 'Reserved');
create index IX_StockReservation_Waiting on inv.StockReservation (TenantId, VariantId, Id) where State = 'Waiting';
go
-- ───────────── shipping prices of the store ─────────────
create table web.ShippingZone (
  TenantId int not null, Id bigint not null, StorefrontId bigint null, NameAr nvarchar(100) not null, NameEn nvarchar(100) null, Price decimal(19,4) not null, Currency char(3) not null,
  DaysFrom int not null, DaysTo int not null, SortOrder int not null, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_ShippingZone primary key (TenantId, Id), constraint CK_ShippingZone check (Price >= 0 and DaysFrom >= 0 and DaysTo >= DaysFrom));
create table web.ShippingZonePlace (
  TenantId int not null, Id bigint not null, StorefrontId bigint null, PlaceCode varchar(20) not null, ZoneId bigint null, Price decimal(19,4) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_ShippingZonePlace primary key (TenantId, Id), constraint CK_ShippingZonePlace check (ZoneId is not null or Price is null),
  constraint FK_ShippingZonePlace_Zone foreign key (TenantId, ZoneId) references web.ShippingZone (TenantId, Id));
create unique index UX_ShippingZonePlace_Place on web.ShippingZonePlace (TenantId, StorefrontId, PlaceCode);
go
-- ───────────── customers ─────────────
create table cus.Customer (
  TenantId int not null, Id bigint not null, Type varchar(40) not null, Name nvarchar(200) not null, Phone varchar(20) null, PhoneHash binary(32) null, SecondPhone varchar(20) null, Email varchar(254) null,
  Language char(2) not null, State varchar(40) not null, Custom json not null, CreatedAt datetime2(3) not null, RowVersion rowversion, constraint PK_Customer primary key (TenantId, Id));
create unique index UX_Customer_Phone on cus.Customer (TenantId, PhoneHash) where PhoneHash is not null and Type = 'Person';
create table cus.CustomerAddress (
  TenantId int not null, Id bigint not null, CustomerId bigint not null, PlaceCode varchar(20) not null, CityCode varchar(20) null, CityName nvarchar(100) null, District nvarchar(100) null,
  Street nvarchar(400) not null, Landmark nvarchar(200) null, ShortAddress varchar(20) null, LastUsedAt datetime2(3) not null, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_CustomerAddress primary key (TenantId, Id), constraint FK_CustomerAddress_Customer foreign key (TenantId, CustomerId) references cus.Customer (TenantId, Id));
create index IX_CustomerAddress_Customer on cus.CustomerAddress (TenantId, CustomerId, LastUsedAt);
go
-- ───────────── orders ─────────────
create table ord.[Order] (
  TenantId int not null, Id bigint not null, LegalEntityId bigint not null, BranchId bigint not null, StorefrontId bigint null, Number int null, Channel varchar(40) not null,
  SourceKind varchar(60) null, SourceRef varchar(100) null, AgentId bigint null, CustomerId bigint null,
  State varchar(40) not null, StateAt datetime2(3) not null, PlacedAt datetime2(3) not null, NeedsConfirmation bit not null,
  ConfirmedAt datetime2(3) null, ConfirmedBy bigint null, ChargeMoment varchar(40) null, ChargedAt datetime2(3) null,
  CancelledAt datetime2(3) null, CancelledByKind varchar(40) null, CancelledBy bigint null, CancelReasonId bigint null,
  PhoneHash binary(32) null, ItemsHash binary(32) not null, ReenteredFromId bigint null, DuplicateOfId bigint null,
  PlaceCode varchar(20) null, CityCode varchar(20) null, CityName nvarchar(100) null,
  Currency char(3) not null, ProductsTotal decimal(19,4) not null, DiscountTotal decimal(19,4) not null, ShippingPrice decimal(19,4) not null, ChargesTotal decimal(19,4) not null, TaxTotal decimal(19,4) not null,
  Total as (ProductsTotal - DiscountTotal + ShippingPrice + ChargesTotal + TaxTotal) persisted, FeeBase as (ProductsTotal - DiscountTotal) persisted,
  PaymentMethod varchar(40) not null, PaymentState varchar(40) not null, PaidAmount decimal(19,4) not null, ReturnedAmount decimal(19,4) not null,
  ShippingZoneId bigint null, DaysFrom int null, DaysTo int null, WarehouseId bigint null, StockState varchar(40) not null,
  DataMode varchar(40) not null, OpenFields varchar(100) not null, Language char(2) not null, Voice varchar(40) not null, TrackingKey varchar(40) not null, ConfigAt datetime2(3) not null, Custom json not null,
  CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_Order primary key (TenantId, Id),
  constraint CK_Order_Draft check (State = 'Draft' or (Number is not null and PlaceCode is not null)),
  constraint CK_Order_Charged check ((ChargedAt is null and ChargeMoment is null) or (ChargedAt is not null and ChargeMoment is not null)),
  constraint CK_Order_ConfirmedIsCharged check (State not in ('Confirmed', 'Preparing', 'Shipped', 'Delivered', 'Returned') or (ChargedAt is not null and ConfirmedAt is not null)),
  constraint CK_Order_Cancelled check ((State = 'Cancelled' and CancelledAt is not null and CancelledByKind is not null) or (State <> 'Cancelled' and CancelledAt is null)),
  constraint CK_Order_NoCustomerBeforeCharge check (CustomerId is null or ChargedAt is not null or Channel not in ('Storefront', 'Manual')),
  constraint CK_Order_Money check (ProductsTotal >= 0 and DiscountTotal >= 0 and DiscountTotal <= ProductsTotal and ShippingPrice >= 0 and ReturnedAmount <= PaidAmount));
create unique index UX_Order_Number on ord.[Order] (TenantId, StorefrontId, Number) where Number is not null;
create unique index UX_Order_TrackingKey on ord.[Order] (TenantId, TrackingKey);
create unique index UX_Order_Source on ord.[Order] (TenantId, SourceKind, SourceRef) where SourceRef is not null;
create index IX_Order_State on ord.[Order] (TenantId, State, Id);
create index IX_Order_Phone on ord.[Order] (TenantId, PhoneHash, PlacedAt) include (State, ItemsHash) where PhoneHash is not null;
create index IX_Order_Customer on ord.[Order] (TenantId, CustomerId, Id) where CustomerId is not null;
create table ord.OrderLine (
  TenantId int not null, Id bigint not null, OrderId bigint not null, LineNumber int not null, ProductId bigint not null, VariantId bigint not null, NameAr nvarchar(200) not null, NameEn nvarchar(200) null,
  ChoiceAr nvarchar(200) null, ChoiceEn nvarchar(200) null, Sku varchar(80) null, Quantity decimal(19,4) not null, ListPrice decimal(19,4) not null, UnitPrice decimal(19,4) not null, PriceSource varchar(40) not null,
  PriceSourceId bigint null, TierLabel nvarchar(60) null, Discount decimal(19,4) not null, LineTotal decimal(19,4) not null, WeightGrams int null, Custom json not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_OrderLine primary key (TenantId, Id), constraint FK_OrderLine_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id),
  constraint CK_OrderLine check (Quantity > 0 and UnitPrice >= 0 and Discount >= 0 and LineTotal >= 0));
create unique index UX_OrderLine_Number on ord.OrderLine (TenantId, OrderId, LineNumber);
create index IX_OrderLine_Variant on ord.OrderLine (TenantId, VariantId, OrderId);
create table ord.OrderContact (
  TenantId int not null, OrderId bigint not null, Name varchar(1000) null, Phone varchar(400) null, SecondPhone varchar(400) null, Email varchar(800) null, District varchar(800) null, Street varchar(2400) null,
  Landmark varchar(1200) null, ShortAddress varchar(400) null, Note varchar(3000) null, ErasedAt datetime2(3) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_OrderContact primary key (TenantId, OrderId), constraint FK_OrderContact_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id),
  constraint CK_OrderContact_Erased check (ErasedAt is null or coalesce(Name, Phone, SecondPhone, Email, District, Street, Landmark, ShortAddress, Note) is null));
create table ord.OrderConfirmation (
  TenantId int not null, OrderId bigint not null, State varchar(40) not null, HoldReason varchar(40) null, HeldAt datetime2(3) null, SentAt datetime2(3) null, DeliveredAt datetime2(3) null, ReminderSentAt datetime2(3) null,
  RevealFrom datetime2(3) null, CancelAt datetime2(3) null, NextStep varchar(40) null, NextStepAt datetime2(3) null, Sends int not null, LastSendAt datetime2(3) null, AnsweredAt datetime2(3) null, RestoreUntil datetime2(3) null,
  RestoredAt datetime2(3) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_OrderConfirmation primary key (TenantId, OrderId), constraint FK_OrderConfirmation_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id),
  constraint CK_OrderConfirmation_Held check ((State = 'Held' and HoldReason is not null) or (State <> 'Held' and HoldReason is null)),
  constraint CK_OrderConfirmation_NoTimerWhileHeld check (State <> 'Held' or (HoldReason = 'OrderReview' and NextStep is not null and NextStep = 'Cancel') or (HoldReason <> 'OrderReview' and NextStepAt is null)),
  constraint CK_OrderConfirmation_TimerFromDelivery check (RevealFrom is null or DeliveredAt is not null or State not in ('Waiting', 'Held', 'Sent')),
  constraint CK_OrderConfirmation_Next check ((NextStep is null and NextStepAt is null) or (NextStep is not null and NextStepAt is not null)));
create index IX_OrderConfirmation_Next on ord.OrderConfirmation (TenantId, NextStepAt) where NextStepAt is not null;
create index IX_OrderConfirmation_Held on ord.OrderConfirmation (TenantId, HoldReason, OrderId) where HoldReason is not null;
create table ord.OrderFee (
  TenantId int not null, OrderId bigint not null, Moment varchar(40) not null, Schedule varchar(60) not null, ScheduleChangeId bigint null, ScheduleVersion int not null, Kind varchar(40) not null,
  BandFrom decimal(19,4) null, BandTo decimal(19,4) null, Base decimal(19,4) not null, Amount decimal(19,4) not null, Currency char(3) not null, WalletEntryId bigint not null, ActorId bigint null, At datetime2(3) not null,
  constraint PK_OrderFee primary key (TenantId, OrderId), constraint CK_OrderFee_Amount check (Amount >= 0 and Base >= 0),
  constraint FK_OrderFee_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id));
create table ord.OrderOrigin (
  TenantId int not null, OrderId bigint not null, PlacedFrom varchar(40) not null, IpHash binary(32) null, DeviceHash binary(32) null, At datetime2(3) not null, constraint PK_OrderOrigin primary key (TenantId, OrderId),
  constraint FK_OrderOrigin_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id));
create index IX_OrderOrigin_Ip on ord.OrderOrigin (TenantId, IpHash, At) where IpHash is not null;
create index IX_OrderOrigin_Device on ord.OrderOrigin (TenantId, DeviceHash, At) where DeviceHash is not null;
go
-- ───────────── WhatsApp ─────────────
create table msg.WhatsAppMessage (
  TenantId int not null, Id bigint not null, StorefrontId bigint null, SourceKind varchar(60) not null, SourceId bigint not null, Purpose varchar(40) not null, SendKey varchar(100) not null, Template varchar(60) not null,
  TemplateVersion int not null, Language char(2) not null, Sender varchar(40) not null, State varchar(40) not null, ProviderMessageId varchar(200) null, Tries int not null, NextTryAt datetime2(3) null,
  SentAt datetime2(3) null, DeliveredAt datetime2(3) null, ReadAt datetime2(3) null, FailedAt datetime2(3) null, Error varchar(100) null, PriceCategory varchar(40) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_WhatsAppMessage primary key (TenantId, Id));
create unique index UX_WhatsAppMessage_SendKey on msg.WhatsAppMessage (TenantId, SendKey);
create index IX_WhatsAppMessage_Next on msg.WhatsAppMessage (TenantId, NextTryAt) where State = 'Waiting';
create index IX_WhatsAppMessage_Source on msg.WhatsAppMessage (TenantId, SourceKind, SourceId, Id);
create table msg.WhatsAppReply (
  TenantId int not null, Id bigint not null, MessageId bigint not null, ProviderMessageId varchar(200) not null, Action varchar(40) not null, Result varchar(40) not null, At datetime2(3) not null,
  constraint PK_WhatsAppReply primary key (TenantId, Id), constraint FK_WhatsAppReply_Message foreign key (TenantId, MessageId) references msg.WhatsAppMessage (TenantId, Id));
create unique index UX_WhatsAppReply_Provider on msg.WhatsAppReply (TenantId, ProviderMessageId);
create table msg.MessageDay (
  TenantId int not null, StorefrontId bigint not null, Day date not null, Sent int not null, Budget int null, AlertedAt datetime2(3) null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_MessageDay primary key (TenantId, StorefrontId, Day));
go
-- ───────────── wallet (002, with the columns that this slice adds) ─────────────
create table bil.Wallet (TenantId int not null, Id bigint not null, Currency char(3) not null, Balance decimal(19,4) not null, GiftBalance decimal(19,4) not null default 0, State varchar(40) not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_Wallet primary key (TenantId, Id), constraint CK_Wallet_Gift check (GiftBalance >= 0));
create unique index UX_Wallet_Currency on bil.Wallet (TenantId, Currency);
create table bil.WalletEntry (
  TenantId int not null, Id bigint not null, WalletId bigint not null, Type varchar(40) not null, Amount decimal(19,4) not null, BalanceAfter decimal(19,4) not null, ChargeKey varchar(100) not null,
  RefKind varchar(60) not null, RefId bigint not null, RefLabel varchar(60) null, StorefrontId bigint null, Base decimal(19,4) null, GiftPart decimal(19,4) not null default 0,
  Method varchar(40) null, LinkedEntryId bigint null, ActorId bigint null, IsAutomatic bit not null, At datetime2(3) not null,
  constraint PK_WalletEntry primary key (TenantId, Id), constraint FK_WalletEntry_Wallet foreign key (TenantId, WalletId) references bil.Wallet (TenantId, Id));
create unique index UX_WalletEntry_ChargeKey on bil.WalletEntry (TenantId, WalletId, ChargeKey);
create index IX_WalletEntry_Type on bil.WalletEntry (TenantId, WalletId, Type, Id);
create table bil.TopUp (
  TenantId int not null, Id bigint not null, WalletId bigint not null, Reference varchar(30) not null, Method varchar(40) not null, Amount decimal(19,4) not null, PaymentFee decimal(19,4) not null, ToPay as (Amount + PaymentFee) persisted,
  Currency char(3) not null, State varchar(40) not null, GatewayOrderRef varchar(100) null, GatewayPaymentRef varchar(100) null, PayCode varchar(40) null, ExpiresAt datetime2(3) null, PaidAt datetime2(3) null, FailCode varchar(60) null,
  WalletEntryId bigint null, ReturnToKind varchar(60) null, ReturnToId bigint null, RequestedBy bigint not null, CreatedAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_TopUp primary key (TenantId, Id), constraint FK_TopUp_Wallet foreign key (TenantId, WalletId) references bil.Wallet (TenantId, Id),
  constraint CK_TopUp_Paid check ((State = 'Paid' and PaidAt is not null and WalletEntryId is not null) or (State <> 'Paid' and WalletEntryId is null)), constraint CK_TopUp_Amount check (Amount > 0 and PaymentFee >= 0));
create unique index UX_TopUp_Reference on bil.TopUp (TenantId, Reference);
create unique index UX_TopUp_Gateway on bil.TopUp (TenantId, GatewayPaymentRef) where GatewayPaymentRef is not null;
create index IX_TopUp_Open on bil.TopUp (TenantId, ExpiresAt) where State in ('Pending', 'Processing');
go
-- ───────────── the wall between companies (T-05) ─────────────
create schema sec;
go
create function sec.OwnCompany(@TenantId int) returns table with schemabinding as
return select 1 as Own where @TenantId = cast(session_context(N'TenantId') as int) or user_name() = N'erp_reader';
go
create or alter procedure dbo.BuildWall as
begin
  declare @s nvarchar(max) = N'';
  select @s += concat('create security policy sec.', quotename(concat(schema_name(t.schema_id), t.name)), ' add filter predicate sec.OwnCompany(TenantId) on ', quotename(schema_name(t.schema_id)), '.', quotename(t.name),
    ', add block predicate sec.OwnCompany(TenantId) on ', quotename(schema_name(t.schema_id)), '.', quotename(t.name), ' with (state = on);')
  from sys.tables t where schema_name(t.schema_id) <> 'plat' and exists (select 1 from sys.columns c where c.object_id = t.object_id and c.name = 'TenantId');
  exec (@s);
end
go
