# Feature Specification: First build slice (a shopper orders, the order is confirmed, the fee leaves the wallet)

**Feature Branch**: `013-first-slice`
**Created**: 2026-12-28
**Status**: Draft
**Input**: Owner, 2026-12-28: "Start the first slice." The scope is the owner's decision of 2026-12-22 (Y-12) in [001 "First build slice"](../001-design-baseline/spec.md#first-build-slice).
**Constitution**: v2.2.0, Principles I to X, XI, XII, XVI

**In short**: the smallest part of the product that works from end to end. A shopper opens a store, orders with cash on delivery, and answers one WhatsApp message. The order becomes confirmed, stock is reserved, and one fee leaves the merchant's wallet.

**This file adds no business rule.** The rules stay in their own specs, and each requirement here names its source. If this file and the source disagree, the source is right, and this file is corrected. The four choices the owner accepted as settings on 2026-12-28 (F-17 to F-20) are the only new thing.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Put products in the store (Priority: P1)

The merchant adds a category and a product with sizes and colours, gives each one a price and a quantity, sets the shipping price of each governorate, and sees the product in the store on the phone.

**Why this priority**: Nothing can be ordered before there is a product, a quantity and a shipping price.

**Independent Test**: Add «قميص كتان» with 2 colours and 3 sizes, set the quantity of each to 5, publish it, and open its page in Arabic and in English.

**Acceptance Scenarios**:

1. **Given** a new product with the options «اللون» and «المقاس», **When** the merchant saves it, **Then** there is one line for each combination, with its own price, quantity, weight and SKU.
2. **Given** a product in «مسودة», **When** a shopper opens its link, **Then** it is not found. After «ظاهر», it opens.
3. **Given** a product that was ordered before, **When** the merchant deletes it, **Then** it goes to the archive, and the old orders keep its name and price.
4. **Given** the merchant changes a quantity by hand from 5 to 8, **When** it is saved, **Then** the history shows +3 with the reason, the person and the time.
5. **Given** the company does not follow quantities (ST-178 off), **When** the product page opens, **Then** no quantity is asked or shown, and the product can always be ordered.
6. **Given** a governorate that no shipping zone covers, **When** the merchant opens the shipping page, **Then** it is listed as not served, and a shopper there is told before writing an address.

---

### User Story 2 - Order from the phone (Priority: P1)

A shopper from the Instagram link picks a size, writes a name, a phone and an address on one page, and sends the order with no account.

**Why this priority**: It is the start of every order, and most of the sales are made on this page.

**Independent Test**: Order 2 pieces with cash on delivery to الجيزة. The total shows products + shipping before sending, and the order appears in the merchant's list as «مستني التأكيد» with hidden contact data.

**Acceptance Scenarios**:

1. **Given** a cart of 749 ج.م and shipping of 50 ج.م to الجيزة, **When** the shopper picks the governorate, **Then** the total becomes 799 ج.م before «اطلب دلوقتي».
2. **Given** the phone's connection stops while sending, **When** the shopper sends again, **Then** there is one order, not two.
3. **Given** the same phone already has a waiting order with the same items, **When** it orders again, **Then** the shopper is asked first, and a second order is made only if they want it.
4. **Given** the price changed or the last piece was sold while the page was open, **When** the shopper sends, **Then** the page says exactly what changed and asks before going on.
5. **Given** the 4th order from one phone in an hour, **When** it is sent, **Then** it is saved as «محتاج مراجعة», with no message and no fee, and the merchant can release it or cancel it.
6. **Given** the store page is in English, **When** the shopper changes the language, **Then** the same page opens in Arabic, right to left, with the cart as it was.
7. **Given** the company's data mode is «مخفي», **When** the merchant opens the new order, **Then** the governorate and the city are shown, and the name, phone, district and street are hidden everywhere, also in exports and search.

---

### User Story 3 - Confirm or cancel on WhatsApp (Priority: P1)

The shopper gets one message with the order and two buttons. «تأكيد» confirms the order, «إلغاء» cancels it. If nothing comes back, the order reminds, waits, and ends by itself.

**Why this priority**: The fee is only for a confirmed order (Principle I), so this is the moment the business earns.

