# Tasks: Store launch (014)

**Input**: [spec.md](spec.md) · [plan.md](plan.md) · [research.md](research.md) · [data-model.md](data-model.md) · [launch-flows.md](contracts/launch-flows.md) · [launch-api.yaml](contracts/launch-api.yaml) · [quickstart.md](quickstart.md)

**Starts after**: all of [013](../013-first-slice/tasks.md), and T058, T059, T062, T067, T100 and T142 of [002](../002-erp-foundation/tasks.md). The tasks marked **now** need no code and can start today.

## Format

`- [ ] T### [P] [US#] what, with the file`. [P] = can be done beside others. Numbers go on from 013 (T301–T376).

- The tests of a story are written first, and must fail before the code.
- The limits of a field are in data-model.md. A task names the field and does not repeat the limit.
- A "Build" task on the server includes its endpoints in [launch-api.yaml](contracts/launch-api.yaml).
- A setting is loaded in the task whose code reads it, so no switch does nothing.
- A task that makes tables moves their cases of `tests/Trials/LaunchSchema/rules.sql` to the tests of its module.
- A story that makes a table with a 🔒 field writes its eraser in the same task (N-11).
- A task that adds an event adds it to the notification matrix of 002 (FR-110), and checks its permission on the screen and in the API (FR-111).
- Each story ends with the module test kit, the stand-ins, and the check in Arabic, English and on a phone, with the empty, loading, error and offline states (FR-113). Admin screens are checked on a computer.

**US2 comes before US1.** Both are P1. The admin can create the first companies (002), and nobody can sell without closing an order.

---

# Release A: the first real merchant

## Phase 1: Setup (stage A1)

