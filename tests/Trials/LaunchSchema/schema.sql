-- Trial 6 (feature 014, N-22): the new tables of specs/014-store-launch/data-model.md, on top of the tables of trial 5.
-- This is a trial, not the product. The real tables come from EF migrations. If the two differ, data-model.md is right.
-- The base columns (CreatedAt, CreatedBy, ChangedAt, ChangedBy) are left out.
set nocount on;
go
create schema dlv;
go
create schema cfg;
go
create schema doc;
go
-- ───────────── platform store ─────────────
create table plat.SignUp (
  Id bigint not null primary key, MarketCode varchar(20) not null, Name varchar(400) null, Phone varchar(300) null, PhoneHash binary(32) not null, Email varchar(500) null, PasswordHash varchar(300) null,
  TermsValueId bigint not null, CodeHash varchar(300) null, CodeChannel varchar(40) null, CodeTries int not null default 0, CodeExpiresAt datetime2(3) null, State varchar(40) not null,
  UserId bigint null, TenantId int null, Approval varchar(40) not null, DecidedBy bigint null, DecidedAt datetime2(3) null, DecisionReason nvarchar(500) null, LastStep varchar(40) null,
  RemindedAt datetime2(3) null, LinkWarnedAt datetime2(3) null, DeviceHash binary(32) null, IpHash binary(32) null, RowVersion rowversion,
  constraint CK_SignUp_Done check (State <> 'Done' or (UserId is not null and TenantId is not null and Phone is null and Email is null and PasswordHash is null)),
  constraint CK_SignUp_Refused check (Approval <> 'Refused' or (DecisionReason is not null and DecidedBy is not null)));
create unique index UX_SignUp_Tenant on plat.SignUp (TenantId) where TenantId is not null;
create table plat.SignUpInterest (Id bigint not null primary key, MarketCode varchar(20) not null, Phone varchar(300) null, AgreedAt datetime2(3) not null, State varchar(40) not null,
  constraint CK_SignUpInterest_Phone check (State <> 'Told' or Phone is null));
create table plat.SendCount (Kind varchar(40) not null, KeyHash binary(32) not null, Day date not null, Count int not null, constraint PK_SendCount primary key (Kind, KeyHash, Day));
create table plat.TermsAcceptance (Id bigint not null primary key, UserId bigint not null, TenantId int not null, TermsValueId bigint not null, At datetime2(3) not null, IpHash binary(32) null,
  constraint UX_TermsAcceptance unique (TenantId, TermsValueId, UserId));
create table plat.MerchantDocument (Id bigint not null primary key, TenantId int not null, KindItemId bigint not null, StorageKey varchar(200) not null, State varchar(40) not null, DecidedBy bigint null, DecidedAt datetime2(3) null, Reason nvarchar(500) null, RowVersion rowversion,
  constraint CK_MerchantDocument_Refused check (State <> 'Refused' or Reason is not null));
create unique index UX_MerchantDocument_Kind on plat.MerchantDocument (TenantId, KindItemId) where State in ('Waiting', 'Accepted');
create table plat.StorefrontHost (
  Id bigint not null primary key, Host varchar(253) not null, TenantId int not null, StorefrontId bigint not null, Kind varchar(40) not null, IsPrimary bit not null, State varchar(40) not null, RedirectUntil datetime2(3) null,
  CertificateEndsAt datetime2(3) null, CertificateCheckedAt datetime2(3) null, ToldAt datetime2(3) null, LastCheckAt datetime2(3) null, LastError nvarchar(400) null, RowVersion rowversion,
  constraint CK_StorefrontHost_Redirect check ((State = 'Redirect' and RedirectUntil is not null) or (State <> 'Redirect' and RedirectUntil is null)),
  constraint CK_StorefrontHost_Primary check (IsPrimary = 0 or State in ('Active', 'Reserved')));