**Independent Test**: With a test phone, confirm one order, cancel one, and leave one. Move the clock. Check the state, the stock and the wallet of each.

**Acceptance Scenarios**:

1. **Given** a delivered message, **When** the shopper presses «تأكيد», **Then** the order is «مؤكد», the stock is reserved, the contact data opens for the permitted team, and one fee of the right band leaves the wallet, all together.
2. **Given** the shopper presses «تأكيد» twice, or WhatsApp sends the same answer twice, **When** the second one arrives, **Then** nothing changes and no second fee is taken.
3. **Given** a delivered message with no answer, **When** 2 hours pass, **Then** one reminder is sent. After 6 hours the order is «من غير رد» and can be revealed. After 3 days it is cancelled with no fee.
4. **Given** the shopper cancelled 20 minutes ago, **When** they press «رجّع الطلب», **Then** the order waits again and its timers go on from the first delivery. After 30 minutes the answer has a link to order again.
5. **Given** the message did not arrive in 30 minutes, or the number is not on WhatsApp, **When** the merchant opens the order, **Then** it says «الرسالة ما وصلتش» and can be revealed at once at the normal fee. The shopper is asked on the order page to fix the number.
6. **Given** two shoppers confirm the last piece at the same moment, **When** both answers arrive, **Then** both orders are confirmed, one has the piece, and the other says «مفيش مخزون كفاية» and waits for the merchant's decision.
7. **Given** the shared WhatsApp number is down or the store passed its daily budget, **When** a new order arrives, **Then** the order is saved, its message waits in «في الانتظار», no timer runs, and the merchant sees why in plain words.
8. **Given** an order that is «محتاج مراجعة» and nobody released or cancelled it, **When** 3 days pass from the order, **Then** it is cancelled by itself, with no message and no fee.

---

### User Story 4 - Pay the fee from a wallet (Priority: P1)

The owner tops up the wallet by card, mobile wallet or a Fawry code, and can explain every pound that left it.

**Why this priority**: Without a balance the confirmations stop. Without a clear ledger the merchant does not trust the fee.

**Independent Test**: Top up 500 ج.م, confirm 3 orders of three bands, and compare the ledger with the orders line by line.

**Acceptance Scenarios**:

1. **Given** a top-up of 500 ج.م by card, **When** the owner reviews it, **Then** the page shows «رسوم الدفع», «هيتضاف لمحفظتك 500 ج.م» and the total before paying, and the balance changes only after the payment is confirmed.
2. **Given** a balance under −50 ج.م, **When** new orders arrive, **Then** they are received and their messages wait. After a paid top-up they go out in the order they came, within 1 minute.
3. **Given** the payment company sends the same result twice, **When** the second one arrives, **Then** the balance does not change.
4. **Given** a Fawry code that was not paid in its time, **When** the time ends, **Then** the ledger shows «انتهى» and nothing is added.
5. **Given** 4 waiting orders of 5, 5, 15 and 30, **When** the wallet opens, **Then** it shows «مستني تأكيد: 4 طلبات ≈ 55 ج.م».
6. **Given** the bank takes back a top-up of 500 ج.م, **When** the notice arrives, **Then** there is a new line of −500 linked to the first one, also if the balance goes under zero.

---

### User Story 5 - Reveal, or confirm by hand (Priority: P2)

The shopper did not answer. A permitted person opens the contact data for the normal fee, or, when the phone is already visible to this company, calls and presses «أكّد الطلب».

**Why this priority**: It saves orders that would be lost, but the store works without it.

**Independent Test**: Reveal an order after 6 hours, and confirm another by hand in a company in «ظاهر». Each one has one fee, one audit line and the right label.

**Acceptance Scenarios**:

1. **Given** an order in «من غير رد», **When** a permitted person presses «كشف», **Then** the dialog shows the fee, its base and the balance after it. After the agreement the data opens and the order is «مؤكد · بالكشف».
2. **Given** a balance of −40 and a fee of 15, **When** the person presses «كشف», **Then** the data stays hidden, and the page shows the exact amount to top up and comes back to the order after it.
3. **Given** a company in «ظاهر» or a phone that is open in «جزئي», **When** the team opens a waiting order, **Then** «أكّد الطلب» is there in place of «كشف», with the same fee and the same balance rule.
4. **Given** the shopper answers while the dialog is open, **When** the person agrees, **Then** the page says the order was just confirmed, and there is one fee only.
5. **Given** a company in «قيد المراجعة», **When** a person opens a waiting order, **Then** the reveal and the hand confirmation are closed with the reason, unless the admin opened them in ST-032.

