# Feature Specification: Platform Design Baseline (Storefront, Merchant Dashboard, Platform Admin)

**Feature Branch**: `001-design-baseline`

**Created**: 2026-12-17

**Status**: Draft (analysis of Claude Duet design round 4)

**Note (2026-12-23)**: the requirements below are up to date with the decisions of 2026-12-22 and constitution v2.0.0. The list of design files is from round 4. Today there are 14 files and 468 screens ([README](../../README.md)).

**Input**: User description: "Analyze all Claude Duet design files and the design spec, check that every business decision and flow is correct and executable on the drawn screens, and prepare the baseline for the BRD and per-module Spec Kit features."

**Sources analyzed**:
- Design files (187 screens):
  - `1 Design system` (24 component cards)
  - `2 Storefront - product page, checkout, order placed` (22)
  - `3 Merchant - orders, order detail, wallet` (26)
  - `4 Merchant - onboarding and store design` (20)
  - `5 Storefront - home, listing, cart, tracking, system pages` (38)
  - `6 Merchant - sign in, overview, products, shipping, settings` (39)
  - `7 Platform admin` (18)
- `E-commerce platform design spec.docx/.pdf`
- Business decisions D1–D17 in `Design review - enhancement prompts.md`

**Governing document**: `.specify/memory/constitution.md` v1.0.0

**Companion files**:
- [scenarios.md](scenarios.md): 100 acceptance scenarios with screen traceability and verdicts.
- [analysis.md](analysis.md): findings report.
- [checklists/requirements.md](checklists/requirements.md)
- [checklists/design-quality.md](checklists/design-quality.md)
- [duet-prompts.md](duet-prompts.md): the change requests for Claude Duet.

---

## User Scenarios & Testing *(mandatory)*

Actors:
- **Shopper**: buys from a store. Has no account.
- **Merchant owner**
- **Merchant staff**
- **Platform admin**: support, finance or owner.
- **System**: WhatsApp, payment gateway, carriers.

### User Story 1 - Shopper places a cash-on-delivery order in one step (Priority: P1)

A shopper arrives from an ad, opens a product, picks a variant and places a COD order without an account. They see the full total, shipping included, before submitting.

**Why this priority**: It is the revenue event of every merchant and the source of every platform fee.

**Independent Test**: Open any store, order one product with COD. The order appears in the merchant's orders list as "مستني التأكيد", showing governorate and city only.

**Acceptance Scenarios**:

