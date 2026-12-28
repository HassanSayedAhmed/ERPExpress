# Tasks: First build slice (013)

**Input**: [spec.md](spec.md) · [plan.md](plan.md) · [research.md](research.md) · [data-model.md](data-model.md) · [order-flow.md](contracts/order-flow.md) · [slice-api.yaml](contracts/slice-api.yaml) · [quickstart.md](quickstart.md)

**Starts after**: step 8 of the [order of 002 and 010](../002-erp-foundation/tasks.md#the-one-order-for-002-and-010). T301 and T302 are requests to other companies and can start now.

## Format

`- [ ] T### [P] [US#] what, with the file`. [P] = can be done beside others. Numbers go on from 010 (T201–T281).

- The tests of a story are written first, and must fail before the code.
- The limits of a field are in data-model.md. A task names the field and does not repeat the limit.
- A setting is loaded in the task whose code reads it, so no switch does nothing.
- Each story ends with the module test kit, the stand-ins, and the check in Arabic, English and on a phone.

---

## Phase 1: Setup (stage A)

- [ ] T301 [P] Ask Meta for the number, the business check and the templates in both languages, and write the state in `deploy/whatsapp.md`. The confirmation template is neutral (F-16)
- [ ] T302 [P] Open the Paymob test account, and write in `specs/013-first-slice/research.md` P-10 how a payment is asked about and how a bank reversal is reported
- [ ] T303 Create the modules Catalog, Inventory, Customers, Ordering and Storefront with their `Contracts` in `src/Modules/`, and add them after `Wallet` in `src/Platform/Modules/ModuleList.cs` and to `tests/ArchitectureTests/`
- [ ] T304 [P] Choose the picture library (MIT) and add resizing in `src/Platform/Files/Pictures.cs`: widths, a size limit, and no hidden data of the camera
- [ ] T305 [P] Create `web/projects/storefront` with server rendering, the shared texts and both directions, and add it to `start:all` and to the build
- [ ] T306 [P] Add `specs/013-first-slice/contracts/slice-api.yaml` to `tests/ArchitectureTests/ApiContractTests.cs`

## Phase 2: Foundational (stage A)

**Nothing of a story starts before this phase ends.**

### Tests

- [ ] T307 [P] Move the 42 cases of `tests/Trials/SliceSchema/rules.sql` to `tests/Ordering.IntegrationTests/TableRulesTests.cs` and its neighbours, on the tables that come from migrations
- [ ] T308 [P] Unit tests in `tests/Customers.UnitTests/PhoneTests.cs`: one form for every way of writing a phone, another hash in another company, no hash without the key
- [ ] T309 [P] Unit tests in `tests/Ordering.UnitTests/FeeTests.cs`: every band and its ends, 2,000.50, rounding of ST-199, a fee of 0, a schedule that starts tomorrow

### Implementation

- [ ] T310 Create Place, TopUpRoute, WhatsAppRoute and WebhookInbox in `src/Modules/Storefront/Storefront/Data/Platform/`, `src/Modules/Wallet/Wallet/Data/Platform/` and `src/Modules/Messaging/Messaging/Data/Platform/`. Limits: data-model.md `Place.Level`, `Place.State`, `WebhookInbox.ProviderEventId`, `WebhookInbox.Body`
- [ ] T311 [P] Load the 27 governorates and their cities from `src/Modules/Storefront/Storefront/Places/egypt.json`. A person checks the names (P-13)
- [ ] T312 [P] Create the Catalogue tables in `src/Modules/Catalog/Catalog/Data/`. Limits: data-model.md `Category.Slug`, `Product.Slug`, `Product.Status`, `Variant.ChoiceKey`, `Variant.Sku`, `Variant.Barcode`, `Variant.CompareAtPrice`, `VariantChoice.ProductId`
- [ ] T313 [P] Create the Stock tables in `src/Modules/Inventory/Inventory/Data/`. Limits: data-model.md `StockBalance.Reserved`, `StockBalance.Available`, `StockMovement.Quantity`, `StockReservation.State`
- [ ] T314 [P] Create ShippingZone and ShippingZonePlace in `src/Modules/Storefront/Storefront/Data/`. Limits: data-model.md `ShippingZonePlace.PlaceCode`, `ShippingZonePlace.Price`
- [ ] T315 [P] Create Customer and CustomerAddress in `src/Modules/Customers/Customers/Data/`. Limits: data-model.md `Customer.PhoneHash`, `Customer.Type`
- [ ] T316 Create the Orders tables in `src/Modules/Ordering/Ordering/Data/`, with the named rules. Limits: data-model.md `Order.State`, `Order.Number`, `Order.TrackingKey`, `Order.CustomerId`, `Order.FeeBase`, `OrderLine.LineNumber`, `OrderContact.ErasedAt`, `OrderConfirmation.HoldReason`, `OrderConfirmation.NextStep`, `OrderFee.OrderId`
- [ ] T317 [P] Create WhatsAppMessage, WhatsAppReply and MessageDay in `src/Modules/Messaging/Messaging/WhatsApp/Data/`. Limits: data-model.md `WhatsAppMessage.SendKey`, `WhatsAppReply.ProviderMessageId`
- [ ] T318 Add the four columns and the new type to Wallet and WalletEntry, and create TopUp, in `src/Modules/Wallet/Wallet/Data/`. Limits: data-model.md `TopUp.GatewayPaymentRef`, `TopUp.WalletEntryId`, `Wallet.GiftBalance`
- [ ] T319 Build the phone form and hash in `src/Modules/Customers/Customers/PhoneHasher.cs`, and the encrypted field in `src/Platform/Secrets/EncryptedField.cs`, both with keys from `Secrets:KeyFolder` (P-04, P-05)
- [ ] T320 Build the fee in `src/Modules/Ordering/Ordering/Fees/FeeCalculator.cs`, load ST-033, ST-034 and ST-199, and add rule R-09 (P-11)
- [ ] T321 Build the inbox in `src/Platform/Webhooks/`: check the signature, save once, answer, work later, and empty the body (P-08)
- [ ] T322 [P] Build the stand-ins of Meta and Paymob in `tests/Kits/ModuleTestKit/Outside/`, with the page of the quickstart for development only
- [ ] T323 Write the manifests of the five modules in `src/Modules/*/settings.json`: permissions, menu, record kinds, events of order-flow §6, option lists for cancel and stock reasons

**Checkpoint**: the 42 cases pass on tables made by migrations. Two companies cannot see each other's orders.

---

## Phase 3: User Story 1 - Products in the store (P1) (stage B)

**Goal**: a product with sizes is seen on the phone. **Independent test**: quickstart 1 to 3.

- [ ] T324 [P] [US1] Integration tests in `tests/Catalog.IntegrationTests/ProductTests.cs`: combinations, draft and hidden, archive with old orders, slug, both languages
- [ ] T325 [P] [US1] Integration tests in `tests/Inventory.IntegrationTests/StockTests.cs`: a change writes a movement, the queue gets new stock in order, reserved equals the open reservations, 8 callers on 100 pieces
- [ ] T326 [US1] Build products, options and variants in `src/Modules/Catalog/Catalog/Products/`, with the fields of each store category, and ST-198 with `Product.SellWhenOut` (F-18)
- [ ] T327 [P] [US1] Build categories, size guides and pictures in `src/Modules/Catalog/Catalog/`
- [ ] T328 [US1] Build the Inventory service of order-flow §7 in `src/Modules/Inventory/Inventory/StockService.cs`, with ST-164, ST-166 and ST-178, and its stand-in
- [ ] T329 [US1] Build shipping zones and the price of a place in `src/Modules/Storefront/Storefront/Shipping/`, with ST-051
- [ ] T330 [US1] Build the catalogue, stock and zone endpoints of slice-api, with search and the import and export kinds of products
- [ ] T331 [P] [US1] Build the product, category, stock and shipping screens in `web/projects/dashboard/src/app/catalog/` and `.../shipping/`
- [ ] T332 [US1] Build home, category, search, product, and shipping and returns pages in `web/projects/storefront/src/app/`, with the store look, voice and category (ST-049, ST-050, ST-054, ST-057). The trust lines come only from the merchant's own settings (001 FR-006)
- [ ] T333 [US1] Find the store by its host, in Caddy, the storefront server and `src/Hosts/Api/`: our own header, always overwritten, and the certificate question of T-26 (P-14)

**Checkpoint**: a product added on the dashboard opens on a phone.

---

## Phase 4: User Story 2 - Order from the phone (P1) (stage C)

**Goal**: an order arrives, with hidden data. **Independent test**: quickstart 4 to 6.

- [ ] T334 [P] [US2] Integration tests in `tests/Ordering.IntegrationTests/PlaceOrderTests.cs`: prices from the server, repeat of a key, duplicate, changed cart, limits, a closed store, a place that is not served
- [ ] T335 [P] [US2] Privacy tests in `tests/Ordering.IntegrationTests/HiddenDataTests.cs`: the stand-in order tests of 010, again on real orders, in the three modes, with lists, search, export, events, audit and logs (SC-007)
- [ ] T336 [US2] Price a cart in `src/Modules/Storefront/Storefront/Cart/CartPricer.cs`: what changed, what is missing, shipping and total
- [ ] T337 [US2] Place an order in `src/Modules/Ordering/Ordering/Placing/` as order-flow §1, with ST-029, ST-023, ST-024, ST-027 and ST-048 (F-20). The copy of the mode comes from 010
- [ ] T338 [US2] Read orders through the gate in `src/Modules/Ordering/Ordering/Reading/`: list, counts of labels, one order, its steps, export and search kinds
- [ ] T339 [US2] Add rules R-07 (with ST-047) and R-08, and start R-01, in `src/Modules/Ordering/Ordering/Rules/`
- [ ] T340 [US2] Build cart, checkout, the form on the product page (ST-006), the privacy line (010 T241), the notice of a store that will close (ST-141) and the thank-you page in `web/projects/storefront/`, with what was typed kept after an error or a lost connection
- [ ] T341 [P] [US2] Build the order list and the order page in `web/projects/dashboard/src/app/orders/`, with every label of data-model "Order states"
- [ ] T342 [P] [US2] Empty the hashes and old routes each day in `src/Modules/Ordering/Ordering/Jobs/OriginCleanup.cs` and `src/Modules/Messaging/Messaging/WhatsApp/RouteCleanup.cs` (ST-203)

**Checkpoint**: an order from the phone is in the list, and its contact data is nowhere else.

---

## Phase 5: User Story 3 - Confirm or cancel on WhatsApp (P1) (stage D)

**Goal**: an answer confirms the order. **Independent test**: quickstart 7 to 12, and 25.

- [ ] T343 [P] [US3] Integration tests in `tests/Ordering.IntegrationTests/ConfirmTests.cs`: order-flow §2 whole or not at all, the same answer twice, shopper and merchant together, the last piece, a deadlock that runs again
- [ ] T344 [P] [US3] Integration tests in `tests/Ordering.IntegrationTests/TimerTests.cs`: each step of order-flow §4 with a moved clock, a worker that was off, an order held for the balance with no timer, an order over the limits that ends after ST-019 and one released before that, restore at 29 and 31 minutes
- [ ] T345 [P] [US3] Integration tests in `tests/Messaging.IntegrationTests/WhatsAppTests.cs`: notices twice and out of order, read without delivered, delivered after failed, a wrong signature, a break between sending and saving
- [ ] T346 [US3] Build sending in `src/Modules/Messaging/Messaging/WhatsApp/` as order-flow §9, with ST-028, and the answers and states from the inbox
- [ ] T347 [US3] Build the confirmation in `src/Modules/Ordering/Ordering/Confirming/ConfirmOrder.cs` as order-flow §2, used by every way of confirming
- [ ] T348 [US3] Find or make the customer in `src/Modules/Customers/Customers/CustomerService.cs`, with its export and search kinds
- [ ] T349 [US3] Build the timers in `src/Modules/Ordering/Ordering/Confirming/ConfirmationTimers.cs`, with ST-016 to ST-020, ST-200 and ST-201, and the question "which companies have a due step" in `src/Platform/Data/RowSecurity/CrossCompanyReader.cs`
- [ ] T350 [US3] Build holding and releasing in `src/Modules/Ordering/Ordering/Confirming/Holds.cs`, with ST-025, ST-032 and ST-043 (FR-018), and the end of an order over the limits after ST-019 (order-flow §1)
- [ ] T351 [US3] Stop and open the shared number in `web/projects/admin/`, with the reason and an alert to the admins (001 FR-080, without the standby number)
- [ ] T352 [P] [US3] Show the steps, the held reason and the times on the order page of the dashboard

**Checkpoint**: an order is confirmed, cancelled or ended with no person touching it.

---

## Phase 6: User Story 4 - Pay the fee from a wallet (P1) (stage D)

**Goal**: the owner tops up and understands each line. **Independent test**: quickstart 13 to 15 and 22.

- [ ] T353 [P] [US4] Integration tests in `tests/Wallet.IntegrationTests/TopUpTests.cs`: each method and state, the same notice twice, another amount than asked, late payment after the end, reversal under zero
- [ ] T354 [US4] Build top-ups in `src/Modules/Wallet/Wallet/TopUps/` as P-10, with ST-039 to ST-041 and ST-202
- [ ] T355 [US4] Build the reversal, and the count of ST-179 for the review list of the admin
- [ ] T356 [US4] Let the waiting messages go after a top-up, oldest first (`wallet.topped_up`, order-flow §1)
- [ ] T357 [US4] Build the wallet endpoints of slice-api, with the fees on the way from the same calculator (001 FR-023)
- [ ] T358 [P] [US4] Build the wallet screens in `web/projects/dashboard/src/app/wallet/`: balance, states, ledger, top-up with the fee before paying, the low balance notice (ST-042)

**Checkpoint (the slice works)**: product → order → «تأكيد» → reserved → one fee in the ledger. Run quickstart 1 to 15 and show it.

---

## Phase 7: User Story 5 - Reveal, or confirm by hand (P2) (stage E)

**Independent test**: quickstart 16 to 18.

- [ ] T359 [P] [US5] Integration tests in `tests/Ordering.IntegrationTests/RevealTests.cs`: before its time, no balance, no permission, the daily limit, under review, an answer that comes first, the audit line
- [ ] T360 [US5] Build reveal and hand confirmation on `ConfirmOrder` in `src/Modules/Ordering/Ordering/Confirming/`, with ST-021, ST-022 and ST-026, and the new item of ST-032 (F-19)
- [ ] T361 [US5] Build both dialogs in the dashboard, with the exact amount to top up and the way back to the order
- [ ] T362 [US5] Feed the cancel alert ST-012 (010 FR-077) from real orders

**Checkpoint**: an order with no answer is saved by a person, with one fee.

## Phase 8: User Story 6 - Enter an order by hand (P2) (stage E)

**Independent test**: quickstart 19 and 20.

- [ ] T363 [P] [US6] Integration tests in `tests/Ordering.IntegrationTests/ManualOrderTests.cs`: both ways of charging, the debt floor, the draft, the flag of ST-027
- [ ] T364 [US6] Build manual orders and drafts in `src/Modules/Ordering/Ordering/Manual/` as order-flow §3, with ST-044
- [ ] T365 [US6] Build the form in `web/projects/dashboard/src/app/orders/new/`, with the fee and its base before saving

**Checkpoint**: an Instagram order and a store order are in one list.

## Phase 9: User Story 7 - Follow and change the order (P2) (stage E)

**Independent test**: quickstart 21, and the link in the message.

- [ ] T366 [P] [US7] Integration tests in `tests/Ordering.IntegrationTests/ChangeOrderTests.cs`: order-flow §5, two people at once, the fee that stays, the limit of ST-204
- [ ] T367 [US7] Build change and cancel in `src/Modules/Ordering/Ordering/Changing/`, with the reservations of the lines
- [ ] T368 [US7] Build the order page, the search by number and phone, the correction of the number, and sending again, in `web/projects/storefront/` and its endpoints
- [ ] T369 [P] [US7] Build change and cancel in the dashboard, with «الرسوم مش بتتغير بعد التأكيد»

**Checkpoint**: all seven stories work alone and together.

---

## Phase 10: Checks (stage F)

- [ ] T370 [P] Measure SC-003 and SC-004 in `tests/Ordering.IntegrationTests/RaceTests.cs`, and write the time that a wallet row is locked
- [ ] T371 [P] Measure SC-002 on a slow phone profile, and SC-005
- [ ] T372 [P] Browser tests of quickstart 1 to 21 and 25 in `tests/e2e/slice/`, in both languages, on a phone and a computer, with the accessibility check
- [ ] T373 Security review: public endpoints, webhooks, the private link, uploads, limits, and what each answer says about other people
- [ ] T374 Run the module test kit on the five modules: on, off, on again, locked, and open work when the store service closes
- [ ] T375 Run the whole quickstart by a person who did not build it, and write the result in it
- [ ] T376 Update the screens list, [open-items.md](../open-items.md) and the README with what was learned

---

## Dependencies

```text
002 and 010, steps 1–8 ─> phases 1, 2 ─> US1 ─> US2 ─> US3 ─> US4 ─> US5
                                                         │              
                                                         ├─> US6        ─> checks
                                                         └─> US7
```

- US3 and US4 give one result together. US3 can be tested before US4 with a balance added by the wallet service.
- US5, US6 and US7 need US3, and not each other. US5 and US6 need the wallet page of US4 only for «اشحن».

| Phase | Together |
|---|---|
| 1 and 2 | T301, T302, T304, T305 and T306; then T312 to T315 and T317 |
| US1 | T327 beside T328; T331 beside T332 |
| US2 | T341 and T342 beside T340 |
| US3 | the three test files; T352 beside T351 |

**First thing to show**: the end of phase 6.

## Not in these tasks

The list is in [spec.md, "Out of this slice"](spec.md#out-of-this-slice). Three of them must come before the first real merchant: moving to the standby number (001 FR-080), «امسح بياناتي» (001 FR-081), and how long data is kept (L-04).

Also moved here from 002, now that WhatsApp sending exists: the owner's invitation and the password code on WhatsApp. They are one small task each, after T346, and are planned with the notifications of 003.