---

### User Story 6 - Enter an order by hand (Priority: P2)

The merchant takes an order from an Instagram chat and types it.

**Why this priority**: Most small merchants sell in chats beside the store, and one list for both is a reason to use the system.

**Independent Test**: Enter one order without WhatsApp and one with «ابعت تأكيد واتساب». The first is charged when saved, the second when confirmed.

**Acceptance Scenarios**:

1. **Given** products of 749 ج.م, **When** the form is filled, **Then** it shows «رسوم الطلب 15 ج.م · الشريحة محسوبة على 749 ج.م» before saving.
2. **Given** «ابعت تأكيد واتساب» is not ticked, **When** the order is saved, **Then** it is «مؤكد», charged and reserved at once, and the typed data stays visible.
3. **Given** the wallet is at −500 ج.م, **When** the merchant saves a new manual order, **Then** it is refused with «لازم تشحن المحفظة علشان تسجّل طلبات يدوي», and what was typed is kept as a draft.
4. **Given** a store order was cancelled before confirmation 3 days ago, **When** the same phone is entered by hand, **Then** both orders carry «اتلغى واتدخّل تاني», with no phone digits.

---

### User Story 7 - Follow and change the order (Priority: P2)

The shopper follows the order from a private link. The team corrects or cancels it before it ships.

**Why this priority**: It answers «طلبي فين؟» without a call, but the order can be made and confirmed without it.

**Independent Test**: Open the order from the link in the message, and from the order number with the phone. Change a quantity after confirmation. The total changes and the fee does not.

**Acceptance Scenarios**:

1. **Given** the link in the message, **When** the shopper opens it, **Then** the state and the items are shown. The order number alone never opens an order.
2. **Given** a waiting order with a wrong number, **When** the shopper corrects it on the order page, **Then** a new message goes to the new number, within the allowed number of sends.
3. **Given** a confirmed order that is not shipped, **When** the merchant changes the quantity from 1 to 3, **Then** the total and the reserved stock change, and the form says «الرسوم مش بتتغير بعد التأكيد».
4. **Given** a confirmed order, **When** a permitted person cancels it with a reason, **Then** the stock is free at once and the fee is kept.

---

### Edge Cases

- **The fee band changed between the order and the confirmation**: the fee in force at the moment of the charge is used, and the order keeps a copy of it.
- **A base between two bands**, such as 2,000.50 ج.م: the higher band starts right after the lower one ends (F-17). The admin can choose to round first.
- **The fee of a contract is zero**: the order still gets a wallet line of 0, so the count of confirmed orders is right.
- **The wallet cannot be reached at the moment of «تأكيد»**: the answer is kept and tried again. The order is not half confirmed.
- **The merchant closes the WhatsApp confirmation (ST-016) while the phone is hidden**: the change is refused with the reason, because orders could never be confirmed (R-01).
- **The company changes its data mode**: orders already made keep the mode they had.
- **The clock moves for summer time**: timers count real hours. A day of the budget is a day of the company.
- **A message is held for a long time**: no timer runs, except for an order over the limits. That one ends by itself after ST-019 from the order. The shopper can still cancel from the order page, and the merchant can cancel from the list.
- **The answer comes after the order was cancelled by the timer**: no fee, and the reply has a link to order again.
- **The shopper resends the message while the reminder is due**: only one of them goes out.
- **The number of a held order is corrected**: the limits of the new number are checked too. If the order is held for them, ST-019 counts from the correction.
- **A product is archived while it waits in a cart**: the line is marked, and the rest can still be ordered.
- **The store service is closed for a company**: new orders stop. Waiting orders are finished first (Principle XVI).

## Requirements *(mandatory)*

### Functional Requirements

**Products and stock**

