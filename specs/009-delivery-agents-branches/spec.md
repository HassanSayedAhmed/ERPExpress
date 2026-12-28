# Feature Specification: Delivery Agents, Branches & Shipment Operations

**Feature Branch**: `009-delivery-agents-branches`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "Agents = delivery agents (Android courier app, like Accurate) and sales agents. Delivery = the client's own couriers on our app + external carriers, with COD collection and settlement inside the system." Research: `specs/research/accurate-web-system.md` (ACC-01…ACC-60), `specs/research/accurate-courier-app.md` (CA-01…CA-20).
**Constitution**: v2.2.0. Principles I, III, IV, VIII, IX, X, XI, XII, XIII, XIV, XV, XVI.
**Depends on**: 001 (orders, confirmation, D17), 002 (tenants, branches, roles, numbering, workflows, notifications), 003 (carrier adapters, SMS/WhatsApp), 005 (custody sub-ledger, posting rules), 006 (charges, invoices), 007 (locations, stock), 008 (channels, sales-agent custody pattern).

## Scope in one paragraph

A tenant that enables the **التوصيل** module runs its own last-mile operation: branches and hubs, zones and routes, pickups, a warehouse, couriers on an Android app, returns, branch transfers, and the money that comes with it (COD custody, end-of-day clearance, commissions, payouts). The same shipment timeline is shown whether a parcel goes with the tenant's own courier or with an external carrier (Bosta, J&T, Mylerz, Aramex through 003). The model follows Accurate (manifests, clearance, price grid, money milestones), but the screens are grouped by **job to be done** with plain Arabic names, never internal codes (Principle XIII).

**Two operating modes** (one setting per tenant, chosen in the setup wizard):
- **«بوصّل طلباتي»** (default): a store or company delivers its own orders. The shipper is always the tenant's own store/branch.
- **«شركة شحن»** (industry template): the tenant also delivers for external shippers (merchants who are its customers), with price lists per shipper, shipper portal, payouts and requests. Phase P3 features are marked.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Dispatch confirmed orders to our own couriers (Priority: P1)

The dispatcher at «فرع المعادي» assigns today's confirmed orders to couriers by route and hands them over by scanning.

**Why this priority**: Without it nothing leaves the warehouse. It is the core of the module.

**Independent Test**: Take 30 confirmed COD orders in the hub. Assign them to courier «أحمد» (route «المعادي – دجلة») and courier «كريم» (route «حلوان»). Scan to hand over. Both couriers see their run in the app within 1 minute, and the orders show «خرجت للتوصيل» to the merchant.

**Acceptance Scenarios**:
1. **Given** 30 confirmed orders «في المخزن», **When** the dispatcher opens «توزيع على المناديب», **Then** orders are grouped by route with counts and COD totals ("المعادي – دجلة · 18 شحنة · 21,450 ج.م"), and a suggested courier per route.
2. **Given** the dispatcher scans 18 parcels into أحمد's run sheet, **When** a parcel that belongs to another route is scanned, **Then** the screen beeps, shows "الشحنة دي تبع خط حلوان – تحطها هنا برضه؟" and adds it only on confirmation.
3. **Given** the run sheet is approved («اعتمد وسلّم»), **When** أحمد opens the app, **Then** he sees 18 shipments, total COD 21,450 ج.م, and the run is «مستنيك تبدأ».
4. **Given** an order that is **not yet confirmed**, **When** anyone tries to add it to a run sheet, **Then** it is blocked with "الطلب لسه متأكدش – مينفعش يتشحن" (001 FR-030, Principle III).
5. **Given** the tenant enables «موافقة المندوب على التوصيل» (off by default, ST-168), **When** the run is sent, **Then** أحمد must accept it in the app before it turns «خرجت للتوصيل»; a refusal needs a reason and returns the parcels to «في المخزن».

### User Story 2 - Courier delivers with proof and collects COD (Priority: P1)

**Why this priority**: Delivery and cash collection are the money moments.

**Independent Test**: In the app, start the run, deliver one order fully with OTP, one partially, one refused, one postponed; all without network for 20 minutes. After reconnecting, the server shows 4 correct outcomes, custody = cash collected, and no duplicate events.

**Acceptance Scenarios**:
1. **Given** أحمد taps «ابدأ اليوم», **When** the run starts, **Then** all 18 orders turn «خرجت للتوصيل», each shopper gets a WhatsApp from the platform number in the store's voice (Principle IV, A3), and the app shows a foreground notification "التتبع شغال طول ما اليوم شغال".
2. **Given** order #10466 (COD 1,250 ج.م), **When** أحمد taps «اتسلمت», enters the 4-digit code the shopper received on WhatsApp, and confirms "استلمت 1,250 ج.م كاش", **Then** the order turns «اتسلمت», custody rises by 1,250, and the proof (OTP ok, time, GPS at that moment) is stored.
3. **Given** a 3-item order where the shopper keeps 2 items, **When** أحمد chooses «تسليم جزئي» and ticks the 2 items, **Then** the app recomputes the amount from the order lines (including quantity tiers from 008, re-evaluated per 008 rules) and collects only that; the 3rd item is a partial return.
4. **Given** the shopper refuses at the door, **When** أحمد chooses «العميل رفض», **Then** the app applies the store's D17 setting with the one shared sentence: "العميل مش هيدفع حاجة" or "العميل هيدفع الشحن بس: 50 ج.م", and the parcel becomes «متسلمتش» → return path.
5. **Given** the shopper asks to postpone, **When** أحمد picks reason «العميل طلب تأجيل الاستلام» and a date, **Then** the order turns «هنحاول تاني» with that date, and the shopper gets a WhatsApp confirming the new day.
6. **Given** no network, **When** أحمد records outcomes, **Then** each shows the badge «مستني نت – هيتبعت لوحده», and sync later preserves the original time and location of each action.

### User Story 3 - End-of-day clearance (تسوية المندوب) (Priority: P1)

**Why this priority**: Cash in couriers' hands is the biggest financial risk of COD (Principle XII).

**Independent Test**: أحمد returns with 14,300 ج.م cash and 4 parcels (2 failed, 1 partial return, 1 refused). The cashier closes his clearance in ≤ 5 minutes. Custody goes to 0, the cash box rises by 14,300, the journal entries balance, and the 4 parcels are «رجعت المخزن».