- [ ] T401 [P] **now** Ask Meta for the standby number in its own portfolio, verify both businesses, and send the templates of both numbers for approval: code, shipped, delivered, returned, deletion, and a market that opens. Write the state in `deploy/whatsapp.md` (N-12, F-25)
- [ ] T402 [P] **now** Write the message to Duet for the 13 missing screens and the 4 boards that differ from a rule, from the end of [spec.md](spec.md#screens-to-design), in `specs/duet/18-store-launch.md`. Put the drawings that come back in the table of the spec, and check them against the rules
- [ ] T403 [P] **now** Choose the DNS provider with the server (S-02): Caddy must support it. Read again the limit of Let's Encrypt and Caddy's wildcard page, and correct N-05 and its sources in `specs/014-store-launch/research.md`
- [ ] T404 [P] Open a Kashier test account, and write in `specs/014-store-launch/research.md` N-14 how a payment is asked about, where the refunded amount is, and if a dispute is reported. The same for the Paymob account of a merchant
- [ ] T405 Create the modules Delivery and Operations with their `Contracts` in `src/Modules/`, and add them in `src/Platform/Modules/ModuleList.cs` (Delivery after Ordering, Operations last) and to `tests/ArchitectureTests/`
- [ ] T406 [P] Add `specs/014-store-launch/contracts/launch-api.yaml` to `tests/ArchitectureTests/ApiContractTests.cs`, with a list of the paths that are not built yet. Each story takes its paths out

## Phase 2: Foundational (stage A1)

**Nothing of a story starts before this phase ends.**

### Tests

- [ ] T407 [P] Tests in `tests/ArchitectureTests/EraserTests.cs`: a table with a 🔒 field and no `IErasePersonalData` fails the build, and an eraser that runs twice is not an error
- [ ] T408 [P] Tests in `tests/Platform.IntegrationTests/StoreGateTests.cs`: a write waits while the gate is paused, answers 503 after 30 seconds, two writers do not wait for each other, and the time that the lock adds to a write is written down. The time comes from ST-241
- [ ] T409 [P] Tests in `tests/Operations.IntegrationTests/AdminActionTests.cs`: no reason, no permission, the audit line, and the message to the merchant is the one shown

### Implementation

- [ ] T410 Create StoreGate in `src/Modules/Configuration/Configuration/Data/`, and read it at the start of each write in `src/Platform/Data/StoreSession.cs` with `HOLDLOCK` (N-19), and wait up to ST-241. Limits: data-model.md `StoreGate.State`
- [ ] T411 Add `IErasePersonalData` in `src/Platform/Privacy/`, for a shopper or for one order (launch-flows §6), with its build check, and write the erasers of the tables of 002 and 013 in their own modules: OrderContact, OrderOrigin, the hash on orders, Customer, CustomerAddress, RecordHistory and personal custom fields (N-11)
- [ ] T412 Build the one dialog for admin actions (FR-041): the preview endpoint `/api/admin/actions/preview` in `src/Modules/Operations/Operations/Actions/`, and the dialog in `web/projects/admin/src/app/shared/action-dialog/`
- [ ] T413 Create TenantDay, StoreMessageDay and OwnerMark in `src/Modules/Operations/Operations/Data/Platform/`, filled from events, with a job that builds them again and leaves out test orders (N-08). Limits: data-model.md `OwnerMark.Kind`, `OwnerMark.Mark`, `StoreMessageDay.Category`, `StoreMessageDay.Day`, `TenantDay.Day`
- [ ] T414 Add `Order.IsTest` and widen the named rules of 013 in `src/Modules/Ordering/Ordering/Data/`. Limits: data-model.md `Order.IsTest`, `OrderConfirmation.HoldReason`, `Order.ChargeMoment`, `Order.PaymentMethod`, `Order.PaymentState`
- [ ] T415 [P] Write the manifests of the two modules, and the new permissions (the list of FR-111), events (launch-flows §14) and lists of all modules, in `src/Modules/*/settings.json`
- [ ] T416 [P] Widen the stand-ins in `tests/Kits/ModuleTestKit/Outside/`: Meta (a stopped number, a notice with no phone), SMS, DNS, Caddy's question and a carrier, with their buttons on the development page

**Checkpoint**: every write passes the gate, and a table with personal data cannot be added without its eraser.

---

## Phase 3: User Story 2 - Send the order and close it (P1) (stage A2)

**Goal**: an order goes from «مؤكد» to «اتسلّم» or «رجع». **Independent test**: quickstart 14 to 20.

- [ ] T417 [P] [US2] Integration tests in `tests/Delivery.IntegrationTests/MoveTests.cs`: each step of N-07 and each step that is not allowed, a correction, a partial delivery, the same carrier notice twice, two people at once
- [ ] T418 [P] [US2] Integration tests in `tests/Ordering.IntegrationTests/SendOrderTests.cs`: an order that waits, the way closed (ST-218), 10 orders with 2 bad addresses, stock out and back, no change in the fee
- [ ] T419 [US2] Create the Delivery tables in `src/Modules/Delivery/Delivery/Data/`, with the cases of `tests/Trials/LaunchSchema/rules.sql` for them in `tests/Delivery.IntegrationTests/TableRulesTests.cs`. Limits: data-model.md `Shipment.Status`, `Shipment.TrackingUrl`, `Shipment.CashToCollect`, `Shipment.ReturnCost`, `ShipmentLine.Quantity`, `ShipmentLine.Delivered`, `ShipmentLine.GoodBack`, `ShipmentLine.DamagedBack`, `ShipmentEvent.ToStatus`, `ShipmentEvent.ReasonItemId`, `ShipmentEvent.SourceRef`, `Shipment.Carrier`, `Shipment.Kind`, `Shipment.SourceId`, `Shipment.SourceKind`, `ShipmentEvent.ShipmentId`, `ShipmentEvent.Source`
- [ ] T420 [US2] Build `Make`, `Move` and `Of`, and `IShipmentSource`, in `src/Modules/Delivery/Delivery/ShipmentService.cs` as launch-flows §3, with its stand-in. Delivery uses no other module. A correction needs `orders.correct_step`
- [ ] T421 [US2] Build the source of orders in `src/Modules/Ordering/Ordering/Shipping/OrderShipmentSource.cs`: lock and check, the order state, the stock out and back, and ST-054
- [ ] T422 [US2] Build sending by hand with ST-218, ST-219 and ST-228 (the sites a tracking link may open. Only an admin writes the site of a carrier) in `src/Modules/Ordering/Ordering/Shipping/SendOrders.cs`, for one order and for many, with the reasons of ST-064 and ST-065, and the endpoints `/api/app/orders/{id}/shipment`, `/api/app/orders/ship` and `/api/app/shipments/{id}/steps`
- [ ] T423 [P] [US2] Build the packing slip in `src/Modules/Ordering/Ordering/Shipping/PackingSlip.cs`, through the gate of 010 and never saved
- [ ] T424 [US2] Send the messages of a sent, delivered and returned order from `src/Modules/Messaging/Messaging/WhatsApp/`, with ST-220 and the language of the order. Limits: data-model.md `WhatsAppMessage.SenderNumberId`, `WhatsAppMessage.Purpose`
- [ ] T425 [US2] Build sending, the steps, the correction and the return with its cost in `web/projects/dashboard/src/app/orders/shipping/`, with the new labels and the note that the fee does not come back
- [ ] T426 [P] [US2] Show the steps and the tracking link on the order page in `web/projects/storefront/src/app/order/`

**Checkpoint**: an order is sent and closed, and the same screens move with the carrier stand-in.

---

## Phase 4: User Story 1 - Open a store alone (P1) (stage A3)

**Goal**: a new phone number has a published store in 10 minutes. **Independent test**: quickstart 1 to 13, and 68 to 71.

- [ ] T427 [P] [US1] Integration tests in `tests/Tenancy.IntegrationTests/SignUpTests.cs`: each line of launch-flows §1, the same answer for a known phone, a stop in each step, the limits of codes with two requests at once, every step typed is there on another device (SC-002), a signed-in person with another company, a new version of the terms, and another country before and after the first wallet line
- [ ] T428 [P] [US1] Race test in `tests/Tenancy.IntegrationTests/SignUpRaceTests.cs`: 200 sign-ups at once and 20 for one link (SC-003)
- [ ] T429 [P] [US1] Unit tests in `tests/Storefront.UnitTests/LookMakerTests.cs`: the same input gives the same look, every look passes the contrast rule, no logo, an Arabic description, another turn
- [ ] T430 [US1] Create SignUp, SignUpInterest, SendCount, TermsAcceptance and MerchantDocument with their erasers in `src/Modules/Tenancy/Tenancy/Data/`. Limits: data-model.md `SignUp.TenantId`, `SignUp.State`, `SignUp.DecisionReason`, `SendCount.Count`, `TermsAcceptance.TermsValueId`, `MerchantDocument.State`, `MerchantDocument.Reason`, `MerchantDocument.KindItemId`, `SendCount.Day`, `SendCount.KeyHash`, `SendCount.Kind`, `SignUp.Approval`, `SignUp.DecidedBy`, `SignUp.Email`, `SignUp.PasswordHash`, `SignUp.Phone`, `SignUpInterest.Phone`, `SignUpInterest.State`
- [ ] T431 [US1] Widen StorefrontHost in `src/Modules/Tenancy/Tenancy/Data/Tenant.cs` (N-04), and the store in `src/Modules/Organization/`. Limits: data-model.md `StorefrontHost.Host`, `StorefrontHost.State`, `StorefrontHost.RedirectUntil`, `Storefront.ShippingSeenAt`, `StorefrontHost.IsPrimary`, `StorefrontHost.Kind`
- [ ] T432 [US1] Build sign-up in `src/Modules/Tenancy/Tenancy/SignUp/`: the code by its ways, the company with the steps of 002 T058, another company for a signed-in person, with `User.CompanyLimit` in `src/Modules/Access/`, the interest list and its message when a market opens, and `/api/sign-up*`, `/api/me/companies` and `/api/admin/users/{id}/company-limit`, with ST-205 to ST-209 and rule R-10. Limits: data-model.md `User.CompanyLimit`
- [ ] T433 [P] [US1] Send the code in `src/Modules/Messaging/Messaging/Codes/`: the authentication template of Meta, SMS behind `ISmsSender`, and email. A way that is not ready is passed over
- [ ] T434 [US1] Build the terms in `src/Modules/Tenancy/Tenancy/Terms/` with ST-210: the text in force, the question at the next sign-in, and `/api/app/terms` (FR-004)
- [ ] T435 [US1] Build the link in `src/Modules/Tenancy/Tenancy/Hosts/`: take, change, redirect and release, with ST-211, ST-212 and three free ones
- [ ] T436 [US1] Build the look in `src/Modules/Storefront/Storefront/Looks/`: `ILookMaker`, the contrast check and StoreLook (N-06). Limits: data-model.md `StoreLook.VersionNo`, `StoreLook.Source`
- [ ] T437 [US1] Build the eight steps and publishing in `src/Modules/Storefront/Storefront/Setup/` as launch-flows §2, on SetupTask of 002, with ST-215 and ST-216, the change of country, for a company made by the admin too
- [ ] T438 [US1] Build the merchant documents in `src/Modules/Tenancy/Tenancy/Documents/` with ST-213 and ST-243: upload, review, a log line for each opening, and what waits while one is missing (launch-flows §2), also in `src/Modules/Wallet/Wallet/TopUps/`. Tests in `tests/Tenancy.IntegrationTests/DocumentTests.cs`: each of the three times, and a store that stays open
- [ ] T439 [US1] Build the daily reminder and the free link in `src/Modules/Tenancy/Tenancy/Jobs/UnfinishedStoresJob.cs` with ST-217, and delete unproved sign-ups after ST-238
- [ ] T440 [P] [US1] Get the wildcard certificate in `deploy/Caddyfile` with the DNS provider of T403, and write the steps in `deploy/README.md`
- [ ] T441 [US1] Build sign-up, the code, the closed market, another company and the terms question in `web/projects/dashboard/src/app/sign-up/`
- [ ] T442 [US1] Build the eight steps, the documents, the preview, what is missing, and the list after publishing in `web/projects/dashboard/src/app/setup/`, on a phone first
- [ ] T443 [P] [US1] Build the page of a store that is not published and the move from an old link in `web/projects/storefront/src/app/`
- [ ] T444 [P] [US1] Build the admin's sign-ups, documents and sign-up settings in `web/projects/admin/src/app/sign-ups/`

**Checkpoint**: a person with a new phone opens a store, and another phone orders from it.

---

## Phase 5: User Story 3 - Report a problem, and block a number (P1) (stage A4)

**Goal**: a wrong fee comes back with two people, and a blocked number gets no message. **Independent test**: quickstart 21 to 25, and 75.

- [ ] T445 [P] [US3] Integration tests in `tests/Operations.IntegrationTests/ReportTests.cs`: one open report, after its time, the same person twice, a stop between the wallet line and «done» (SC-004)
- [ ] T446 [P] [US3] Integration tests in `tests/Customers.IntegrationTests/BlockedNumberTests.cs`: a hidden phone, a new order, an end by itself, unblocking with another reason to hold, a manual order
- [ ] T447 [US3] Create OrderReport and WalletAdjustment in `src/Modules/Operations/Operations/Data/Platform/`. Limits: data-model.md `OrderReport.State`, `OrderReport.Answer`, `WalletAdjustment.Amount`, `WalletAdjustment.DecidedBy`, `WalletAdjustment.WalletEntryId`, `OrderReport.AnsweredAt`, `OrderReport.AnsweredBy`, `OrderReport.OrderId`, `WalletAdjustment.Kind`, `WalletAdjustment.NeedsSecond`, `WalletAdjustment.RequestedBy`, `WalletAdjustment.State`
- [ ] T448 [US3] Build reports in `src/Modules/Operations/Operations/Reports/` as launch-flows §4, with ST-221 and ST-031, for the merchant and for support
- [ ] T449 [US3] Build adjustments in `src/Modules/Operations/Operations/Adjustments/`, with ST-045, the key `adjustment:{id}` and the worker that finishes an approved one (N-09)
- [ ] T450 [US3] Create BlockedNumber, and block, find and end it, in `src/Modules/Customers/Customers/Blocking/` with ST-030 and ST-222. Load ST-223 closed, with rule R-11. Limits: data-model.md `BlockedNumber.PhoneHash`
- [ ] T451 [US3] Hold an order from a blocked number, and end it after ST-019, in `src/Modules/Ordering/Ordering/Confirming/Holds.cs` (launch-flows §5), and warn before a manual order for that number is saved, in `src/Modules/Ordering/Ordering/Manual/`
- [ ] T452 [US3] End an order over the limits by itself in `src/Modules/Ordering/Ordering/Confirming/Holds.cs`, **only if F-26 is answered yes** (G-6), and widen its rule in the database
- [ ] T453 [P] [US3] Build «بلّغ عن مشكلة», its result, «احظر الرقم ده» and the list of blocked numbers in `web/projects/dashboard/src/app/orders/`
- [ ] T454 [P] [US3] Build the reports and the adjustments in `web/projects/admin/src/app/reports/` and `web/projects/admin/src/app/adjustments/`

**Checkpoint**: one admin asks, another approves, and the merchant sees one new line.

---

## Phase 6: User Story 4 - Run the platform (P1) (stage A4)

**Goal**: support answers a merchant, and finance changes a fee, with no work in the database. **Independent test**: quickstart 26 to 30, and 72.

- [ ] T455 [P] [US4] Integration tests in `tests/Operations.IntegrationTests/CompanyPageTests.cs`: numbers beside similar companies, fewer than 5 of them, one store that is down, each role and what it cannot do
- [ ] T456 [P] [US4] Integration tests in `tests/Operations.IntegrationTests/OrderViewTests.cs`: 30 minutes and then closed, an order that is still hidden, another order of the same company, the audit line
- [ ] T457 [US4] Create TenantNote and OrderViewGrant in `src/Modules/Operations/Operations/Data/Platform/`, and let the gate of 010 read the grant, with ST-013. Limits: data-model.md `OrderViewGrant.EndsAt`, `OrderViewGrant.StartsAt`
- [ ] T458 [US4] Add the four ready platform roles to `src/Modules/Access/`, which the owner can edit, with the second sign-in step always on (FR-043)
- [ ] T459 [US4] Build the numbers, the history and the notes of a company in `src/Modules/Operations/Operations/Companies/` (FR-040), with ST-242
- [ ] T460 [US4] Build finding an order and a top-up in `src/Modules/Operations/Operations/Finding/`, with `Reference` on TopUpRoute in `src/Modules/Wallet/Wallet/Data/Platform/` (FR-042)
- [ ] T461 [US4] Build the simulation of a fee change in `src/Modules/Operations/Operations/Fees/FeeSimulationJob.cs`, on the calculator of 013 T320 and the change path of 010, and «no orders» when there are none
- [ ] T462 [US4] Create Case and CaseEvent, and a first list where a case can be read and closed, in `src/Modules/Operations/Operations/Cases/`, with ST-234 for two kinds: forbidden goods (ST-214, FR-008) and a store name to look at (ST-211, after US1). Tests in `tests/Operations.IntegrationTests/FirstCasesTests.cs`: one open case, a kind that is off, closing with no reason. Limits: data-model.md `Case.State`, `Case.Score`, `Case.CloseReason`, `Case.ClosedAt`, `Case.Kind`, `CaseEvent.Kind`
- [ ] T463 [US4] Build the company page, finding, the customer data with a reason, and the notes in `web/projects/admin/src/app/companies/` and `web/projects/admin/src/app/find/`
- [ ] T464 [P] [US4] Build the fee change with its simulation in `web/projects/admin/src/app/fees/`, and the first list of cases in `web/projects/admin/src/app/cases/`

**Checkpoint**: an admin finds an order and says why it was charged in under 1 minute (SC-010).

---

## Phase 7: User Story 5 - Keep the shopper's data and the messages safe (P1) (stage A5)

**Goal**: a shopper is deleted everywhere, and messages go on when the number stops. **Independent test**: quickstart 31 to 35, 73, 74 and 76.

- [ ] T465 [P] [US5] Integration tests in `tests/Operations.IntegrationTests/ErasureTests.cs`: two companies, an order on its way, a stop in the middle, a second run, a shopper whose number is blocked, an old cancelled order beside another order of the same phone (T470), and a search of every table, export, event and log for the name, phone and address (SC-005)
- [ ] T466 [P] [US5] Integration tests in `tests/Messaging.IntegrationTests/StandbyNumberTests.cs`: 20 waiting and one in `sending`, the order of leaving, an answer to the old number, going back, a number at its limit for the day, 5 minutes after ST-181 (SC-006)
- [ ] T467 [US5] Create ErasureRequest, ErasureStep and ErasureProof in `src/Modules/Operations/Operations/Data/Platform/`. Limits: data-model.md `ErasureRequest.PhoneHash`, `ErasureRequest.Phone`, `ErasureStep.State`, `ErasureProof.TokenHash`, `ErasureRequest.DoneAt`, `ErasureRequest.State`
- [ ] T468 [US5] Know the shopper of «امسح بياناتي» in `src/Modules/Messaging/Messaging/WhatsApp/`: the phone, the message it answers, or the link with the button (FR-047), with `/api/store/data-request/{token}`
- [ ] T469 [US5] Run a request in `src/Modules/Operations/Operations/Erasure/` as launch-flows §6, with ST-183 and ST-225, the check after each step, and the message to each merchant
- [ ] T470 [US5] Empty the contact of orders cancelled before confirmation each night in `src/Modules/Ordering/Ordering/Jobs/OldContactJob.cs` with ST-224 (FR-044). It calls the erasers for one order, never for the phone
- [ ] T471 [US5] Create SenderNumber, and stop, switch and go back in `src/Modules/Messaging/Messaging/WhatsApp/Numbers/` as launch-flows §7, with ST-181, ST-182 and ST-240. It takes the place of the stop of 013 T351. Limits: data-model.md `SenderNumber.IsSending`, `SenderNumber.State`, `SenderNumber.StoppedReason`, `SenderNumber.Role`, `SenderNumber.StoppedAt`
- [ ] T472 [P] [US5] Show «بيانات العميل اتمسحت بطلبه» in `web/projects/dashboard/src/app/orders/`, in lists, on the order and in exports
- [ ] T473 [P] [US5] Build the deletion requests and the two numbers in `web/projects/admin/src/app/privacy/` and `web/projects/admin/src/app/whatsapp/`, with the daily limit and how much of it is used
- [ ] T474 [P] [US5] Build the page that proves a request in `web/projects/storefront/src/app/data-request/`

**Checkpoint**: the search finds nothing, and the standby number sends the waiting messages in order.

---

## Phase 8: Checks of release A (stage A6)

- [ ] T475 [P] Browser tests of quickstart 1 to 35 and 68 to 76 in `tests/e2e/launch-a/`, in both languages, on a phone and a computer, with the accessibility check (SC-012)
- [ ] T476 [P] Test in `tests/Configuration.IntegrationTests/LaunchSettingsTests.cs` that each setting loaded in release A works on and off in a test company (SC-011)
- [ ] T477 [P] Measure Caddy's question under load, and the first messages of the standby number, and write the numbers in `specs/014-store-launch/quickstart.md`
- [ ] T478 Security review of the public paths: sign-up, the link of a deletion, documents, the tracking link, and what each answer says about other people. Write what was found in `specs/014-store-launch/checklists/security-a.md`
- [ ] T479 Run the module test kit on Delivery and Operations in `tests/ArchitectureTests/`: on, off, on again, and open work when the store service closes
- [ ] T480 Ask 10 people who never saw the system to open a store, and one support person to find an order (SC-001, SC-010). Write the result in `specs/014-store-launch/quickstart.md`
- [ ] T481 Check every line of [Before the first real merchant](spec.md#before-the-first-real-merchant), and write the state of each one in `specs/open-items.md`. If F-24 is answered yes, write shipping by hand in 001 FR-030 and 009 FR-080

**Checkpoint (release A is ready)**: the first real merchant can start, when the lines above that are not code are done too.

---

# Release B: a complete store

## Phase 9: User Story 6 - Make the store look like the brand (P2) (stage B1)

**Goal**: a store with its own look, pages and domain. **Independent test**: quickstart 36 to 41.

- [ ] T482 [P] [US6] Integration tests in `tests/Storefront.IntegrationTests/LookAndPagesTests.cs`: restore, a failing pair of colours, a phone in a page, a number that follows its setting, a hidden page in a menu, the privacy page
- [ ] T483 [P] [US6] Integration tests in `tests/Tenancy.IntegrationTests/DomainTests.cs`: one record missing, two stores and one domain, records that go away, a certificate near its end
- [ ] T484 [US6] Create Page, PageText and MenuItem in `src/Modules/Storefront/Storefront/Data/`. Limits: data-model.md `Page.Slug`, `Page.State`, `PageText.Side`, `MenuItem.Url`, `MenuItem.TargetId`, `MenuItem.Kind`, `MenuItem.Place`, `Page.Kind`, `PageText.Language`
- [ ] T485 [US6] Build the look editor in `src/Modules/Storefront/Storefront/Looks/`: save, versions, restore, and the preview of another category, with ST-226 and ST-227
- [ ] T486 [US6] Build pages and menus in `src/Modules/Storefront/Storefront/Pages/`, with the first texts of the platform, the marks for numbers, and ST-195
- [ ] T487 [US6] Create DomainClaim, and check domains and certificates, in `src/Modules/Tenancy/Tenancy/Domains/` with ST-055, ST-229 and ST-239. Limits: data-model.md `DomainClaim.Token`, `DomainClaim.State`, `StorefrontHost.CertificateEndsAt`, `DomainClaim.HasToken`, `DomainClaim.Host`, `DomainClaim.PointsToUs`
- [ ] T488 [US6] Open own domains in `deploy/Caddyfile` with the question of `/internal/caddy/may-have-certificate`, which says yes only for an active own domain (N-05)
- [ ] T489 [US6] Build closing and opening a store in `src/Modules/Organization/`, with ST-056, the text and the time to open (FR-055). Limits: data-model.md `Storefront.ReopenAt`, `Storefront.ClosedTextAr`, `Storefront.ClosedTextEn`
- [ ] T490 [US6] Build store design with the preview on two sizes and two languages in `web/projects/dashboard/src/app/design/`
- [ ] T491 [P] [US6] Build pages, menus and domains in `web/projects/dashboard/src/app/pages/` and `web/projects/dashboard/src/app/domains/`
- [ ] T492 [P] [US6] Show the look, the pages, the menus and the closed page in `web/projects/storefront/src/app/`

**Checkpoint**: a store opens on its own domain with its own look.

---

## Phase 10: User Story 7 - Discounts (P2) (stage B2)

**Goal**: a code that is never used more than its number. **Independent test**: quickstart 42 to 45.

- [ ] T493 [P] [US7] Integration tests in `tests/Ordering.IntegrationTests/DiscountTests.cs`: 100 shoppers and 50 uses (SC-007), once for each phone, given back, an edit after the charge, more than the products, the lines add up to the total
- [ ] T494 [US7] Create Discount and DiscountUse in `src/Modules/Storefront/Storefront/Data/`, with the eraser of the hash, and OrderDiscount in `src/Modules/Ordering/Ordering/Data/`. Limits: data-model.md `Discount.Code`, `Discount.Value`, `Discount.UsedCount`, `Discount.EndsAt`, `DiscountUse.PhoneHash`, `DiscountUse.OrderId`, `OrderDiscount.Amount`, `Discount.Kind`, `Discount.MaxUses`, `Discount.StartsAt`, `Discount.State`, `DiscountUse.DiscountId`, `DiscountUse.State`, `OrderDiscount.Kind`
- [ ] T495 [US7] Build `Best`, `Use` and `GiveBack` in `src/Modules/Storefront/Storefront/Discounts/` as launch-flows §8, with ST-052, ST-230 and ST-231, and their stand-in
- [ ] T496 [US7] Use a discount when an order is placed, changed and cancelled in `src/Modules/Ordering/Ordering/Placing/` and `src/Modules/Ordering/Ordering/Changing/`. The lock on the discount is the last one
- [ ] T497 [P] [US7] Build the discounts with their numbers in `web/projects/dashboard/src/app/discounts/`
- [ ] T498 [P] [US7] Build the code in the cart and the checkout in `web/projects/storefront/src/app/cart/`, with the reason when it is not accepted

**Checkpoint**: two shoppers send the last use at once, one gets it, and the other loses nothing that was typed.

---

## Phase 11: User Story 8 - Pay by card (P2) (stage B2)

**Goal**: a paid order is confirmed once, however the notice arrives. **Independent test**: quickstart 46 to 52, and 77. The first real card needs the gateway connection of 003 (US2). Until then it runs on the stand-in.

- [ ] T499 [P] [US8] Integration tests in `tests/Ordering.IntegrationTests/CardPaymentTests.cs`: 500 payments with each notice twice, late and out of order (SC-008), every line of "a payment after the end" with both values of ST-244, another amount, a test order
- [ ] T500 [P] [US8] Build the stand-ins of Kashier and of a merchant's Paymob in `tests/Kits/ModuleTestKit/Outside/`
- [ ] T501 [US8] Create CardPayment and CardPaymentEvent in `src/Modules/Ordering/Ordering/Data/`. Limits: data-model.md `CardPayment.State`, `CardPayment.GatewayPaymentRef`, `CardPayment.ReturnedAmount`, `CardPaymentEvent.GatewayRef`, `CardPayment.Amount`, `CardPayment.ConnectionId`, `CardPayment.OrderId`, `CardPayment.PaidAt`, `CardPaymentEvent.Kind`
- [ ] T502 [US8] Define `IPaymentGateway` (start, ask, health) in the contracts of Ordering, for 003 to fill, and save the notices of `/api/webhooks/payments/{connectionKey}` in the inbox of 013, with `TenantId` and `ConnectionId` on WebhookInbox. Limits: data-model.md `WebhookInbox.Source`, `WebhookInbox.ProviderEventId`
- [ ] T503 [US8] Build the card order in `src/Modules/Ordering/Ordering/Cards/` as launch-flows §9: hold the pieces, ask the gateway, confirm, end, change to cash and late payments, with ST-142, ST-180, ST-044 and ST-244, and rule R-12
- [ ] T504 [US8] Build money returned and disputes in `src/Modules/Ordering/Ordering/Cards/Returned.cs`, with the filters of the orders list (FR-073)
- [ ] T505 [US8] Build paying, coming back, paying again and «خليها دفع عند الاستلام» in `web/projects/storefront/src/app/checkout/`
- [ ] T506 [P] [US8] Show the payment, the money returned, the dispute and «طلب تجريبي» in `web/projects/dashboard/src/app/orders/`

**Checkpoint**: every paid order has one fee, and no unpaid order is confirmed.

---

## Phase 12: User Story 9 - Exchange and return (P2) (stage B2)

**Goal**: a request is followed from the shopper's page to its end. **Independent test**: quickstart 53 to 57.

- [ ] T507 [P] [US9] Integration tests in `tests/Ordering.IntegrationTests/ReturnTests.cs`: after the last day, more pieces than delivered, a new piece that is not there, another price, refused with no reason, no new fee
- [ ] T508 [US9] Create ReturnRequest and ReturnLine in `src/Modules/Ordering/Ordering/Data/`, with the eraser of the note and the photo. Limits: data-model.md `ReturnRequest.State`, `ReturnRequest.RefuseReason`, `ReturnLine.Quantity`, `ReturnLine.GoodQuantity`, `ReturnLine.DamagedQuantity`, `ReturnRequest.Kind`, `ReturnRequest.OrderId`
- [ ] T509 [US9] Build requests in `src/Modules/Ordering/Ordering/Returns/` as launch-flows §10, as a shipment source of its own, with ST-154, ST-186 to ST-189, ST-232 and ST-233
- [ ] T510 [US9] Build the request and its states in `web/projects/storefront/src/app/order/returns/`, with the photo
- [ ] T511 [P] [US9] Build the list, the days left, accept, refuse, receive and finish in `web/projects/dashboard/src/app/returns/`, and the record by hand

**Checkpoint**: an exchange ends with the new piece at the shopper and no new fee.

---

## Phase 13: User Story 10 - Catch misuse and watch the health (P2) (stage B3)

**Goal**: one list of cases with evidence, the real cost of WhatsApp, and a company moved while it sells. **Independent test**: quickstart 58 to 62, and 78.

- [ ] T512 [P] [US10] Integration tests in `tests/Operations.IntegrationTests/CaseTests.cs`: one case of each kind in data-model "Case", a second alert that joins the open one, a kind that is off, and nothing stopped by itself
- [ ] T513 [P] [US10] Integration tests in `tests/Wallet.IntegrationTests/GiftTests.cs`: which grant goes first, ST-184 both ways, a fee that comes back, a grant that ends, over the limit of one person
- [ ] T514 [P] [US10] Integration tests in `tests/Tenancy.IntegrationTests/MoveCompanyTests.cs`: a stop in each step, writes during the whole move, a difference that stops it, 100,000 orders over two databases (SC-009)
- [ ] T515 [US10] Build the other detectors, the score and the actions of a case in `src/Modules/Operations/Operations/Cases/`, with the other kinds of ST-234, ST-012, ST-023 to ST-025, ST-027, ST-179, ST-192, ST-193 and ST-196 (data-model "Case"). The waybill kind shows «لسه مش شغال»
- [ ] T516 [US10] Create MetaCostDay, read Meta's cost each day, and share it over the stores in `src/Modules/Messaging/Messaging/WhatsApp/Cost/` (N-17), with ST-046. Limits: data-model.md `MetaCostDay.Cost`, `MetaCostDay.Category`, `MetaCostDay.Country`, `MetaCostDay.Day`
- [ ] T517 [US10] Create GiftGrant and GiftUse, and give, spend, return and end a gift in `src/Modules/Wallet/Wallet/Gifts/` as launch-flows §12, with ST-184, ST-185 and ST-235. Limits: data-model.md `GiftGrant.Left`, `GiftUse.Amount`, `GiftGrant.Amount`, `GiftGrant.State`, `WalletEntry.Type`
- [ ] T518 [US10] Create StoreMove and StoreMoveTable, and build the move, in `src/Modules/Tenancy/Tenancy/Moving/` as N-19. Limits: data-model.md `StoreMove.ToStoreId`, `StoreMove.State`, `StoreMove.OldCopyDeletedAt`, `StoreMove.SwitchedAt`, `StoreMoveTable.TableName`
- [ ] T519 [US10] Put the limit, the name, the time and the daily summary of ST-194 on every export, in "Files out" of `src/Modules/Workspace/Workspace/` (FR-095). Tests in `tests/Workspace.IntegrationTests/ExportLimitTests.cs`: over the limit, the name and time on the file, one summary a day, and the export of all company data
- [ ] T520 [US10] Add certificates and failed notices with «جرّب تاني» to the health page in `web/projects/admin/src/app/health/` and its endpoints (FR-093)
- [ ] T521 [US10] Build the cases, the cost of WhatsApp and the top-ups taken back (ST-179) in `web/projects/admin/src/app/cases/`, `web/projects/admin/src/app/whatsapp/` and `web/projects/admin/src/app/wallets/`
- [ ] T522 [P] [US10] Build giving a gift and moving a company in `web/projects/admin/src/app/gifts/` and `web/projects/admin/src/app/moves/`, and «رصيد هدية» in `web/projects/dashboard/src/app/wallet/`

**Checkpoint**: a company moves while orders arrive, and the count and the balance are the same.

---

# Release C: more sales

## Phase 14: User Story 11 - Reviews and «نبّهني لما يرجع» (P3) (stage C1)

**Goal**: a review the merchant approved, and one message when a size is back. **Independent test**: quickstart 63 to 65.

- [ ] T523 [P] [US11] Integration tests in `tests/Storefront.IntegrationTests/ReviewAndAlertTests.cs`: one review for each product and order, the average of the shown ones, a phone in the text, one message, the number that is gone after it, the daily limit
- [ ] T524 [US11] Create Review, ProductRating and StockAlert with their erasers in `src/Modules/Storefront/Storefront/Data/`. Limits: data-model.md `Review.Stars`, `Review.State`, `ProductRating.StarsSum`, `StockAlert.Phone`, `StockAlert.State`, `ProductRating.Shown`, `StockAlert.PhoneHash`, `StockAlert.VariantId`
- [ ] T525 [US11] Build reviews in `src/Modules/Storefront/Storefront/Reviews/`, with ST-053 and a message of their own after «اتسلّم» (N-20)
- [ ] T526 [US11] Build stock alerts in `src/Modules/Storefront/Storefront/StockAlerts/` with ST-236, sent after the confirmation messages and as marketing for Meta
- [ ] T527 [P] [US11] Build rating, the reviews of a product, the alert form, and the saved address of ST-237 (FR-102) in `web/projects/storefront/src/app/`
- [ ] T528 [P] [US11] Build the reviews and the count of alerts in `web/projects/dashboard/src/app/reviews/` and `web/projects/dashboard/src/app/catalog/`

**Checkpoint**: one message goes out when the size is back, and no phone is left in the table.

---

## Phase 15: User Story 12 - Many products at once (P3) (stage C2)

**Goal**: 500 products with no typing. **Independent test**: quickstart 66 and 67. Needs the import of 002 (T121).

- [ ] T529 [P] [US12] Integration tests in `tests/Catalog.IntegrationTests/ProductImportTests.cs`: other headings, 39 good and 3 bad, drafts only, a picture link inside our network, a link that redirects there, prices of 30 products
- [ ] T530 [US12] Create ImportMap in `src/Modules/Workspace/Workspace/Import/`, and remember the columns of a file. Limits: data-model.md `ImportMap.HeadingsHash`, `ImportMap.Kind`
- [ ] T531 [US12] Get pictures from links in `src/Platform/Files/PictureFetcher.cs` as N-21, and use it in the product import with ST-172 and ST-127
- [ ] T532 [US12] Build the changes to many products in `src/Modules/Catalog/Catalog/Products/ManyProducts.cs` on the list actions of 002, with the preview of prices (FR-104)
- [ ] T533 [P] [US12] Build the import and the changes to many in `web/projects/dashboard/src/app/catalog/`

**Checkpoint**: a file of 42 rows gives 39 drafts and a file of 3 bad rows.

---

## Phase 16: Checks of releases B and C

- [ ] T534 [P] Browser tests of quickstart 36 to 62, 77 and 78 in `tests/e2e/launch-b/`, and of 63 to 67 in `tests/e2e/launch-c/`, as in release A (SC-012)
- [ ] T535 [P] Add the settings of releases B and C to `tests/Configuration.IntegrationTests/LaunchSettingsTests.cs` (SC-011)
- [ ] T536 [P] Run the privacy search of US5 again in `tests/Operations.IntegrationTests/ErasureTests.cs` with the tables of releases B and C
- [ ] T537 Security review of payments, notices, domains, pages, photos and links in files. Write what was found in `specs/014-store-launch/checklists/security-bc.md`
- [ ] T538 Check that the list of paths not built yet in `tests/ArchitectureTests/ApiContractTests.cs` is empty, and that the module tests hold all 80 cases of `tests/Trials/LaunchSchema/rules.sql`. Then let a person who did not build it run the whole quickstart, and write the result in `specs/014-store-launch/quickstart.md`
- [ ] T539 Update the wording of 008 FR-002 and the tables of 002 and 013 as in research "What earlier designs need", and the README, in `specs/`

---

## Requirement → tasks

| Requirement | Tasks |
|---|---|
| FR-001 to FR-003, FR-005 | T427, T428, T430, T432, T433, T441, T444 |
| FR-004 | T430, T434, T441 |
| FR-006 | T431, T435, T440, T443 |
| FR-007 | T430, T438, T442, T444 |
| FR-008 | T462, T464 |
| FR-010, FR-012, FR-013 | T437, T442 |
| FR-011 | T429, T436 |
| FR-014 | T439 |
| FR-020, FR-021 | T417 to T422, T425 |
| FR-022 | T424, T426 |
| FR-023 | T419, T421, T425 |
| FR-024 | T418, T422, T423 |
| FR-030, FR-031 | T445, T447 to T449, T453, T454 |
| FR-032, FR-033 | T446, T450, T451, T453 |
| FR-040 | T413, T455, T457, T459, T463 |
| FR-041 | T409, T412 |
| FR-042 | T456, T457, T460, T463 |
| FR-043 | T458, T461, T464 |
| FR-044 | T411, T465, T470 |
| FR-045, FR-047 | T411, T465, T467 to T469, T472 to T474 |
| FR-046 | T401, T466, T471, T473 |
| FR-050, FR-051 | T485, T490, T492 |
| FR-052, FR-053 | T482, T484, T486, T491, T492 |
| FR-054 | T483, T487, T488, T491 |
| FR-055 | T489, T492 |
| FR-060 to FR-064 | T493 to T498 |
| FR-070 to FR-072 | T414, T499 to T503, T505, T506 |
| FR-073 | T504, T506 |
| FR-080 to FR-083 | T507 to T511 |
| FR-090 | T512, T515, T521 |
| FR-091 | T516, T521 |
| FR-092 | T513, T517, T521, T522 |
| FR-093 | T520 |
| FR-094 | T408, T410, T514, T518, T522 |
| FR-095 | T519 |
| FR-100, FR-101 | T523 to T528 |
| FR-102 | T527 |
| FR-103, FR-104 | T529 to T533 |
| FR-110, FR-111 | T415, and the rules of the format above |
| FR-112 | T476, T535 |
| FR-113 | T475, T534 |

## Dependencies

```text
013 ─> phases 1, 2 ─> US2 ─> US1 ─┐
                       ├──> US3 ──┼─> checks of A ─> US6, US7, US8, US9, US10 ─> US11, US12 ─> checks of B, C
                       ├──> US4 ──┤
                       └──> US5 ──┘
```

| Story | Needs | Why |
|---|---|---|
| US1, US3, US5 | phase 2 only | they can be built beside each other. US1 is shown fully after US2 |
| US4 | phase 2, and T432 of US1 | the store name to look at comes from sign-up. The rest of US4 can be built beside US1 |
| US3 | the wallet of 013 | the adjustment is a wallet line |
| US6 | US1 | the look, the hosts and the setup |
| US7, US8 | phase 2 | both change how an order is placed, so one after the other |
| US9 | US2 | a request is a source of a shipment |
| US10 | US3, US4 | adjustments for big gifts, and the first list of cases |
| US11 | US2 | a review needs a delivered order |
| US12 | T121 of 002 | the import |

**The screens that are not drawn** ([list](spec.md#screens-to-design)): these tasks wait for their drawing from T402.

| Missing screen | Tasks that wait |
|---|---|
| Sign-up closed, approval, another company, a new version of the terms | T441, T444 |
| Shipping prices to check, what is missing, documents | T442, T444 |
| Sending by hand, and its steps | T425 |
| Problem reports, deletion requests, the two numbers | T454, T473, T474 |
| Card paid late, and a dispute | T506 |
| Exchange and return | T510, T511 |
| Top-ups taken back, gift balance | T521, T522 |

US6 to US12 can also start before the checks of A end. They are drawn after them because release A is what the launch waits for.

## What can run together

| Phase | Together |
|---|---|
| 1 | the first four, then the last one beside the modules |
| 2 | the three test files. Later the manifests beside the stand-ins |
| US2 | both test files. The packing slip beside sending. The shopper's page beside the dashboard |
| US1 | the three test files. The codes, the certificate and the admin page beside sign-up |
| US3, US4, US5 | the three stories, by different people. Inside each one: the tests, then the screens |
| US6 to US10 | US6 beside US7. US9 beside US10 |
| Release C | US11 beside US12 |

## Implementation strategy

1. **First thing to show**: the end of phase 3. A real order goes from a phone to «اتسلّم», for a company that the admin made.
2. **The smallest launch**: phases 1 to 8. Everything in release A is needed before a real merchant.
3. Then release B, one story at a time. Each one can be shown and opened alone, because each has its settings.
4. 005 (accounting) starts after release A, as the plan proposes. The owner has not approved this order yet (F-28).

## Waiting for the owner

| Task | Waits for |
|---|---|
| Sending by hand (built closed) | F-24, to open it |
| The standby number and its portfolio | F-25 |
| An order over the limits that ends by itself | F-26 |
| The messages of a store that is closed for a time (T489) | F-27 |
| The start of the build, and card payment before 005 and 006 | F-28 |
| The terms, the forbidden goods, the time to keep data | L-10, L-04. Sign-up stays closed until the terms are there |
| The certificate for free links | S-02 |