- **FR-001**: The system MUST keep products with their variants, prices, SKU, barcode, weight, images, texts in two languages, category and extra fields of the company (007 FR-001, 001 FR-003). A used product is archived, never deleted.
- **FR-002**: Stock MUST be kept as on hand, reserved and available in one warehouse, and every change MUST have a line that is never edited (007 FR-003). A company with ST-178 off has no quantities.
- **FR-003**: The merchant MUST be able to set the shipping price and the delivery days of each zone, with a different price for one governorate, and MUST see what is not served. Free shipping is set in one place (001 FR-006, FR-043).
- **FR-004**: «ممكن يتطلب لما يخلص» MUST be a choice of each product, off by default. The admin MUST be able to close it for a market or a company (F-18, ST-198).

**Store and checkout**

- **FR-005**: The store MUST have a home, category, product, cart, checkout, order page and the shipping and returns page, in Arabic and English, shaped by the store's category and voice (001 FR-002, FR-003, FR-006 to FR-008).
- **FR-006**: A shopper MUST be able to order with cash on delivery on one page, with no account and with the full total before sending (001 FR-001). The limit of 6 counts required fields only, and the admin can change it (F-20, ST-048).
- **FR-007**: Checkout MUST catch a repeated order (001 FR-005), a repeated send, a changed price and a missing quantity, and MUST keep what the shopper typed.
- **FR-008**: Checkout MUST apply the limits for each phone, connection and device (001 FR-066), and the privacy line of the company's data mode (010 FR-076).
- **FR-009**: Cash on delivery MUST NOT be closed while it is the store's only way to pay (001 FR-040).

**The order**

- **FR-010**: There MUST be one order state, from the table of 008 FR-002, for every channel. This slice moves orders up to «مؤكد» and «ملغي». The later states exist and are not used yet.
- **FR-011**: The order MUST keep its own copy of names, prices, shipping, days, data mode, language and settings time, so a later change never touches it.
- **FR-012**: Before the charge moment, the hidden fields of the company's mode MUST be hidden from everyone but the shopper, in every screen, list, search, export, event and log (001 FR-013, 010 FR-070 to FR-075).
- **FR-013**: The customer record MUST be made or found only when the order is confirmed. A phone that is still hidden is never linked to a known customer.
- **FR-014**: The team MUST be able to cancel with a reason, and to change items or address before shipping. The fee does not change after it is charged (001 A1).
- **FR-015**: An order cancelled before confirmation and entered again with the same phone MUST be flagged (001 FR-064).
- **FR-016**: A shopper MUST be able to follow the order with a private link, or with its number and phone together, with a limit on wrong tries (ST-204).

**Confirmation**

- **FR-017**: Every cash order MUST get one WhatsApp message from the platform's number, in the language of the checkout (001 FR-010), with its reminder, waiting, automatic end, restore and correction of the number (001 FR-011, FR-015, FR-016).
- **FR-018**: A message MUST wait, with a reason that the merchant can read, when the balance is under the grace limit, the store is under review, the daily budget is used, the order needs a review, or the number is down (001 FR-021, FR-053, FR-066, FR-067, FR-080). It goes out by itself when the reason ends. An order that needs a review and is not opened ends by itself after ST-019, counted from the order, with no fee.
- **FR-019**: Reveal and hand confirmation MUST follow 001 FR-014, FR-070 and 010 FR-072, FR-073, with the same permission, the same fee and an audit line. Under review stops them by default, and the admin chooses in ST-032 (F-19).

**Fee and wallet**

- **FR-020**: The fee MUST be taken once for each order, at the charge moment, in the same step as the confirmation (Principle I, 001 FR-012). A base between two bands follows F-17 and ST-199.
- **FR-021**: The wallet MUST accept top-ups by card, mobile wallet and Fawry code, with their states, and MUST show the payment fee before paying (001 FR-020, FR-071). A payment the bank takes back is its own line (001 FR-079).
- **FR-022**: The ledger MUST show what 001 FR-022 asks for, and the fees on the way (001 FR-023).
- **FR-023**: Manual orders MUST follow 001 FR-060 and FR-063, and the debt floor MUST follow 001 FR-069.
- **FR-024**: Every wallet line, stock line and order step MUST be saved as an event with the data that accounting needs later (001 "First build slice", Principle XII).

