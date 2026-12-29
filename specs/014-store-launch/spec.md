# Feature Specification: Store launch (sign-up, merchant tools and platform admin)

**Feature Branch**: `014-store-launch`
**Created**: 2026-12-28
**Status**: Draft
**Input**: Owner: "Write the spec", answering the review of 2026-12-28 ([analysis §18](../analysis-cross-feature.md), V-01 and V-02). The question was about the rest of 001 after the first slice, and a merchant who signs up alone.
**Constitution**: v2.2.0, Principles I to X and XVI

**In short**: the first slice (013) can take an order, confirm it and charge the fee. This feature adds what a real merchant and the platform need around it: opening a store alone, sending the order and closing it, solving problems, running the platform, and the store tools that are drawn and have no plan.

**How to read it with 001**: the rules of [001](../001-design-baseline/spec.md) stay as they are. This file does not repeat them. It says who does what, fills the parts that 001 left out, and gives every remaining requirement of 001 a place ([the table](#where-each-remaining-rule-of-001-goes)). If the two files differ, 001 is right, except where this file says that it proposes a change (FR-020).

---

## The three releases

The feature is big, so it ships in three parts. Each part works alone.

| Release | Stories | When |
|---|---|---|
| **A. First real merchant** | US1 to US5 (P1) | After 013, and before any real merchant |
| **B. A complete store** | US6 to US10 (P2) | After A |
| **C. More sales** | US11 and US12 (P3) | After A, in any order |

**Place in the build order**: 013, then release A, then 005, as the constitution says (v2.2.0). B and C run beside the ERP features.

### Before the first real merchant

Release A alone is not enough. These must be true too:

| What | Where |
|---|---|
| A way to send the parcel: the first carrier, or shipping by hand | 003 US1, or FR-020 (F-24) |
| The real prices are in the admin screens | F-12 |
| The text of the terms, and the list of forbidden goods | L-10 |
| What happens to the balance when a merchant leaves | L-01 |
| The documents asked from a merchant, or the decision to ask for none | L-03 |
| How long customer data is kept | L-04 |
| The days and cost of an exchange or a return | L-13 |
| The platform's WhatsApp number, and a standby number in its own Meta portfolio. Meta has verified both businesses | FR-046, F-25 |
| The server, and one tested restore of a backup | S-02, 002 T144 |

---

## User Scenarios & Testing *(mandatory)*

Actors: **merchant** (the owner of the company), **team member**, **shopper**, **platform admin** with one of the roles owner, finance, support or monitoring.

### User Story 1 - Open a store alone (Priority: P1)

Someone who sells on Instagram opens the site on a phone, signs up with a WhatsApp code, answers eight short steps, and has a store with a link to send.

**Why this priority**: Today only the admin can create a company (002 US1). Without this, every new merchant costs the platform a person's time.

**Independent Test**: With a new phone number, sign up, finish the eight steps, close the browser at step 5 and come back. Publish. Another phone opens the link and orders.

**Acceptance Scenarios**:

1. **Given** sign-up is open in Egypt, **When** a person types name, phone, email and password, agrees to the terms, and types the right code, **Then** a company, one store in «لسه بيجهّز» and a wallet are created, and step 1 opens.
2. **Given** the code did not arrive on WhatsApp, **When** the person presses «ما وصلش؟», **Then** the code can go by the next open way (FR-003), and the old code stops working.
3. **Given** the merchant closed the page at step 5, **When** they sign in again from another device, **Then** the home shows «كمّل تجهيز متجرك · وقفت عند الخطوة 5 من 8» and everything typed is there.
4. **Given** the link `lamsa` belongs to another store, **When** the merchant types it, **Then** the page says «محجوز لمتجر تاني» and offers three free ones.
5. **Given** the merchant skips the top-up, **When** the store is published, **Then** it works, and the confirmations go out until the grace limit (001 FR-021).
6. **Given** a store that is not published, **When** a shopper opens its link, **Then** the page says «المتجر ده لسه بيتجهّز», with no store name and no products.
7. **Given** the merchant presses «انشر المتجر», **When** something needed is missing, **Then** the page lists what is missing, with a link to each one, and nothing is published.
8. **Given** the admin set sign-up to «بموافقة الأدمن», **When** the merchant finishes, **Then** the store waits with «مستني موافقة المنصة», and the admin approves or refuses with a reason that the merchant reads.
9. **Given** sign-up is closed in a market, **When** a person opens the sign-up page, **Then** it says so and offers to leave a phone number for later. No account is made.

---

### User Story 2 - Send the order and close it (Priority: P1)

The merchant opens a confirmed order, sends it, and later marks it delivered or returned. The shopper sees each step on the order page.

**Why this priority**: 013 stops at «مؤكد». A merchant who cannot send the order from here goes back to a notebook.

**Independent Test**: Confirm three orders. Send all three. Mark one delivered, one partly delivered and one returned. Check the order page of the shopper, the stock and the wallet for each.

**Acceptance Scenarios**:

1. **Given** a confirmed order and shipping by hand is open, **When** the merchant presses «اتشحن» and picks a carrier name and an optional waybill number and link, **Then** the order is «اتشحن», the shopper gets the message, and the order page shows the link.
2. **Given** an order that waits for confirmation, **When** anyone opens it, **Then** there is no way to send it (001 FR-030).
3. **Given** a sent order of two pieces, **When** the shopper kept one, **Then** the merchant records «اتسلّم جزئيًا» with the quantities, and the total to collect changes. The fee does not.
4. **Given** a returned parcel, **When** the merchant receives it, **Then** each piece is either back in stock or marked «فيه عيب», the cost of the return is saved, and the order says «رسوم الطلب 15 ج.م مش بترجع».
5. **Given** 10 orders are selected and 2 have an address that is not complete, **When** the merchant sends them together, **Then** 8 are sent and 2 are listed with the reason and «عدّل العنوان».
6. **Given** a carrier from 003 is connected, **When** the merchant sends an order, **Then** the carrier moves the steps by itself, on the same screens.

---

### User Story 3 - Report a problem, and block a number (Priority: P1)

A merchant was charged twice, or got a fake order. They report it from the order and get an answer. A shopper who refuses every parcel can be blocked.

**Why this priority**: The fee is taken by itself. A merchant who cannot object to a wrong one stops trusting the wallet.

**Independent Test**: Report a double charge. One admin asks for an adjustment, and the same admin cannot approve it. Another approves. The wallet has one new line, linked to the order and the report.

**Acceptance Scenarios**:

1. **Given** a charged order, **When** the merchant opens «بلّغ عن مشكلة» and picks a reason, **Then** the report is «تحت المراجعة» with the time of the answer, and a second report on the same order is not possible while it is open.
2. **Given** support finds that the mistake is from the platform, **When** they ask for an adjustment, **Then** it waits for a second person in finance (001 FR-051), and the merchant sees nothing yet.
3. **Given** the adjustment is approved, **When** the merchant opens the order, **Then** it says «اترجعت كتسوية +15 ج.م» with the date, and the wallet has the same line.
4. **Given** a report about a parcel refused at the door, **When** support refuses it, **Then** the merchant reads the reason, and the fee stays (Principle I).
5. **Given** a customer whose phone the merchant can see, **When** they press «احظر الرقم ده» with a reason, **Then** the next order from that phone says «طلب من رقم انت حاظره · مش هيتبعتله تأكيد», with no digits, no message and no fee.
6. **Given** an order from a blocked number, **When** the merchant unblocks the number, **Then** the confirmation message goes out, if the order is still open.

---

### User Story 4 - Run the platform (Priority: P1)

The platform team sees every company, answers a merchant who calls, changes the fee with a date, and leaves a reason for everything.

**Why this priority**: The first real merchant will need help in the first week. Doing it in the database is slow, and leaves no trace (Principle VIII).

**Independent Test**: As support, find an order by its number, open the customer data with a reason, and wait until it closes. As finance, change one fee band from a future date and read the simulation. Every step is in the audit log.

**Acceptance Scenarios**:

1. **Given** any action that affects a merchant, **When** the admin starts it, **Then** the same dialog opens: the reason (required), what changes for the merchant and the shopper, if the merchant is told and the text, and «العملية دي بتتسجّل باسمك».
2. **Given** a confirmed order, **When** support asks to see the customer data with a reason, **Then** they see that order only, for 30 minutes (ST-013), and then it closes by itself.
3. **Given** an order that waits for confirmation in a company in «مخفي», **When** any admin opens it, **Then** the button is closed and the page says why.
4. **Given** the fee of 500 to 2,000 goes from 15 to 18, **When** the admin saves it for 1 January, **Then** they first see the old and new bands, the number of merchants, the last 30 days worked out with both, and the message to the merchants. Orders before that date keep the old fee.
5. **Given** a company goes to «قيد المراجعة», **When** the admin confirms, **Then** the messages stop as ST-032 says, the store stays open, and the merchant gets the reason.
6. **Given** a support person without the finance permission, **When** they open the wallets, **Then** they can read and ask for an adjustment, and cannot approve one.

---

### User Story 5 - Keep the shopper's data and the messages safe (Priority: P1)

A shopper asks for their data to be deleted. The platform's WhatsApp number stops, and orders go on.

**Why this priority**: Both are promises to people who never signed a contract with us. 001 FR-080 and FR-081 must be there before the first real merchant.

**Independent Test**: Send «امسح بياناتي» from a phone with orders in two stores. After the deletion, search every list, export and message log for the name, the phone and the address. Then stop the main number and see the waiting messages leave from the standby one, in order.

**Acceptance Scenarios**:

1. **Given** a shopper with a delivered order and one on its way, **When** they send «امسح بياناتي», **Then** they get an answer with the last date, the admin sees a request with no phone digits, and the order on its way is finished first.
2. **Given** the request is done, **When** a merchant opens the old order, **Then** they see the products and the amounts, and «بيانات العميل اتمسحت بطلبه» in the place of the name.
3. **Given** the number is stopped by Meta, **When** 30 minutes pass (ST-181), **Then** the waiting messages go out from the standby number, oldest first, and each timer starts from its own delivery.
4. **Given** an order cancelled before confirmation, **When** its time ends (FR-044), **Then** its name, phone and address are deleted, and the counts in the reports do not change.

---

### User Story 6 - Make the store look like the brand (Priority: P2)

The merchant changes the colours, writes the «من إحنا» page, orders the menus, connects their own domain, and closes the store for a holiday.

**Why this priority**: The generated store is enough to sell on the first day. This is what makes the merchant stay.

**Independent Test**: Generate new colours and undo. Publish a new page and put it in the menu. Connect a domain. Close the store until Sunday, and see it open by itself.

**Acceptance Scenarios**:

1. **Given** changes that are not saved, **When** the merchant leaves the page, **Then** they are asked first, and shoppers see nothing until «احفظ».
2. **Given** a button colour with white text at 1.6 to 1, **When** the merchant picks it, **Then** the page shows the problem and the nearest colour that passes, and the failing pair cannot be saved (Principle X).
3. **Given** new colours were generated, **When** the merchant presses «تراجع», **Then** the ones before come back exactly.
4. **Given** the domain `lamsa.com`, **When** the merchant adds the two records and they are found, **Then** the certificate is issued by itself, the domain becomes «آمن», and the free link goes to it.
5. **Given** a page with a phone number in its text, **When** the merchant saves it, **Then** it is refused with a clear message and the place of the number (ST-195). The support number has its own field.
6. **Given** the merchant closes the store until Sunday 9:00, **When** a shopper opens it, **Then** they see the closed page with the date. The orders that wait go on as before, and the store opens on Sunday by itself.

---

### User Story 7 - Discounts (Priority: P2)

The merchant makes the code SAIF15, and sees how many times it was used.

**Why this priority**: A code is the most common offer in this market, and the cart already has a place for it.

**Independent Test**: Use a code of 10% on 749 ج.م. The shopper pays 724 ج.م with shipping of 50. The fee is worked out on 674.

**Acceptance Scenarios**:

1. **Given** EID10 is 10%, **When** a shopper applies it to 749 ج.م, **Then** the cart shows «خصم (EID10) − 75 ج.م», and the checkout shows the same total.
2. **Given** LAMSA100 needs 1,000 ج.م, **When** the cart is 749 ج.م, **Then** it says «الكود ده لطلب من 1,000 ج.م. فاضلك 251 ج.م».
3. **Given** a code with one use left, **When** two shoppers send their orders at the same moment, **Then** one gets the discount. The other sees the new total and decides, and nothing they typed is lost.
4. **Given** a code is once for each phone, **When** the same phone uses it again, **Then** the shopper is told before the order is sent, and the merchant learns nothing about the phone.
5. **Given** an order with a code is cancelled before confirmation, **When** the next shopper uses the code, **Then** that use is free again.

---

### User Story 8 - Pay by card (Priority: P2)

The shopper pays in the merchant's own Paymob or Kashier account, and the order is confirmed with no WhatsApp question.

**Why this priority**: Most orders are cash on delivery. Card orders are fewer, but they are not refused at the door.

**Independent Test**: In the gateway's test mode: pay one order, fail one, leave one, and refund part of one. Check the label, the fee and the stock of each.

**Acceptance Scenarios**:

1. **Given** the payment succeeds, **When** the gateway tells us, **Then** the order is «مدفوع بالكارت» and confirmed, and the fee is charged once, also if the gateway tells us twice.
2. **Given** the shopper came back without paying, **When** the page opens, **Then** they can continue the payment or press «خليها دفع عند الاستلام». After 30 minutes (ST-142) the order ends with no fee.
3. **Given** the payment succeeds after the order ended, **When** the notice arrives, **Then** the order opens again if the pieces are there. If not, the merchant sees «اتدفع بعد ما الطلب اتلغى» and is asked to return the money from the gateway.
4. **Given** the merchant returned part of the money in the gateway, **When** the gateway tells us, **Then** the order shows «جزء من الفلوس رجع للعميل» with the amount and the date (001 FR-076).
5. **Given** the connection to the gateway breaks, **When** a shopper is at checkout, **Then** the card is not offered, cash on delivery stays, and the merchant is told.

---

### User Story 9 - Exchange and return (Priority: P2)

The shopper asks for another size from the order page. The merchant accepts, and both follow it to the end.

**Why this priority**: The store promises 14 days on every page. Until this ships, the promise is kept in WhatsApp chats.

**Independent Test**: Ask for an exchange and a return on two delivered orders. Accept one and refuse one. Follow the accepted one until the money or the new piece arrives.

**Acceptance Scenarios**:

1. **Given** an order delivered 5 days ago, **When** the shopper opens «اطلب استبدال أو ترجيع», **Then** they pick the pieces and a reason, may add a photo, and see who pays the shipping before sending (ST-189).
2. **Given** the 14 days ended, **When** the shopper opens the order, **Then** the button is not there, and the page says when the time ended.
3. **Given** the merchant refuses, **When** they send it, **Then** a reason is needed, and the shopper reads it.
4. **Given** an accepted return, **When** the piece arrives, **Then** the merchant records its condition and how the money went back (ST-188), and the order shows it. The order fee stays.
5. **Given** the company closed the online request (ST-186), **When** a shopper calls, **Then** the merchant records the request by hand, and it is the same record.

---

### User Story 10 - Catch misuse and watch the health (Priority: P2)

The admin opens one list of cases with evidence, sees what WhatsApp costs, and knows about a full database before the merchants do.

**Why this priority**: With a few merchants the team can watch by eye. With hundreds it cannot.

**Independent Test**: With test data, make one case of each kind. Warn one company, put one under review, and close one with no action. Move a test company to its own database while orders arrive.

**Acceptance Scenarios**:

1. **Given** a company revealed many orders and then cancelled them, **When** it passes ST-193, **Then** a case opens with the numbers beside similar companies. Nothing stops by itself, and no customer data shows.
2. **Given** a new company whose owner has the same phone as a company under review, **When** it signs up, **Then** a case opens (ST-192), and the sign-up goes on.
3. **Given** WhatsApp costs a store more than 25% of its average fee for 7 days (ST-046), **When** the admin opens the page, **Then** the store is listed with both numbers.
4. **Given** the bank took back two top-ups of one company (ST-179), **When** the admin opens the review list, **Then** the company is there with both lines.
5. **Given** a gift of 50 ج.م, **When** the merchant opens the wallet, **Then** it is on its own line «رصيد هدية», with its end date if it has one, and it is spent first (ST-184).
6. **Given** a big company moves to its own database, **When** the move fails in the middle, **Then** it goes back to where it was, and no order is lost or doubled.

---

### User Story 11 - Reviews and «نبّهني لما يرجع» (Priority: P3)

**Why this priority**: Both bring more orders from the same visitors, and a store sells without them.

**Independent Test**: Rate a delivered product from the link. It shows only after the merchant approves it. Ask for an alert on a size that ended, add stock, and get one message.

**Acceptance Scenarios**:

1. **Given** a delivered order, **When** the shopper opens the link in the message, **Then** they rate each product once, with no account.
2. **Given** a new review, **When** the merchant did not approve it, **Then** no shopper sees it. When it shows, it has the first name and the city only.
3. **Given** a size that ended, **When** the shopper leaves a phone number and agrees to one message, **Then** they get one message when it is back, and the number is deleted.
4. **Given** 4 people wait for a size, **When** the merchant opens the product, **Then** they see «تنبيهات لما يرجع: 4», and no names or numbers.

---

### User Story 12 - Many products at once (Priority: P3)

**Why this priority**: A merchant with 20 products types them. One with 500 will not.

**Independent Test**: Import a file of 42 rows with 3 bad ones. 39 become drafts, and the 3 can be downloaded with the reason of each.

**Acceptance Scenarios**:

1. **Given** a file with other column names, **When** it is uploaded, **Then** the merchant says what each column means, and the choice is kept for the next file.
2. **Given** 39 good rows and 3 bad ones, **When** the merchant continues, **Then** 39 are added as drafts, and nothing shows in the store before they publish.
3. **Given** 30 products are selected, **When** the merchant changes the price by 10%, **Then** they see the old and new prices first. Orders already made do not change.

---

### Edge Cases

**Sign-up and store**
- **The phone already has an account**: the person learns it only after typing the right code. Then they sign in to it. Before the code, the page never says if a number is known.
- **Two people take the same link at the same moment**: one gets it, and the other is asked to choose again.
- **A name that copies a known brand or the platform**: the link words in FR-006 are refused. A store name is not refused by itself. It goes to the review list.
- **A person who works in another store signs up**: they have an account already, so they sign in and open their own company (FR-005).
- **The merchant changes the country after step 3**: allowed until the first top-up or the first order, if sign-up is open in the new country. The wallet is still empty, so it takes the new currency. The merchant agrees to the terms of the new country and sees its shipping prices. After that, the currency cannot change (002).
- **No brand description and no logo**: the store is still complete, with a ready look for its category and the name as text.
- **The shipping prices were never opened**: the store starts with the prices of the market. The merchant must see them before publishing (FR-012), so a shopper never pays a price that the merchant did not know.
- **The example products in the preview**: they are never in the published store.

**Orders and problems**
- **A shipment is marked delivered by mistake**: it can be corrected with a reason, and both lines stay. An order that was sent never goes back to a step before «اتشحن» (008 FR-002).
- **An order from a blocked number that nobody opens**: it ends by itself after ST-019, counted from the order, because no message was sent. No order may stay forever (Principle IV). An order over the limits (013) ends in the same way.
- **A blocked shopper orders with another phone**: it is a normal order.
- **The customer of a delivered order asks for deletion while a return is open**: the return is finished first.
- **A report on an order with a gift balance fee**: the money goes back to the gift line, not the paid one.

**Domains and pages**
- **The merchant stops paying for the domain**: the store stays open on the free link, and the merchant is told.
- **A domain that another store removed**: it can be added again only after a new check of its records.
- **The merchant hides the privacy page**: not possible. Its text can change, except the part about who sees the data, which follows the company's mode (010 FR-076).

**Money**
- **The discount is bigger than the products**: the products become 0, never less. The shipping is still paid. The fee is the one for the first band.
- **A code ends while the shopper is at checkout**: the new total is shown and needs a new press on «الطلب الآن».
- **An order with a code changes after confirmation**: a percentage is worked out again on the new products. A fixed amount stays, up to the value of the products. The minimum is not checked again, and the fee does not change (001 A1).
- **The bank takes back a card payment (dispute)**: the order gets a label and the fee stays. The merchant can send proof with a report (001 FR-085).

## Requirements *(mandatory)*

### Functional Requirements

**Signing up (Release A)**

- **FR-001**: The admin MUST choose, for each market, how a company is opened: «مفتوح» (anyone), «بموافقة الأدمن», or «مقفول» (the admin creates it, 002 US1). It is «مقفول» until the admin opens it, and it cannot be opened before the terms of that market are published (L-10).
- **FR-002**: Sign-up MUST ask for the name, phone, email, password and agreement to the terms, and nothing else. A new company starts on the contract profile that the admin chose for sign-ups. If none is chosen, it is the default of the market (ST-138).
- **FR-003**: The phone MUST be proved with a code before a company is created. The admin sets the ways and their order: WhatsApp, SMS and email. The code follows the sign-in rules (002 FR-008). The number of codes for one phone and for one connection in a day has a limit. A sign-up that was not proved is deleted after a time (24 hours by default, ST-238).
- **FR-004**: The agreement MUST be saved with the version of the text, the time and the person. When the admin publishes a new version, each owner is asked at the next sign-in, from the date the admin sets. The store does not stop.
- **FR-005**: One person MUST be able to sign up for a limited number of companies (1 by default, ST-209). It counts the companies they own, not the ones where they are team members. A person who has an account signs in and opens the company from there, with no new code. The admin can set another number for one person, with a reason. A second brand of the same company is a second store (002 FR-005).
- **FR-006**: The link of a store MUST be 3 to 30 small English letters, digits and dashes, and unique. The admin keeps a list of words that are not allowed. After a change, the old link goes to the new one for a time (90 days by default), and nobody else can take it.
- **FR-007**: The admin MAY ask for documents from a merchant (L-03): the list, and when: before publishing, before the first top-up, or after a number of orders. None is asked by default. While a document is missing or refused: publishing is refused if it is asked before publishing, the first top-up is refused if it is asked before the top-up, and after a number of orders ST-243 says what happens (only a reminder by default). It never closes a store. The admin accepts or refuses each one with a reason. Only the platform roles with this permission see them.
- **FR-008**: The admin MUST keep a list of forbidden goods for each market (L-10). A product with one of its words is saved, goes to the review list, and stops nothing by itself.

**The eight steps (Release A)**

- **FR-010**: The setup MUST have the steps of 001 US6, one question on a page, on a phone first. Each step saves by itself. The merchant can go back, leave, and continue from any device.
- **FR-011**: From the category, description, style and logo, the system MUST make a complete look: colours, fonts and the order of the home page. The merchant can ask for another one. The result always passes the contrast rule (Principle X). A company created by the admin gets the same steps.
- **FR-012**: Publishing MUST need: a name, a link, one way to pay, a shipping price for at least one zone that the merchant has seen, the agreement to the terms, and one product. The admin can add the documents of FR-007 and can remove the need for a product. New stores start with the shipping prices of the market.
- **FR-013**: After publishing, the home MUST show what is left: the wallet, the shipping, more products, the domain. Each line disappears when it is done, and the merchant can hide the list.
- **FR-014**: A store that was not finished MUST get a reminder (one after 1 day by default). After 90 days with no sign-in (default) the merchant is told, and 14 days later its link is free again. What was typed is kept.

**Sending and closing the order (Release A)**

- **FR-020**: **Proposed change to 001 FR-030 and 009 FR-080.** The admin MAY open «الشحن بإيدك» for a market or a company: the merchant sends the parcel outside the system and records its steps here. It is closed by default (F-24). When it is closed, orders are sent only by a connected carrier or by «مندوبينا», as 001 and 009 say.
- **FR-021**: Every way of sending MUST use the same steps, labels and screens (001 FR-031, 008 FR-002): sent, delivered, partly delivered with quantities, not delivered with a reason, and returned. A step recorded by hand carries the name of the person.
- **FR-022**: The shopper MUST see each step on the order page and get the messages «اتشحن», «اتسلّم» and «رجع», in the language of the order. The merchant can turn off each of the three.
- **FR-023**: When a parcel returns, the merchant MUST record its cost and the condition of each piece. Good pieces go back to stock, and the others do not (001 FR-033). What the shopper pays follows ST-054.
- **FR-024**: Printing a packing slip and sending many orders together MUST be possible, with a result for each order.

**Problems and blocked numbers (Release A)**

- **FR-030**: A merchant MUST be able to report a problem on an order (001 FR-032), with a reason from the admin's list (ST-031), for a time after the charge (30 days by default). The page shows the time of the answer (2 working days by default) and the result.
- **FR-031**: Support MUST see the report beside the messages and the fee of the order, with no hidden customer data. The end is a refusal with a reason, or an adjustment. An adjustment follows ST-045.
- **FR-032**: Blocking MUST follow 001 FR-073. The list shows the order, the date, the reason and who blocked. A manual order for a blocked number shows a warning before saving, and is allowed.
- **FR-033**: The admin's own block of a phone for all companies («احظر الرقم على المنصة») MUST stay closed until L-05 is answered.

**The platform team (Release A)**

- **FR-040**: The admin MUST have a list of companies with search and filters by status, category, balance and database, and a page for each one with its numbers beside similar companies (5 or more, ST-242), its wallet, its history and internal notes. It adds to the pages of 002 (T062, T067) and does not replace them.
- **FR-041**: Every action that affects a merchant MUST use one dialog with the parts of 001 FR-050. An action without a reason cannot be sent. The merchant's message shows in the text that will be sent.
- **FR-042**: The admin MUST be able to find an order by company and number, and a top-up by its reference, and see the steps, the messages, the fee and its base. Customer data follows 001 FR-052. Each view is in the audit log, with its reason.
- **FR-043**: Changing the fee MUST follow 001 FR-056 and the change path of 010 (FR-050 to FR-054). The simulation uses the real orders of the last 30 days. If there are none, it says so and shows no number. The platform roles (owner, finance, support, monitoring) are ready roles that the owner can edit, and a second sign-in step is always needed for them.

**Shopper data and the number (Release A)**

- **FR-044**: The name, phone and address of an order cancelled before confirmation MUST be deleted after a time that the admin sets for each market (90 days by default, L-04). The order, its products and its amounts stay.
- **FR-045**: Deleting data on request MUST follow 001 FR-081. The admin sees the requests with the days left and presses to run each one, or lets it run by itself (setting, by hand by default). Deleting reaches the orders, the customer, the waiting alerts, the name on reviews, the reports and the message log. Files that a merchant downloaded before are outside the system, and the merchant is told to delete the customer from them, with the order number only.
- **FR-046**: The standby number MUST follow 001 FR-080, with ST-181 and ST-182. The admin page shows which number sends now, how many messages wait, and the oldest one. A shopper who answers the old number still gets the right result. A number stops by itself when Meta says so, after many failures in a row that are our fault, or when it reaches its limit for the day (ST-240).
- **FR-047**: When Meta does not send the phone with «امسح بياناتي», the shopper MUST be known from the message they answer. If there is none, they get a link to prove it with the order number and the phone (F-23).

**The look, the pages and the domain (Release B)**

- **FR-050**: The merchant MUST be able to change the logo, colours, fonts, the sections of the home page (order, show, hide, text and picture), the category, the voice and the fields of the address, with a live preview on a phone and a computer, in both languages. Nothing shows to shoppers before «احفظ».
- **FR-051**: Saved looks MUST be kept (the last 10 by default), and any of them can come back. Changing the category shows first what changes in the product pages, and deletes nothing that was typed.
- **FR-052**: The merchant MUST be able to write pages in Arabic and English, with text and pictures, as a draft or published. The platform gives a first text for «من إحنا», shipping and returns, privacy, terms, contact and questions. The numbers inside them (days, prices, who pays) come from the settings, so a page never says something else (001 FR-006).
- **FR-053**: The top and bottom menus MUST be ordered by the merchant, from categories, pages and ready pages. A link to something hidden disappears by itself. A link to another site is allowed only for the sites on the admin's list (ST-228).
- **FR-054**: Domains MUST follow 001 FR-044, with a number of domains for each store (3 by default). The page says which record is missing and the most probable cause. The times of the checks are in ST-239. The merchant is told when a domain works, when it stops, and when its certificate is not renewed.
- **FR-055**: Closing the store MUST follow 001 FR-042 and ST-056, with an optional text and an optional time to open again. New orders stop at once. Orders already made go on, with their messages and timers. This is Principle VI (constitution v2.2.0).

**Discounts (Release B)**

- **FR-060**: A discount MUST have: a code, or nothing for one that applies by itself; a percentage or a fixed amount; a minimum; a start and an end; a total number of uses; and once for each phone. All but the value are optional. Free shipping is not a discount here. It stays in its one place (001 FR-043).
- **FR-061**: The minimum and the percentage MUST be worked out on the products, without shipping. A percentage is rounded to the nearest pound by default. The fee base is the products after the discount (Principle I).
- **FR-062**: One order MUST have one discount by default. If a code and an automatic discount are both possible, the shopper gets the bigger one, and the page says which. The admin can allow both together.
- **FR-063**: A use MUST be counted when the order is sent, and given back when the order ends before confirmation. The number of uses is never passed, also when many shoppers use it at once.
- **FR-064**: The merchant MUST see for each discount the uses, the confirmed orders, and the total given. A used discount is stopped, never deleted.

**Card payment (Release B)**

- **FR-070**: The merchant connects their own gateway in 003 (FR-002, FR-003). Here, the order side MUST follow the rules of 001 (A2, 001 FR-040 and 001 FR-069), with ST-142 and ST-180: waiting for payment, paid, failed, ended, and changed to cash on delivery.
- **FR-071**: While the shopper pays, the pieces MUST be held for them until ST-142 ends. An order is never confirmed from the page the shopper comes back to. Only the notice or an answer from the gateway confirms it. If a payment arrives after the order ended and its code has no use left, ST-244 decides (the order stays cancelled by default, and the merchant returns the money).
- **FR-072**: Test mode MUST be clear on every test order, with no fee, and test orders are not in the reports.
- **FR-073**: Money returned (001 FR-076) and disputes (001 FR-085) MUST show on the order and in a filter of the orders list.

**Exchange and return (Release B)**

- **FR-080**: The request MUST follow 001 FR-084. Its states are: new, accepted, refused, the piece is on its way, received, and finished. Each one shows to the shopper on the order page.
- **FR-081**: The merchant MUST see new requests in one list with the days left, and is reminded of a request with no answer (after 2 days by default). The reasons are a list that the company can edit.
- **FR-082**: An exchange MUST hold the new piece when it is accepted. If it is not there, the merchant chooses another piece with the shopper, or changes the request to a return. If the price is different, ST-154 applies.
- **FR-083**: The shipment of the request is made by 009 or 003, or by hand (FR-020). The new piece has no new order fee, because it is the same order.

**Misuse, cost and health (Release B)**

- **FR-090**: The alerts of 001 FR-086, FR-064 and FR-066 to FR-068, and 010 FR-077, MUST open cases in one list, with a kind, the evidence, a score, the person in charge and the history. The ends are: a warning to the merchant, «قيد المراجعة», or closing with no action. Each needs a reason. The admin can turn off each kind and edit its limits.
- **FR-091**: The admin MUST see the cost of WhatsApp for each confirmed order, for the platform and for each store (001 FR-068), from the real prices that Meta charges.
- **FR-092**: The review list of returned top-ups MUST follow 001 FR-079, and the gift balance MUST follow 001 FR-082: the admin gives it to one company or to a group, with a reason and a limit for each person. Above the limit it needs a second approval.
- **FR-093**: The health page of 002 (T142) MUST also show the certificates of the domains and the notices that failed, with «جرّب تاني» (001 FR-054).
- **FR-094**: Moving a company to another database MUST follow 001 FR-055. Before starting, the admin sees the size, the free space and the time it may take. The end is all or nothing.
- **FR-095**: The limit on taking data out (001 FR-086, ST-194) MUST work on every export that exists when this feature ships: the row limit, the name and time on the file, and the daily summary to the owner. Reports (004) and later exports use the same rule. The waybill alert (ST-196) opens a case as soon as a carrier connection (003) can report its waybills. Until then the admin sees it as «لسه مش شغال».

**Reviews, alerts and files (Release C)**

- **FR-100**: Reviews MUST follow 001 FR-078. The merchant can show or hide a review, and can never change its text or its stars. The average is worked out from the shown reviews, and the number beside it is their number.
- **FR-101**: «نبّهني لما يرجع» MUST need the shopper's agreement to one message. The number is hidden from the merchant, is used once, and is deleted after the message or after a time (90 days by default). These messages go after the confirmation messages, up to a number for each store in a day (100 by default). The rest go the next day.
- **FR-102**: On the same device, checkout MUST offer the last name and address again. They are kept on the device only, and «بيانات حد تاني؟» deletes them.
- **FR-103**: Importing products MUST use the import of 002 FR-034, with drafts, pictures from links, and a file of the bad rows. The limit is ST-172.
- **FR-104**: On many products at once, the merchant MUST be able to publish, hide, archive, change the category, and change the price by an amount or a percentage, and sees the effect first.

**For everything**

- **FR-110**: Every new event here MUST be in the one notification matrix (002 FR-025, ST-122). No feature sends a merchant message by another way.
- **FR-111**: The seven permissions of 001 FR-041 MUST be checked on every new screen. New ones are: set up the store, change the look and pages, manage domains, close the store, send orders, correct a shipment step, report a problem, block a number, record a card dispute, manage discounts, accept exchange and return, and approve reviews. The terms and the documents are for the owner of the company only.
- **FR-112**: Every number, list, text and rule above MUST be a setting (Principle XVI), with the settings below as a start. A company that has a feature closed sees no trace of it, and its data stays (010 FR-011, FR-012).
- **FR-113**: Every list and page MUST have its empty, loading, error and offline states, in Arabic and English (Principle X).

## Settings this feature adds

They are ST-205 to ST-244 in the [catalogue](../010-configuration-engine/settings-catalog.md). Settings that exist already are named in the text above and are not repeated.

| ID | Setting | Default | Levels | Who may change it |
|---|---|---|---|---|
| ST-205 | فتح حساب جديد: مفتوح، بموافقة الأدمن، مقفول | مقفول | market | الأدمن بس |
| ST-206 | ملف التعاقد للي بيفتح حسابه بنفسه | الافتراضي بتاع السوق (ST-138) | market | الأدمن بس |
| ST-207 | طرق إرسال كود التسجيل وترتيبها | واتساب، ثم SMS، ثم إيميل. الطريقة اللي مش جاهزة بتتخطى | platform → market | الأدمن بس |
| ST-208 | حد أكواد التسجيل في اليوم: للرقم، للـ IP | 5، 20 | platform → market | الأدمن بس |
| ST-209 | كام شركة الشخص يفتحها بنفسه | 1 | market | الأدمن بس |
| ST-210 | نص الشروط، ونسخته، وتاريخ بدايته | فاضي لحد L-10 | market | الأدمن بس |
| ST-211 | كلمات ممنوعة في رابط المتجر | قايمة مبدئية | platform → market | الأدمن بس |
| ST-212 | الرابط القديم بيحوّل على الجديد لمدة | 90 days | platform | الأدمن بس |
| ST-213 | المستندات المطلوبة من التاجر، وإمتى | مفيش (L-03) | market → profile | الأدمن بس |
| ST-214 | البضاعة الممنوعة | قايمة مبدئية (L-10) | market | الأدمن بس |
| ST-215 | المطلوب قبل النشر | منتج واحد على الأقل | market → profile | الأدمن بس |
| ST-216 | أسعار الشحن المبدئية للمتجر الجديد | قالب السوق | market | الأدمن بس |
| ST-217 | تذكير المتجر اللي ما كملش، وإمتى رابطه يتفك | مرة بعد يوم، 90 + 14 days | market | الأدمن بس |
| ST-218 | الشحن بإيدك | off (F-24) | market → company | الأدمن بس |
| ST-219 | شركات الشحن في الشحن بإيدك: الاسم، وموقع التتبع بتاعها | قايمة السوق | market → company | الأسماء: الأدمن والحساب. موقع التتبع: الأدمن بس |
| ST-220 | رسايل العميل: اتشحن، اتسلّم، رجع | on | market → company | الأدمن والحساب |
| ST-221 | مدة البلاغ عن مشكلة، ومدة الرد | 30 days، يومين شغل | market | الأدمن بس |
| ST-222 | أسباب حظر الرقم | رفض الشحنة على الباب، طلبات وهمية، غير كده | market → company | الأدمن والحساب |
| ST-223 | حظر رقم على المنصة كلها | off (L-05) | platform | الأدمن بس |
| ST-224 | مدة حفظ بيانات الطلب الملغي قبل التأكيد | 90 days (L-04) | market | الأدمن بس |
| ST-225 | تنفيذ طلب مسح البيانات: الأدمن، لوحده | الأدمن | platform → market | الأدمن بس |
| ST-226 | تصميم المتجر: الأجزاء اللي التاجر يقدر يغيّرها | كلها | profile → company | الأدمن بس |
| ST-227 | عدد التصميمات المحفوظة | 10 | platform | الأدمن بس |
| ST-228 | مواقع مسموح التاجر يحط لينك ليها | مفيش | market → company | الأدمن بس |
| ST-229 | عدد الدومينات لكل متجر | 3 | profile → company | الأدمن بس |
| ST-230 | أكتر من خصم على نفس الطلب | off | market → company | الأدمن بس |
| ST-231 | تقريب خصم النسبة | أقرب جنيه | market → company | الأدمن والحساب |
| ST-232 | أسباب الاستبدال والترجيع | قايمة مبدئية، فيها «العميل غيّر رأيه» | market → company | الأدمن والحساب |
| ST-233 | تذكير بطلب استبدال ما اتردش عليه | 2 days | market → company | الأدمن والحساب |
| ST-234 | أنواع حالات المراقبة وحدودها | كلها شغالة | platform → market | الأدمن بس |
| ST-235 | أقصى هدية يديها شخص واحد من غير موافقة تانية | 100 ج.م (sample) | market | الأدمن بس |
| ST-236 | «نبّهني لما يرجع»، ومدة حفظ الرقم، وحد الرسايل في اليوم | on, 90 days, 100 | market → company | الأدمن بس |
| ST-237 | بيانات آخر طلب على نفس الجهاز | on | market → company | الأدمن بس |
| ST-238 | مهلة إكمال التسجيل قبل ما يتمسح | 24 hours | platform → market | الأدمن بس |
| ST-239 | فحص الدومين: ندوّر على السجلات قد إيه، والدومين يقف بعد ما تختفي بقد إيه | 7 days، 3 days | platform | الأدمن بس |
| ST-240 | رقم واتساب يقف لوحده: بعد كام رسالة فشلت ورا بعض بسببنا، ولما يوصل حد اليوم | 20، on | platform | الأدمن بس |
| ST-241 | أقصى انتظار لحفظ أي حاجة وقت نقل الشركة | 30 seconds | platform | الأدمن بس |
| ST-242 | أقل عدد شركات علشان نقارن بيها | 5 | platform → market | الأدمن بس |
| ST-243 | المستندات اللي ميعادها بعد عدد طلبات واتأخرت: تنبيه بس، شحن المحفظة يقف | تنبيه بس | market → profile | الأدمن بس |
| ST-244 | كارت اتدفع متأخر وكود الخصم خلص: الطلب يفضل ملغي، يتأكد بالخصم | الطلب يفضل ملغي | market → company | الأدمن بس |

### Key Entities

- **Sign-up**: the person, the proved phone, the market, the version of the terms, the last step, and the approval if needed. It becomes a company with one store.
- **Terms version** and **acceptance**: the text for a market and language, its start date, and who agreed and when.
- **Merchant document**: the kind, the file, the state, the reviewer and the reason.
- **Store look**: colours, fonts, sections and the logo, with earlier versions. One is live.
- **Page** and **menu item**: the text in two languages, draft or published, the last change, and the order.
- **Domain**: the name, the records and their state, the certificate, the main one or not.
- **Shipment recorded by hand**: the carrier's name, the waybill, the link, the steps with their person, and the cost of the return. It is the same shipment record that 009 completes.
- **Problem report**: the order, the reason, the text, the state, the answer, and its adjustment.
- **Blocked number**: a mark that cannot be read back as a number, the order it came from, the reason, who and when.
- **Data deletion request**: the last date, the state, the orders still open, and when it was done. No name and no digits.
- **Discount** and **discount use**: the rules, and one line for each order that used it.
- **Card payment**: the order, the gateway, the reference, the state, the amount returned and the dispute.
- **Exchange or return request**: the pieces, the reason, the photo, the state, who pays, and how the money went back.
- **Case**: the kind, the company, the evidence, the score, the actions and the end.
- **Gift balance**: the amount, the reason, who gave it, the end date, and what is left.
- **Review** and **stock alert**: as in FR-100 and FR-101.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 8 of 10 people who never saw the system open a store and publish it with one product in under 10 minutes, on a phone, with no help (001 SC-006).
- **SC-002**: A merchant who stops at any of the eight steps finds everything typed, on another device, in 100% of tries.
- **SC-003**: In a test where 200 people sign up at once and 20 ask for the same link, one gets the link, and no company is made twice or in part.
- **SC-004**: While ST-045 is on (the default), every adjustment has two different people, a reason and a line in the wallet. A search finds 0 without.
- **SC-005**: After a deletion request is done, a search of the lists, exports, reports, messages and logs finds 0 results for the name, the phone and the address.
- **SC-006**: When the main number stops, the first waiting message leaves from the standby number within 5 minutes of the time in ST-181, and no order gets two confirmation messages.
- **SC-007**: With 100 shoppers using a code that has 50 uses, exactly 50 orders have the discount.
- **SC-008**: In a test of 500 card payments with each notice sent twice, some late and some out of order, every paid order has one fee, and no unpaid order is confirmed.
- **SC-009**: While a company of 100,000 orders moves to another database, shoppers can still order, and the number of orders and the balance are the same before and after.
- **SC-010**: An admin finds an order from its number and says why it was charged in under 1 minute.
- **SC-011**: Every setting in the table above can be changed by the admin in a test company, on and off, with no new release.
- **SC-012**: The scenarios of releases A, B and C pass in Arabic and English, on a phone and a computer, with an accessibility check of level AA. The admin screens are checked on a computer only (001 Assumptions).

## Where each remaining rule of 001 goes

| Rule of 001 | Here | What is built somewhere else |
|---|---|---|
| FR-004 coupons | FR-060 to FR-064 | |
| FR-030 only charged orders are sent | FR-020, FR-021 | carriers: 003. «مندوبينا»: 009 |
| FR-031 the later labels | FR-021, FR-073 | the order table: 013 and 008 |
| FR-032 report a problem | FR-030, FR-031 | |
| FR-033 return cost and restock | FR-023 | |
| FR-040 one way to pay is needed | FR-070 | cash only: 013 FR-009. The connection: 003 |
| FR-041 team permissions | FR-111 | roles: 002. The daily limit: 013 T360 |
| FR-042 close the store | FR-055 | |
| FR-044 domains | FR-054 | |
| FR-050 the admin dialog | FR-041 | the change path: 010 |
| FR-051 second approver | FR-031, FR-092 | |
| FR-052 admin sees customer data | FR-042 | hiding: 010 |
| FR-053 under review | FR-041 | the status: 002 T059 |
| FR-054 system health | FR-093 | 002 T142 |
| FR-055 move a company | FR-094 | |
| FR-056 fee change | FR-043 | the calculation: 013 T320 |
| FR-061, FR-062 leaving, tax, documents | FR-007 for the documents only | waits for L-01, L-02 and L-03 |
| FR-064, FR-066, FR-067 flags and limits | FR-090 (the case list) | the rules: 013 |
| FR-068 cost of WhatsApp | FR-091 | |
| FR-072 monthly services | | 002 T129 to T133 |
| FR-073 blocked numbers | FR-032 | |
| FR-075 shared blocked numbers | FR-033 (closed) | waits for L-05 |
| FR-076 money returned | FR-073 | the credit note: 006 |
| FR-077 light theme | FR-113 | 001 and 002 |
| FR-078 reviews | FR-100 | |
| FR-079 top-ups taken back | FR-092 | the wallet line: 013 T355 |
| FR-080 standby number | FR-046 | stop and open: 013 T351 |
| FR-081 delete my data | FR-045, FR-047 | |
| FR-082 gift balance | FR-092 | its entries: 005 |
| FR-083 one wallet for each currency | | 002 T055, and the market pack for a second currency |
| FR-084 exchange and return | FR-080 to FR-083 | the shipment: 009 |
| FR-085 card dispute | FR-073 | |
| FR-086 misuse | FR-053, FR-090, FR-095 | the waybills of a carrier: 003 |
| US6 the eight steps | FR-001 to FR-014 | |
| US10 catalogue and team | FR-103, FR-104, FR-111 | products and zones: 013 |
| US11 Gulf | | a market pack, not in this feature |

The other rules of 001 are in 013. That includes FR-043 (013 FR-003) and FR-074 (013 FR-012).

**New here, with no numbered rule before**: sign-up (FR-001 to FR-008), the setup rules (FR-010 to FR-014), the messages of a sent order and sending many (FR-022, FR-024), the company page (FR-040), the end of old order data (FR-044, from L-04), store design and pages (FR-050 to FR-053), holding the pieces and test mode for cards (FR-071, FR-072), the stock alert (FR-101) and the saved address (FR-102). Most of them were drawn before they were written.

## Out of this feature

| What | Comes with |
|---|---|
| Connecting carriers, gateways and ad pixels | 003 |
| Couriers, routes and the money they carry | 009 |
| Invoices, credit notes and accounting entries | 005 and 006 |
| Quantity prices, agents and wholesale | 008 |
| Marketing messages, points and left carts | 012 |
| Complaints of customers to a store («الدعم والشكاوى») | not decided (analysis V-05) |
| A company that leaves, and its balance | 002 FR-003, after L-01 |
| Saudi Arabia and the Emirates | a market pack |

## Assumptions

- 002, 010 and 013 are built first. This feature adds to their records and does not rebuild them.
- The eight steps and the merchant screens are the drawn ones (files 3 to 7). Where a drawing and a rule differ, the rule is right.
- Discounts work in the store only. A discount on a manual order comes with 008.
- Making a look from the description needs only the description, the category, the style and the logo. No customer data is used.
- The names of carriers in shipping by hand are text only. Nothing is sent to the carrier.
- What a merchant sees in every number, amount and date here is an example until the real prices are set (F-12).
- The blocked mark of a number stays after a deletion request, because it cannot be read back as a number. The lawyer confirms this with L-04.

### Open decision

- **F-24**: how do the first merchants send their orders? The suggestion: build the first carrier (003 US1) right after release A, and open «الشحن بإيدك» in Egypt until it is ready. Until the answer, the setting exists and stays closed, so nothing changes in 001 FR-030 and 009 FR-080. If the answer is yes, both get this third way.

## Screens to design

Checked in files 3 to 7 of `origin/duet/round-12-fixes`.

**Drawn**: sign-up and sign-in, the eight steps, save and resume, store design, pages and menus, domains, discounts, coupon states in the cart, card payment states, problem report, blocked numbers, closing the store, reviews, stock alert, import, the admin's companies, wallets, approvals, order search, cases, health, moving a database, and fee change.

**Missing**. Nothing of it is drawn yet. The last column is the item that asks for it: R13 is [message 15](../duet/15-owner-decisions.md), R14 is [message 16](../duet/16-business-fixes.md) and R16 is [message 18](../duet/18-store-launch.md). None of the three was sent yet (28 December 2026).

| Screen | For | Asked in |
|---|---|---|
| Sign-up closed, waiting for approval, and opening another company | FR-001, FR-005 | R16-01 to R16-03, R16-08 |
| A new version of the terms | FR-004 | R16-04 |
| Shipping prices to check before publishing, and the list of what is missing | FR-012 | R16-05 |
| Merchant documents: upload, and the admin's review | FR-007 | R16-07, R16-09 |
| Admin: sign-up settings, terms, link words and forbidden goods | FR-001, FR-004, FR-006, FR-008 | R16-08, R16-10, R16-11 |
| Sending by hand, and recording delivered, partly delivered and returned | FR-020 to FR-023 | R16-12 to R16-16 |
| Admin: list of problem reports | FR-031 | R16-17 |
| Admin: deletion requests, and proving the number to the shopper | FR-045, FR-047 | R13-10, then R16-20 and R16-21 |
| Admin: the main and the standby number | FR-046 | R13-07 to R13-09, then R16-22 |
| Exchange and return: the shopper's form, its states, and the merchant's list | FR-080 to FR-082 | R13-11 to R13-13, then R16-26 |
| Gift balance: the admin's form, and the line in the wallet | FR-092 | R13-02, then R16-27 |
| Admin: top-ups taken back | FR-092 | R13-03 |
| Card paid after the order ended, and a dispute | FR-071, FR-073 | R16-23 to R16-25 |

**Drawings that differ from a rule**:

| Board | Shows | The rule | Asked in |
|---|---|---|---|
| File 7, Abuse cases | «احظر الرقم على المنصة» as an open button | closed until L-05 (FR-033) | R16-28 |
| File 6, CSV import | «لحد 2,000 منتج» | the number of ST-172 | R16-29 |
| File 7, Protection limits | a limit for each phone in a day, and at least 50 messages | 3 in an hour (ST-023), and 30 (ST-025) | R14-05 |
| File 5, Shipping and returns | «اطلب استبدال على واتساب» | the request is on the order page when ST-186 is on | R13-11 |
| File 3, Order detail: delivered, returned, partial | the merchant reads «والتسوية +15 ج.م مستنية موافقة» | the merchant sees nothing before the approval (User Story 3, scenario 2) | R16-18 |