create unique index UX_StorefrontHost_Host on plat.StorefrontHost (Host);
create unique index UX_StorefrontHost_Primary on plat.StorefrontHost (StorefrontId) where IsPrimary = 1;
create table plat.DomainClaim (Id bigint not null primary key, Host varchar(253) not null, TenantId int not null, StorefrontId bigint not null, Token varchar(60) not null, PointsToUs varchar(40) not null, HasToken varchar(40) not null, FoundInstead nvarchar(400) null,
  State varchar(40) not null, LastCheckAt datetime2(3) null, NextCheckAt datetime2(3) null, RowVersion rowversion,
  constraint CK_DomainClaim_Verified check (State <> 'Verified' or (PointsToUs = 'Yes' and HasToken = 'Yes')));
create unique index UX_DomainClaim_Open on plat.DomainClaim (StorefrontId, Host) where State = 'Waiting';
create table plat.SenderNumber (Id bigint not null primary key, PhoneNumberRef varchar(60) not null unique, AccountRef varchar(60) not null, PortfolioRef varchar(60) not null, Role varchar(40) not null, State varchar(40) not null, IsSending bit not null,
  StoppedAt datetime2(3) null, StoppedReason nvarchar(400) null, StoppedBy bigint null, DailyLimit int null, LimitCheckedAt datetime2(3) null, RowVersion rowversion,
  constraint CK_SenderNumber_Sending check (IsSending = 0 or State = 'Active'), constraint CK_SenderNumber_Stopped check (State <> 'Stopped' or (StoppedAt is not null and StoppedReason is not null)));
create unique index UX_SenderNumber_One on plat.SenderNumber (IsSending) where IsSending = 1;
create table plat.MetaCostDay (SenderNumberId bigint not null references plat.SenderNumber (Id), Day date not null, Country char(2) not null, Category varchar(40) not null, Messages int not null, Cost decimal(19,4) not null, Currency char(3) not null, ReadAt datetime2(3) not null,
  constraint PK_MetaCostDay primary key (SenderNumberId, Day, Country, Category));
create table plat.TenantDay (TenantId int not null, StorefrontId bigint not null, Day date not null, Orders int not null, Confirmed int not null, CancelledBefore int not null, Reentered int not null, Revealed int not null, RevealedThenCancelled int not null, Held int not null,
  Fees decimal(19,4) not null, Sales decimal(19,4) not null, Currency char(3) not null, constraint PK_TenantDay primary key (TenantId, StorefrontId, Day));
create table plat.StoreMessageDay (TenantId int not null, StorefrontId bigint not null, Day date not null, Category varchar(40) not null, Messages int not null, constraint PK_StoreMessageDay primary key (TenantId, StorefrontId, Day, Category));
create table plat.OwnerMark (TenantId int not null, Kind varchar(40) not null, Mark binary(32) not null, At datetime2(3) not null, constraint PK_OwnerMark primary key (TenantId, Kind, Mark));
create index IX_OwnerMark_Mark on plat.OwnerMark (Mark, Kind);
create table plat.OrderReport (Id bigint not null primary key, TenantId int not null, OrderId bigint not null, OrderNumber bigint not null, ReasonItemId bigint not null, Text nvarchar(1000) null, State varchar(40) not null, DueAt datetime2(3) not null,
  AssignedTo bigint null, AnsweredBy bigint null, AnsweredAt datetime2(3) null, Answer nvarchar(1000) null, RowVersion rowversion,
  constraint CK_OrderReport_Answer check (State = 'Open' or (Answer is not null and AnsweredBy is not null and AnsweredAt is not null)));