1. **Given** a fashion product with sizes S–XXL and no size preselected, **When** the shopper taps the sticky button, **Then** it says "اختار المقاس الأول" (or the store's voice form) and opens the size sheet.
2. **Given** the shopper has not chosen a governorate, **When** they view the summary, **Then** shipping reads "بعد اختيار المحافظة" and the button reads "اطلب الآن" with no amount.
3. **Given** Cairo is chosen and the product costs 749, **When** the summary updates, **Then** shipping is 50 and the button reads "اطلب الآن · 799 ج.م".
4. **Given** the shopper picks an unserved governorate (الوادي الجديد), **When** the field validates, **Then** "للأسف مش بنشحن للمحافظة دي دلوقتي" shows with a contact link, and submitting is blocked.
5. **Given** the same phone already has an identical order waiting for confirmation, **When** the shopper submits, **Then** the duplicate sheet offers "افتح واتساب وأكّده" or "لأ، ده طلب جديد".

---

### User Story 2 - Shopper confirms or cancels on WhatsApp (Priority: P1)

After placing the order, the shopper receives one message from the platform number, starting with the store name, with "تأكيد الطلب" / "إلغاء الطلب" buttons.

**Why this priority**: Confirmation triggers the fee and releases the customer's data to the merchant. It is the core of the business model.

**Independent Test**: Place an order and tap "تأكيد الطلب". The merchant sees the full customer data, and the wallet shows −15 with the base amount.

**Acceptance Scenarios**:

1. **Given** the message was delivered at 11:46 ص, **When** the shopper confirms at 11:58 ص, **Then** the order becomes "مؤكد", the fee is charged once, and the timeline shows each step's time.
2. **Given** the shopper taps "إلغاء الطلب", **When** they tap "رجّع الطلب" within 30 minutes, **Then** the order goes back to waiting and no fee is charged.
3. **Given** there has been no reply for 2 hours, **When** the reminder fires, **Then** exactly one reminder is sent using the canonical template.
4. **Given** there has been no reply and no reveal for 3 days, **When** the auto-cancel runs, **Then** the order is cancelled, the shopper is notified, and there is no fee.
5. **Given** the number is not on WhatsApp, **When** delivery fails, **Then** behavior follows Clarification C1. The order must never stay stuck.

---

### User Story 3 - Merchant reveals a no-reply order and pays the fee (Priority: P1)

**Why this priority**: It is the second fee trigger. It keeps orders moving when shoppers ignore WhatsApp.

**Independent Test**: Take an order whose message was delivered 6 hours ago. Reveal it: the dialog shows the fee, the tier base, and the balance before and after. After confirming, the name, phone and address appear.

**Acceptance Scenarios**:

1. **Given** the message was delivered 5 h 56 min ago, **When** the merchant opens the order, **Then** Reveal is disabled with the countdown "بعد 4 د".
2. **Given** the balance is −40 and the fee is 15, **When** the merchant tries to reveal, **Then** it is blocked (it would reach −55, below −50) and a top-up is offered.
3. **Given** the reveal dialog is open, **When** the customer confirms on WhatsApp meanwhile, **Then** the dialog closes with "العميل لسه أكد، ما اتخصمش حاجة زيادة" and only one fee is charged.

---

### User Story 4 - Merchant keeps the wallet funded (Priority: P1)

**Why this priority**: Without a balance, confirmations stop and no fees are earned.

**Independent Test**: Top up with each Paymob method (card, mobile wallet, Fawry code) and check the ledger and balance states.

**Acceptance Scenarios**:

1. **Given** the balance drops to 150, **When** the next fee is charged, **Then** the low-balance alert appears on the overview, in notifications and by WhatsApp/email.
2. **Given** the balance is below −50, **When** a new COD order arrives, **Then** it is stored, no message is sent, the order shows "التأكيد متوقف", and the shopper sees "رسالة التأكيد هتوصلك قريب".
3. **Given** a Fawry code was issued, **When** it is not paid within its validity, **Then** the ledger shows "انتهى" and nothing is added.
4. **Given** the store is paused with 3 waiting orders, **When** a top-up is paid, **Then** 3 messages go out and their timers start from delivery.

---

### User Story 5 - Merchant ships confirmed orders through connected carriers (Priority: P1)

**Acceptance Scenarios**:

1. **Given** only Bosta is connected, **When** the merchant picks a carrier, **Then** only Bosta is selectable and the others show "اربط".
2. **Given** 10 orders are selected and 2 have bad addresses, **When** the merchant runs bulk ship, **Then** the summary reads "8 اتعملوا، 2 فشلوا", with the reason and a retry or edit-address action for each.
3. **Given** a shipment is refused at the door, **When** it returns, **Then** the fee is kept, the shopper's charge follows D17, and the merchant can "رجّعها للمخزون".

---

### User Story 6 - Merchant onboards and publishes a store in minutes (Priority: P2)

Eight steps: name, category, country and currency, brand description and logo, generated preview, link, optional first top-up, first product. Save and resume. The store stays "لسه بيجهّز" until published.

---

### User Story 7 - Shopper pays by card through the merchant's own gateway (Priority: P2)

The card order skips WhatsApp, shows "مدفوع بالكارت", and the fee is charged at payment. The flow covers pending, failed, and "came back without paying" with the choices "كمّل الدفع" / "خليها دفع عند الاستلام".

---

### User Story 8 - Shopper tracks the order without an account (Priority: P2)

Tracking works through a token link (never the order number) or a lookup by order number + phone. States: waiting, confirmed, out for delivery, delivered (review), cancelled, returned, card-paid, not found.

---

### User Story 9 - Platform admin keeps the platform healthy and fair (Priority: P2)

Covers:
- the dashboard, merchants and merchant detail;
- "قيد المراجعة" with a reason, and lifting it;
- adjustments with second-person approval;
- fee changes with a reason, an effective date and a merchant notification;
- abuse cases;
- order lookup with masked data;
- the audit log;
- moving a store to a dedicated database;
- system health within SQL Server Express limits;
- integrations.

---

### User Story 10 - Merchant runs the catalog, settings and team (Priority: P3)

Covers:
- the product editor in AR and EN, with variants, weight and SEO;
- CSV import and bulk actions;
- shipping zones, with free shipping configured in one place;
- payments, with the COD switch and Paymob/Kashier connection;
- domains and SSL;
- WhatsApp settings;
- team permissions and the daily reveal limit;
- closing the store temporarily;
- reports and notifications.

---

### User Story 11 - Gulf market readiness (Priority: P3)

A Saudi checkout in SAR with +966, Region → City → District and an optional national short address, in neutral Gulf voice. The UAE follows the same market pack.

---

### Edge Cases

- The WhatsApp message cannot be delivered → C1.
- The shopper taps confirm after an auto-cancel → the "late tap" reply with a reorder link, and no fee.
- Confirm and reveal happen at the same moment → only one fee (idempotent charge).
- A card payment succeeds while the store is paused → the fee is charged and the balance may go below −50.
- An item sells out, the price changes or the quantity drops at submit → an error frame that keeps the typed data.
- The shopper goes offline at submit → the order is queued: "هنبعت الطلب أول ما النت يرجع".
- A store under review gets orders → the storefront stays open, messages are paused, card orders are accepted.
- The shared database reaches 7 GB → an alert, and the largest stores are moved to dedicated databases (Express limit of 10 GB per database).
- The merchant edits a confirmed order and crosses a tier → the order total changes and the fee stays as charged. The form says «الرسوم مش بتتغير بعد التأكيد» (A1).
- The same owner farms the grace balance with many stores → an abuse signal.
- The merchant cancels a storefront order before confirmation and enters it again as a manual order with the same phone within 7 days → the new order is charged at creation and flagged «اتلغى واتدخّل تاني» for the merchant and the admin (FR-064).
- A bot places 40 COD orders from one phone hash in 10 minutes → orders after the velocity limit are held «محتاج مراجعة», no WhatsApp message is sent, and no fee is charged (FR-066).
- Balance is −40 and the reveal fee is 15 → reveal is blocked with «اشحن عشان تكشف · محتاج تشحن 5 ج.م على الأقل» (FR-070).
- A store reaches −500 with the floor on → the card option is not offered at checkout (cash on delivery stays, no word about the merchant's balance), new manual orders can't be saved if the admin applied the floor to them, and the merchant sees a «لازم تشحن» banner; already paid or saved orders continue normally (FR-069).
- The balance cannot cover the monthly charge of the Accounting module → Accounting turns «موقوف لعدم الرصيد» (read-only, export allowed); storefront orders and automatic postings continue (FR-072).

## Requirements *(mandatory)*

### Functional Requirements

**Storefront and checkout**
- **FR-001**: The system MUST let a shopper place a COD order without an account in one step, showing products, shipping by governorate, and the total before submitting.
- **FR-002**: The system MUST offer an optional inline order form on the product page, enabled by the merchant in Store design.
- **FR-003**: The system MUST adapt the product page, home section order and card meta lines to the store category (fashion, electronics, food and beauty, general).
- **FR-004**: The system MUST apply coupons in the cart and at checkout (applied, invalid, expired, minimum not met), and carry a cart coupon over to checkout.
- **FR-005**: The system MUST detect a duplicate order (same phone + same items, still waiting) before creating a new one.
- **FR-006**: The system MUST show trust lines (open box, delivery time, zone prices, returns) only from the merchant's own Shipping and Returns settings.
- **FR-007**: The system MUST support Arabic RTL and English LTR on every storefront page, and the language switch MUST keep the shopper on the same page.
- **FR-008**: The system MUST use the store's chosen way of addressing shoppers (محايد, the default, / مؤنث / مذكر) on every storefront string and WhatsApp message.

**Confirmation and fees**
- **FR-010**: The system MUST send every COD order one confirmation message from the shared platform number, using the canonical template, in the checkout language.
- **FR-011**: The system MUST start the 6-hour no-reply timer at message delivery. It MUST send a reminder after 2 hours and auto-cancel after 3 days without a reply or reveal. These are defaults (ST-017 to ST-019).
- **FR-012**: The system MUST charge the order fee exactly once per order: on WhatsApp confirmation, on reveal, on card payment, or when the merchant confirms by hand while the phone is visible (010 FR-072), or when an unpaid card order becomes COD in a company where ST-180 is «يتحسب متأكد» (A2). The tier is computed on products after discount, excluding shipping.
- **FR-013**: What the merchant sees before confirmation MUST follow the mode the platform admin sets for the company (010 FR-070): «مخفي» (default), «جزئي» or «ظاهر». In «مخفي» the system MUST hide the customer's name, phone, district and street from everyone except the shopper until confirmation or reveal. That covers lists, details, exports, notifications, shipments, pixels and the admin. In every mode, carriers and pixels get nothing before confirmation. *Founder decision 2026-12-22.*
- **FR-014**: The system MUST block a reveal that would take the balance below the grace limit (ST-043), and offer a top-up.
- **FR-015**: The system MUST allow restoring a cancelled order from WhatsApp within 30 minutes (default, ST-020).
- **FR-016**: The system MUST handle undeliverable messages per C1.

**Wallet**
- **FR-020**: The system MUST accept top-ups only through Paymob (card, mobile wallet, Fawry code), with pending, processing, paid, failed and expired states.
- **FR-021**: The system MUST pause sending confirmations when the balance is below the grace limit (default −50, ST-043), keep receiving orders, and resume sending automatically after a top-up.
- **FR-022**: The wallet ledger MUST show, for each row: date, type, order or reference, method, fee base, actor ("بواسطة" or "تلقائي"), amount and running balance.
- **FR-023**: The wallet MUST show the fees still on the way ("مستني تأكيد: N طلب ≈ X ج.م") as the real sum of the tier fees of the waiting orders.

**Orders and shipping**
- **FR-030**: The system MUST allow shipping only orders past their charge moment (the list is in 009 FR-067), through a connected carrier or the company's own couriers «مندوبينا» (009 FR-080).
- **FR-031**: Order detail MUST support these states: waiting, no reply, confirmed, confirmed by the merchant (010 FR-072), revealed, card-paid, paused, shipped, delivered, partially delivered, returned, money returned to the customer in full or in part (FR-076), cancelled before confirmation, cancelled after confirmation.
- **FR-032**: Merchants MUST be able to report a problem on an order (fake, duplicate, refused). The report's outcome is linked to a ledger adjustment.
- **FR-033**: The system MUST record the carrier return cost, and let the merchant restock returned items.

**Merchant settings and team**
- **FR-040**: The COD switch MUST NOT be turned off unless a card gateway is connected ("متجرك محتاج طريقة دفع واحدة على الأقل").
- **FR-041**: Team permissions MUST separate seeing orders, seeing customer data, reveal, cancel, export, seeing the wallet and fees, and top-up. A daily reveal limit per staff member is optional (no limit by default, ST-026).
- **FR-042**: Only the merchant can close the store ("اقفل المتجر مؤقتًا"). The storefront then shows the closed page and takes no new orders. Orders already made go on, with their messages and timers.
- **FR-043**: Free shipping MUST be configured in one place only (Shipping settings).
- **FR-044**: Custom domains MUST go through verification and automatic SSL, with pending, active and failed states, and a primary domain.

**Platform admin**
- **FR-050**: Every admin action affecting a merchant MUST open a confirmation with a required reason, the impact on the merchant and on shoppers, and the notification text, and MUST be written to an immutable audit log.
- **FR-051**: Adjustments MUST be approved by a different admin than the requester.
- **FR-052**: Admin access to customer data MUST be tied to a reason, one order and a time limit (default 30 minutes, ST-013), and MUST never show a field that is still hidden for that company.
- **FR-053**: Admins MUST be able to set and lift "قيد المراجعة". By default (ST-032) it pauses the confirmation messages, the reveal and the hand confirmation, keeps the storefront open and accepts card orders.
- **FR-054**: System health MUST show the shared and dedicated databases against the size limit of the database edition (10 GB each on Express) with an alert the admin sets (default 7 GB, ST-152), the last backup per database, SSL certificate status, and a failed-webhook queue with retry.
- **FR-055**: Admins MUST be able to move a company, with all its storefronts, to a dedicated database and back, with progress, success and rolled-back states. The storefront keeps accepting orders during a move.
- **FR-056**: Fee changes MUST show the old and new tiers, an effective date, the merchant notification and a simulation, and MUST require a reason.

**Founder decisions 2026-12-21 (constitution v1.2.0)**
- **FR-060**: Manual orders (for example from Instagram DMs) use the **storefront tier table** (5/15/30, same base rule) by default, and the platform admin may set another table (ST-034, *founder decision 2026-12-28, F-07*). They are **charged at creation**. No WhatsApp confirmation by default; if the merchant ticks «ابعت تأكيد واتساب», the storefront charge moments apply instead (charged on confirmation or reveal). *Resolved C3, founder 2026-12-21.*
- **FR-063**: The manual-order form MUST show the fee and its tier base before saving («رسوم الطلب 15 ج.م · الشريحة محسوبة على 749 ج.م»), and MUST follow the wallet rules: like a card order, a manual order is charged even in «التأكيد متوقف», and it counts toward the same debt floor (FR-069): when the floor covers manual orders (the default), new ones are blocked at the block amount (default −500, ST-044) until a top-up, so manual entry does not grow the debt without limit.
- **FR-064**: A storefront order cancelled before confirmation and re-entered (manual or any channel) with the same phone hash within 7 days (default, ST-027) MUST be auto-flagged «اتلغى واتدخّل تاني» on the order and in the admin abuse report. The flag never shows phone digits.
- **FR-065**: Unconfirmed orders MUST never cost the merchant anything beyond the existing rules. No "cost-recovery" fee exists.
- **FR-066**: Checkout MUST enforce automatic velocity limits per phone hash, IP and device (defaults, per market: 3 COD orders per phone hash per hour, ST-023; 10 per IP per hour, ST-024). Orders over the limit are saved as «محتاج مراجعة», no WhatsApp message is sent and no fee is charged; the merchant can release them (then the normal flow starts) or cancel them. One that nobody opens ends by itself after ST-019, counted from the order, with no fee.
- **FR-067**: Each store MUST have a daily budget of unconfirmed WhatsApp messages (default: max(30, 3 × the store's 30-day average confirmed orders per day), ST-025). Over budget, new messages wait in «في الانتظار» and the admin is alerted; the merchant sees a plain explanation, not an error.
- **FR-068**: Platform admin MUST show the KPI «تكلفة واتساب لكل طلب مؤكد» per store and platform-wide, with an alert when a store's cost is above 25% of its average fee for 7 days (defaults, ST-046).
- **FR-069**: Debt floor for orders charged without the grace check. It MUST be a platform-admin setting per market (ST-044): on/off (default on), warning amount (default −250), block amount (default −500), and scope: any of card payment, manual, sales-agent, B2B and marketplace orders (default: all of them; *founder decision 2026-12-28, F-06*). The admin MAY override it per company with a required reason (audited). At the warning amount the merchant sees a warning banner. At the block amount, depending on scope: the card option is not offered at checkout (cash on delivery stays; the shopper sees nothing about the merchant's balance), a new manual order can't be saved («لازم تشحن المحفظة علشان تسجّل طلبات يدوي»), sales-agent and B2B orders wait for a top-up before they reach «مؤكد», and marketplace orders are received and held, until a top-up brings the balance above the block amount. Already paid or saved orders are never affected. This is a banner, not a store status.
- **FR-070**: Reveal is allowed only when balance − fee stays at or above the grace limit (default −50, ST-043). Otherwise the reveal button opens «اشحن عشان تكشف» with the exact amount needed and a top-up shortcut that returns to the order.
- **FR-071**: The top-up screen MUST show the amount, the line «رسوم الدفع» (Paymob fee for the chosen method, paid by the merchant) and «هيتضاف لمحفظتك», before payment. Minimum top-up 200 ج.م (default per market, ST-041); quick amounts start at the minimum.
- **FR-072**: ERP modules and active users are charged monthly from the same wallet and appear on the platform invoice. If the balance cannot cover a module charge (after the grace limit), the module becomes «موقوف لعدم الرصيد»: read-only, export allowed, back on top-up. Storefront orders, WhatsApp confirmation and automatic postings are never blocked by a module state.
- **FR-073**: A merchant MAY block a shopper only from an order whose phone it can see («احظر الرقم ده»), with a reason. Future orders from the same phone hash are marked «طلب من رقم انت حاظره · مش هيتبعتله تأكيد», get no WhatsApp message and no fee, and show no digits. Unblock is available from «الأرقام المحظورة» in settings (list shows order number and date, never the phone).
- **FR-074**: Principle III scope: the company's data mode (010 FR-070) applies to storefront orders and any order awaiting WhatsApp confirmation. Manual orders entered by the merchant show the data the merchant typed.
- **FR-075**: Cross-store sharing of blocked shoppers [NEEDS CLARIFICATION C6: personal data across tenants, PDPL review].

**Added from the review of 2026-12-22**
- **FR-076**: Card refunds. The refund itself happens in the merchant's own gateway (Principle V). When the gateway reports it, the order MUST show «الفلوس رجعت للعميل» or «جزء من الفلوس رجع للعميل», with the amount, the date and the gateway reference. A repeated gateway message changes nothing. If the Accounts service is on (002 FR-010), a credit note is created (006). Stock goes back only after the goods are received back, or at once if they never left. The order fee is kept (Principle I). *From finding B-19.*
- **FR-077**: Every screen MUST open in the light theme. A dark phone or computer MUST NOT turn a screen dark by itself. Dark mode is a setting (ST-144), closed by default, and is opened only after the main screens are drawn and checked in dark.
- **FR-078**: Product reviews MUST be a setting (ST-053, on by default). A review link goes out after delivery. A review shows in the store only after the merchant approves it, with the first name and city only.

**Founder decisions 2026-12-27 and 2026-12-28**
- **FR-079**: A top-up that the bank takes back. The system MUST take the credited amount out of the wallet as its own ledger row, linked to the first top-up, also when the balance goes below zero. The normal rules then apply: the grace limit (FR-021) and the debt floor (FR-069). The same gateway reference MUST never be recorded twice, neither as a top-up nor as a reversal. When a company reaches the number of reversals in ST-179, it appears in the admin's review list. The admin decides if it goes to «قيد المراجعة». *From B-07 (F-03).*
- **FR-080**: When the shared WhatsApp number is stopped, limited or down:
  - Orders are still received. Their messages wait in «في الانتظار», and no timer starts before delivery (FR-011). The merchant sees a plain explanation.
  - The platform admin is alerted at once.
  - After the time in ST-181, sending moves to the standby number, and the waiting messages go out in order. The admin can also move it by hand, in both directions, with a reason (FR-050).
  - The admin can open confirmation by hand for a time (ST-182). It works only where the merchant can see the phone (010 FR-072, Principle III). Hidden data stays hidden.
  - *From Z-15 (G-12).*
- **FR-081**: A shopper asks to delete their data by sending «امسح بياناتي» on WhatsApp from the same phone.
  - The request is recorded by itself, and the shopper gets a reply that it was received. The platform admin sees it with its deadline (default 30 days, ST-183) and is reminded before it ends. The request shows no phone digits.
  - One request covers every store the phone ordered from. No store learns about the others. An order still on its way is finished first.
  - The name, phone and address are deleted. Invoices and journal entries stay without them, unless the law asks for something else (L-04).
  - *From Z-13 (G-10).*
- **FR-082**: Gift balance. Credit that the platform gives in an offer MUST be separate from paid money, on its own line («رصيد هدية»). It pays the fees like paid money, and it is never paid back in cash. The admin sets which is spent first (ST-184, the gift by default) and how long a gift lasts (ST-185, no end by default). Accounting (005) gives it its own posting rule, so it does not mix with the money owed to merchants. *From B-09 (F-02), decided 2026-12-28.*
- **FR-083**: One wallet for each company and currency (constitution Principle II). All storefronts of the company in that currency share it, and money never moves between two wallets by itself. A fee is taken from the wallet of the order's currency. The monthly services are paid from the wallet of the company's base currency. *From B-08 (F-01), decided 2026-12-28.*
- **FR-084**: A shopper asks for an exchange or a return.
  - The order page has «اطلب استبدال أو ترجيع», with the items, a reason and an optional photo. The company can close it (ST-186, on by default). Then the shopper contacts the store, and the merchant records the request by hand. Both ways make the same record.
  - The request is open for the days in ST-187 after delivery. The merchant accepts or refuses it. A refusal needs a reason, and the shopper sees it.
  - An accepted request opens the shipment of the right type (009 FR-022). Who pays its shipping is ST-189, one choice for an exchange and one for a return.
  - The money goes back in one of the ways in ST-188. A card payment goes back through the merchant's own gateway (FR-076). The platform never holds this money.
  - The order fee is kept (Principle I).
  - *From Z-14 (G-11), decided 2026-12-28.*
- **FR-085**: A shopper disputes a card payment at the bank. The order fee is kept (Principle I). The admin MAY give it back with an adjustment when the merchant sends proof, for example of a stolen card (FR-051). The help page says when fees come back. *From B-20 (G-04), decided 2026-12-28.*
- **FR-086**: Protection from misuse. Each one is a setting. The alerts go to the platform admin with the evidence, and none of them stops a company by itself. No alert shows customer data. *From B-11, B-15, B-16 and B-18 (G-03), decided 2026-12-28.*
  - **Several accounts for one person** (ST-192): a new company with the same owner phone, card fingerprint, device or domain as a company in «قيد المراجعة» or one that took a gift balance.
  - **Reveal, then cancel** (ST-193): the company's share of revealed orders that it cancelled is over the limit.
  - **Taking data out** (ST-194): a row limit for each export, the user's name and the time on the file, and a daily summary to the company owner. The export of all company data (002 FR-007) has no row limit, because only the owner can ask for it.
  - **Selling outside the platform**: phone numbers and links are refused in the text of products and pages, with a clear message (ST-195). A carrier waybill with no order here raises an alert (ST-196).

**Clarifications needed** (all open items: [open-items.md](../open-items.md))
- **FR-061**: Wallet balance when a merchant leaves [NEEDS CLARIFICATION C4: legal review].
- **FR-062**: VAT on platform fees, merchant KYC, and retention of cancelled-order data [NEEDS CLARIFICATION C5: legal/accounting review].

### Clarifications

- **C1 (D16) Undeliverable WhatsApp message**: no timer; the merchant may reveal immediately for the normal fee; the shopper is asked to fix the number. *Approved by the founder, 2026-12-17.*
- **C2 (D17) Refusal at the door**: a merchant setting, "مش بيدفع حاجة" (the default) or "بيدفع الشحن بس", with one sentence used on every page. *Approved, 2026-12-17.*
- **A1**: the fee never changes after confirmation, even if an edit moves the order to another tier. *Approved, 2026-12-17.*
- **A2**: an unpaid card order expires after 30 minutes and is offered as COD (default, ST-142). *Approved, 2026-12-17.* The admin chooses how the converted order continues (ST-180). *Founder decision 2026-12-27 (F-10).*
  - «يحتاج تأكيد» (default): it is a normal COD order. It gets the confirmation message with a new timer, and the fee is charged as for any COD order (FR-012).
  - «يتحسب متأكد»: the shopper's choice to convert counts as the confirmation, and the fee is charged at that moment (constitution v2.1.0, Principle I).
- **A3**: WhatsApp messages follow the store's voice setting (محايد/مؤنث/مذكر). *Approved, 2026-12-17.*
- **C3 Manual orders**: storefront tiers, charged at creation; optional WhatsApp confirmation switches to storefront moments; re-entry within 7 days is flagged. *Approved by the founder, 2026-12-21.* See FR-060, FR-063, FR-064.
- **D18 Fake-order protection**: automatic limits only, no extra merchant fee. *Approved, 2026-12-21.* FR-065–FR-068.
- **D19 Top-up fee and card-only floor**: merchant pays the Paymob fee (shown first), minimum top-up 200 ج.م, debt floor −250 / −500 as an admin setting per market (on/off; since 2026-12-28 the scope is any of the channels, all by default; before it was card + manual, card only or manual only; per-company override with reason). *Approved, 2026-12-21; scope made configurable the same day.* FR-069, FR-071.
- **D20 ERP module billing**: monthly from the same wallet; «موقوف لعدم الرصيد» replaces «منتهي الاشتراك». *Approved, 2026-12-21.* FR-072.
- **D21 The admin controls the options**: the platform admin can add, edit, turn on or turn off any option or limit (constitution XVI, 002 FR-062–FR-065). Applied first to the delivery code (channels and limit, admin only) and to payment methods at the door (009 FR-065, FR-065a, FR-069; 005 FR-013, FR-032). *Approved, 2026-12-22.*
- **D22 Everything is configured**: every feature, rule, limit, field and number can be opened, closed, added or edited, to fit any contract or business. Customer data before confirmation is a setting per merchant, controlled by the platform admin. Fixed: one fee per confirmed order, balanced entries that are never deleted, the audit log, and customisation by settings only. *Founder, 2026-12-22.* Constitution XVI and III, feature 010.
- **B-06 / B-14** (from the analysis, adopted with v1.2.0): reveal room rule FR-070; blocklist FR-073.
- **C4–C6**: see FR-061, FR-062, FR-075.

### Key Entities

- **Storefront**: one of the company's stores (002 FR-005). Name, subdomain and domains, category, currency, voice (محايد/مؤنث/مذكر), status (Principle VI), brand theme. The company (tenant) holds the country, the wallet and the database placement (shared or dedicated). In this spec, "store" means the storefront, and "merchant" means the company.
- **Merchant user / Staff**: role and permissions, daily reveal limit, 2FA (admins).
- **Product / Variant**: AR and EN content, price, compare-at price, stock per variant, weight, SEO, status (ظاهر/مسودة/مخفي), category-specific attributes.
- **Order**: storefront, per-storefront sequence number for the shopper (not a document series, 002 FR-022), tracking token, items, products subtotal after discount, shipping by zone, total, payment method (COD or card), confirmation state, fee charged (tier, base, trigger), voice and language at checkout.
- **Confirmation message**: template, language, sent, delivered, read and failed timestamps, reply, reminder, auto-cancel.
- **Customer**: created when the order passes its charge moment (FR-012, FR-060). Phone, name, addresses, blocked flag.
- **Wallet / Ledger entry**: type (top-up, fee for confirmation, reveal or card, adjustment, refund), reference, method, base, actor, amount, running balance.
- **Top-up**: Paymob method, reference (TP-…), status, expiry (Fawry code).
- **Shipment**: carrier, status, failure reason, return cost, restocked flag.
- **Carrier connection / Gateway connection**: credentials (masked), test or live mode, last check.
- **Shipping zone**: governorates, price, delivery time, overrides, unserved list. Free-shipping threshold.
- **Admin action / Audit entry**: admin, action, merchant, before and after, reason, IP, time. Customer personal data is never stored in it (002 FR-027).
- **Adjustment**: requester, approver, type, linked order or top-up, status.
- **Abuse case**: type (fee evasion, fake orders, multi-store/same device), signals, evidence, actions, status.
- **Fee schedule**: market, currency, tiers, effective date, history.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A shopper places a COD order from an ad in under 60 seconds on a 390 px phone (one screen, at most 6 fields).
- **SC-002**: 100% of confirmation messages start their timer from the delivery time, and no order stays waiting longer than the auto-cancel limit set for its company (default 3 days, ST-019).
- **SC-003**: 0 cases of a hidden customer field visible to a merchant, staff member or admin before confirmation or reveal, in every data mode (auditable).
- **SC-004**: Every order is charged at most one fee, and the ledger reconciles to the wallet balance with zero difference.
- **SC-005**: A paused store resumes sending messages within 1 minute of a successful top-up.
- **SC-006**: A merchant publishes a store with a first product in under 10 minutes.
- **SC-007**: 100% of admin actions affecting a merchant have a reason and an audit entry.
- **SC-008**: Every screen passes WCAG 2.2 AA contrast, 44 px tap targets and a 13 px minimum text size.
- **SC-009**: Design and spec reach zero contradictions between files, with one sample dataset (the design review gate in the constitution).

## First build slice

*Founder decision 2026-12-22 (Y-12).* After 002 and 010, the first thing built is a small working slice: a shopper orders a product, the order is confirmed, and the fee leaves the wallet. It is planned as one Spec Kit feature. It takes the requirements below as they are, and changes none of them. The feature is [013](../013-first-slice/spec.md): spec, plan, database design and tasks.

| Part | Owner of the model | In the slice | Later, with its own feature |
|---|---|---|---|
| Storefront | 002 FR-005 (record), 001 (pages) | FR-001 to FR-003, FR-005 to FR-008 | coupons FR-004, custom domains FR-044, reviews FR-078 |
| Product | 007 FR-001 | product, variants, price, one warehouse, on hand / reserved / available (007 FR-003), and the switch ST-178 (002 FR-010) | purchasing, transfers, counts, batches, serials, costing |
| Order | 008 FR-001, FR-002 | the full order-state table, with two channels only: store and manual. FR-010 to FR-016, FR-031 (up to «confirmed» and cancelled), FR-060, FR-063 to FR-067 | agents, B2B, marketplace, quantity tiers, card payment |
| Wallet | 001 (rules), 005 (books) | FR-020 to FR-023, FR-069 to FR-071 | module billing FR-072, entries in the books (005) |

- **Models are built whole, screens are not.** The tables keep the fields that 005, 007 and 008 need, so later features add to them and do not rebuild them.
- The wallet record carries the company and the currency from the start (FR-083). The slice opens the wallet of the base currency only.
- Every wallet movement is saved as an event with the data 005 needs. When 005 is built, it posts the old events too.
- The slice is a build step, not a launch. Real merchants also need shipping (FR-030, 009 or 003), onboarding, team permissions and the platform admin screens (FR-050 to FR-056).
- What is left of this file after the slice, with sign-up, is in feature [014](../014-store-launch/spec.md). Its release A comes before the first real merchant, and so before 005 (constitution v2.2.0).
- After that, the build order in the constitution continues: 005 → 006 → 003 → 004 → 007 → 008 → 009.

## Assumptions

- Egypt launches first (EGP, +20, governorate → city). The Gulf uses the same flows with a market pack.
- Fee tiers 5/15/30, grace −50, alert 150, 6 h, 2 h reminder and 3-day auto-cancel are placeholders, configurable per market by the admin.
- One shared WhatsApp Business number at launch (D1), with a standby number for when it stops (FR-080). Merchant-owned numbers are out of scope.
- Online card payments go only to the merchant's own Paymob or Kashier account. Platform-collected payments are out of scope until a legal review.
- The admin dashboard is desktop only. Merchant and storefront screens are phone first.
- The design files are the source of truth for the UI; this spec is the source of truth for behavior.
