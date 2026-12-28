# Implementation Plan: Store launch (sign-up, merchant tools and platform admin)

**Branch**: `014-store-launch` | **Date**: 2026-12-28 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/014-store-launch/spec.md`

## Summary

What a real merchant and the platform team need around the first slice (013): opening a store alone, sending and closing an order, solving a problem, running the platform, and the store tools that are drawn. It ships in three releases. Two modules are new, Delivery and Operations. The rest joins the modules that are there.

The five hardest points, and how each is held:

1. **Two people, one link or one last use of a code.** A unique row and a guarded counter in the database, not a check in the code (N-04, N-13).
2. **Money that needs two people and two databases.** The request is in the platform store, the wallet line is in the company store, and one key ties them (N-09).
3. **Deleting a shopper everywhere.** Every module says how it deletes, and a table with customer data and no eraser fails the build (N-11).
4. **A card payment that comes late or twice.** The gateway's own answer decides, never the notice or the page (N-14).
5. **Moving a company while it sells.** One gate row that every write reads (N-19).

The tables were tried on a real SQL Server before this plan was written: 80 of 80 cases, and three races ([results](research.md#n-22-trial-of-the-tables)).

## Technical Context

**Language/Version**: C# on .NET 10, TypeScript on Angular 22 (as 002)
**Primary Dependencies**: those of 002 and 013. A DNS module of Caddy for the platform's DNS provider (N-05). No new library in the code
**Outside services**: WhatsApp Cloud API and its analytics, Paymob, Kashier, an SMS sender (if ST-207 uses it), Let's Encrypt through Caddy. Each behind an interface, with a stand-in for tests
**Storage**: SQL Server 2025, 44 new tables: 22 in the platform store and 22 in the company store. Files in the file storage of 002
**Testing**: xUnit on a real SQL Server, module test kit, Playwright in Arabic and English, the trial in `tests/Trials/LaunchSchema/`
**Target Platform**: Linux VPS behind Caddy. Phone browsers for the store and the setup, a computer for the admin
**Project Type**: web application, added to the existing repository
**Performance Goals**: SC-003, SC-006 to SC-009, and Caddy's question under 10 ms at the server
**Constraints**: 10 GB for one Express database. No personal data in logs, events or messages to others. 250 people a day on WhatsApp until Meta verifies the business (N-12)
**Scale/Scope**: 1,400 companies, 64 requirements, 89 API paths, 40 new settings. Most screens are drawn (files 3 to 7). 13 screens or groups of screens are not ([list](spec.md#screens-to-design)), and their tasks wait for T402

No open technical question stops the plan. Two things are read from search results only and are checked by the first task that uses them ([sources](research.md#sources)).

## Constitution Check

*Checked before research and again after the design. Constitution v2.1.0.*

| Principle | Result | How this plan meets it |
|---|---|---|
| I Pay for confirmed orders | ✅ | A card order is charged once, at the payment. Test orders, exchanges and blocked orders have no fee. A return does not give the fee back |
| II Prepaid wallet | ✅ | Adjustments and gifts are lines. Nothing else changes a balance |
| III Customer data | ✅ | Hashes for blocks and codes, one eraser for each 🔒 field, 30 minutes for the admin with a reason, no digits in any admin list |
| IV WhatsApp confirmation | ⚠️ F-26 | Standby number. A blocked order ends by itself. One order of 013 can still stay forever (G-6). The answer is with the owner (F-26) |
| V Card orders | ✅ | In the merchant's own gateway. Confirmed only by the gateway's answer. The first real card needs 003 US2 |
| VI Store status | ⚠️ F-27 | «قيد المراجعة» stays the action of 002. No case changes a company by itself. Closing a store stops new orders only, and the principle says no messages at all. The owner decides the wording |
| VII Arabic first | ✅ | Eight steps, one question each, on a phone first, in both languages |
| VIII Accountability | ✅ | One admin dialog, a reason for each action, two people for money, every view of data in the audit log |
| IX One source of truth | ✅ | One shipment record for hand, carrier and courier. The order state follows it. The numbers inside pages come from the settings |
| X Honest, accessible | ✅ | A failing colour pair cannot be saved. «مفيش شركات كفاية للمقارنة» and «تكلفة تقريبية» are said as they are |
| XI Configurable core | ✅ | Lists for the reasons, `Custom` stays on the records of 013 |
| XII Accounting integrity | ✅ | Shipment steps, wallet lines and payment events are never edited. A correction is a new line |
| XIII Self-explanatory | ✅ | Each refusal says how to fix it, such as the missing record of a domain |
| XIV Integration first | ✅ | Named events, one notification matrix, carriers and gateways behind the interfaces of 003 |
| XV Data and reporting | ✅ | `TenantDay` for the platform's numbers, scope columns on every new record |
| XVI Everything is configured | ✅ | ST-205 to ST-244. A feature that is not decided starts closed: sign-up, shipping by hand, platform block |

**After the design**: passes, except two points that wait for the owner: orders over the limits that never end (F-26), and the messages of a closed store (F-27). The build order also differs from the constitution (F-28). One more needs the owner's word: shipping by hand (FR-020) changes 001 FR-030 and 009 FR-080. It is built closed (ST-218), so those rules hold until the owner opens it.

## Project Structure

### Documentation (this feature)

```text
specs/014-store-launch/
├── spec.md
├── plan.md
├── research.md                # N-01 to N-22, gaps G-5 to G-9
├── data-model.md              # the tables, and the changes to tables of 002 and 013
├── quickstart.md
├── contracts/
│   ├── launch-api.yaml        # sign-up, store, dashboard, admin, webhooks
│   └── launch-flows.md        # what is saved together, events, services between modules
├── checklists/requirements.md
└── tasks.md                   # T401 to T539
```

### Source Code (repository root)

```text
src/Modules/
├── Tenancy/                   # + sign-up, terms, documents, hosts, domains, moving a company
├── Storefront/                # + look, pages, menus, discounts, reviews, stock alerts
├── Ordering/                  # + card payment, exchange and return, sending many
├── Customers/                 # + blocked numbers
├── Messaging/                 # + sender numbers, cost, new purposes
├── Wallet/                    # + gifts, adjustments
├── Delivery/                  # new · dlv: shipments and their steps
├── Operations/                # new · platform store: reports, cases, deletion requests, daily numbers
└── <each>/                    # + IErasePersonalData where there is a 🔒 field
src/Platform/                  # + the gate in StoreSession
src/Hosts/Api/                 # + sign-up, admin, payment notices, Caddy's question
src/Hosts/Worker/              # + timers, certificates, cost, detectors, erasing, moving
web/projects/
├── storefront/                # + pages, look, codes, card, returns, reviews
├── dashboard/                 # + eight steps, sending, reports, design, discounts, returns
└── admin/                     # + the admin pages of 001 US7
deploy/                        # + Caddy: wildcard and on-demand certificates
tests/
├── <Module>.IntegrationTests/
├── e2e/
└── Trials/LaunchSchema/       # N-22, already there
```

**Structure Decision**: the structure of 002. `ModuleList.Names` gets `Delivery` after `Ordering`, and `Operations` last. Nothing depends on Operations.

## Place in the build order

**Proposed (F-28)**: 013 → release A → 005 → the rest as the constitution says. Release B and C run beside 005 and 006.

- Release A needs all of 013. It also needs these parts of 002: creating a company (T058), its status (T059), the company pages (T062, T067), notifications (T100).
- The first real merchant needs a way to send a parcel. The suggestion of F-24 is the first carrier (003 US1) right after release A, with shipping by hand open until then.
- Card payment (US8) needs the gateway connection of 003 (US2). The order side is built and tested on a stand-in.
- Importing products (US12) needs the import of 002 (T121).

## Build stages

| Stage | Contents | Shown at the end |
|---|---|---|
| **A1. Base** | the shared tables and changed columns, the gate, the eraser interface and its build check, the admin dialog, stand-ins | Their cases of the trial pass on tables made by migrations. Each story then brings its own tables and cases |
| **A2. Send and close** (US2) | shipments, steps, messages, stock back, many orders | **An order goes from «مؤكد» to «اتسلّم»** |
| **A3. Open a store** (US1) | sign-up, terms, documents, eight steps, look maker, publishing, links | A new phone number has a store in 10 minutes |
| **A4. Problems and the platform** (US3, US4) | reports, adjustments, blocks, finding, fee simulation, the first list of cases | A wrong fee comes back with two people |
| **A5. Data and number** (US5) | erasing, cleaning cancelled orders, two numbers | The privacy search finds nothing |
| **A6. Checks of A** | races, privacy, accessibility, quickstart 1 to 35 and 68 to 76 | **Ready for the first real merchant**, with the [other needs](spec.md#before-the-first-real-merchant) |
| **B1. Brand** (US6) | look editor, pages, menus, domains, closing | A store on its own domain |
| **B2. Sell more safely** (US7, US8, US9) | discounts, card, exchange and return | Quickstart 42 to 57, and 77 |
| **B3. Watch** (US10) | the other cases, cost, gifts, health, moving a company | SC-009 is measured |
| **C1. Reviews and alerts** (US11) | reviews, «نبّهني لما يرجع» | Quickstart 63 to 65 |
| **C2. Many products** (US12) | import, changes to many | Quickstart 66 and 67 |

A2 comes before A3 on purpose. The platform admin can create the first companies (002), and nobody can sell without closing an order.

## Requirement coverage

| Requirement | Where it is met |
|---|---|
| FR-001 | ST-205; rule R-10; launch-api `/sign-up/options`, `/sign-up/interest` |
| FR-002 | N-02; `SignUp`; ST-206 |
| FR-003 | launch-flows §1; `SendCount`; ST-207, ST-208 |
| FR-004 | N-03; `TermsAcceptance`; ST-210 |
| FR-005 | N-02 (lock on the user); ST-209; `User.CompanyLimit`; launch-api `/me/companies` |
| FR-006 | N-04; `StorefrontHost`; ST-211, ST-212 |
| FR-007 | `MerchantDocument`; ST-213, ST-243; launch-flows §2 |
| FR-008 | ST-214; the first list of cases, in release A (N-16) |
| FR-010 | `SetupTask` of 002; launch-flows §2 |
| FR-011 | N-06; `StoreLook`; `ILookMaker` |
| FR-012 | launch-flows §2; ST-215, ST-216 |
| FR-013 | launch-api `/setup/store` |
| FR-014 | a daily job; `SignUp.RemindedAt`, `LinkWarnedAt`; ST-217 |
| FR-020 | N-07 (`by_hand`); ST-218, ST-219 |
| FR-021 | N-07; `ShipmentEvent`; launch-flows §3 |
| FR-022 | launch-flows §3; ST-220 |
| FR-023 | `ShipmentLine`, `Shipment.ReturnCost`; ST-054 |
| FR-024 | launch-api `/orders/ship`, `/orders/packing-slips` |
| FR-030 | `OrderReport`; ST-221, ST-031 |
| FR-031 | N-08, N-09; launch-flows §4 |
| FR-032 | N-10; `BlockedNumber`; ST-222 |
| FR-033 | ST-223; rule R-11. Nothing is built before L-05 |
| FR-040 | N-08; `TenantDay`, `TenantNote` |
| FR-041 | launch-api `/admin/actions/preview`; the change path of 010 |
| FR-042 | N-08; `OrderViewGrant`; `TopUpRoute.Reference` |
| FR-043 | launch-api `/admin/fees/simulate`; the change path of 010; roles of 002 |
| FR-044 | N-11, last point; ST-224 |
| FR-045 | N-11; launch-flows §6; ST-225 |
| FR-046 | N-12; `SenderNumber`; launch-flows §7 |
| FR-047 | N-11; `ErasureProof` |
| FR-050 | `StoreLook`; launch-api tag `look`; ST-226 |
| FR-051 | `StoreLook` versions; ST-227; launch-api `/category/preview` |
| FR-052 | `Page`, `PageText`; numbers read from the settings |
| FR-053 | `MenuItem`; ST-228, ST-195 |
| FR-054 | N-04, N-05; `DomainClaim`; ST-229 |
| FR-055 | launch-api `/close`, `/open`; ST-056 |
| FR-060 | `Discount` |
| FR-061 | N-13; ST-231 |
| FR-062 | N-13; launch-flows §8; ST-230 |
| FR-063 | N-13; `DiscountUse`; `CK_Discount_Uses` |
| FR-064 | launch-api `/discounts`; stop, no delete |
| FR-070 | N-14; launch-flows §9; ST-142, ST-180 |
| FR-071 | N-14; `CardPayment`; `StockReservation` of 013 |
| FR-072 | N-14; `Order.IsTest`, `CK_Order_Test` |
| FR-073 | `CardPaymentEvent`; launch-api `/dispute`; order list filters |
| FR-080 | N-15; `ReturnRequest`; ST-186 to ST-189 |
| FR-081 | launch-api `/returns`; ST-232, ST-233 |
| FR-082 | N-15; launch-flows §10; ST-154 |
| FR-083 | `Shipment` kinds exchange and return |
| FR-090 | N-16; `Case`; ST-234 |
| FR-091 | N-17; `MetaCostDay`, `StoreMessageDay` |
| FR-092 | N-18; `GiftGrant`; launch-api `/top-ups/returned`; ST-235 |
| FR-093 | N-05; launch-api `/notices/failed`; the health page of 002 |
| FR-094 | N-19; `StoreMove`, `StoreGate` |
| FR-095 | launch-flows §16; ST-194. ST-196 waits for 003 |
| FR-100 | N-20; `Review`, `ProductRating` |
| FR-101 | N-20; `StockAlert`; ST-236 |
| FR-102 | in the `storefront` app only; ST-237 |
| FR-103 | the import of 002; N-21; `ImportMap` |
| FR-104 | the list actions of 002; N-21 |
| FR-110 | launch-flows §14; the matrix of 002 |
| FR-111 | `x-permission` on each operation of launch-api |
| FR-112 | ST-205 to ST-244 in the catalogue |
| FR-113 | the list, page and form parts of 002; the e2e check of stages A6, B and C |

## Risks

| Risk | What we do |
|---|---|
| WhatsApp reaches 250 people a day until Meta verifies the business. That is all stores together | Verify both businesses before launch (F-25). The health page shows how much of the limit is used |
| Our DNS provider is not one that Caddy supports, so there is no wildcard certificate | Chosen with the server (S-02), before stage A3. Without it only 50 new stores a week can open |
| The first merchants cannot send a parcel, because F-24 is not answered | Stage A2 builds shipping by hand and leaves it closed. Opening it is one setting |
| A module of a later feature forgets to erase | The build fails (N-11) |
| The look maker is too simple for merchants | Measured in SC-001. Another maker can replace it behind the same interface |
| Refund and dispute notices do not say enough | The amount is asked from the gateway. A dispute is written by the merchant until a test account shows more |
| The feature is large | Three releases, and each stage can be shown alone. Release A is the only one that the launch waits for |
| Other sessions change the same files of specs | Small conflicts in the catalogue and the open items are expected at the merge |

## Complexity Tracking

No violation to justify.