create unique index UX_OrderReport_Open on plat.OrderReport (TenantId, OrderId) where State = 'Open';
create index IX_OrderReport_Due on plat.OrderReport (DueAt) where State = 'Open';
create table plat.WalletAdjustment (Id bigint not null primary key, TenantId int not null, WalletId bigint not null, Kind varchar(40) not null, Amount decimal(19,4) not null, Currency char(3) not null, Reason nvarchar(500) not null, OrderReportId bigint null references plat.OrderReport (Id), OrderId bigint null, GiftEndsAt datetime2(3) null,
  RequestedBy bigint not null, NeedsSecond bit not null, State varchar(40) not null, DecidedBy bigint null, DecidedAt datetime2(3) null, DecisionReason nvarchar(500) null, WalletEntryId bigint null, RowVersion rowversion,
  constraint CK_WalletAdjustment_Amount check (Amount <> 0),
  constraint CK_WalletAdjustment_TwoPeople check (NeedsSecond = 0 or State not in ('Approved', 'Done') or (DecidedBy is not null and DecidedBy <> RequestedBy)),
  constraint CK_WalletAdjustment_Done check ((State = 'Done' and WalletEntryId is not null) or (State <> 'Done' and WalletEntryId is null)));
create table plat.[Case] (Id bigint not null primary key, TenantId int not null, Kind varchar(60) not null, State varchar(40) not null, Score tinyint not null, Evidence json not null, AssignedTo bigint null, OpenedAt datetime2(3) not null, ClosedAt datetime2(3) null, CloseReason nvarchar(500) null, RowVersion rowversion,
  constraint CK_Case_Score check (Score <= 100), constraint CK_Case_Closed check ((State = 'Closed' and ClosedAt is not null and CloseReason is not null) or (State <> 'Closed' and ClosedAt is null)));
create unique index UX_Case_Open on plat.[Case] (TenantId, Kind) where State <> 'Closed';
create table plat.CaseEvent (Id bigint not null primary key, CaseId bigint not null references plat.[Case] (Id), Kind varchar(40) not null, ActorId bigint null, Text nvarchar(1000) null, At datetime2(3) not null);
create table plat.ErasureRequest (Id bigint not null primary key, PhoneHash binary(32) not null, Phone varchar(300) null, Language char(2) not null, ProvedBy varchar(40) not null, RequestedAt datetime2(3) not null, DueAt datetime2(3) not null, State varchar(40) not null, RunBy bigint null, DoneAt datetime2(3) null, RowVersion rowversion,
  constraint CK_ErasureRequest_Phone check ((State = 'Done' and Phone is null and DoneAt is not null) or (State <> 'Done' and Phone is not null)));
create unique index UX_ErasureRequest_Open on plat.ErasureRequest (PhoneHash) where State <> 'Done';
create table plat.ErasureStep (RequestId bigint not null references plat.ErasureRequest (Id), TenantId int not null, State varchar(40) not null, OpenOrders int not null, DoneAt datetime2(3) null, Counts json null, constraint PK_ErasureStep primary key (RequestId, TenantId));
create table plat.ErasureProof (TokenHash binary(32) not null primary key, SenderHash binary(32) null, Tries int not null, ExpiresAt datetime2(3) not null, UsedAt datetime2(3) null);
create table plat.TenantNote (Id bigint not null primary key, TenantId int not null, Text nvarchar(2000) not null, At datetime2(3) not null, ActorId bigint not null);
create table plat.OrderViewGrant (Id bigint not null primary key, TenantId int not null, OrderId bigint not null, UserId bigint not null, Reason nvarchar(500) not null, StartsAt datetime2(3) not null, EndsAt datetime2(3) not null, constraint CK_OrderViewGrant_Ends check (EndsAt > StartsAt));
create table plat.StoreMove (Id bigint not null primary key, TenantId int not null, FromStoreId bigint not null, ToStoreId bigint not null, State varchar(40) not null, Reason nvarchar(500) not null, RequestedBy bigint not null, StartedAt datetime2(3) null, PausedAt datetime2(3) null, SwitchedAt datetime2(3) null, EndedAt datetime2(3) null, PauseMs int null, SizeBytes bigint not null, Error varchar(200) null, OldCopyDeletedAt datetime2(3) null, RowVersion rowversion,
  constraint CK_StoreMove_Stores check (FromStoreId <> ToStoreId), constraint CK_StoreMove_OldCopy check (OldCopyDeletedAt is null or SwitchedAt is not null));