**Acceptance Scenarios**:
1. **Given** أحمد arrives at the branch, **When** the cashier opens «تسوية المناديب › أحمد», **Then** one screen shows three blocks: «الفلوس» (expected 14,300 from 13 deliveries), «الشحنات اللي راجعة» (4 expected), «العمولة» (13 × 10 = 130 ج.م), each with a counter "اتعدّ 0 من 4".
2. **Given** the cashier scans the 4 parcels and counts 14,300 cash, **When** they press «اقفل التسوية», **Then**: Dr «خزينة فرع المعادي» 14,300 / Cr «عهدة المندوب أحمد» 14,300; the parcels move to «رجعت المخزن»; the commission accrues (Dr «مصروف عمولات التوصيل» 130 / Cr «مستحقات المندوب أحمد» 130) per 005 posting rules.
3. **Given** the counted cash is 14,100 (shortage 200), **When** the cashier closes, **Then** the shortage needs a supervisor approval with a reason and posts Dr «مديونية مندوب – أحمد» 200 / Cr «عهدة المندوب أحمد» 200 (005 edge case), visible in أحمد's app statement as "عليك 200 ج.م عجز".
4. **Given** a parcel is expected back but missing, **When** the cashier closes, **Then** clearance cannot close until the parcel is marked «مع المندوب لبكرة» (carried over, counted as custody of goods) or «مفقودة» (incident workflow, approval).
5. **Given** a courier with open custody older than the alert limit (default 24 hours, ST-145), **When** the branch manager opens the dashboard, **Then** he appears in «فلوس متأخرة مع المناديب» with an «اطلب تسليم» WhatsApp action.

### User Story 4 - Statuses everyone understands (Priority: P1)

**Acceptance Scenarios**:
1. **Given** any shipment, **When** the merchant, the dispatcher or the courier looks at it, **Then** they see the same plain status label from one dictionary (Principle IX) and one line "اللي هيحصل بعد كده" (table in FR-040).
2. **Given** the merchant's order list, **When** it shows delivery progress, **Then** it uses 6 stages only («عند التاجر» · «في الطريق للفرع» · «في المخزن» · «مع المندوب» · «اتسلمت» · «مرتجع»); the 19 detailed statuses are in the shipment timeline.
3. **Given** a shipment sent with Bosta, **When** Bosta reports "Out for delivery", **Then** our timeline shows «خرجت للتوصيل» with the carrier's logo, via the 003 status mapping (Principle XIV).
4. **Given** an implementer, **When** they add a secondary status «العميل طالب يفتح الشحنة» under «متسلمتش», **Then** it appears in the app reason picker and in reports, while accounting and KPIs still use the fixed main status (CA-18).

### User Story 5 - Pickups, warehouse receive, returns and branch transfers (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a pickup request from «مخزن التجمع» for 40 parcels, 10:00–13:00, **When** it is assigned to courier «سيد» (vehicle «ربع نقل»), **Then** سيد sees it in «استلامات النهارده», scans each parcel at pickup, and a count mismatch ("38 من 40") must be explained before confirming.
2. **Given** a parcel is refused at pickup (damaged packaging), **When** سيد selects reason «شحنه مرفوضه لصعوبه نقلها», **Then** it becomes «اترفضت عند الاستلام» and the shipper is notified.
3. **Given** parcels arrive at the hub, **When** the storekeeper scans them on the «محطة المسح» in mode «استلام في المخزن», **Then** each becomes «في المخزن», and unexpected parcels go to a «شحنات مش متوقعة» tray.
4. **Given** 12 returns for store «Nour Fashion», **When** the dispatcher creates «توصيل المرتجعات» and the courier hands them over with the store's signature, **Then** they turn «رجعت للتاجر», the store can tick «رجّعها للمخزون» per item (001 FR-033), and return fees follow the tenant's return-payer rule.
5. **Given** 60 parcels from «فرع المعادي» to «فرع الإسكندرية», **When** they are scanned out (تحويل لفرع) and scanned in at Alexandria, **Then** the receiving branch sees "وصل 58 من 60 – 2 ناقصين", and the 2 stay «خارجة لفرع تاني» with an incident until resolved.

### User Story 6 - Delivery pricing and courier commission (Priority: P2)

**Acceptance Scenarios**:
1. **Given** the price list «الافتراضية» with origin «القاهرة», service «عادي», destination «الجيزة»: up to 5 kg = 60, each extra 1 kg = 10, return fee = 30, COD fee 1% above 3,000, **When** a 7 kg parcel with COD 4,000 is created, **Then** the quote shows 60 + 20 + 10 = 90 ج.م, each part explained.
2. **Given** «بوصّل طلباتي» mode, **When** a store sets zone shipping 50/60/70/75 (001), **Then** that remains the shopper's shipping price; the price list is used for internal cost and courier commission only, and the two are never confused on screen ("الشحن اللي العميل بيدفعه" vs "تكلفة التوصيل عليك").
3. **Given** courier commission list «القاهرة الكبرى»: 10 ج.م per delivered parcel, 5 ج.م per pickup, **When** a run closes, **Then** commission accrues only for delivered and picked-up parcels, and returns earn 0 unless the list says otherwise.
4. **Given** «شركة شحن» mode and shipper «متجر هدى» on list «50 ل 100 شحنة يوميا», **When** her parcel is priced, **Then** her assigned list is used, not the branch default.

### User Story 7 - Shipper statements and payouts («شركة شحن» mode) (Priority: P3)

**Acceptance Scenarios**:
1. **Given** shipper «متجر هدى» with weekly payout via InstaPay, **When** Thursday's payout run starts, **Then** her statement lists delivered COD − delivery fees − COD fees − return fees = net due, and a payout voucher is drafted for approval.
2. **Given** the shipment page, **When** anyone opens it, **Then** 4 money milestones show: «اتطلبت» → «اتحصّلت من المندوب» → «اتدفعت للتاجر» → «عمولة المندوب اتصرفت», each with date and document link.
3. **Given** the shipper portal, **When** هدى taps «اطلب تسوية» / «اطلب مرتجعاتي» / «اطلب مواد تغليف», **Then** a request is created, appears in the ops dashboard counters, and she sees its status.

