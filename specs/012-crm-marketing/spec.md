# Feature Specification: Marketing and Customer Follow-up

**Feature Branch**: `012-crm-marketing`
**Created**: 2026-12-28
**Status**: Draft
**Input**: Owner, answering F-05: "Write a spec for it now." The question was about marketing and customer follow-up: campaigns, points and the abandoned cart. Today there is only the customer record (008).
**Decision (2026-12-28)**: The spec is written now. Building it is not planned yet, so no client is promised it before the plan is approved.
**Constitution**: v2.1.0, Principles I to IV, VIII, X, XI, XII, XV, XVI

**In short**: a company brings its customers back. It chooses a group of customers, sends them a message they agreed to get, gives points, and reminds people of a cart they left. Two rules lead everything here: **no marketing message without consent**, and **no marketing message ever from the shared confirmation number**.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Group customers (Priority: P1)

The owner builds «اشتروا مرتين أو أكتر، ومن 60 يوم ما اشتروش» without code, and sees how many people are in it.

**Why this priority**: Every other part (campaigns, points, follow-up) starts from a group.

**Independent Test**: Build the group on sample data. The count equals the same filter in the customer report.

**Acceptance Scenarios**:

1. **Given** the group builder, **When** the owner adds rules (orders, amount, last order, product, governorate, tag), **Then** the number of customers changes at once, with how many of them agreed to marketing.
2. **Given** a group, **When** a customer starts or stops matching, **Then** they enter or leave it by themselves.
3. **Given** a customer whose only order is not confirmed yet and whose phone is hidden, **When** the group is counted, **Then** they are not in it (Principle III).

---

### User Story 2 - Send a campaign (Priority: P1)

**Why this priority**: It is what owners ask for first, and where a mistake costs the most.

**Independent Test**: Send to a group of 100, where 70 agreed. 70 messages go out, 30 are listed as «ما وافقوش», and the cost equals 70 messages.

**Acceptance Scenarios**:

1. **Given** a group of 1,000 with 640 who agreed, **When** the owner prepares a campaign, **Then** the page shows «هتوصل لـ 640» and the cost before sending: «640 × 0.50 = 320 ج.م من المحفظة» (a sample price).
2. **Given** the balance does not cover the cost, **When** the owner sends, **Then** nothing is sent, and the page asks for a top-up. A campaign never takes the balance below zero, so order confirmations are never stopped by it.
3. **Given** the quiet hours 10 م to 10 ص, **When** a campaign is started at 9:55 م, **Then** what is left waits until 10 ص.
4. **Given** a message with «وقف الرسايل», **When** the customer uses it, **Then** their consent ends at once for this company, in every channel they choose, and the next campaign leaves them out.
5. **Given** a campaign was sent, **When** the owner opens it, **Then** it shows sent, delivered, opened if known, stopped, orders, and sales after it, with the rule used to link an order to the campaign.

---

### User Story 3 - Remind about a cart (Priority: P2)

A shopper put two products in the cart, wrote the phone, and left.

**Why this priority**: These shoppers are the closest to buying. It is also the most sensitive for privacy, because there is no order yet.

**Independent Test**: Leave one cart with consent and one without. Only the first gets a reminder. The merchant sees two carts and no phone.

**Acceptance Scenarios**:

1. **Given** the box «ابعتولي لو نسيت السلة» was ticked by the shopper, **When** the cart is left for an hour, **Then** one reminder goes out with a link that opens the same cart.
2. **Given** the box was not ticked, **When** the cart is left, **Then** nothing is sent, and the phone is not kept.
3. **Given** the shopper ordered from another device before the reminder, **When** its time comes, **Then** it is not sent.
4. **Given** the merchant opens «سلال متروكة», **When** the list loads, **Then** it shows products, amount, governorate and time only. The phone and the name never appear, in any customer-data mode.

---

### User Story 4 - Points (Priority: P2)

**Independent Test**: 1 point for each 10 ج.م. An order of 800 gives 80 points after delivery. Returning half of it takes back 40.

**Acceptance Scenarios**:

1. **Given** points are on, **When** an order is delivered and the return period ends, **Then** the points are added, and the customer sees them on the order page.
2. **Given** 200 points worth 20 ج.م, **When** the customer uses them at checkout after proving the phone is theirs, **Then** they work as a discount, and the order fee is computed on the products after it (Principle I).
3. **Given** a delivered order is returned, **When** the return is accepted, **Then** its points are taken back, and the balance can go below zero.
4. **Given** points end after 12 months, **When** 30 days are left, **Then** the customer is told, if they agreed to messages.

