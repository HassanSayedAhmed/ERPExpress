# Data Model: First build slice (013)

**Date**: 2026-12-28 · **Plan**: [plan.md](plan.md) · **Reasons**: [research.md](research.md)

The [rules for every table](../002-erp-foundation/data-model.md#rules-for-every-table) of 002 hold here: company first, ids made by the app, UTC, money with 4 decimals and its currency, row version, no delete, real links inside a module only. `TenantId`, `Id`, `Created`, `Changed` and the row version are not listed.

- 🔒 = personal field (T-14). `?` = can be empty.
- **Later** = the column exists from day one and nothing fills it yet. The full list is at the end.
- Names of values are in English in the database. The Arabic word is the label.
- The tables were built and tested by hand: `tests/Trials/SliceSchema/` (P-15).

## The picture

```text
 Category ─< Product ─< Variant ─────────────< StockBalance >── StockLocation ·· Warehouse (002)
                │          │                    StockMovement
                │          │                    StockReservation ··┐
          Option ─< Value ─┘                                       │
                                                                   │
 ShippingZone ─< ShippingZonePlace ·· Place                        │
                                                                   │
 Storefront (002) ··< Order ─< OrderLine ··························┘
                        ├── OrderContact 🔒
                        ├── OrderOrigin
                        ├── OrderConfirmation ··< WhatsAppMessage ─< WhatsAppReply
                        ├── OrderFee ·· WalletEntry >── Wallet ─< TopUp
                        └··· Customer 🔒 ─< CustomerAddress 🔒

 ── a real link in the database      ·· only the id, because it is another module
```

31 new tables: 27 in the company store and 4 in the platform store. `Wallet` and `WalletEntry` come from 002 and get 4 more columns here.

---

## Platform store (schema `plat`)

### Place (P-13)

| Field | Notes |
|---|---|
| Code | key, such as `EG-GZ`. Never changes |
| MarketCode, ParentCode?, Level | 1 = governorate or region, 2 = city or area. Level 1 has no parent, and every other level has one |
| NameAr, NameEn, SearchText | the search text has no hamza or diacritics |
| SortOrder, State | active · closed. A closed one stays readable on old orders |

### TopUpRoute, WhatsAppRoute (P-08)

- **TopUpRoute**: GatewayOrderRef (key), TenantId, CreatedAt.
- **WhatsAppRoute**: ProviderMessageId (key), TenantId, MessageId, SentAt. Deleted after ST-203. An answer that comes later gets a general reply.

They hold no customer data. They only say which company to open.

### WebhookInbox (P-08)

| Field | Notes |
|---|---|
| Source, ProviderEventId | `whatsapp` or `paymob`. Unique together, so the same notice is saved once |
| Body? 🔒 | encrypted. Emptied when the state is `done`, and the database holds that rule |
| State, Tries, NextTryAt, ReceivedAt, Error? | waiting · done · failed. `Error` is a type, never a text |

`ProviderEventId` for a WhatsApp state is the message id with the state, because one message has several.

---

## Catalogue (module Catalog, schema `cat`)

### Category

NameAr, NameEn?, Slug, ImageKey?, IsVisible, SortOrder, State (active · archived).

- `Slug` is unique in the company.
- Archiving a category leaves its products with no category. It does not archive them.

### Product

| Field | Notes |
|---|---|
| Kind | goods · service · bundle. The slice makes `goods` only. **Later**: 011 |
| Status | draft · visible · hidden · archived. A hidden one opens by its link and is not listed |
| SellWhenOut | «ممكن يتطلب لما يخلص». Off. It works only while ST-198 is on for the company |
| NameAr, NameEn? | with no English name, the English page shows the Arabic one |
| Slug | unique in the company, also among archived ones, so an old link never opens another product |
| CategoryId?, SizeGuideId? | |
| UnitItemId? | unit of measure. **Later**: 007 |
| SearchWords? | extra words the merchant adds |
| Details | the fields of the store category (material, brand, ingredients …), checked by the schema of that category (001 FR-003) |
| Custom | fields of the company (T-16) |
| SortOrder, PublishedAt? | |

### ProductText

ProductId, Language (key together), Description?, SeoTitle?, SeoDescription?. Apart, so lists do not read long texts. The description is cleaned of scripts when it is saved.

### ProductOption, ProductOptionValue

- **ProductOption**: ProductId, Kind (size · color · other), NameAr, NameEn?, SortOrder.
- **ProductOptionValue**: OptionId, NameAr, NameEn?, Color?, SortOrder, State (active · archived).

### Variant (P-12)

| Field | Notes |
|---|---|
| ProductId, ChoiceKey | the ids of its values in the order of the options. Unique in the product among those not archived. Empty for a product with no options |
| Sku?, Barcode? | each unique in the company among those not archived. 003 links by `Sku` |
| Price, CompareAtPrice?, Currency | the old price must be higher than the price. Currency = the storefront's legal entity |
| WeightGrams? | needed by 009 |
| State, SortOrder | active · archived. A used variant is archived, never deleted |

**VariantChoice**: VariantId, OptionId (key together), ProductId, ValueId. The product is repeated so the database itself refuses a value of another product.

### ProductImage, SizeGuide

- **ProductImage**: ProductId, OptionValueId? (the picture of a colour), StorageKey, AltAr?, AltEn?, Width, Height, SortOrder (the first is the main one), State.
- **SizeGuide**: NameAr, NameEn?, Body (rows and columns), State.

---

## Stock (module Inventory, schema `inv`)

| Table | Fields | Rules |
|---|---|---|
| **StockLocation** | WarehouseId, Kind (warehouse · bin · returns · in_transit · agent_vehicle), State | the slice makes one of kind `warehouse` for each warehouse. **Later**: the other kinds, 007 FR-002 |
| **StockBalance** | VariantId, LocationId (key together), OnHand, Reserved, *Available* | `Available` = on hand − reserved, worked out by the database. `Reserved` is never under zero. On hand can be, only if ST-164 is on |
| **StockMovement** | VariantId, LocationId, Type, Quantity, OnHandAfter, UnitCost?, Currency?, ReasonItemId?, SourceKind?, SourceId?, ActorId?, At | never changed or deleted. Quantity is not zero. Type in the slice: opening · adjustment. **Later**: sale, return, receipt, transfer, count. `UnitCost` is **later** |
| **StockReservation** | VariantId, LocationId, Quantity, State, SourceKind, SourceId, SourceLineId, EndedAt? | one open reservation for each source line |

**Reservation states**

```text
 enough ──> reserved ──> used        (shipped, 009)
                │
 not enough ─> waiting ─> reserved   (new stock, oldest first)
                │
                └──────> released    (order cancelled, or the line changed)
```

- Only `reserved` counts in `StockBalance.Reserved`. The sum of the first is always the second, and a daily check says so if not.
- The three rules of P-03: a guarded update, no reservation in the movements, the oldest first.
- With ST-178 off there is no balance, movement or reservation. Turning it on starts at an opening count.
- Batch and serial (007) come as two columns in the key of a new balance table for followed products. They are not added now, because the key would change for everyone.

---

## Shipping prices (module Storefront, schema `web`)

- **ShippingZone**: StorefrontId? (empty = all stores of the company), NameAr, NameEn?, Price, Currency, DaysFrom, DaysTo, SortOrder, State.
- **ShippingZonePlace**: StorefrontId?, PlaceCode, ZoneId?, Price?. The place is a governorate. `Price` is an exception to the zone's price. A row with no zone means «مش بنوصّل هنا». A place is in one zone only.

A governorate with no row is not served either, and the merchant sees it in the list. Free shipping is ST-051. 009 reads these prices and adds what the company pays the courier in its own tables.

---

## Customers (module Customers, schema `cus`)

### Customer

| Field | Notes |
|---|---|
| Type | person · business. **Later**: business, 008 |
| Name 🔒, Phone? 🔒, SecondPhone? 🔒, Email? 🔒 | |
| PhoneHash? | P-05. Unique among persons. Two businesses may share a phone |
| Language, State | active · archived · erased |
| Custom | |

- Made or found only at the charge moment, in the same transaction (FR-013).
- A known phone with another name: the customer keeps its name, and the order keeps what was typed.
- Groups, credit, terms, tax number, owner agent and price list come with 008 as their own table beside this one. Marketing consent comes with 012 the same way. A consent is never guessed from an order.

### CustomerAddress

CustomerId, PlaceCode, CityCode?, CityName?, District? 🔒, Street 🔒, Landmark? 🔒, ShortAddress? 🔒 (Gulf), LastUsedAt, State. The same address is not added twice.

---

## Orders (module Ordering, schema `ord`)

### Order

| Group | Fields | Notes |
|---|---|---|
| Place in the company | LegalEntityId, BranchId, StorefrontId? | from the storefront |
| Name | Number?, TrackingKey | `Number` is empty while the order is a draft, and is unique in the storefront (002 `StorefrontCounter`). `TrackingKey` is random, 160 bits, and is the private link |
| Origin | Channel, SourceKind?, SourceRef?, AgentId? | storefront · manual. **Later**: agent, b2b, marketplace. Source and reference are unique together, so a connected store cannot send an order twice (003) |
| State | State, StateAt, PlacedAt, NeedsConfirmation | see "Order states" |
| Confirmed | ConfirmedAt?, ConfirmedBy?, ChargeMoment?, ChargedAt? | moment: customer · reveal · by_hand · created. **Later**: card. Both charge fields are filled or both are empty |
| Cancelled | CancelledAt?, CancelledByKind?, CancelledBy?, CancelReasonId? | shopper · member · system. The reasons are an option list |
| Matching | PhoneHash?, ItemsHash, ReenteredFromId?, DuplicateOfId? | P-05. `ItemsHash` = variants with quantities, sorted |
| Where | PlaceCode?, CityCode?, CityName? | always shown. Empty only in a draft |
| Customer | CustomerId? | empty until the charge. The database refuses it before that for the two channels of the slice |
| Money | Currency, ProductsTotal, DiscountTotal, ShippingPrice, ChargesTotal, TaxTotal, *Total*, *FeeBase* | the last two are worked out by the database. `FeeBase` = products − discount (Principle I). **Later**: discount (coupons), charges and tax (006) |
| Payment | PaymentMethod, PaymentState, PaidAmount, ReturnedAmount | cash · unpaid. **Later**: card, partly paid, paid, returned |
| Shipping | ShippingZoneId?, DaysFrom?, DaysTo?, WarehouseId? | copies of what the shopper saw |
| Stock | StockState | not_tracked · none · reserved · short · released |
| Kept from that day | DataMode, OpenFields, Language, Voice, ConfigAt | a later change of the setting does not touch the order |
| Custom | Custom | |

**Held by the database**

| Rule | Name |
|---|---|
| No confirmed order without a charge | `CK_Order_ConfirmedIsCharged` |
| Only a draft may have no number and no governorate | `CK_Order_Draft` |
| No customer before the charge | `CK_Order_NoCustomerBeforeCharge` |
| A cancelled order says when and by whom | `CK_Order_Cancelled` |
| A discount is not more than the products. Money returned is not more than money paid | `CK_Order_Money` |

### Order states

```text
 draft ──> waiting_confirmation ──────────> confirmed ──> preparing ──> shipped ──> delivered
   │         │    ▲                           ▲   │                        └─────> returned
   │         │    │ within 30 min             │   │
   │         ▼    │                           │   ▼
   │       cancelled ◄────────────────────────┼── cancelled (fee kept)
   │                                          │
   └── manual, no WhatsApp ───────────────────┤
   └── approval rule ──> pending_approval ────┘
```

This is the table of [008 FR-002](../008-sales-channels-agents/spec.md). The slice makes: draft, waiting_confirmation, confirmed, cancelled. The others are in the list and no code moves to them yet.

**Labels are worked out, never stored** (P-06):

| Label | From |
|---|---|
| مستني التأكيد | waiting, and the question is `waiting`, `sent` or `delivered` |
| في الانتظار | waiting, and `held` for balance, budget, number down or review of the store |
| محتاج مراجعة | waiting, and `held` for `order_review` |
| من غير رد | waiting, and `no_reply` |
| الرسالة ما وصلتش | waiting, and `not_delivered` |
| مؤكد · مؤكد · بالكشف · مؤكد · من المتجر | confirmed, by `ChargeMoment` |
| اتلغى قبل التأكيد · بعد التأكيد | cancelled, with `ChargedAt` empty or not |
| اتلغى واتدخّل تاني | `ReenteredFromId` |
| مفيش مخزون كفاية | `StockState` = short |

### OrderLine

| Field | Notes |
|---|---|
| OrderId, LineNumber | unique together |
| ProductId, VariantId | the slice puts the same variant on one line. The database allows more, because 011 can book one service twice in an order |
| NameAr, NameEn?, ChoiceAr?, ChoiceEn?, Sku?, WeightGrams? | copies |
| Quantity, ListPrice, UnitPrice, Discount, LineTotal | |
| PriceSource, PriceSourceId?, TierLabel? | product · typed. **Later**: price_list, tier, quotation (008) |
| Custom | |

The tax of a line, with its rate and code, comes with 006 as its own table.

### OrderContact 🔒 (P-04)

OrderId (key), Name?, Phone?, SecondPhone?, Email?, District?, Street?, Landmark?, ShortAddress?, Note?, ErasedAt?.

- Each field is encrypted by the app, always.
- All fields are 🔒. `Name`, `Phone`, `District` and `Street` follow the mode of the order. `SecondPhone` follows the phone. `Email`, `Landmark`, `ShortAddress` and `Note` follow the street.
- When `ErasedAt` is set, the database accepts only empty fields.

### OrderOrigin

OrderId (key), PlacedFrom (cart · product_form · manual), IpHash?, DeviceHash?, At. It serves the limits ST-023 and ST-024. The two hashes are emptied after ST-203.

### OrderConfirmation (P-07)

One row for each order that needs an answer. A manual order without WhatsApp has none.

| Field | Notes |
|---|---|
| State | waiting · held · sent · delivered · no_reply · not_delivered · no_message (ST-016 off) · answered · ended |
| HoldReason?, HeldAt? | balance · store_review · order_review · budget · number_down. Filled only while `held` |
| SentAt?, DeliveredAt?, ReminderSentAt? | |
| RevealFrom?, CancelAt? | when «كشف» opens, and when the order ends by itself |
| NextStep?, NextStepAt? | check_delivery · remind · no_reply · cancel. Both or none |
| Sends, LastSendAt? | against ST-200 |
| AnsweredAt?, RestoreUntil?, RestoredAt? | |

```text
          ┌─ held ◄──── a reason ─────┐
          ▼    reason ends            │
 new ─> waiting ─> sent ─> delivered ─2h─> (reminder) ─6h─> no_reply ─3 days─> ended (cancelled)
          ▲          │         │                               │
          │          │         └────────── answer ─────────────┴──> answered
          │          └─30 min─> not_delivered ─3 days from sending─> ended (cancelled)
          └── number corrected ──┘

 held (order_review) ─3 days from the order, nobody opened it─> ended (cancelled)
```

| Rule | Held by |
|---|---|
| No timer while the message is held, except `order_review`, which always has the step `cancel` | `CK_OrderConfirmation_NoTimerWhileHeld` |
| No reveal time before the message arrived, unless it could not | `CK_OrderConfirmation_TimerFromDelivery` |
| A reveal or a hand confirmation sets `ended`, and empties the next step | code, in the same transaction |
| Several reasons at once: the one that needs a person comes first (order_review, store_review), then balance, number_down, budget | code. When one ends, the others are checked again |

### OrderFee (P-11)

OrderId (key), Moment, Schedule, ScheduleChangeId?, ScheduleVersion, Kind (fixed · percent · free), BandFrom?, BandTo?, Base, Amount, Currency, WalletEntryId, ActorId?, At.

- One for each order, by its key. Never changed. The slice uses `fixed` only.
- A correction by the admin (001 FR-051) is a new wallet line, and does not touch this row.

---

## WhatsApp (module Messaging, schema `msg`)

| Table | Fields | Rules |
|---|---|---|
| **WhatsAppMessage** | StorefrontId?, SourceKind, SourceId, Purpose (confirm · remind · reply), SendKey, Template, TemplateVersion, Language, Sender (shared · standby), State (waiting · sending · sent · delivered · read · failed), ProviderMessageId?, Tries, NextTryAt?, SentAt?, DeliveredAt?, ReadAt?, FailedAt?, Error?, PriceCategory? | `SendKey` is unique, such as `confirm:{order}:{send number}`. The phone and the text are not saved: the worker reads them when it sends. `PriceCategory` serves 001 FR-068 |
| **WhatsAppReply** | MessageId, ProviderMessageId, Action (confirm · cancel · restore · other), Result (done · repeated · too_late · refused), At | never changed. Unique by `ProviderMessageId`. The text of `other` is not saved |
| **MessageDay** | StorefrontId, Day (key together), Sent, Budget?, AlertedAt? | the day is the company's. `Budget` is worked out from ST-025 at the first message |

---

## Wallet (module Wallet, schema `bil`)

**Wallet** and **WalletEntry** are defined in [002](../002-erp-foundation/data-model.md#wallet-and-service-charges-schema-bil). The slice adds:

| Table | New | Why |
|---|---|---|
| Wallet | GiftBalance | 001 FR-082. `Balance` is everything that can be spent, and this is the part that was a gift. Zero until the feature is built |
| WalletEntry | GiftPart | the part of the amount that came from the gift or went to it. Zero for now |
| WalletEntry | LinkedEntryId? | the first line of a reversal or a correction (001 FR-079) |
| WalletEntry | RefLabel? | the order number or the top-up reference, so the ledger needs no other module |
| WalletEntry | a new type, `top_up_reversal` | |

Added now, because lines are never changed later.

### TopUp (P-10)

| Field | Notes |
|---|---|
| WalletId, Reference | `TP-2027-000123`, unique in the company |
| Method | card · mobile_wallet · fawry_code (ST-039) |
| Amount, PaymentFee, *ToPay*, Currency | the wallet gets `Amount`. The fee is copied at the time of the review (ST-040) |
| State | pending · processing · paid · failed · expired |
| GatewayOrderRef?, GatewayPaymentRef? | the second is unique |
| PayCode? | the Fawry code |
| ExpiresAt?, PaidAt?, FailCode? | ST-202 |
| WalletEntryId? | filled only when it is paid, and the database holds that rule |
| ReturnToKind?, ReturnToId? | where to go back after the payment, such as the order to reveal |
| RequestedBy | |

```text
 pending ─> processing ─> paid ──(the bank takes it back)──> a new wallet line, the state stays paid
    │            └──────> failed
    └─ time ends, asked once more ─> expired ──(a late payment)──> paid
```

A payment that arrives after `expired` is still added. The money was taken, so the merchant must have it.

---

## Who may see 🔒 fields

| Table | Reader |
|---|---|
| OrderContact | the gate of [010 §5](../010-configuration-engine/contracts/settings-resolution.md), with the mode of the order |
| Customer, CustomerAddress | the permission to see customer data. The customer exists only after a charge |
| WebhookInbox.Body | the worker only |

The audit line of a change shows the name of the field and never its value. Events, `SearchEntry`, logs and saved answers never hold any of them.

## Settings that the slice reads

| For | Settings |
|---|---|
| Customer data | ST-009 to ST-013 |
| Confirmation | ST-016 to ST-029, ST-032, **ST-200**, **ST-201** |
| Fee and wallet | ST-033, ST-034, ST-039 to ST-044, ST-179, **ST-199**, **ST-202** |
| Store | ST-006, ST-141, ST-047 to ST-051, ST-054, ST-057, ST-166, ST-178, ST-164, **ST-198**, **ST-204** |
| Upkeep | **ST-203** |

Bold = new in this feature.

## Fields kept for later features

Each later feature was read for what it needs. A column is here only when adding it later would mean rebuilding rows or keys.

| Feature | Uses what is here | Adds its own |
|---|---|---|
| 003 connections | `Order.SourceKind` + `SourceRef`, `Variant.Sku`, `Barcode`, stock events | link tables |
| 005 accounting | money events, `OrderFee`, `WalletEntry`, `LegalEntityId`, `BranchId`, `StockMovement.UnitCost` | accounts, entries |
| 006 tax | `Order.ChargesTotal`, `TaxTotal`, currency | tax for each line, product tax codes |
| 007 purchasing | `StockLocation.Kind`, `StockMovement`, 4 decimals, `Product.UnitItemId` | vendors, units, batches and serials, reorder levels |
| 008 sales | `Order.Channel`, `AgentId`, `OrderLine.PriceSource`, `TierLabel`, `Customer.Type`, state `pending_approval`, `OrderFee.Kind` | price lists, tiers, terms of a customer |
| 009 delivery | `Order.PlaceCode`, `WeightGrams`, `WarehouseId`, states after confirmed | shipments, with an order id |
| 011 bookings | `Product.Kind`, order with no stock (`not_tracked`) | calendar, time of a line |
| 012 marketing | `Customer`, never the contact of an order | consents |
| 001 later parts | `Order.PaymentMethod`, `DiscountTotal`, `ReturnedAmount`, `Wallet.GiftBalance`, `OrderContact.ErasedAt`, `PhoneHash` | coupons, blocked numbers, delete requests |

## Spec entities and where they are

| Spec entity | Here |
|---|---|
| Category, product, option, variant, image | `Category` · `Product`, `ProductText`, `SizeGuide` · `ProductOption`, `ProductOptionValue` · `Variant`, `VariantChoice` · `ProductImage` |
| Stock place, balance, movement, reservation | `StockLocation` · `StockBalance` · `StockMovement` · `StockReservation` |
| Shipping zone | `ShippingZone`, `ShippingZonePlace`, `Place` |
| Order, order line · Order contact | `Order`, `OrderLine`, `OrderOrigin` · `OrderContact` |
| Confirmation · Order fee | `OrderConfirmation` · `OrderFee` |
| Customer, address | `Customer`, `CustomerAddress` |
| WhatsApp message, answer | `WhatsAppMessage`, `WhatsAppReply`, `MessageDay`, `WhatsAppRoute`, `WebhookInbox` |
| Top-up | `TopUp`, `TopUpRoute`, with `Wallet` and `WalletEntry` |

The steps of an order (timeline) are read from events, messages and the audit log. They have no table, as in 002.