create unique index UX_StoreMove_One on plat.StoreMove (TenantId) where State in ('Planned', 'Copying', 'CatchingUp', 'Pausing');
create table plat.StoreMoveTable (MoveId bigint not null references plat.StoreMove (Id), TableName varchar(130) not null, Copied bigint not null, FromRows bigint null, ToRows bigint null, FromSum decimal(28,4) null, ToSum decimal(28,4) null, constraint PK_StoreMoveTable primary key (MoveId, TableName));
alter table plat.TopUpRoute add Reference varchar(30) null;
alter table plat.WebhookInbox add TenantId int null, ConnectionId bigint null;
go
create index IX_TopUpRoute_Reference on plat.TopUpRoute (Reference) where Reference is not null;
go
-- ───────────── orders (013, widened) ─────────────
alter table ord.[Order] add IsTest bit not null constraint DF_Order_IsTest default 0;
go
alter table ord.[Order] add constraint CK_Order_Test check (ChargeMoment is null or (IsTest = 1 and ChargeMoment = 'Test') or (IsTest = 0 and ChargeMoment <> 'Test'));
alter table ord.OrderConfirmation drop constraint CK_OrderConfirmation_NoTimerWhileHeld;
alter table ord.OrderConfirmation add constraint CK_OrderConfirmation_NoTimerWhileHeld check (State <> 'Held' or (HoldReason in ('BlockedNumber', 'OrderReview') and NextStep is not null and NextStep = 'Cancel') or (HoldReason not in ('BlockedNumber', 'OrderReview') and NextStepAt is null));
create table ord.OrderDiscount (TenantId int not null, OrderId bigint not null, DiscountId bigint not null, Code nvarchar(40) null, Kind varchar(40) not null, Value decimal(19,4) not null, Minimum decimal(19,4) null, Amount decimal(19,4) not null, RowVersion rowversion,
  constraint PK_OrderDiscount primary key (TenantId, OrderId, DiscountId), constraint FK_OrderDiscount_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id), constraint CK_OrderDiscount check (Amount >= 0));
create table ord.CardPayment (TenantId int not null, Id bigint not null, OrderId bigint not null, ConnectionId bigint not null, Gateway varchar(40) not null, IsTest bit not null, Amount decimal(19,4) not null, Currency char(3) not null, GatewayOrderRef varchar(100) null, GatewayPaymentRef varchar(100) null,
  State varchar(40) not null, ExpiresAt datetime2(3) not null, PaidAt datetime2(3) null, IsLate bit not null default 0, ReturnedAmount decimal(19,4) not null default 0, RowVersion rowversion,
  constraint PK_CardPayment primary key (TenantId, Id), constraint FK_CardPayment_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id),
  constraint CK_CardPayment_Paid check (State <> 'Paid' or (PaidAt is not null and GatewayPaymentRef is not null)), constraint CK_CardPayment_Returned check (ReturnedAmount >= 0 and ReturnedAmount <= Amount and (ReturnedAmount = 0 or State = 'Paid')));
create unique index UX_CardPayment_Open on ord.CardPayment (TenantId, OrderId) where State = 'Waiting';
create unique index UX_CardPayment_Ref on ord.CardPayment (TenantId, ConnectionId, GatewayPaymentRef) where GatewayPaymentRef is not null;
create index IX_CardPayment_Due on ord.CardPayment (ExpiresAt) where State = 'Waiting';
create table ord.CardPaymentEvent (TenantId int not null, Id bigint not null, PaymentId bigint not null, Kind varchar(40) not null, GatewayRef varchar(100) not null, Amount decimal(19,4) null, At datetime2(3) not null, ActorId bigint null,
  constraint PK_CardPaymentEvent primary key (TenantId, Id), constraint UX_CardPaymentEvent unique (TenantId, PaymentId, Kind, GatewayRef), constraint FK_CardPaymentEvent_Payment foreign key (TenantId, PaymentId) references ord.CardPayment (TenantId, Id));