### User Story 8 - Support desk and courier complaints (Priority: P3)

**Acceptance Scenarios**:
1. **Given** a shopper complains "المندوب طلب فلوس زيادة", **When** support creates a ticket linked to the shipment and courier, **Then** it is routed to the «التشغيل» department, has an SLA timer, and adds a flag to the courier's profile.
2. **Given** courier rating is enabled, **When** an order is delivered, **Then** the shopper can rate 1–5 from the WhatsApp message, and the courier's average shows on the couriers list.

### Edge Cases

- **Order cancelled while out for delivery**: the app pushes «الطلب اتلغى – متسلموش» (CA-16); the parcel joins the return path; no COD expected.
- **Delivered offline after the order was cancelled**: the delivery and the cash are kept as they happened, with the original time. The order becomes «اتسلّم» with the mark «حصل تعارض», the cash counts in custody, and the dispatcher closes the mark with a reason (audited).
- **Merchant edits COD amount after dispatch**: allowed only with a reason; the courier gets a push and must acknowledge the new amount before delivering.
- **Shopper asks to change the address**: the courier records «العميل طلب تغيير العنوان»; the new address needs dispatcher approval and may change the route.
- **Store enters «قيد المراجعة» or «المتجر مقفول»** mid-run: assigned runs finish; no new assignments for that store (Principle VI).
- **Courier's phone lost with offline actions**: unsynced actions are lost; the clearance shows "شحنات ملهاش نتيجة" and the supervisor records outcomes manually with a reason (audited).
- **Same action synced twice** (retry): idempotent; one event only.
- **Courier deactivated with open custody**: deactivation is blocked until custody and goods are 0 ("أحمد معاه 3,200 ج.م و 2 شحنة – اقفل تسويته الأول").
- **Duplicate receiver phone within the window** (ACC-55): new shipment flagged «ممكن تكون مكررة», needs confirmation.
- **Non-cash payment at the door** (card on the machine, Fawry, wallet, InstaPay): does not raise cash custody; waits in «لسه ما وصلتش البنك» until it is matched to the bank (005 FR-032).
- **The admin turns a payment method off during a run**: shipments already on a run sheet keep the methods they left with; new run sheets do not show it.
- **The code message was not delivered on any channel**: the dispatcher sees «الكود ما وصلش», and the courier uses the signature-and-photo path.
- **Carrier status with no mapping**: shown as «حالة من شركة الشحن: …» under the last known stage; an alert goes to the implementer to map it.
- **GPS denied** on the phone: the run can start; proofs record "الموقع مش متاح"; the platform admin may require GPS for delivery proof (ST-061).
- **Back-dated manifests**: only with permission and only within the open fiscal period (005).
- **Partial delivery of a tiered order**: the unit price of kept items follows 008's partial-return rule; the app shows the recomputed amount before collection.
- **Failed delivery 3 times**: after the tenant's maximum attempts (default 3), the next step is forced to «هترجع للتاجر».

---

## Requirements *(mandatory)*

### Functional Requirements

**Network: branches, zones, routes, services**
- **FR-001**: Branches (002) MUST support the hub role: code, address, default price list, main flag, cash boxes, warehouse sections. Every shipment carries an **origin branch** and a **current branch**. An optional «فصل الفروع» setting (off by default, ST-169) isolates branches from each other (row-level, Principle XV).
- **FR-002**: Zones MUST be a 2-level hierarchy (governorate → area), each area linked to a serving branch. Egypt seed: 27 governorates with main areas; Gulf market packs later.
- **FR-003**: Routes («خطوط السير») MUST group areas, with an optional vehicle and default courier. Overlapping areas across routes show a warning.
- **FR-004**: Service types MUST be configurable (e.g. «عادي» 2 days, «سريع» same day), each with delivery days and revenue/expense account mapping (005).

**Pricing and charges**
- **FR-010**: Delivery price lists MUST be a grid: origin (branch/governorate) × service → destination row with: base weight, base fee, extra-weight step and price, return fee, COD fee (fixed or %) with a threshold and step. Lists have validity dates and a default.
- **FR-011**: Price lists MUST be assignable per branch (default) and, in «شركة شحن» mode, per shipper; volume-tier lists (e.g. «اقل من 50 شحنة يوميا») are just named lists assigned by the implementer.
- **FR-012**: Volumetric weight MUST use a configurable dimension factor (default 5,000 cm³ per kg, ST-075); chargeable weight = max(actual, volumetric).
- **FR-013**: Price type MUST be stored per shipment: COD «شامل الشحن» or «غير شامل الشحن».
- **FR-014**: Surcharges and tax on delivery fees MUST come from 006 charges (percent/fixed, optional), not a separate engine.
- **FR-015**: The **return-payer rule** MUST be a per-shipper setting with the 6 options (sender pays all / no charge / sender pays part / receiver paid shipping / receiver paid part / partial return). In «بوصّل طلباتي» mode the shopper side is governed by D17 only; the return cost is recorded as the store's own delivery cost.
- **FR-016**: Every computed fee MUST be shown as a breakdown ("أساسي 60 + وزن زيادة 20 + تحصيل 10") wherever a fee appears.

**Pickup and intake**
- **FR-020**: Pickup requests MUST have shipper, address, time window, expected count, vehicle, courier, and optional courier acceptance. Shippers can request pickups from their portal (P3).
- **FR-021**: Shipments MUST be creatable from: confirmed orders (automatic, 001/008), manual entry (simple and advanced form), Excel import with row-level validation report, and integration entries (003).
- **FR-022**: Request types MUST include full delivery, partial delivery, exchange (طرد مقابل طرد) and reverse pickup (استرجاع طرد). The last two can start from a request that the shopper made and the merchant accepted (001 FR-084).
  - **Exchange with a price difference:** the courier sees both parcels and one line: «العميل هيدفع فرق 150 ج.م» or «المتجر هيرجّع للعميل 100 ج.م». A difference the customer owes is collected with the door payment methods (FR-069). A difference owed to the customer is returned by the store after the old item is received, and the courier pays no cash (default, ST-154). The new parcel is handed over only when the old one is received. An exchange belongs to the original order, so there is no second order fee (Principle I). *From the review of 2026-12-22 (FL-05).*