---

### User Story 5 - Follow up with a customer (Priority: P2)

A sales person writes «كلّم مدام منى يوم الأحد بخصوص طلبية العيد», and the system reminds them.

**Independent Test**: Add a task to a customer, let its time pass, and see it as late on the home page of the person and of the manager.

**Acceptance Scenarios**:

1. **Given** the customer page (008 US3), **When** the user opens «المتابعة», **Then** notes, tasks, calls, messages and orders are in one time line.
2. **Given** a possible sale («فرصة»), **When** it moves between steps, **Then** the board shows the amount in each step. The company edits the steps.
3. **Given** a rule «عميل جملة من غير طلب 30 يوم», **When** it matches, **Then** a task is made for the customer's sales agent.

---

### User Story 6 - Messages that run by themselves (Priority: P3)

**Acceptance Scenarios**:

1. **Given** the ready flow «أهلًا بيك», **When** a new customer's first order is delivered, **Then** the steps run in order: thanks, wait 7 days, coupon. The flow stops when the customer stops the messages.
2. **Given** a flow is edited while people are in it, **When** it is saved, **Then** people inside finish the old version.

---

### Edge Cases

- **A customer of two companies**: consent, points and groups are separate. No company learns about the other (Principle III).
- **The order was cancelled before confirmation**: this person is not a marketing contact.
- **The same person gets several campaigns**: a weekly limit for each customer, over all campaigns and flows of the company.
- **An imported list of phones**: every row needs where and when the consent was given. Rows without it are imported as «من غير موافقة».
- **Many people stop the messages or complain**: over a limit, the platform stops the company's campaigns and tells the admin and the company why.
- **A coupon in a campaign ends before the message arrives**: messages left are stopped, and the owner is told.
- **A shopper asks to delete their data** (001 FR-081): the points, tags, groups, notes and tasks about them go too. The number of messages sent stays, without the person. The phone is kept only as a mark that cannot be read, so that an import does not add it again.
- **The service is closed for a company**: campaigns and flows stop. The points already earned can be used until a date that the company announces.

## Requirements *(mandatory)*

### Functional Requirements

**Consent**
- **FR-001**: A marketing message MUST go only to a customer who agreed. Agreeing is a separate box, empty by default, never needed to finish an order (Principle X).
- **FR-002**: The system MUST keep for each consent: the company, the channel, the text shown, the time and the place. The customer can end it from every message and from the order page.
- **FR-003**: The confirmation, tracking and invoice messages are not marketing, and MUST NOT carry offers.

**Channels**
- **FR-010**: Marketing messages MUST NOT go out from the platform's shared WhatsApp number or its standby number. A complaint about one store would stop the confirmations of every store (Principle IV, 001 FR-080).
- **FR-011**: The channels are a list that the admin opens for each market and company: email, SMS (the providers of 003 FR-018), and WhatsApp from a number that belongs to the company itself, connected through 003. By default only email is open.
- **FR-012**: Each channel has a price for each message, set by the admin for each market (it can be zero). The cost is taken from the wallet as its own line. The campaign holds its expected cost when it starts, and gives back what was not sent.

**Groups and campaigns**
- **FR-020**: Groups MUST be built from orders, products, amounts, dates, place, channel, points, tags and custom fields, with «و» and «أو». A group is live or fixed at a moment. The customer groups of 008 (price lists) can be used, and are not changed by this feature.
- **FR-021**: A campaign has a group, a channel, a text in Arabic and English, a time, and an optional coupon. It can be tested on a small part first, with two texts.
- **FR-022**: The admin can require approval of a company's campaigns before sending (off by default), and has a list of words that are not allowed for each market.
- **FR-023**: Quiet hours, the limit for each customer, and the limit of complaints apply to campaigns and flows together.
- **FR-024**: Results MUST show delivered, stopped, orders and net sales. An order belongs to the last campaign that reached the customer in the days the company sets (default 7).

**Cart**
- **FR-030**: A left cart is one with products and no order after a set time. Its phone is kept only if the shopper ticked the box, only to send the reminder, and is deleted after a set time.
- **FR-031**: The merchant sees left carts without any personal data, and the total that was not bought. Outside ad tools get nothing about them beyond what 001 allows.

**Points**
- **FR-040**: The company sets how points are earned (by amount, product or group), what they are worth, the least number to use, the most they cover of an order, and when they end.
- **FR-041**: Points MUST be a ledger with no deleted lines. Accounting gets the value of points not used yet as a debt, through posting rules (005).
- **FR-042**: Points are never paid in cash, and never move between customers or companies.