create table ord.ReturnRequest (TenantId int not null, Id bigint not null, OrderId bigint not null, Kind varchar(40) not null, AskedBy varchar(40) not null, State varchar(40) not null, ReasonItemId bigint not null, Note varchar(max) null, PhotoId bigint null, RefuseReason nvarchar(500) null,
  ShippingPaidBy varchar(40) not null, ShippingPrice decimal(19,4) null, PriceDifference decimal(19,4) null, RefundWayItemId bigint null, RefundAmount decimal(19,4) null, RefundAt datetime2(3) null, RemindAt datetime2(3) null, ShipmentId bigint null, NewShipmentId bigint null, RowVersion rowversion,
  constraint PK_ReturnRequest primary key (TenantId, Id), constraint FK_ReturnRequest_Order foreign key (TenantId, OrderId) references ord.[Order] (TenantId, Id), constraint UX_ReturnRequest_Kind unique (TenantId, Id, Kind),
  constraint CK_ReturnRequest_Refused check (State <> 'Refused' or RefuseReason is not null));
create unique index UX_ReturnRequest_Open on ord.ReturnRequest (TenantId, OrderId) where State <> 'Refused' and State <> 'Finished';
create table ord.ReturnLine (TenantId int not null, RequestId bigint not null, OrderLineId bigint not null, Quantity decimal(19,4) not null, NewVariantId bigint null, GoodQuantity decimal(19,4) null, DamagedQuantity decimal(19,4) null, RowVersion rowversion,
  constraint PK_ReturnLine primary key (TenantId, RequestId, OrderLineId), constraint FK_ReturnLine_Request foreign key (TenantId, RequestId) references ord.ReturnRequest (TenantId, Id),
  constraint CK_ReturnLine check (Quantity > 0 and coalesce(GoodQuantity, 0) >= 0 and coalesce(DamagedQuantity, 0) >= 0 and coalesce(GoodQuantity, 0) + coalesce(DamagedQuantity, 0) <= Quantity));
go
-- ───────────── store ─────────────
create table web.StoreLook (TenantId int not null, Id bigint not null, StorefrontId bigint not null, VersionNo int not null, Body json not null, Source varchar(40) not null, RestoredFromId bigint null, At datetime2(3) not null, constraint PK_StoreLook primary key (TenantId, Id), constraint UX_StoreLook unique (TenantId, StorefrontId, VersionNo));
create table web.Page (TenantId int not null, Id bigint not null, StorefrontId bigint not null, Kind varchar(40) not null, Slug varchar(150) not null, State varchar(40) not null, SortOrder int not null, RowVersion rowversion,
  constraint PK_Page primary key (TenantId, Id), constraint UX_Page_Slug unique (TenantId, StorefrontId, Slug), constraint CK_Page_Privacy check (Kind <> 'Privacy' or State = 'Published'));
create unique index UX_Page_Kind on web.Page (TenantId, StorefrontId, Kind) where Kind <> 'Own';
create table web.PageText (TenantId int not null, PageId bigint not null, Language char(2) not null, Side varchar(10) not null, Title nvarchar(200) not null, Body json not null, RowVersion rowversion, constraint PK_PageText primary key (TenantId, PageId, Language, Side), constraint FK_PageText_Page foreign key (TenantId, PageId) references web.Page (TenantId, Id));
create table web.MenuItem (TenantId int not null, Id bigint not null, StorefrontId bigint not null, Place varchar(40) not null, Kind varchar(40) not null, TargetId bigint null, Url varchar(500) null, LabelAr nvarchar(100) null, LabelEn nvarchar(100) null, SortOrder int not null, RowVersion rowversion,
  constraint PK_MenuItem primary key (TenantId, Id), constraint CK_MenuItem_Target check ((Kind = 'Outside' and Url like 'https://%' and TargetId is null) or (Kind <> 'Outside' and Url is null and TargetId is not null)));