- **FR-023**: Barcode batches MUST let the tenant pre-print waybill labels per shipper; scanning a pre-printed label at pickup links it to the shipment.
- **FR-024**: Waybill printing MUST support A6/A4 and thermal templates from the 006 designer, with QR/barcode, and bulk «استلم واطبع».
- **FR-025**: The receiver-phone duplicate window (configurable hours, off until set, ST-015) MUST flag possible duplicates.

**Manifests: the single movement document**
- **FR-030**: Every physical movement MUST be a **manifest**: header (branch, courier/route if relevant, date, notes) → scanned parcels → approve. Approval moves all its parcels to the manifest's target status atomically and notifies the courier/shipper.
- **FR-031**: Manifest types MUST be (plain names shown to users; codes are internal): «استلام من التاجر» (pkm), «تجهيز» (prp), «استلام في المخزن» (rits), «تسليم للمندوب» (std), «كشف توصيل» (otd), «إعادة توصيل» (htr), «قرار إرجاع» (rts), «استلام اللي متسلمش» (rcv), «توصيل المرتجعات» (otr), «تسليم المرتجعات للتاجر» (rtrn), «تحويل لفرع» (bmt), «استلام من فرع» (bmr).
- **FR-032**: One **«محطة المسح» (scan station)** screen MUST serve all manifest types: the user picks a job («استلام» / «توزيع» / «مرتجعات» / «تحويل»), scans, and the system proposes the manifest type from context. Unexpected, duplicate or wrong-branch scans get a sound + plain message.
- **FR-033**: «من قائمة» MUST create a new manifest from a previous one (e.g. today's undelivered → tomorrow's re-delivery).
- **FR-034**: Branch transfers MUST reconcile scan-out vs scan-in and open an incident for every missing or extra parcel.
- **FR-035**: Warehouse sections and a scan-based stocktake («جرد») MUST exist per branch; the stocktake result lists missing and unexpected parcels. Fulfilment (prepare from merchant stock) uses 007 locations.

**Statuses and reasons**
- **FR-040**: The system MUST use exactly these 19 main statuses, each with one label and one "what happens next" line from the shared dictionary:

| # | Our status | Accurate | Merchant stage | «اللي هيحصل بعد كده» |
|---|---|---|---|---|
| 1 | اتطلب شحنها | PKR | عند التاجر | هيتحدد مندوب يستلمها |
| 2 | مستنية استلام تاني | PKH | عند التاجر | المندوب هيرجع يستلمها في الميعاد الجديد |
| 3 | المندوب رايح يستلمها | PKM | عند التاجر | هتتسلم النهارده |
| 4 | اتسلمت من التاجر | PKD | في الطريق للفرع | هتوصل الفرع وتتسجل في المخزن |
| 5 | اترفضت عند الاستلام | RJCT | عند التاجر | يتصلّح السبب ويتطلب استلام تاني |
| 6 | بتتجهّز | PRP | في المخزن | هتتغلف وتبقى جاهزة للتوزيع |
| 7 | اتجهزت | PRPD | في المخزن | هتتوزع على مندوب |
| 8 | في المخزن | RITS | في المخزن | هتخرج مع أول مندوب على خطها |
| 9 | رايحة للمندوب | STD | مع المندوب | المندوب هيستلمها ويبدأ يومه |
| 10 | خرجت للتوصيل | OTD | مع المندوب | المندوب هيكلم العميل قبل ما يوصل |
| 11 | اتسلمت | DTR | اتسلمت | الفلوس مع المندوب لحد ما يسلّمها للخزنة |
| 12 | متسلمتش | DEX | مع المندوب | هتتحدد: نحاول تاني ولا ترجع |
| 13 | هنحاول تاني | HTR | في المخزن | هتخرج تاني في الميعاد المحدد |
| 14 | رجعت المخزن | RCV | في المخزن | هنقرر: محاولة تانية ولا ترجع للتاجر |
| 15 | هترجع للتاجر | RTS | مرتجع | هتتجمع مع مرتجعات نفس التاجر |
| 16 | في الطريق للتاجر | OTR | مرتجع | المندوب هيسلّمها للتاجر ويمضّيه |
| 17 | رجعت للتاجر | RTRN | مرتجع | خلصت · رسوم الإرجاع (لو فيه) في كشف الحساب |
| 18 | خارجة لفرع تاني | BMT | في الطريق للفرع | هتتسجل لما الفرع التاني يمسحها |
| 19 | وصلت الفرع | BMR | في المخزن | هتدخل مخزن الفرع الجديد |

- **FR-041**: Allowed transitions MUST be enforced by a state machine; manual status edits are a permission with a reason, logged (Principle VIII). «حذف آخر حركة» is a separate permission.
- **FR-042**: Tenants MAY add **secondary statuses** under a main status (CA-18); reports and accounting always use the main status.
- **FR-043**: Reasons MUST be typed lists: «أسباب عدم التسليم» (13 default reasons, cleaned from the 16 in Accurate; they include «التاجر طلب إلغاء») and «أسباب رفض الاستلام» (4 default reasons). The default lists are the ones drawn in OP-20, and both are editable (ST-064, ST-065). Reasons are soft-deleted (history keeps them). Each reason maps to a next step (retry / return / cancel).
- **FR-044**: A maximum attempts setting (default 3, ST-063) MUST force the return path after the last failed attempt.