**Follow-up**
- **FR-050**: Tasks, notes, calls and possible sales MUST hang on the customer record of 008, not on a second record. A person sees the customers of their scope only.
- **FR-051**: Flows are built from: a start, a condition, a wait, a message, a coupon, points, a tag, a task. Ready flows come for each business type.

**Reports**
- **FR-060**: Marketing is a reporting source (004 FR-001): customers who came back, what a customer is worth over time, campaigns, points, consent and stopping.

### Settings this feature adds

They get their ST numbers in the [settings catalogue](../010-configuration-engine/settings-catalog.md) when the plan is written (010 FR-090).

| Setting | Kind | Default | Who |
|---|---|---|---|
| خدمة التسويق | switch | off | الأدمن بس |
| القنوات المفتوحة | list | إيميل | الأدمن بس |
| سعر الرسالة لكل قناة | schedule | sample values | الأدمن بس |
| موافقة الأدمن قبل الإرسال | switch | off | الأدمن بس |
| كلام ممنوع في الحملات | list | seed list | الأدمن بس |
| وقف الحملات لو الشكاوى زادت | switch + limit | on, 0.3% | الأدمن بس |
| ساعات الهدوء | limit | 10 م – 10 ص | الأدمن والحساب |
| أقصى رسايل للعميل | limit | 2 in a week | الأدمن والحساب |
| السلة المتروكة: شغالة، بعد كام، كام تذكير | switch + limit | off, 1 hour, 1 | الأدمن والحساب |
| مدة حفظ رقم السلة | limit | 7 days | الأدمن بس |
| الطلب يتحسب للحملة خلال | limit | 7 days | الأدمن والحساب |
| النقط: الكسب، القيمة، الحد، المدة | switch + schedule | off | الأدمن والحساب |
| خطوات الفرص | list | جديد · اتكلمنا · عرض سعر · كسبناه · خسرناه | الأدمن والحساب |

### Key Entities

- **Consent**: customer, company, channel, text shown, where, when, ended when.
- **Group**: name, rules, live or fixed, count.
- **Campaign**: group, channel, texts, time, coupon, cost, results.
- **Message**: campaign or flow, customer, channel, state, cost.
- **Left cart**: products, amount, governorate, time, state; the phone apart, if there is consent.
- **Points line**: customer, order, amount, reason, end date.
- **Flow / Flow run**: steps and version; where each customer is.
- **Follow-up**: task, note, call or possible sale on a customer.

## Success Criteria *(mandatory)*

- **SC-001**: An owner builds a group and sends a first campaign in 10 minutes or less, without help.
- **SC-002**: 0 marketing messages reach a person who did not agree, or who stopped them more than a minute before.
- **SC-003**: 0 marketing messages leave from the shared number or its standby.
- **SC-004**: The cost taken equals the messages sent times the price, with 0 differences in tests.
- **SC-005**: 5% of left carts that got a reminder become orders in the pilot.
- **SC-006**: The points ledger equals the debt in accounting every day, with 0 differences.

## Assumptions

- Out of scope: managing ads on Meta, Google or TikTok, a call centre with recording, social media posting, and an AI that writes to customers alone.
- WhatsApp numbers that belong to the company were out of scope for the launch (001 Assumptions). They stay so for confirmation. This feature needs them for marketing only.
- The service comes after the first real merchants. It needs 008 (customers), 003 (channels) and 004 (reports) first.
- All numbers here are defaults.
- **Before the plan**, two things need an answer. They are in [open-items.md](../open-items.md): the constitution has no marketing service and no charge for messages yet (F-14), and the lawyer confirms the consent text and the cart reminder (L-12).

## Screens to design

| # | Screen | Purpose | States |
|---|---|---|---|
| 1 | Marketing home | What worked this month | nothing sent yet, campaigns stopped |
| 2 | Groups and the group builder | Choose people | 0 people, nobody agreed |
| 3 | New campaign | Text, time, cost | balance not enough, waits for approval |
| 4 | Campaign results | What came back | sending, stopped in the middle |
| 5 | Left carts | See what was left | no carts, reminder closed |
| 6 | Points: rules and customer balance | Set up and check | closed, balance below zero |
| 7 | Storefront: consent, my points, stop messages | The customer decides | already stopped |
| 8 | Follow-up on the customer page and «مهامي» | Do not forget anyone | late tasks |
| 9 | Board of possible sales | See the steps | empty step |
| 10 | Flows | Messages that run alone | draft, running, stopped |
| 11 | Admin: channels, prices, complaints | Keep the platform safe | company over the limit |
