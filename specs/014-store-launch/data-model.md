# Data Model: Store launch (014)

**Date**: 2026-12-28 · **Plan**: [plan.md](plan.md) · **Reasons**: [research.md](research.md)

The [rules for every table](../002-erp-foundation/data-model.md#rules-for-every-table) of 002 hold here. `TenantId`, `Id`, `Created`, `Changed` and the row version are not listed for tables of the company store. In the platform store, `TenantId` is listed where it exists.

- 🔒 = personal field (T-14). `?` = can be empty. **A**, **B**, **C** = the release that makes it.
- **(once)** = the row is written once and never changed.
- The tables and rules were tried by hand in `tests/Trials/LaunchSchema/` (N-22).

## The picture

```text
 PLATFORM STORE (plat)
 SignUp ──> User (002) ─< TermsAcceptance          StorefrontHost (002) <── DomainClaim
    └─────> Tenant (002) ─< MerchantDocument       SenderNumber ─< MetaCostDay
                │  └─< TenantDay, StoreMessageDay, OwnerMark, TenantNote
                ├─< OrderReport ── WalletAdjustment
                ├─< Case ─< CaseEvent              ErasureRequest 🔒 ─< ErasureStep
                ├─< OrderViewGrant                 StoreMove ─< StoreMoveTable
 ─────────────────────────────────────────────────────────────────────────────
 COMPANY STORE
 web: StoreLook · Page ─< PageText · MenuItem · Discount ─< DiscountUse · Review · StockAlert 🔒
 ord: Order (013) ─┬─ OrderDiscount
                   ├─< CardPayment ─< CardPaymentEvent
                   └─< ReturnRequest ─< ReturnLine
 dlv: Shipment ─< ShipmentLine        cus: BlockedNumber
         └─────< ShipmentEvent        bil: GiftGrant ─< GiftUse >── WalletEntry (013)
 cfg: StoreGate                       doc: ImportMap
```

44 new tables: 22 in the platform store and 22 in the company store.

---

## Platform store (schema `plat`)

### SignUp · A (N-02)

| Field | Notes |
|---|---|
| MarketCode, Name 🔒, Phone 🔒, PhoneHash, Email 🔒, PasswordHash | the hash uses the platform key |
| TermsValueId | the value of ST-210 that the person agreed to |
| CodeHash?, CodeChannel?, CodeTries, CodeExpiresAt? | one code at a time. A new one takes the place of the old |
| State | code_sent · proved · done · ended |
| UserId?, TenantId? | filled when made. `TenantId` is unique |
| Approval, DecidedBy?, DecidedAt?, DecisionReason? | not_needed · waiting · approved · refused. A refusal needs a reason, and the database holds that |
| LastStep, RemindedAt?, LinkWarnedAt? | for ST-217 |
| DeviceHash?, IpHash? | |

```text
 code_sent ──(right code)──> proved ──(company made)──> done
     └──(24 hours)──> ended, then deleted
```

The 24 hours are ST-238. After `done`, the contact fields and the hash of the password are emptied. The user has them.

A signed-in person who opens another company gets a row that starts at `proved`, with `UserId` and no contact fields.

**User** (002) gets `CompanyLimit?`: the number for this person. Empty = ST-209. Only an admin changes it, with a reason. The companies counted are the ones with this person in `Tenant.OwnerUserId`.

**SignUpInterest** · A: MarketCode, Phone 🔒, AgreedAt, State (waiting · told). For a market that is closed (US1.9). When ST-205 opens, each one gets one message, and then the phone is emptied.

**SendCount** · A: Kind (code_phone · code_ip), KeyHash, Day (key together), Count. Counted with a guarded update against ST-208. Deleted after 2 days.

### TermsAcceptance · A (once) (N-03)

UserId, TenantId, TermsValueId, At, IpHash?. Unique: TenantId + TermsValueId + UserId.

### MerchantDocument · A

TenantId, KindItemId (ST-213), StorageKey, State (waiting · accepted · refused · replaced), DecidedBy?, DecidedAt?, Reason?. One `waiting` or `accepted` row for each kind. A refusal needs a reason. The file opens only through the permission `platform.documents`, and each opening is logged.

### StorefrontHost (002), widened · A (N-04)

| Field | Notes |
|---|---|
| Host | unique |
| Kind | free · own |
| State | pending · active · failed (002) · **reserved** · **redirect** · **released** |
| RedirectUntil? | only and always with `redirect` |
| CertificateEndsAt?, CertificateCheckedAt? | measured by us (N-05). Own domains only |
| ToldAt? | when the merchant was last told about a problem |

- One primary active host for each store (`IsPrimary`, 002).
- A `released` row can be taken by any store. The rest cannot.
- The ask of Caddy reads the row by its host: `own` and `active` → yes.

### DomainClaim · B

Host, TenantId, StorefrontId, Token (random), PointsToUs, HasToken (yes · no · not checked), FoundInstead? (what the record says now), State (waiting · verified · failed · dropped), LastCheckAt?, NextCheckAt?. One open claim for each store and host. Several stores may claim one host.

```text
 waiting ──(both records)──> verified ──> StorefrontHost active
    ├──(7 days of checks)──> failed ──(«جرّب تاني»)──> waiting
    └──> dropped
```

`own` hosts are checked again each day. The 7 days and the 3 days here are ST-239. When the records are gone for 3 days, the host becomes `failed`, the free link is the primary one, and the merchant is told.

### SenderNumber · A (N-12)

PhoneNumberRef, AccountRef, PortfolioRef (names at Meta), Role (main · standby), State (active · stopped · closed), IsSending, StoppedAt?, StoppedReason?, StoppedBy? (empty = by itself), DailyLimit?, LimitCheckedAt?. **One row only has `IsSending`.** A stopped number cannot be the one that sends. A number at its limit for the day is `stopped` with the reason `limit`, and `active` again when Meta accepts (ST-240).

**MetaCostDay** · B: SenderNumberId, Day, Country, Category (key together), Messages, Cost, Currency, ReadAt.

### Numbers of companies · A

| Table | Fields | For |
|---|---|---|
| **TenantDay** | TenantId, StorefrontId, Day (key together), Orders, Confirmed, CancelledBefore, Reentered, Revealed, RevealedThenCancelled, Held, Fees, Sales, Currency | company page, similar companies, cases |
| **StoreMessageDay** | TenantId, StorefrontId, Day, Category (key together), Messages | cost of WhatsApp |
| **OwnerMark** | TenantId, Kind (phone · device · domain · card), Mark (hash with the platform key), At | same person, several accounts. Index on Mark |

They are read copies from events, and can be built again. Test orders are not in them.

### OrderReport · A

| Field | Notes |
|---|---|
| TenantId, OrderId, OrderNumber, ReasonItemId (ST-031), Text? | a text with a phone number is refused, as in T-14 |
| State | open · refused · adjusted |
| DueAt | from ST-221, in working days of the market |
| AssignedTo?, AnsweredBy?, AnsweredAt?, Answer? | an answer is needed to end it |

One open report for each order, held by the database.

### WalletAdjustment · A (N-09)

| Field | Notes |
|---|---|
| TenantId, WalletId, Kind (adjustment · gift), Amount (not zero), Currency | |
| Reason, OrderReportId?, OrderId?, GiftEndsAt? | |
| RequestedBy, NeedsSecond | `NeedsSecond` is copied from ST-045 or ST-235 at the request |
| State | waiting · refused · approved · done |
| DecidedBy?, DecidedAt?, DecisionReason? | |
| WalletEntryId? | with `done`, and only then |

`CK_WalletAdjustment_TwoPeople`: when `NeedsSecond` is on and the state is approved or done, `DecidedBy` is filled and is not `RequestedBy`.

### Case, CaseEvent · A (N-16)

Release A makes the tables and a first list with two kinds: forbidden goods, and a name to look at (FR-008). Release B adds the rest.

- **Case**: TenantId, Kind (item of ST-234), State (open · warned · under_review · closed), Score (0 to 100), Evidence (numbers and ids, JSON), AssignedTo?, OpenedAt, ClosedAt?, CloseReason?. One case that is not closed for each company and kind. Closing needs a reason.
- **CaseEvent** (once): CaseId, Kind (opened · evidence · note · warned · review · closed), ActorId?, Text?, At.

| Kind | Reads | Setting |
|---|---|---|
| Orders cancelled and entered again | `TenantDay.Reentered`, event | ST-027 |
| Cancelled before confirmation, in an open data mode | `TenantDay` against similar companies | ST-012 |
| Reveal, then cancel | `TenantDay` | ST-193 |
| Over the limits, over the budget | events of 013 | ST-023 to ST-025 |
| Same person, several accounts | `OwnerMark` | ST-192 |
| WhatsApp cost | `MetaCostDay`, `StoreMessageDay` | ST-046 |
| Top-ups taken back | event `wallet.top_up_reversed` | ST-179 |
| Forbidden goods, or a name to look at | event `product.changed`, sign-up | ST-214, ST-211 |
| Waybill with no order | 003, «لسه مش شغال» until then | ST-196 |

### ErasureRequest, ErasureStep · A (N-11)

- **ErasureRequest**: PhoneHash (platform key), Phone? 🔒 (emptied when done), Language, ProvedBy (notice · answered_message · button), RequestedAt, DueAt (ST-183), State (received · running · waiting_orders · done), RunBy? (empty = by itself), DoneAt?. One open request for each phone. `CK_ErasureRequest_Phone`: `done` means the phone is empty.
- **ErasureStep**: RequestId, TenantId (key together), State (waiting · blocked · done), OpenOrders, DoneAt?, Counts (rows for each kind). A merchant is told for its own step only, with the order numbers.
- **ErasureProof**: TokenHash (key), SenderHash?, Tries, ExpiresAt, UsedAt?. The link for a shopper whose phone did not arrive. It leads to a message with a button to the phone.

### TenantNote, OrderViewGrant · A

- **TenantNote** (once): TenantId, Text, At, ActorId. Seen by the platform team only.
- **OrderViewGrant** (once): TenantId, OrderId, UserId, Reason, StartsAt, EndsAt (ST-013). The gate of 010 reads it. No row is given for an order whose data is still hidden for the company.

### StoreMove, StoreMoveTable · B (N-19)

- **StoreMove**: TenantId, FromStoreId, ToStoreId, State, Reason, RequestedBy, StartedAt?, PausedAt?, SwitchedAt?, EndedAt?, PauseMs?, SizeBytes, Error?, OldCopyDeletedAt?. One move at a time for each company. The two stores are different.
- **StoreMoveTable**: MoveId, TableName (key together), Copied, FromRows?, ToRows?, FromSum?, ToSum?.

```text
 planned ─> copying ─> catching_up ─> pausing ─> switched ─> old_deleted
              └─────────────┴─────────────┴────> rolled_back
```

### Additions to tables of 013

- **TopUpRoute**: Reference (index, not unique).
- **WebhookInbox**: TenantId?, ConnectionId?. New values of `Source`: `kashier`, and `paymob_store` for the gateway of a merchant. `ProviderEventId` for these = connection + payment + kind + state.

---

## Store (module Storefront, schema `web`)

### On `Storefront` (schema `org`, 002)

| Field | Release | Notes |
|---|---|---|
| ShippingSeenAt? | A | the merchant opened the shipping prices (FR-012). Emptied when the market template changes them |
| PublishedAt? | A | |
| LookId? | A | the live look |
| ClosedTextAr?, ClosedTextEn?, ReopenAt? | B | only with `closed_by_merchant` |

The eight steps, and the list after publishing, are `SetupTask` rows (002) with the module `store`.

### StoreLook · A (N-06)

StorefrontId, VersionNo, Body (colours, font pair, sections in order with their texts and pictures, logo key), Source (made · edited · restored), RestoredFromId?. **(once)**. The last ones of ST-227 are kept. The live one is never deleted.

### Page, PageText, MenuItem · B

- **Page**: StorefrontId, Kind (about · shipping · privacy · terms · contact · questions · own), Slug, State (draft · published · archived), SortOrder. Slug is unique in the store. One page of each ready kind. **The privacy page is always published**, held by the database.
- **PageText**: PageId, Language, Side (live · draft) (key together), Title, Body. The body is a list of blocks with no scripts. A number in it is a mark, such as `{return_days}`, filled from the settings when the page opens (FR-052).
- **MenuItem**: StorefrontId, Place (top · bottom), Kind (category · page · ready · outside), TargetId?, Url?, LabelAr?, LabelEn?, SortOrder. `outside` has a Url and no target. The others have a target and no Url. An item whose target is hidden is left out when the menu is read.

### Discount, DiscountUse · B (N-13)

| Field of **Discount** | Notes |
|---|---|
| StorefrontId? | empty = all stores |
| Code? | in capital letters, Western digits. Empty = applies by itself. Unique among active ones |
| Kind, Value | percent (over 0, up to 100) · amount (over 0) |
| Minimum?, StartsAt, EndsAt? | on products, without shipping |
| MaxUses?, UsedCount | `UsedCount` is never over `MaxUses`, held by the database |
| OncePerPhone | |
| State | active · stopped. Never deleted after a use |

**DiscountUse**: DiscountId, OrderId (unique together), PhoneHash?, OncePerPhone (copied), Amount, State (used · given_back). One `used` line for each discount and phone hash when the copy is on.

### Review · C

ProductId, OrderId, OrderLineId, Stars (1 to 5), Text?, FirstName? 🔒, CityName?, State (waiting · shown · hidden), DecidedBy?. Unique: order + product. The text and the stars never change. A phone or a link in the text is refused (ST-195).

**ProductRating**: ProductId, Shown, StarsSum. Changed in the transaction that shows or hides a review.

### StockAlert · C

VariantId, StorefrontId, Phone? 🔒, PhoneHash, Language, AgreedAt, State (waiting · queued · sent · ended), ExpiresAt (ST-236). One waiting row for each variant and phone. The phone is emptied with `sent` and `ended`, held by the database.

---

## Orders (module Ordering, schema `ord`)

### On `Order` (013)

| Field | Notes |
|---|---|
| IsTest | copied from the connection (N-14). A test order has the charge moment `test`, and only a test order has it |
| New values | `ChargeMoment`: card · converted · test. `PaymentMethod`: card. `PaymentState`: waiting · paid · partly_returned · returned · failed |

**OrderConfirmation** (013): new `HoldReason` value `blocked_number`. `CK_OrderConfirmation_NoTimerWhileHeld` becomes: no timer while held, except the step `cancel` for `blocked_number` (and for `order_review` if G-6 is approved).

More labels, worked out and never stored:

| Label | From |
|---|---|
| مستني الدفع · الدفع ما كملش | waiting_confirmation, with `PaymentState` waiting or failed |
| مدفوع بالكارت | `ChargeMoment` = card |
| اتحوّل لدفع عند الاستلام | a `CardPayment` in `converted` |
| اتدفع بعد ما الطلب اتلغى | cancelled, with a paid `CardPayment` |
| الفلوس رجعت للعميل · جزء من الفلوس رجع للعميل | `ReturnedAmount` |
| اعتراض من البنك | an open dispute in `CardPaymentEvent` |
| طلب من رقم انت حاظره · مش هيتبعتله تأكيد | held for `blocked_number` |
| اتسلّم جزئيًا | delivered, with a line under its quantity |
| طلب تجريبي | `IsTest` |

### OrderDiscount · B

OrderId, DiscountId (key together), Code?, Kind, Value, Minimum?, Amount. Copies. The sum is `Order.DiscountTotal`. The share of each line is `OrderLine.Discount` (013).

### CardPayment, CardPaymentEvent · B (N-14)

| Field of **CardPayment** | Notes |
|---|---|
| OrderId, ConnectionId, Gateway, IsTest | one open payment for each order |
| Amount, Currency | the total of the order at that time |
| GatewayOrderRef?, GatewayPaymentRef? | the second is unique for each connection |
| State | waiting · paid · failed · ended · converted |
| ExpiresAt, PaidAt?, IsLate | from ST-142 |
| ReturnedAmount | not more than the amount |

```text
 waiting ─> paid                       (order: confirmed, moment card)
    ├─────> failed ─> a new payment    (while the time is open)
    ├─────> converted                  («خليها دفع عند الاستلام», ST-180)
    └─────> ended ──(a late payment)─> paid, IsLate
```

**CardPaymentEvent** (once): PaymentId, Kind (paid · failed · refund · dispute · dispute_ended), GatewayRef (unique with the payment and the kind), Amount?, At, ActorId? (filled when a person recorded it).

### ReturnRequest, ReturnLine · B (N-15)

| Field of **ReturnRequest** | Notes |
|---|---|
| OrderId, Kind (exchange · return), AskedBy (shopper · member) | one open request for each order |
| State | new · accepted · refused · on_the_way · received · finished |
| ReasonItemId (ST-232), Note? 🔒, PhotoId? 🔒 | |
| RefuseReason? | needed with `refused` |
| ShippingPaidBy, ShippingPrice? | copied from ST-189 when it is sent |
| PriceDifference?, RefundWayItemId? (ST-188), RefundAmount?, RefundAt? | |
| RemindAt?, ShipmentId?, NewShipmentId? | |

**ReturnLine**: RequestId, OrderLineId, Quantity, NewVariantId? (exchange only), GoodQuantity?, DamagedQuantity?. Good and damaged together are not more than the quantity.

---

## Delivery (module Delivery, schema `dlv`) · A (N-07)

009 adds branches, manifests, couriers, prices and money to these tables.

### Shipment

| Field | Notes |
|---|---|
| SourceKind (order · return_request), SourceId, OrderId | |
| Kind | full · partial · exchange · pick_up (009 FR-022) |
| Carrier | by_hand · own_couriers · connected. **Later**: the last two |
| CarrierItemId? (ST-219), CarrierName, ConnectionId?, Waybill?, TrackingUrl? | the name is a copy. `TrackingUrl` starts with https |
| Status, StatusAt | 1 to 19, the numbers of 009 FR-040 |
| CashToCollect, Currency | changes when the delivery is partial |
| ReturnCost? | FR-023 |
| Attempts, Pieces, WeightGrams? | |
| SentAt?, DeliveredAt?, ReturnedAt?, ClosedAt? | |

One open shipment for each source, held by the database. It holds no name, phone or address: the packing slip reads them through the gate when it is printed.

### ShipmentLine, ShipmentEvent

- **ShipmentLine**: ShipmentId, OrderLineId, Quantity, Delivered, GoodBack, DamagedBack. Delivered + good back + damaged back are not more than the quantity.
- **ShipmentEvent** (once): ShipmentId, FromStatus?, ToStatus, ReasonItemId? (needed for 12), Note?, ActorId?, Source (person · carrier · device), SourceRef?, At, SavedAt, CorrectsEventId?. The same notice of a carrier is saved once.

A piece that comes back good is a stock movement of the type `return`. A damaged one is written on the line and is not stock.

---

## Customers (schema `cus`) · A

**BlockedNumber**: PhoneHash, OrderId, OrderNumber, ReasonItemId (ST-222), BlockedBy, At, EndedAt?, EndedBy?. One row that is not ended for each hash. The list shows the order, the date, the reason and the person, never a digit.

## Messages (schema `msg`)

`WhatsAppMessage` (013) gets **SenderNumberId?** and new values of `Purpose`: code · shipped · delivered · returned · erasure · market_open · rate · back_in_stock. A sign-up code has no company, so it is a row of the platform's own company.

## Wallet (schema `bil`) · B

- **GiftGrant**: WalletId, Amount, *Left*, Currency, Reason, GivenBy, StartsAt, EndsAt?, State (open · used · ended), WalletEntryId, AdjustmentId?. `Left` is from 0 to the amount.
- **GiftUse** (once): GrantId, WalletEntryId (key together), Amount (over 0 = spent, under 0 = came back).
- **WalletEntry** (013): new values of `Type`: `gift` and `gift_ended`.
- `Wallet.GiftBalance` = the sum of `Left`. A daily check says so if it is not.

## Other · A to C

- **StoreGate** (schema `cfg`, A): one row for each company, State (open · paused · moved). Read with a shared lock by each write transaction (N-19).
- **ImportMap** (schema `doc`, C): Kind, HeadingsHash (unique together), Map.

---

## Who may see 🔒 fields

| Table | Reader |
|---|---|
| SignUp, SignUpInterest | the platform permission `platform.sign_ups`. Never the code |
| ErasureRequest.Phone | the worker only |
| MerchantDocument | the platform permission `platform.documents` |
| StockAlert.Phone | the worker only. The merchant sees a count |
| Review.FirstName | everyone, after it is shown |
| ReturnRequest note and photo | the permission to see customer data |

**Each 🔒 field has an eraser** (N-11). The list for one phone in one company: OrderContact, OrderOrigin and the phone hash of orders (013); Customer and CustomerAddress (013); RecordHistory (002); custom fields marked personal (002); DiscountUse hash; StockAlert; Review name; ReturnRequest note and photo. BlockedNumber stays, and the check after the deletion does not look at it.

## Settings that this feature reads

New: ST-205 to ST-244 ([catalogue](../010-configuration-engine/settings-catalog.md), and the table in the [spec](spec.md#settings-this-feature-adds)).

| For | New | From before |
|---|---|---|
| Sign-up and steps | ST-205 to ST-217, ST-238, ST-243 | ST-047, ST-048, ST-049, ST-057, ST-134, ST-138 |
| Sending | ST-218 to ST-220 | ST-054, ST-064, ST-065 |
| Problems and blocks | ST-221 to ST-223 | ST-019, ST-030, ST-031, ST-045 |
| Shopper data and number | ST-224, ST-225, ST-240 | ST-013, ST-181 to ST-183 |
| Look, pages, domains | ST-226 to ST-229, ST-239 | ST-055, ST-056, ST-195 |
| Discounts | ST-230, ST-231 | ST-052 |
| Card | ST-244 | ST-044, ST-142, ST-180 |
| Exchange and return | ST-232, ST-233 | ST-154, ST-186 to ST-189 |
| Misuse, cost, gift, moving, similar companies | ST-234, ST-235, ST-241, ST-242 | ST-012, ST-023 to ST-027, ST-046, ST-152, ST-179, ST-184, ST-185, ST-192 to ST-194, ST-196 |
| Reviews, alerts, files | ST-236, ST-237 | ST-053, ST-127, ST-172 |

Rules when a setting is saved, beside R-01 to R-09:

| Rule | Refuses |
|---|---|
| R-10 | opening ST-205 in a market whose terms (ST-210) are not in force |
| R-11 | opening ST-223 before L-05 is answered |
| R-12 | ST-047 with the card only, when no gateway is connected |

## Spec entities and where they are

| Spec entity | Here |
|---|---|
| Sign-up | `SignUp`, `SignUpInterest`, `SendCount` |
| Terms version, acceptance | the value of ST-210 · `TermsAcceptance` |
| Merchant document | `MerchantDocument` |
| Store look | `StoreLook`, `Storefront.LookId` |
| Page, menu item | `Page`, `PageText`, `MenuItem` |
| Domain | `DomainClaim`, `StorefrontHost` |
| Shipment recorded by hand | `Shipment`, `ShipmentLine`, `ShipmentEvent` |
| Problem report | `OrderReport`, `WalletAdjustment` |
| Blocked number | `BlockedNumber` |
| Data deletion request | `ErasureRequest`, `ErasureStep`, `ErasureProof` |
| Discount, discount use | `Discount`, `DiscountUse`, `OrderDiscount` |
| Card payment | `CardPayment`, `CardPaymentEvent` |
| Exchange or return request | `ReturnRequest`, `ReturnLine` |
| Case | `Case`, `CaseEvent`, with `TenantDay` and `OwnerMark` |
| Gift balance | `GiftGrant`, `GiftUse` |
| Review, stock alert | `Review`, `ProductRating` · `StockAlert` |

The saved address of FR-102 is on the shopper's device only, so it has no table.