**Courier app (Android) – folds in CA-01…CA-20**
- **FR-050**: One tenant-aware Android app for all agents, with tabs by role (002 FR-006; sales tabs in 008 FR-022), Arabic RTL first with English; tenant chosen by company code at first login; phone + password and optional 4-digit PIN; the admin can disable a courier and end the session at once; forced-update and kill switch per tenant (ST-170); delete-account flow; no ad-ID (CA-01, CA-02, CA-19).
- **FR-051**: Home shows today only: to pick up, to deliver, delivered, failed, **cash with me**, commission today (CA-03).
- **FR-052**: Pickups: accept/reject with reason, scan to confirm per parcel, bulk actions, count mismatch explanation (CA-04).
- **FR-053**: Run: ordered list, drag to reorder, "رتّب بالمسافة", one tap «ابدأ اليوم» marks all out for delivery and triggers the shopper WhatsApp (CA-05).
- **FR-054**: Shipment card shows only: name, phone with call/WhatsApp buttons, address + map pin, COD amount, open-parcel allowed flag, pieces, notes (CA-06).
- **FR-055**: Outcomes: delivered (full / partial by item), not delivered (reason + retry date or return), refused (applies D17 sentence and amount), with collected amount ≤ due and a payment method from the list the platform admin configures (FR-069; CA-07, CA-08). One delivery MAY be paid with more than one method; the parts add up to the collected amount.
- **FR-056**: Calls made from the app's call button are logged as attempt events (time, duration if the OS returns it). The app MUST NOT request READ_CALL_LOG or any SMS permission (CA-09).
- **FR-057**: Offline queue: every action is stored locally with its original time and GPS, synced idempotently, with the «مستني نت – هيتبعت لوحده» badge and a "كل حاجة اتبعتت" confirmation (CA-11). Proof with the delivery code works offline (FR-065a).
- **FR-058**: Returns: bulk return to the hub or the shipper with piece counts and fees per rule (CA-12). Branch transfer scan-out/scan-in with a mismatch report (CA-17).
- **FR-059**: «فلوسي» screen in plain words: «استلمت النهارده – سلّمت للخزنة – معاك دلوقتي – عمولتك – عليك (عجز)»; history by day; the accountant view is a separate web screen (CA-13, CA-14).
- **FR-060**: Push notifications: new assignment, address changed, order cancelled, COD amount changed, clearance approved/rejected (CA-16). Every status in the app shows its "what next" line (CA-15).
- **FR-061**: 44 px tap targets, 16 px body, primary actions at the bottom for one-hand use, high-contrast mode for sunlight, WCAG AA (CA-20, Principle X).

**Proof of delivery, location and privacy**
- **FR-065**: Proof of delivery MUST be configurable by the platform admin per market and per payment type: any combination of delivery code, signature, photo and GPS stamp. Default: delivery code for COD of **2,000 ج.م or more**, photo for "left with doorman".
  - **Limit:** the platform admin sets it to «كل الطلبات», «من مبلغ» (default 2,000 in Egypt) or «مقفول» (ST-058). Accounts see it read-only. The admin MAY override it per company with a required reason (audited). *Founder decision 2026-12-22; replaces the 2026-12-21 rule that let each account change it.*
  - **Channels:** WhatsApp (from the platform number), SMS and email. The admin turns each one on or off per market and sets the order. If a message is not delivered, the next channel is tried. Email is used only when the order has an email address. At least one channel stays on while the code is on.
  - **Sending:** the code is created when the shipment is put on a run sheet, and sent when the run starts. The courier never sees the code.
- **FR-065a**: The delivery code MUST be checkable with no network. The data that checks it downloads with the run sheet, as a salted hash per shipment, never the code itself. The app allows 3 wrong attempts per shipment (default, ST-060), counted on the phone; it then asks for a signature and a photo, and the delivery is marked «محتاج مراجعة» for the dispatcher. The server checks the result again on sync. A shipment added to the run while the phone is offline has no check data and follows the same signature-and-photo path. Check data is kept in the phone's encrypted storage and erased when the run closes. A 4-digit code can still be guessed on a tampered phone, so the dispatcher report lists couriers with unusual offline code results. *Founder decision 2026-12-22.*
- **FR-066**: GPS MUST be recorded only (a) at proof/outcome events and (b) while a run is active, with a visible foreground notification; never outside a shift (CA-10, ACC-32). The dispatcher map shows live positions during runs only; trails are kept for a set time (default 30 days, ST-146).
- **FR-067**: Couriers MUST only ever receive orders past their charge moment (Principle I): confirmed on WhatsApp or by the merchant, revealed, card-paid, changed from card to cash where that counts as confirmation (ST-180), manual (charged at creation), or sales-agent / B2B / marketplace orders that reached «مؤكد»; the recipient phone and address appear only on shipments assigned to that courier, only until the shipment closes + **7 days** (default decided 2026-12-21, ST-014), after which the app shows «البيانات اتقفلت». Every view of recipient data in the web ops screens is logged (Principles III, VIII).
- **FR-069**: Payment methods at the door MUST be a list the platform admin manages per market (Principle XVI, ST-062): add, edit, reorder, turn on or off. Launch list for Egypt: كاش, كارت على الماكينة, فوري, محفظة موبايل, إنستاباي. Each method has:
  - name and icon, on/off, smallest and largest amount;
  - kind: **كاش مع المندوب** (raises custody) or **مش كاش** (does not);
  - what the courier must enter: nothing, a reference number, or a photo of the receipt;
  - whether it works with no network;
  - the account it is posted to and whether it is matched to the bank (005 FR-013, FR-032).
  The money goes to the company's own account with the provider, never to the platform (Principle V). At least one method stays on. *Founder decision 2026-12-22.*
- **FR-068**: «إخفاء بيانات المندوب عن التاجر» and «إخفاء رقم الراسل» MUST be settings (ACC, «شركة شحن» mode).

