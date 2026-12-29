# Implementation Plan: First build slice

**Branch**: `013-first-slice` | **Date**: 2026-12-28 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/013-first-slice/spec.md`

## Summary

A shopper orders with cash on delivery, answers one WhatsApp message, and one fee leaves the merchant's wallet. The slice adds five modules to the monolith of 002 (Catalog, Inventory, Customers, Ordering, Storefront), WhatsApp sending to Messaging, top-ups to Wallet, and the store app.

The three hardest points, and how each is held:

1. **One fee for one confirmed order.** One transaction with a fixed order of locks, and two unique keys in the database (P-02).
2. **Hidden customer data.** It is in its own encrypted table, and every reader goes through the gate of 010 (P-04).
3. **An order is never stuck.** One row says what happens next and when (P-07).

The tables were tried on a real SQL Server before this plan was written (P-15).

## Technical Context

**Language/Version**: C# on .NET 10, TypeScript on Angular 22 (as 002)
**Primary Dependencies**: those of 002 (EF Core 10, Hangfire, Transloco), Angular server rendering, a picture library with an MIT licence (chosen in T304)
**Outside services**: WhatsApp Cloud API of Meta, Paymob. Both behind an interface, with a stand-in for tests
**Storage**: SQL Server 2025, platform store and company stores (T-04). Pictures in the file storage of 002
**Testing**: xUnit on a real SQL Server, module test kit, Playwright in Arabic and English
**Target Platform**: Linux VPS behind Caddy; phone browsers for the store
**Project Type**: web application, added to the existing repository
**Performance Goals**: SC-002 (2.5 s on 4G), SC-005 (message in 10 s), list of orders under 300 ms at the server
**Constraints**: the 10 GB limit of one Express database (about 2.5 KB for each order, P-15); no customer data in logs, events, search or messages to others
**Scale/Scope**: 1,400 companies in one store as in T-05, 1 million orders, about 25 screens that are already drawn

No open technical question stops the plan.

## Constitution Check

*Checked before research and again after the design. Constitution v2.2.0.*

| Principle | Result | How this plan meets it |
|---|---|---|
| I Pay for confirmed orders | ✅ | One transaction, a unique fee for each order. An order cancelled before confirmation has no line |
| II Prepaid wallet | ✅ | Top-up through Paymob only. Grace limit and debt floor are checked by the wallet, not by the caller |
| III Customer data | ✅ | `OrderContact` encrypted, mode saved on the order, one gate. Governorate and city always show |
| IV WhatsApp confirmation | ✅ | One neutral template in two languages. Every path ends by an answer, a person or a timer, also an order over the limits (F-26) |
| V Card orders | ✅ | Not in the slice. Cash cannot be closed. The columns for payment exist |
| VI Store status | ✅ | Read from 002. A held message has a reason and does not close the store |
| VII Arabic first | ✅ | Server-rendered pages, right to left first, 6 required fields at most |
| VIII Accountability | ✅ | Reveal, hand confirm, cancel, release and stock change have a person, a time and an audit line |
| IX One source of truth | ✅ | One order state. Labels are worked out from it |
| X Honest, accessible | ✅ | Each screen has its empty, loading, error and offline state. AA check in the build |
| XI Configurable core | ✅ | `Custom` on product, order, line and customer |
| XII Accounting integrity | ✅ | Wallet lines, stock movements and fees are never edited. Money events carry what 005 needs |
| XIII Self-explanatory | ✅ | Uses the list, page and form parts of 002 |
| XIV Integration first | ✅ | Source and its reference on the order, named events, ids that do not change |
| XV Data and reporting | ✅ | Scope columns on every order. No report is built here |
| XVI Everything is configured | ✅ | Seven new rows, ST-198 to ST-204. Each switch arrives with the code that reads it |

**After the design**: passes, with no violation to justify.

## Project Structure

### Documentation (this feature)

```text
specs/013-first-slice/
├── spec.md
├── plan.md
├── research.md                # P-01 to P-15
├── data-model.md              # the tables
├── quickstart.md
├── contracts/
│   ├── slice-api.yaml         # store, dashboard and webhooks
│   └── order-flow.md          # what is saved together, events, services between modules
├── checklists/requirements.md
└── tasks.md                   # T301 onward
```

### Source Code (repository root)

```text
src/Modules/
├── Catalog/                   # new · cat
├── Inventory/                 # new · inv
├── Customers/                 # new · cus
├── Ordering/                  # new · ord
├── Storefront/                # new · web: public pages, prices of a cart, shipping zones
├── Messaging/                 # + WhatsApp: send, answers, daily budget
└── Wallet/                    # + top-up, reversal, order fees
src/Hosts/Api/                 # + store endpoints and webhooks
src/Hosts/Worker/              # + timers, sending, inbox
web/projects/
├── storefront/                # new, server-rendered
├── dashboard/                 # + products, stock, shipping, orders, wallet
└── admin/                     # + release and hold views of the slice settings
tests/
├── <Module>.IntegrationTests/
├── e2e/
└── Trials/SliceSchema/        # P-15, already there
```

**Structure Decision**: the structure of 002, with five modules more. `ModuleList.Names` lists them after `Wallet`, because Ordering uses it.

## Build stages

| Stage | Contents | Shown at the end |
|---|---|---|
| **A. Base** | modules, tables, places, phone hash, encrypted contact, stand-ins for WhatsApp and Paymob | The tables of the data model come from migrations, and the 42 cases of the trial pass on them |
| **B. Products** (US1) | products, stock, shipping prices | A product page opens on the phone |
| **C. Order** (US2) | store, cart, checkout, limits, list of orders with hidden data | An order arrives |
| **D. Confirm and charge** (US3, US4) | message, answers, timers, reservation, fee, top-up, ledger | **The slice works from end to end** |
| **E. The team's ways** (US5, US6, US7) | reveal, hand confirm, manual orders, order page, edit, cancel | All seven stories |
| **F. Checks** | races, speed, privacy sweep, accessibility, quickstart | The success criteria are measured |

The slice needs steps 1 to 8 of the [002 and 010 order](../002-erp-foundation/tasks.md#the-one-order-for-002-and-010). Of stage A, the design is ready now. The migrations wait for the structure and wallet tables of 002 (T052, T055).

## Requirement coverage

| Requirement | Where it is met |
|---|---|
| FR-001 | data-model "Catalogue"; P-12 |
| FR-002 | data-model "Stock"; P-03 |
| FR-003 | data-model "Shipping prices"; P-13 |
| FR-004 | `Product.SellWhenOut`; ST-198 |
| FR-005 | P-14; `storefront` app |
| FR-006 | slice-api `/checkout`; ST-048 |
| FR-007 | order-flow §1; `Order.ItemsHash`; `Idempotency-Key` |
| FR-008 | `OrderOrigin`; P-05; ST-023, ST-024 |
| FR-009 | rule R-07 in the Ordering manifest |
| FR-010 | P-06; data-model "Order states" |
| FR-011 | copies on `Order` and `OrderLine` |
| FR-012 | P-04; gate of 010; privacy sweep in stage F |
| FR-013 | `CK_Order_NoCustomerBeforeCharge`; order-flow §2 |
| FR-014 | order-flow §5; P-11 |
| FR-015 | `Order.ReenteredFromId`; ST-027 |
| FR-016 | `Order.TrackingKey`; ST-204 |
| FR-017 | P-07, P-09; data-model "Confirmation" |
| FR-018 | `OrderConfirmation.HoldReason`; `MessageDay` |
| FR-019 | order-flow §2; ST-032 |
| FR-020 | P-02, P-11; ST-199 |
| FR-021 | P-10; `TopUp` |
| FR-022 | `WalletEntry`; slice-api `/wallet` |
| FR-023 | order-flow §2 and §3; ST-044 |
| FR-024 | order-flow §6 |
| FR-025 | settings list in data-model |
| FR-026 | data-model "Fields kept for later features" |

## Risks

| Risk | What we do |
|---|---|
| Meta takes weeks to approve the number and the templates | Ask for them at the start of stage A. Everything is built and tested with a stand-in |
| Paymob reports a bank reversal in a way we have not seen | Check in the test account in stage D. The admin can record it by hand |
| The first slice waits for steps 2 to 8 of 002 and 010, which are not built | This plan does not change the order. The design is ready, so no time is lost later |
| Many confirmations of one company wait for its wallet row | The lock is short, and nothing is sent inside it. Measured in stage F |
| One database reaches 10 GB | About 2.5 KB for each order. The alert ST-152 comes first, then a second store (T-04) |
| The key of the hashes and the contact data is lost | Backed up apart from the database, and the restore test of 002 includes it |

## Complexity Tracking

No violation to justify.