create table web.Discount (TenantId int not null, Id bigint not null, StorefrontId bigint null, Code nvarchar(40) null, Kind varchar(40) not null, Value decimal(19,4) not null, Minimum decimal(19,4) null, StartsAt datetime2(3) not null, EndsAt datetime2(3) null, MaxUses int null, UsedCount int not null default 0, OncePerPhone bit not null, State varchar(40) not null, RowVersion rowversion,
  constraint PK_Discount primary key (TenantId, Id), constraint CK_Discount_Value check ((Kind = 'Percent' and Value > 0 and Value <= 100) or (Kind = 'Amount' and Value > 0)),
  constraint CK_Discount_Uses check (UsedCount >= 0 and (MaxUses is null or UsedCount <= MaxUses)), constraint CK_Discount_Dates check (EndsAt is null or EndsAt > StartsAt));
create unique index UX_Discount_Code on web.Discount (TenantId, Code) where Code is not null and State = 'Active';
create table web.DiscountUse (TenantId int not null, DiscountId bigint not null, OrderId bigint not null, PhoneHash binary(32) null, OncePerPhone bit not null, Amount decimal(19,4) not null, State varchar(40) not null, RowVersion rowversion,
  constraint PK_DiscountUse primary key (TenantId, DiscountId, OrderId), constraint FK_DiscountUse_Discount foreign key (TenantId, DiscountId) references web.Discount (TenantId, Id));
create unique index UX_DiscountUse_Phone on web.DiscountUse (TenantId, DiscountId, PhoneHash) where OncePerPhone = 1 and State = 'Used' and PhoneHash is not null;
create table web.Review (TenantId int not null, Id bigint not null, ProductId bigint not null, OrderId bigint not null, OrderLineId bigint not null, Stars tinyint not null, Text nvarchar(1000) null, FirstName nvarchar(60) null, CityName nvarchar(100) null, State varchar(40) not null, DecidedBy bigint null, RowVersion rowversion,
  constraint PK_Review primary key (TenantId, Id), constraint UX_Review unique (TenantId, OrderId, ProductId), constraint CK_Review_Stars check (Stars between 1 and 5));
create table web.ProductRating (TenantId int not null, ProductId bigint not null, Shown int not null, StarsSum int not null, RowVersion rowversion, constraint PK_ProductRating primary key (TenantId, ProductId), constraint CK_ProductRating check (Shown >= 0 and StarsSum between Shown and Shown * 5));
create table web.StockAlert (TenantId int not null, Id bigint not null, VariantId bigint not null, StorefrontId bigint not null, Phone varchar(300) null, PhoneHash binary(32) not null, Language char(2) not null, AgreedAt datetime2(3) not null, State varchar(40) not null, ExpiresAt datetime2(3) not null, RowVersion rowversion,
  constraint PK_StockAlert primary key (TenantId, Id), constraint CK_StockAlert_Phone check ((State in ('Sent', 'Ended') and Phone is null) or (State not in ('Sent', 'Ended') and Phone is not null)));
create unique index UX_StockAlert_Waiting on web.StockAlert (TenantId, VariantId, PhoneHash) where State = 'Waiting';
go
-- ───────────── delivery, customers, wallet, other ─────────────
create table dlv.Shipment (TenantId int not null, Id bigint not null, SourceKind varchar(40) not null, SourceId bigint not null, OrderId bigint not null, Kind varchar(40) not null, Carrier varchar(40) not null, CarrierItemId bigint null, CarrierName nvarchar(100) not null, ConnectionId bigint null, Waybill varchar(80) null, TrackingUrl varchar(500) null,
  Status tinyint not null, StatusAt datetime2(3) not null, CashToCollect decimal(19,4) not null, Currency char(3) not null, ReturnCost decimal(19,4) null, Attempts int not null default 0, Pieces int not null, WeightGrams int null, SentAt datetime2(3) null, DeliveredAt datetime2(3) null, ReturnedAt datetime2(3) null, ClosedAt datetime2(3) null, RowVersion rowversion,
  constraint PK_Shipment primary key (TenantId, Id), constraint CK_Shipment_Status check (Status between 1 and 19), constraint CK_Shipment_Url check (TrackingUrl is null or TrackingUrl like 'https://%'), constraint CK_Shipment_Money check (CashToCollect >= 0 and (ReturnCost is null or ReturnCost >= 0)));