**Money: custody, clearance, commission, payouts**
- **FR-070**: Each courier MUST have a custody sub-ledger (005 FR-021), created automatically. It is the one account of the agent record (002 FR-006), shared with sales collections. COD paid with a «كاش مع المندوب» method increases custody at the delivered event; «مش كاش» methods do not (FR-069).
- **FR-071**: **Courier clearance** («تسوية المندوب») MUST be one document per courier per run/day that links: cash counted vs expected (delivery cash, change money and any sales collections by the same person), parcels returned vs expected (rcv/rits), and commission earned; it closes only when all three match or differences are approved. Closing posts entries per 005 (cash box ← custody; shortage → receivable from courier with approval; overage → suspense with approval).
- **FR-072**: Cash boxes («الخزن») MUST have per-user access and allowed operations (005); clearance can only go to a cash box the cashier may use.
- **FR-073**: Commission lists MUST support per zone: fixed per delivered parcel or % of delivery fee, pickup commission, and optional return commission; accrual on clearance; payout by voucher or auto-payout flag; export for payroll (005 hook).
- **FR-074**: Pending-settlement views MUST exist: «فلوس لسه مع المناديب» (by courier, aging, last hand-over) and, in «شركة شحن» mode, «اتحصّلت ولسه متدفعتش للتجار».
- **FR-075**: Every shipment MUST show 4 money milestones with dates and document links: «اتطلبت» → «اتحصّلت من المندوب» → «اتدفعت للتاجر» (in «بوصّل طلباتي» mode: «دخلت الخزنة») → «عمولة المندوب اتصرفت».
- **FR-076** (P3): Shipper payouts MUST compute net due (COD collected − delivery − COD − return fees ± adjustments), support methods bank / Vodafone Cash / InstaPay / cash at office and schedules weekly / bi-weekly / monthly, and draft payout vouchers for approval; the shipper statement is printable and shareable on WhatsApp.
- **FR-077** (P3): Credit shippers (payment type آجل) MUST get periodic invoices from 006; card-paid shipments link to the e-payment log (003/005).
- **FR-078**: Change money before the run («صرف فكة للمندوب») MUST be a setting, closed by default (ST-153). When it is open, the cashier gives the courier an amount up to the limit, and the courier accepts it in the app. It is added to the courier's custody (Dr «عهدة المندوب» / Cr «الخزنة») and to the expected cash in FR-071, so the clearance shows «تحصيل + فكة = المتوقع». Reports show it separately from collected cash. *From the review of 2026-12-22 (FL-03).*
- **FR-079**: Changing a run after it started: the dispatcher MAY add a shipment, or move the undelivered ones to another courier, with a reason (switch, ST-155). A parcel stays with the first courier until the second one scans it. Money already collected stays in the first courier's custody. Both couriers get a message, and both runs keep the history. *From the review of 2026-12-22 (FL-04).*

**External carriers**
- **FR-080**: A shipment's carrier MUST be either «مندوبينا» or a connected carrier (003). Both use the same status contract (FR-040) via a mapping table per carrier; the merchant sees one timeline.
- **FR-081**: Assignment rules MAY route automatically (e.g. areas outside our routes → Bosta; COD > 10,000 → own courier) — configured by the implementer (Principle XI).
- **FR-082**: Carrier COD settlements are reconciled per 005 FR-022; carrier delivery costs feed the same cost reports as own couriers, so «تكلفة التوصيل للطلب» is comparable.

**Shipper portal, requests, support**
- **FR-090** (P3): Shipper portal: create shipments, bulk upload, pickups, track, statement, requests: «اطلب تسوية», «اطلب مرتجعاتي», «اطلب مواد تغليف»; self-registration with approval queue (002).
- **FR-091** (P3): Support desk: tickets linked to shipment/shipper/courier, departments, teams, SLA, account-manager teams per shipper and per courier. Delivered as the «الدعم والشكاوى» module in the 002 catalogue.
- **FR-092**: Courier rating (setting) from the shopper's delivered WhatsApp; complaints about a courier are tickets with a courier flag.

**Notifications, reports, audit**
- **FR-095**: Delivery events MUST be registered in the one notification matrix (002 FR-025), with default recipients and channels. It defines, per event (created, picked up, in hub, out for delivery, delivered, failed, retry scheduled, returning, returned, manifest approved, pickup request created/updated, clearance closed, payout made), the recipients (shipper, shopper, courier, staff) and channels (in-app, push, WhatsApp via the official API, SMS, email), with editable templates in AR/EN. The channels come from 003. Shopper messages for own-store orders always go through the platform WhatsApp number (Principle IV).
- **FR-096**: The shipment page MUST have tabs: timeline (all movements with manifest, courier, branch, reason, fees), calls/attempts, proofs, money, audit log, integration log.
- **FR-097**: Lists MUST show 4 visible filters (status, date, courier, area) + search that understands shipment code and phone + saved views + column chooser + Excel export (permissioned, masked per Principle III).
- **FR-098**: Delivery KPIs MUST be governed metrics in 004: success rate first attempt, attempts per delivery, average delivery time by zone, COD outstanding and aging, cash held > 24h, returns rate by reason, courier productivity, cost per delivered order (own vs carrier).
- **FR-099**: Back-dating of shipments and manifests MUST be a permission + setting, limited to the open period.

### Key Entities

- **Branch / Hub**: code, address, main flag, default price list, cash boxes, warehouse sections, serving areas.
- **Zone (Governorate, Area)**: name AR/EN, parent, serving branch.
- **Route**: name, areas, vehicle, default courier, active.
- **Service type**: name, delivery days, accounts.
- **Price list / Price row**: origin, service, destination, base weight, base fee, extra step, extra price, return fee, COD fee rule (type, threshold, step); validity; assignments (branch, shipper).
- **Shipper** («شركة شحن» mode): tenant customer with price list, return-payer rule, payment types, payout method and schedule, portal users.
- **Shipment**: code, order link (001/008), shipper, origin/current branch, service, request type, weight/dimensions/pieces, COD amount, price type, payment type, receiver (masked per III), status, secondary status, attempts, carrier, fees breakdown, money milestones.
- **Shipment event**: status from/to, time (device and server), branch, manifest, courier, reason, GPS, proof refs, actor.
- **Manifest**: type, code (002 numbering), branch, courier, route, status (draft/approved), lines (shipment, scan time, result).
- **Pickup request**: shipper, address, window, expected count, vehicle, courier, acceptance, status.
- **Courier**: the delivery part of the agent record (002 FR-006): route, commission list, rating, consent flags.
- **Proof of delivery**: type (OTP/signature/photo/GPS), value ref, time, location.
- **Clearance**: courier, date, cash box, expected vs counted cash, expected vs returned parcels, commission, differences, approvals, journal link, closed flag.
- **Commission list / rule**: zone, type (fixed/%), amount, pickup amount, return amount.
- **Reason**: type, label AR/EN, next step, active (soft delete).
- **Incident**: type (missing parcel, shortage, transfer mismatch, damage), links, owner, resolution.
- **Shipper request** (P3): type (payout/return/packaging), status, links.
- **Ticket** (P3): subject, department, team, shipment/shipper/courier links, SLA, status.

## Success Criteria *(mandatory)*