**For every part**

- **FR-025**: Every number, rule and text above MUST be a setting with a level and an owner (Principle XVI). New ones are ST-198 to ST-204 in the [catalogue](../010-configuration-engine/settings-catalog.md).
- **FR-026**: The records MUST have the fields that 003 to 009, 011 and 012 need, so a later feature adds to them and does not rebuild them. A field that nothing fills yet is listed as such in the data model.

### Key Entities

- **Category, product, option, variant, image**: what is sold. Each variant has its own price, SKU and quantity.
- **Stock place, balance, movement, reservation**: how many there are, why the number changed, and who is waiting for a piece.
- **Shipping zone**: a price, the days, and the governorates it covers.
- **Order, order line**: what was agreed, copied at the moment of the order.
- **Order contact**: who and where. It is kept apart from the order, so it can be hidden, and removed while the order stays.
- **Confirmation**: where the WhatsApp question stands, why it waits, and what happens next and when.
- **Order fee**: the one charge of the order, with its band, base, moment and wallet line.
- **Customer, address**: a person or a business that has a confirmed order.
- **WhatsApp message, answer**: what was sent, whether it arrived, and what came back.
- **Top-up**: a payment into the wallet and its state.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A shopper who knows what they want orders in under 60 seconds from the product page, on a phone.
- **SC-002**: The store page is ready to use within 2.5 seconds on a normal 4G phone, for 75% of visits.
- **SC-003**: In a test with 1,000 orders answered at the same time and every answer sent twice, each confirmed order has exactly one fee, and the balance equals the sum of the lines.
- **SC-004**: In a test where 300 shoppers confirm 100 pieces at once, 100 pieces are reserved, never 101.
- **SC-005**: The message leaves within 10 seconds of the order in 95% of cases, when nothing holds it.
- **SC-006**: After a paid top-up, the first waiting message goes out within 1 minute, and the order of sending is kept.
- **SC-007**: A search of the lists, exports, logs, events and audit finds no name, phone, district or street of an order that waits, in «مخفي».
- **SC-008**: Every number in this file can be changed by the admin in the test company with no new release.
- **SC-009**: A person who did not see the system before adds a product and gets it into the store in under 5 minutes.
- **SC-010**: The scenarios pass in Arabic and in English, on a phone and on a computer, with an accessibility check of level AA.

## Out of this slice

| What | Comes with |
|---|---|
| Coupons, own domain, reviews, back-in-stock alerts | [014](../014-store-launch/spec.md) |
| Ad pixels | 003 US6 |
| Card payment by the shopper | 014 (the order side, 001 A2) and 003 (the connection) |
| Shipping, tracking of the parcel, returns, exchanges, money back | 014 (001 FR-030, FR-076, FR-084), with 003 and 009 for the carriers |
| Report a problem, blocked numbers, delete my data, moving to the standby number | 014 release A (001 FR-032, FR-073, FR-080, FR-081), before the first real merchant |
| Alerts of misuse and the cost of WhatsApp for each order | 014 (001 FR-068, FR-086) |
| Gift balance: giving and ending it | 014 (001 FR-082). The wallet already keeps it apart |
| Purchasing, transfers, counts, batches, cost | 007 |
| Quantity tiers, price lists, agents, B2B, marketplaces | 008 and 003 |
| Entries in the books, tax lines, invoices | 005 and 006. They read the saved events |

The slice is a build step, not a launch.

## Assumptions

- Steps 1 to 8 of the [002 and 010 order table](../002-erp-foundation/tasks.md#the-one-order-for-002-and-010) are built before the slice starts.
- Egypt only: EGP, +20, 27 governorates. The records allow another market.
- F-16 is still open. Until it is answered, the confirmation message is neutral, as the constitution says. Other texts follow the store's voice.
- F-15 is still open. The privacy line uses the text of 010 FR-076, and the admin can change it.
- All products of a company show in all its storefronts. No spec says otherwise, and it is asked in [open items](../open-items.md) (F-22).
- L-04 (how long customer data is kept) is needed before the first real merchant, not before the build.