create unique index UX_Shipment_Open on dlv.Shipment (TenantId, SourceKind, SourceId, Kind) where ClosedAt is null;
create table dlv.ShipmentLine (TenantId int not null, ShipmentId bigint not null, OrderLineId bigint not null, Quantity decimal(19,4) not null, Delivered decimal(19,4) not null default 0, GoodBack decimal(19,4) not null default 0, DamagedBack decimal(19,4) not null default 0, RowVersion rowversion,
  constraint PK_ShipmentLine primary key (TenantId, ShipmentId, OrderLineId), constraint FK_ShipmentLine_Shipment foreign key (TenantId, ShipmentId) references dlv.Shipment (TenantId, Id),
  constraint CK_ShipmentLine check (Quantity > 0 and Delivered >= 0 and GoodBack >= 0 and DamagedBack >= 0 and Delivered + GoodBack + DamagedBack <= Quantity));
create table dlv.ShipmentEvent (TenantId int not null, Id bigint not null, ShipmentId bigint not null, FromStatus tinyint null, ToStatus tinyint not null, ReasonItemId bigint null, Note nvarchar(500) null, ActorId bigint null, Source varchar(40) not null, SourceRef varchar(100) null, At datetime2(3) not null, SavedAt datetime2(3) not null, CorrectsEventId bigint null,
  constraint PK_ShipmentEvent primary key (TenantId, Id), constraint FK_ShipmentEvent_Shipment foreign key (TenantId, ShipmentId) references dlv.Shipment (TenantId, Id),
  constraint CK_ShipmentEvent_Reason check (ToStatus <> 12 or ReasonItemId is not null), constraint CK_ShipmentEvent_Person check (Source <> 'Person' or ActorId is not null));
create unique index UX_ShipmentEvent_Source on dlv.ShipmentEvent (TenantId, ShipmentId, SourceRef) where SourceRef is not null;
create table cus.BlockedNumber (TenantId int not null, Id bigint not null, PhoneHash binary(32) not null, OrderId bigint not null, OrderNumber bigint not null, ReasonItemId bigint not null, BlockedBy bigint not null, At datetime2(3) not null, EndedAt datetime2(3) null, EndedBy bigint null, RowVersion rowversion, constraint PK_BlockedNumber primary key (TenantId, Id));
create unique index UX_BlockedNumber on cus.BlockedNumber (TenantId, PhoneHash) where EndedAt is null;
create table bil.GiftGrant (TenantId int not null, Id bigint not null, WalletId bigint not null, Amount decimal(19,4) not null, [Left] decimal(19,4) not null, Currency char(3) not null, Reason nvarchar(500) not null, GivenBy bigint not null, StartsAt datetime2(3) not null, EndsAt datetime2(3) null, State varchar(40) not null, WalletEntryId bigint not null, AdjustmentId bigint null, RowVersion rowversion,
  constraint PK_GiftGrant primary key (TenantId, Id), constraint FK_GiftGrant_Wallet foreign key (TenantId, WalletId) references bil.Wallet (TenantId, Id), constraint CK_GiftGrant_Left check (Amount > 0 and [Left] >= 0 and [Left] <= Amount));
create table bil.GiftUse (TenantId int not null, GrantId bigint not null, WalletEntryId bigint not null, Amount decimal(19,4) not null, constraint PK_GiftUse primary key (TenantId, GrantId, WalletEntryId), constraint FK_GiftUse_Grant foreign key (TenantId, GrantId) references bil.GiftGrant (TenantId, Id), constraint CK_GiftUse check (Amount <> 0));
create table cfg.StoreGate (TenantId int not null primary key, State varchar(40) not null);
create table doc.ImportMap (TenantId int not null, Kind varchar(60) not null, HeadingsHash binary(32) not null, Map json not null, RowVersion rowversion, constraint PK_ImportMap primary key (TenantId, Kind, HeadingsHash));
go
exec dbo.BuildWall;