- **SC-001**: A dispatcher hands 100 parcels to 5 couriers by scanning in ≤ 5 minutes.
- **SC-002**: A courier records a delivery with OTP and cash in ≤ 20 seconds; a first-time courier completes a 10-parcel test run without training (5 of 5 testers).
- **SC-003**: A cashier closes a clearance of 40 deliveries and 6 returns in ≤ 5 minutes.
- **SC-004**: Courier custody per the sub-ledger equals cash COD collected, plus change money received (FR-078) and cash sales collections by the same person (008 FR-024), minus cash handed over and approved shortages (FR-071), with 0 difference in all tests; the trial balance balances after every clearance.
- **SC-005**: 100% of offline actions sync with original time and location, with 0 duplicates in a 500-action chaos test (network on/off, app killed).
- **SC-006**: 100% of shipment statuses shown to merchants carry a "what next" line; merchants answer "فين شحنتي وإيه اللي جاي؟" correctly from the order page in 5 of 5 tests.
- **SC-007**: The released app's permission list contains no call-log, SMS or background-location-outside-run permission usage (store listing audit).
- **SC-008**: Own-courier and carrier shipments appear in one timeline and one cost report, with 0 unmapped carrier statuses older than 24 h in production.

## Assumptions

- Couriers use Android phones (Android 8+). An iOS courier app is out of scope.
- The delivery code uses the platform WhatsApp number, and the platform SMS and email connectors (003 FR-016), in the order the admin sets.
- «شركة شحن» mode (US7, US8, FR-076, FR-077, FR-090, FR-091) is P3; the model supports it from day one so no schema change is needed later.
- Number masking/proxy calls (shopper sees a masked number) is phase 2; at launch the app opens the normal dialer.
- Egypt zone seed data is prepared once by the implementer team and shipped as a template (002 templates).
- Payroll is out of scope; commissions are exported (005 hook).

**Defaults decided 2026-12-21 (all are settings, 010; who may change each one is in the settings catalogue):**
- «شركة شحن» mode is **P3**, not needed at launch (model supports it from day one).
- Recipient data locked **7 days** after the shipment closes.
- Maximum delivery attempts before forced return: **3**.
- Proof of delivery: code required for COD **≥ 2,000 ج.م** (sample value per market; set or turned off by the platform admin only, 2026-12-22).
- Courier commission **10 ج.م per delivered parcel, 5 ج.م per pickup** are **sample values** in the Egypt template; each tenant sets its own.
- Couriers receive only orders whose fee was charged under Principle I: confirmed, revealed, card-paid, or manual orders (charged at creation).

## Information Architecture

**Ops web (tenant, role-based home):**
1. الرئيسية: today's numbers (to pick up, in hub, out, delivered, failed), «فلوس مع المناديب», «مستني موافقتك», alerts.
2. الشحنات: list (6-stage tabs), shipment page, create, import.
3. الاستلام: pickup requests, «استلام من التاجر», «استلام في المخزن».
4. التوزيع: «توزيع على المناديب», run sheets, live map (runs only).
5. المرتجعات: «اللي متسلمش», «قرار إرجاع», «توصيل المرتجعات».
6. الفروع والتحويل: transfers out/in, incidents, stocktake.
7. محطة المسح: one scan screen for all jobs.
8. الفلوس: «تسوية المناديب», «فلوس لسه مع المناديب», commissions, (P3) shipper payouts and statements.
9. المناديب: couriers, routes, commission lists, ratings, complaints.
10. الإعدادات (implementer/admin): zones, services, price lists, reasons, secondary statuses, proof rules, notifications matrix, modes.

**Courier app (bottom tabs):** النهارده · استلامات · توصيلات · فلوسي · حسابي.

## Screens to design

### Ops web

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| W1 | Delivery home | Today at a glance | 5 stage tiles, «فلوس مع المناديب» with aging, approvals, alerts, quick actions (امسح · وزّع · سوّي) | first-day (setup checklist), loading skeleton per tile | each tile says what it counts |
| W2 | Shipments list | Find any parcel | 6-stage tabs, 4 filters, smart search, saved views, column chooser, bulk actions, export | empty (teach: "الطلبات المأكدة بتظهر هنا لوحدها"), masked data | status chip + "what next" on hover |
| W3 | Shipment page | Everything about one parcel | header with status + next line, 4 money milestones, stage progress, tabs (timeline, attempts, proofs, money, audit, integration) | carrier shipment (logo), closed data locked | each milestone explains itself |
| W4 | Create shipment | Manual / phone orders | simple form (default) with "advanced" toggle, live fee breakdown, duplicate-phone warning | validation inline | field help on weight/volumetric |
| W5 | Import shipments | Bulk create | template download, upload, row validation report, fix-and-retry | partial success | sample file |
| W6 | Pickup requests | Plan pickups | list by window, assign courier/vehicle, acceptance status | courier rejected (reason) | — |
| W7 | Scan station | All physical moves | job picker (استلام/توزيع/مرتجعات/تحويل), big scan input, running counter, expected vs scanned, sounds, approve | wrong-branch, duplicate, unexpected, offline scanner | "امسح الباركود أو اكتب الكود" |
| W8 | Dispatch board | Assign runs | routes with counts and COD, suggested courier, drag parcels, capacity hint, approve & notify | courier at capacity, unconfirmed order blocked | "الشحنة دي تبع خط…" |
| W9 | Run sheet (manifest) | One courier's run | header, parcels, progress live, print | courier didn't accept yet | — |
| W10 | Live map | Where are runs | couriers during runs only, last event, delays | no active runs (explains privacy rule) | legend |
| W11 | Undelivered & returns | Decide the next step | grouped by reason, bulk «حاول تاني بكرة» / «رجّع للتاجر», attempts count | max attempts reached | reason → next step shown |
| W12 | Branch transfer | Move between branches | scan out, in-transit list, scan in, mismatch incident | partial arrival | — |
| W13 | Stocktake | Count the hub | section picker, scan, missing/unexpected result | — | — |
| W14 | Courier clearance | Close the day | three blocks (cash, parcels, commission) with counters, difference flow with approval, close & print | shortage/overage, parcel missing, carried over | "اقفل لما الأرقام تتطابق" |
| W15 | Cash with couriers | Control risk | couriers × custody × aging × last hand-over, «اطلب تسليم» | none open (celebrate) | colour by aging |
| W16 | Couriers list + courier page | Manage couriers | profile, route, commission, custody, devices, rating, complaints, deactivate (guarded) | deactivation blocked by custody | — |
| W17 | Routes & zones | Map the area | zone tree, route editor with map, overlap warnings | — | — |
| W18 | Price lists | Delivery pricing | grid editor (destinations × columns), "جرّب سعر" calculator, assignments | missing destination row | each column explained |
| W19 | Commission lists | Pay couriers | per-zone rules, preview on last month | — | plain-language summary |
| W20 | Delivery settings | Configure | mode, proof rules (delivery code and payment methods read-only: the platform admin controls them), max attempts, reasons, secondary statuses, return-payer default, acceptance settings, retention | — | implementer-only section marked |
| W21 | Notification matrix | Who hears what | events × recipients × channels grid, template editor AR/EN, preview | channel not connected (link to 003) | — |
| W22 (P3) | Shipper statements & payouts | Pay shippers | due list by schedule, statement, payout voucher, method | — | — |
| W23 (P3) | Shipper portal | Self-service | create/track, pickups, statement, requests | registration pending | — |
| W24 (P3) | Support desk | Tickets | inbox, ticket page with links, SLA, teams | — | — |

### Courier app

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| C1 | Company code + login | Enter | company code, phone, password, PIN setup | wrong code, disabled courier | "الكود من الشركة اللي شغال معاها" |
| C2 | النهارده (home) | My day | counters, «معاك دلوقتي» cash, commission today, «ابدأ اليوم» | no run yet, offline banner, sync pending | big buttons |
| C3 | Accept run / pickup | Confirm work | list summary, accept / reject with reason | — | — |
| C4 | Pickups list + pickup | Collect from shipper | address, window, scan parcels, count mismatch | 38 of 40 | — |
| C5 | Deliveries list | Run | ordered cards, reorder, «رتّب بالمسافة», filters (remaining/done/failed) | all done (celebrate + "روح سلّم الفلوس") | — |
| C6 | Shipment card | Do the delivery | name, call/WhatsApp, map, COD, open-parcel flag, pieces, notes, actions at bottom | data locked after close | status "what next" |
| C7 | Deliver (full/partial) | Record success | item ticks for partial, amount recomputed, payment method, proof steps (OTP/signature/photo) | code wrong, code checked offline, 3 wrong attempts, code not delivered | "اطلب من العميل الكود اللي وصله" |
| C8 | Not delivered | Record failure | reason list, retry date or return, refused (D17 sentence + amount) | max attempts reached | each reason shows its next step |
| C9 | Returns | Hand back | bulk scan, piece counts | — | — |
| C10 | Branch transfer | Carry between branches | scan out/in, mismatch | — | — |
| C11 | فلوسي | My money | استلمت · سلّمت للخزنة · معاك دلوقتي · عمولتك · عليك, history by day | shortage shown with reason | plain Arabic, no accounting terms |
| C12 | Notifications | Updates | assignment, address change, cancel, COD change (must acknowledge), clearance result | — | — |
| C13 | حسابي | Profile | language, high-contrast, device, delete account, help | — | — |
| C14 | Sync status | Trust offline | queued actions list, last sync, «ابعت دلوقتي» | all sent | "كل حاجة اتبعتت" |

---

## Traceability

### Accurate features (ACC) → requirement

| ACC | Where | ACC | Where | ACC | Where |
|---|---|---|---|---|---|
| 01 | FR-001 | 21 | FR-077, 003, 005 | 41 | FR-070, 005 FR-021 |
| 02 | FR-040, FR-042 | 22 | FR-075 | 42 | 005 |
| 03 | FR-043 | 23 | FR-096 | 43 | 005 |
| 04 | FR-030, FR-031 | 24 | FR-096, FR-098 (004) | 44 | FR-072, 005 |
| 05 | FR-033 | 25 | FR-021 | 45 | 005, 006 |
| 06 | FR-022, FR-055 | 26 | FR-021, 003 | 46 | 005, 004 |
| 07 | FR-015 | 27 | FR-023 | 47 | FR-071, 005 FR-010 |
| 08 | FR-010, FR-011 | 28 | FR-024 | 48 | FR-004 |
| 09 | FR-014, 006 | 29 | FR-035 | 49 | 002 (numbering for manifests) |
| 10 | FR-012 | 30 | FR-020 | 50 | 002 (reasons FR-043) |
| 11 | FR-013 | 31 | FR-020, US1-5 | 51 | 002 |
| 12 | FR-055, FR-077 | 32 | FR-066 | 52 | 006, 003 |
| 13 | FR-070, FR-073 | 33 | FR-092 | 53 | 005 (wallet) |
| 14 | FR-003, FR-073 | 34 | FR-090, 002 | 54 | FR-035, 007 |
| 15 | FR-071 | 35 | 006, 008 | 55 | FR-025 |
| 16 | FR-071 | 36 | FR-090 | 56 | FR-099 |
| 17 | FR-074 | 37 | FR-091 (NEW module) | 57 | FR-020…FR-025, 002 |
| 18 | FR-076 | 38 | FR-095, 002 | 58 | W1, FR-098 |
| 19 | FR-073 | 39 | FR-095 | 59 | FR-098 (004) |
| 20 | FR-077, 006 | 40 | FR-095, 003 | 60 | FR-097 |

Coverage: 60 of 60 mapped (51 to a 009 FR or screen; 9 owned by another spec and referenced: 35, 42, 43, 45, 46, 49, 51, 52, 53).

### Courier app (CA) → requirement

| CA | FR | CA | FR | CA | FR | CA | FR |
|---|---|---|---|---|---|---|---|
| 01 | FR-050 | 06 | FR-054, FR-067 | 11 | FR-057 | 16 | FR-060 |
| 02 | FR-050 | 07 | FR-055, FR-065 | 12 | FR-058 | 17 | FR-058, FR-034 |
| 03 | FR-051 | 08 | FR-055 | 13 | FR-059, FR-070 | 18 | FR-042, FR-043 |
| 04 | FR-052 | 09 | FR-056 | 14 | FR-059 | 19 | FR-050 |
| 05 | FR-053 | 10 | FR-066 | 15 | FR-060 | 20 | FR-061 |

Coverage: 20 of 20.
