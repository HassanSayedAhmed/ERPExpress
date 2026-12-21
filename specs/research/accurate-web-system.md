# Research: Accurate "Prime Zone" web admin (shipping-company system)

**Studied**: 2026-12-21, read-only, in the founder's signed-in browser session at `prime.lg.accuratess.com/admin`. Product footer: «برايم زون تطوير أكيوريت (5.4.0)».
**Method**:
- Expanded every sidebar group and opened each list page.
- Opened "add" forms only to read their field labels, then left them without saving.
- Opened dropdowns only to read their options.
- Nothing was saved, submitted, approved, deleted or sent.
- No personal data is recorded here: no names, phones, addresses or money tied to a person. The data in this environment is demo data (one shipment, a few customers).

**Companion**: [accurate-courier-app.md](accurate-courier-app.md) (static study of the courier Android app). Section 4 below corrects two status-code guesses made there.

---

## 1. Overview

### Purpose
Accurate is a white-label system for last-mile courier companies. It covers the full cycle, end to end:
- **Operations**: shipments, pickups, warehouse, manifests, couriers, branch transfers, returns.
- **Money**: COD collection from couriers, merchant payouts, courier commissions, credit invoices.
- **Accounting**: a complete general ledger.
- **Support desk**: complaints, plus a merchant self-service portal.

### Tenant model
- Each courier company is a tenant with its own sub-domain. Here the tenant is "Prime Zone", on the `prime.lg.` host.
- The courier app logs in with a company code (see the APK study).
- A tenant's own identity lives in Master data → «بيانات الشركة» (company profile).

### Branches
- Branches are first-class. Each branch has: name, code, phone, address, fax, a default price list, a "main branch" flag, and an active flag.
- Almost every record carries a branch, and shipment records carry two:
  - «فرع المنشأ»: the origin branch.
  - «الفرع الحالى»: the branch currently holding the shipment.
- Branches can be isolated from each other with the «فصل الفروع» setting.
- Shipment edits can be limited to the origin branch, the current branch, or both («تعديل الشحنة بواسطة»).

### Roles
- Roles are typed by user type:
  - موظف: staff
  - عميل: customer, meaning the merchant
  - مندوب: courier
- Seeded roles: Admin, Accountant, Data Entry, Operation, Customer, Delivery Agent.
- Roles can have sub-roles («الأدوار الفرعية») and a base role («الدور الاساسي»).
- Users carry: username, role, linked customer account or linked courier account, an expiry date («ينتهي في»), and an active flag.

### Three front-ends, one back-end
1. The admin web app (this study).
2. The merchant ("customer") web portal, with self-registration approved by the admin.
3. The courier Android app.

---

## 2. Navigation tree (16 top-level items, 85 menu leaves)

| # | Menu (AR) | Gloss | Leaves (AR → route) |
|---|---|---|---|
| 1 | لوحة التحكم | Dashboard | `/admin` |
| 2 | رسائل الإدارة | Admin broadcast messages | `/alert` |
| 3 | الشحنات | Shipments | قائمة الشحنات `/shipments` · إنشاء شحنة (opens a dialog) · حركات الشحنات `/shipments/transactions` · تحميل من اكسيل `/shipments/import` · تحميل رسائل الشحنات `/shipments/import-messages` · شحنات فى المخزن `/shipments/in-warehouse` · جرد المخزن `/shipments/stocktake` · قيد التوصيل/الإلتقاط `/shipments/out-for-delivery-pickup` · شحنات لم تسلم `/shipments/undelivered` · الشحنات المحذوفة `/shipments/deleted` · مدخلات التكامل `/shipments/integration-entries` |
| 4 | الباركود | Pre-printed barcode batches | مجموعات الباركود `/barcode-batches` · إنشاء باركود `/barcode-batches/create` |
| 5 | طلبات الالتقاط | Pickup requests | قائمة طلبات الالتقاط `/pickups` · إنشاء طلب التقاط `/pickups/create` |
| 6 | التحويل بين الفروع | Branch transfers | تحويل إلى فرع آخر `/manifests/bmt` · استلام من فرع آخر `/manifests/bmr` |
| 7 | العمليات اليومية | Daily operations (manifests) | قوائم الالتقاط `pkm` · قوائم التجهيز `prp` · قوائم الاستلام بالمخزن `rits` · قوائم إرسال للمندوب `std` · قوائم التوصيل `otd` · قوائم إعادة التوصيل `htr` · قوائم ارتجاع للعميل `rts` · قوائم استلام شحنات لم تسلم `rcv` · قوائم توصيل المرتجعات `otr` · قوائم تسليم المرتجعات `rtrn` (all under `/manifests/<code>`) |
| 8 | العمليات المالية | Financial operations | التحصيل من المندوبين `/collections/dlvby` · تحصيل الشحنات المسددة مسبقا `/collections/custm` · عمليات الدفع الإلكترونى `/e-payment-transactions` · سداد مستحقات العملاء `/payments/custm` · سداد عمولة المناديب `/payments/dlvby` · فواتير الشحنات الآجلة `/invoices` |
| 9 | العملاء | Customers (merchants) | قائمة العملاء · إنشاء عميل · الحسابات المسجلة (self-sign-ups awaiting approval) · قوائم أسعار الشحن · قيد التسوية مع العملاء (`/customers/not-paid`) · مستحقات العملاء (`/customers/due-inquiry`) |
| 10 | مندوبي التوصيل | Couriers | قائمة المندوبين · إنشاء مندوب · قوائم عمولات المندوبين · خطوط سير المندوبين (routes) · قيد التسوية مع المندوبين (`/uncollected`) · تحركات المندوبين (GPS track) · تسوية المندوبين (clearance) · مستحقات المندوبين · الإبلاغ عن المندوبين (reports *about* couriers) |
| 11 | الحسابات | Accounting | دليل الحسابات · حساب الاستاذ العام · كشف حساب · ميزان المراجعة · قيود اليومية · قائمة العملات · السنوات المالية · سندات القبض و الدفع · القوائم المالية · الحسابات الختامية |
| 12 | التعريفات الأساسية | Master data | بيانات الشركة · الفروع · البنوك · الأقاليم والمناطق · خدمات الشحن · أسباب الإلغاء · مسلسلات النظام · انواع الحركات · الخزائن · اقسام المخزن · اليوميات المساعدة · أنواع القيد المحاسبى · مراجع النظام · الرسوم الإضافية · الحالات الفرعية للشحنات |
| 13 | الدعم الفني | Support / CRM | الشكاوى · أقسام الدعم · فرق الدعم · فرق إدارة حسابات العملاء · فرق إدارة حسابات المندوبيين |
| 14 | طلبات العملاء | Merchant requests | طلبات التسوية المالية (`pmnt`) · طلبات المرتجعات (`rtrn`) · طلبات مواد التغليف (`mtrl`) |
| 15 | الأمان | Security | المستخدمين · الأدوار |
| 16 | الإعدادات | Settings | إعدادات الشحن · إعدادات الحسابات · إعدادات التنبيهات. These are one tabbed page with 10 tabs: الشحنات، العملاء، العمليات اليومية، الحسابات، البريد الإلكتروني، واتساب، الرسائل النصية، التنبيهات، الفاتورة الإلكترونية، أخرى |
| 17 | التقارير | Reports | الإجمالي بالمناطق · الإجمالي بالرسوم |

### Top bar
- Global search.
- Notifications bell.
- Conversations: `/admin/conversations`, a chat inbox with message categories («تصنيف الرسائل»).
- Support headset.
- Account menu: language, light/dark mode, change password, sign out.

### Hidden modules
The permission tree (§3.13) lists modules that have no menu entry in this tenant:
- products and storage (fulfilment)
- wallet top-up and withdrawal requests and their providers
- e-invoice
- calls
- courier rating

These are most likely licensed per tenant.

---

## 3. Modules

### 3.1 Dashboard
Widgets:
- **Shipment statistics** donut with a period picker (30 days). Legend:
  - إنتظار الشحن: waiting to ship
  - تم التسليم: delivered
  - لم يتم التسليم: not delivered
  - قيد التوصيل: out for delivery
  - في المخزن: in warehouse
  - ارتجاع: returned
- **Latest shipments** table: code, date, customer, receiver, destination, parcel value, status.
- **«انتظار الموافقة»** (awaiting approval) counters: shipments, pickup requests, customer accounts.
- **«الدعم الفني»** counters: settlement requests, return requests, packaging-material requests, complaints.
- **«التسويات المالية»** (settlements):
  - Customers card: total balance, due to pay.
  - Couriers card: due to collect.

Note: the dashboard took more than 10 s to load the first time, with no skeleton shown.

### 3.2 Shipments

#### List
- **Columns**: code, status, date, customer, sender name, branch, origin branch, source, receiver, destination, description, parcel value, courier, sub-status.
- **Column chooser**: «عرض الأعمدة».
- **30 filters**:
  - free search, code, receiver phone, date, last-movement date
  - status, sub-status, request type, in-warehouse, new
  - current branch, origin branch, dealing type (MERCHANT / INDIVIDUAL), customer, courier, created-by
  - from city/area, to city/area, route, reference no.
  - service, delivery type, return type, payment type
  - collected, paid to customer, cancelled, has products, collection method
- **Toolbar**:
  - search, add new, export Excel, print waybill («طباعة البوليصة»)
  - «المزيد» menu: تجهيز (prepare), طباعة القائمة (print list), إستلام و طباعة (receive and print), تعديل الحالة الفرعية (set sub-status), عرض الأعمدة (columns), حذف (delete)

#### Create
A dialog with two modes, set in Settings as «نموذج إنشاء الشحنات»: Advanced or Simple. Fields:
- **Header**: date, delivery date, shipment no., origin branch\*, transaction type\*, request type\*.
- **Parcel**: description, weight\*, L\*, W\*, H\*, pieces\*, payment type\*, parcel value\*, price type\*, reference no., open-parcel allowed\*, notes.
- **Sender**: customer\*, sender name\*, service\*, city\*, area\*, mobile\*, phone, address\* (with a map pin).
- **Receiver**: name, city\*, area\*, mobile\*, phone, address\* (map pin, address-book button).
- **Computed money**: amount, delivery fee, extra-weight price, collection fee, return fee, courier commission.
- **Volumetric weight**: a dimension factor setting, «معامل الأبعاد».

#### Detail
- **Header**: shipment no. and current status chip.
- **4 money-milestone chips**:
  - طلب شحن: ordered
  - التحصيل من المندوب: collected from courier
  - تم السداد للعميل: paid to merchant
  - سداد عمولة المندوب: courier commission paid
- **4-step progress bar**: تم الانشاء → تم الشحن → جاري التوصيل → تم التسليم.
- **Tabs**:
  - الوصف: description
  - الحركات: movements. Columns: date, code, status, branch, manifest name, manifest code, courier, transaction type, delivery type, delivery value, return type, fees, notes, cancellation reason, edited by.
  - المكالمات: calls
  - سجل التعديلات: audit log
  - التكامل: integration log
- **Description fields**:
  - date, origin and current branch, weight, pieces, request type, service, pickup request, notes, admin notes (editable inline)
  - parcel description, open-parcel, reference, delivery date, created date, in-warehouse, cancelled, transaction type
  - sender block and receiver block (city/area, phone, postcode, address)
  - **money block**: payment type, price type («شامل / غير شامل مصاريف الشحن»), parcel value, amount, delivery fee, extra-weight price, collection fee, total, return fee, delivery type, delivered value, due, fees due, partial-return status, return value, fees collected, courier commission
- **Toolbar**: edit, messages, print, delete, more (cancel, set sub-status).

#### Other shipment pages
- **Movements log**: a global, filterable list of every status change.
- **Excel import**:
  - branch, transaction type, file
  - a separate import for *messages*: bulk notes sent to shipments
- **In warehouse**: filters on warehouse section («قسم المخزن»). Print waybill and print list.
- **Stocktake** («جرد المخزن»): choose branch and warehouse section, then scan barcodes against the expected list. Button «ابدأ الجرد».
- **Out for delivery/pickup**: a live list, with bulk edit.
- **Undelivered**: a list with a bulk «استلام» action (receive back into the warehouse).
- **Deleted shipments**: a soft-delete bin.
- **Integration entries**: inbound API/marketplace records. Columns: date, shipment, customer, courier, type, status.

### 3.3 Barcode batches
- Pre-generate waybill barcodes for a customer and branch. Fields: branch\*, transaction type\*, customer.
- The list filters by an «معتمد» (approved) flag.
- Merchants stick pre-printed labels on parcels before pickup.

### 3.4 Pickup requests
- **List filters**: code, date, new, branch, courier, customer, request status, courier acceptance («موافقة المندوب»).
- **Create fields**: code, date, branch\*, transaction type\*, customer\*, courier, vehicle, time window (from and to), number of shipments, notes.
- Courier acceptance is a setting: «موافقة المندوب على الالتقاط».

### 3.5 Daily operations: the manifest engine
Every physical movement is a **manifest** (قائمة). A manifest is a header document plus scanned shipments, and each manifest type moves its shipments to one status.

| Code | Manifest (AR) | Moves shipment to |
|---|---|---|
| pkm | قوائم الالتقاط | PKM قيد الالتقاط, then PKD تم الالتقاط |
| prp | قوائم التجهيز | PRP جارى التجهيز, then PRPD تم التجهيز |
| rits | قوائم الاستلام بالمخزن | RITS تم الاستلام بالمخزن |
| std | قوائم إرسال للمندوب | STD قيد الارسال للمندوب |
| otd | قوائم التوصيل | OTD قيد التوصيل |
| htr | قوائم إعادة التوصيل | HTR انتظار لاعادة التوصيل |
| rts | قوائم ارتجاع للعميل | RTS ارتجاع للراسل |
| rcv | قوائم استلام شحنات لم تسلم | RCV ارتجاع للمخزن |
| otr | قوائم توصيل المرتجعات | OTR قيد الارجاع |
| rtrn | قوائم تسليم المرتجعات | RTRN تم الارجاع للراسل |
| bmt / bmr | تحويل إلى / استلام من فرع آخر | BMT صادر / BMR وارد |

- **List filters** (all manifest types): date, code, current branch, status, courier, from/to city and area. Customer is added for pkm, otr and rtrn. Transfer type is added for bmt and bmr.
- **Create form** (e.g. otd): list code, date, branch\*, courier\*, route\*, transaction type\*, «من قائمة» (copy from another manifest), notes.
- **Flow**: save the header, then scan or add shipments, then approve («اعتماد»). Approving a manifest notifies the courier.
- **Settings**:
  - a default transaction type per manifest kind
  - back-dating allowed or not
  - courier acceptance of delivery («موافقة المندوب علي التوصيل»)

### 3.6 Financial operations
All money documents share one pattern: a header, then shipments attached, then approve, then post to accounts. The «الترحيل للحسابات» filter shows posted / not posted.

| Document | Header fields | Purpose |
|---|---|---|
| التحصيل من المندوبين (`collections/dlvby`) | code, date, branch\*, courier\*, transaction type\*, safe\*, notes | Courier hands COD cash to a safe. Print. |
| تحصيل الشحنات المسددة مسبقا (`collections/custm`) | …, customer\* instead of courier | Collect prepaid or cash-paid shipping fees from a merchant |
| عمليات الدفع الإلكترونى | shipment code, date, reference, **provider**, status, posted | Card/online payments against shipments (payment type VISA) |
| سداد مستحقات العملاء (`payments/custm`) | code, date, branch\*, customer\*, safe\*, transaction type\*, notes | **Merchant payout**: COD collected minus fees. Filter by payment method. |
| سداد عمولة المناديب (`payments/dlvby`) | …, courier\*, a "shipments" tab | Pay courier commission per delivered shipment |
| فواتير الشحنات الآجلة (`invoices`) | code, date, branch\*, customer\*, transaction type\*, notes; list filters on weight range and code range | Credit customers (payment type CRDT) get periodic invoices |

**Courier clearance** («تسوية المندوبين», `/delivery-agents/clearance`):
- One closing document per courier per run.
- It links three things:
  - the warehouse-receipt manifests (`rits`), for parcels brought back
  - the undelivered-receipt manifests (`rcv`)
  - the courier collections (`collections/dlvby`), for cash handed in
- It is tied to a safe. A «منتهية» (closed) flag marks it done.
- **This is the "end-of-day courier reconciliation" we need.**

**Pending-settlement views**:
- «قيد التسوية مع المندوبين»: shipments whose cash is still with the courier.
- «قيد التسوية مع العملاء»: shipments collected but not yet paid to the merchant.
- «مستحقات العملاء / المندوبين»: due-balance inquiries, filtered by payment method and payout schedule.

### 3.7 Customers (merchants)
- **List columns**: store name, name, code, created, source, branch, phone, mobile, email, payout schedule, payment method, active.
- **Create form**:
  - active, code, name\*, company representative, branch, GL account, activity
  - price type («شامل / غير شامل مصاريف الشحن»)
  - default request type: full, partial, exchange (طرد مقابل طرد), return pickup (استرجاع طرد)
  - open-parcel allowed / not allowed
  - category: تاجر / شركة / مصنع / سوبر ماركت / أونلاين ستور
  - price list\*
  - tax: خاضع / غير خاضع للضريبة
  - payout method: حساب بنكى / فودافون كاش / نقدى / مقر الشركة / Instapay
  - payout schedule: weekly / monthly, among others
  - hide sender phone
  - custom shipment code, custom receipt code
  - share return fees («مشاركة رسوم الإرجاع»)
  - pay for uncollected shipments («سداد الشحنات الغير محصلة»)
  - city\*, area\*, mobile\*, phone, postcode, address\*, email
  - a grid of **allowed payment types** per customer: COLC واجبة التحصيل (COD), VISA تحصيل بالبطاقة المصرفية, CRDT آجلة, CASH مسددة نقدا
- **Registrations**: a self sign-up queue with approve («إعتماد») and reject («رفض»), plus an email-verified flag.
- **Settings**:
  - auto-create a GL sub-account per customer, courier and individual
  - a default customer role
  - auto-activate new customers or not

### 3.8 Pricing model: «قوائم أسعار الشحن»
**List**: name, code, description, status, default.
- Demo lists are **volume-tiered**: «اقل من 50 شحنة», «50 ل 100 شحنة يوميا», «قائمة أسعار افتراضية».
- A price list is assigned per customer and per branch as the default.

**Structure**: price list → branches → **pickup places** (origin governorate, service) → **delivery places**, one row per destination governorate. Each row has:

| Column | Meaning |
|---|---|
| حتي وزن | base weight included (e.g. 5 kg) |
| رسوم التوصيل | delivery fee for the base weight |
| الوزن الإضافي | extra-weight step (e.g. 1 kg) |
| سعر الوزن الإضافي | price per extra step |
| رسوم الإرجاع | return fee |
| رسوم التحصيل | COD collection fee |
| حتي مبلغ | COD amount covered by the fee |
| الرسوم الإضافيه | extra fee above that amount |
| المبلغ الإضافي | step for the extra COD fee |

**Other pricing parts**:
- **Surcharges** («الرسوم الإضافية»): name, basic flag, amount type (fixed or percent), amount.
- **Tax**: a tax-rate setting and a tax GL account.
- **«عمولة البريد»**: a postal commission, with a threshold and the payment types it applies to.
- **Return-type outcomes** («نوع المرتجع للراسل») decide who pays:
  - full fees from the sender
  - no fees
  - part of the fees from the sender
  - shipping fee collected from the receiver
  - part of it collected from the receiver
  - partial return
- **Volumetric weight**: a dimension factor.

### 3.9 Couriers (delivery agents)
- **List columns**: name, code, **rating**, branch, route, active, auto-commission-payout, pickup commission.
- **Create form**:
  - active, auto-pay commission, code, name\*, branch, GL account, **custody account** («حساب العهد»)
  - route\*, commission list\*
  - commission type: fixed per shipment or a percent (lookup `SHIPPING_COMMISION_TYPE`)
  - commission amount\*, pickup commission
  - mobile, phone, PO box, postcode, address, email
- **Routes** («خطوط السير»): name, code, vehicle, driver, active. A route groups zones for a courier.
- **Commission lists**: named lists, by zone.
- **Movements** («تحركات المندوبين»): a GPS trail by courier and date range.
- **Reports about couriers** («الإبلاغ عن المندوبين»): complaints or flags raised against a courier. Filters: date, courier, request status, status.
- **Settings**:
  - auto-create the courier's account and custody account
  - hide courier data from the merchant
  - courier rating on/off

### 3.10 Accounting
- **Chart of accounts**:
  - five roots: 1 الاصول (debit), 2 الخصوم (credit), 3 المصروفات (debit), 4 الايرادات (credit), 5 حسابات النتيجة (closing)
  - each account has a parent, a closing account, a nature, a type (main or sub) and a class
  - customers, couriers and safes get sub-accounts automatically
- **Journal entries**: date, code, **approved** flag, branch, journal type, GL account, subsidiary journal, description. Lifecycle: create → approve, with "un-approve" as a separate permission.
- **8 journal types**:
  - general
  - cash collections (shipping)
  - cash payments (shipping)
  - courier custody receipt
  - cash receipts
  - cash payments
  - cheque deposit
  - e-payment
- **Subsidiary journals** («اليوميات المساعدة»): 5 configured.
- **Vouchers** («سندات القبض و الدفع»):
  - types: سند قبض (receipt) and سند دفع (payment)
  - payee type: general account / shipping customer / courier
  - status: approved / under review
  - linked to a safe and a branch
- **Currencies**: 6 seeded, with a local flag and Arabic grammar fields (plural, dual, gender, fraction name) used to print amounts in words.
- **Fiscal years**: start, end, closed flag.
- **Reports**:
  - general-ledger summary: opening, movement Dr/Cr, closing
  - account statement
  - trial balance by level
  - financial statements builder («القوائم المالية»): a user-designed P&L and balance-sheet layout with line types, display and effect
  - final accounts («الحسابات الختامية») by list and balance type
- **Every operational document posts automatically.** Each transaction type («انواع الحركات», 36 seeded) carries: document type, sequence, branch, GL account, journal type and subsidiary journal. Service records carry their own revenue accounts: delivery revenue, collection revenue, courier-commission expense.
- **Safes** («الخزائن»): branch, GL account, and allowed operations (deposit, transfer in, withdraw, transfer out). Each safe has a user list: a permission controls who may use which safe.
- **Banks**: 6 seeded.
- **E-invoice** (Egypt ETA): a settings tab with test/production environment and a permission group of 7 permissions.

### 3.11 Support (CRM) and merchant requests
- **Complaints**: code, title, date, customer, status, department, employee.
- **Departments**: count of tickets per department.
- **Teams**: users per team, linked to departments.
- **Account-manager teams**: a team assigned to each merchant, and one assigned to each courier.
- **Merchant requests** (submitted from the portal; admin can also create them):

| Request | Fields |
|---|---|
| Settlement / payout request (`pmnt`) | date, branch\*, beneficiary\*, customer\*, delivery type\*, linked payout voucher, notes |
| Return request (`rtrn`) | date, branch\*, beneficiary\*, customer\*, delivery type\*, linked manifest, notes |
| Packaging material request (`mtrl`) | date, branch\*, beneficiary\*, customer\*, delivery type\*, notes |

- **Admin messages** (`/alert`):
  - title\*, body\*
  - recipient type: customer / courier
  - kind: Information / Warning
  - channels: in-app notification / WhatsApp / push (FCM) / email / SMS
- **Conversations**: a chat inbox with categories.

### 3.12 Notifications and messaging
**Event matrix** (Settings → التنبيهات). Each event has recipients (customer, receiver, courier, user) and channels (email, push, SMS, WhatsApp). The events:
- admin message sent
- shipment created, updated, or cancelled
- bulk delete
- picked up
- received in warehouse
- out for delivery
- delivered
- delivery failed
- will be re-delivered
- will be returned to sender
- returning
- returned to sender
- messages imported
- message sent
- manifest approved
- export to Excel
- pickup request created, or its status updated
- new customer registered
- …

**Channel settings**:
- **SMS providers**: ISEND, SMSMISR, TEXTLY, VICTORYLINK, MSEGAT, BRQSMS.
- **WhatsApp**: device id and auth token. This looks like an unofficial WhatsApp gateway, not the Cloud API.
- **SMTP**: host, port, username, password.
- **Editable templates** for 5 key messages:
  - admin message
  - received in warehouse
  - out for delivery
  - delivered
  - failed

### 3.13 Security model
- **Permission groups** (counts as shown in the role editor), about 470 permissions in total:

| Group | Permissions |
|---|---|
| الحسابات | 30 |
| النقدية | 20 |
| التعريفات الأساسية | 52 |
| العلاقات العامة | 29 |
| الشحن | 335 |

- **Shipping permission detail**:
  - shipment: 31
  - daily operations: 60
  - collections: 13
  - payout vouchers: 19
  - invoices: 7
  - pickups: 13
  - wallet top-up/withdraw requests: 23
  - storage: 23
  - products: 4
  - e-invoice: 7
  - …
- **Examples of fine-grained permissions**:
  - show delivery code
  - edit admin notes
  - cancel shipment
  - back-date a shipment
  - "empty" shipments («تفريغ الشحنات»)
  - edit shipping fees
  - create for any customer, branch or transaction type
  - delete the last movement
  - edit delivery date
  - search by courier, branch, customer or user
  - view the integration log
- Users have an expiry date. Roles are split by user type.

### 3.14 Reports
Only two report screens are in the menu:
- **«الإجمالي بالمناطق»**: totals by city, with shipments and fees.
- **«الإجمالي بالرسوم»**: totals by fee type, with fee, shipments and total.

Both reuse the full 26-field shipment filter. Every other analysis is done through list filters plus Excel export, plus the accounting statements. **There is no BI, no charts beyond the dashboard donut, and no saved reports.** That is a gap our module 004 fills.

### 3.15 Master data, system tables
- **Zones**: a 2-level hierarchy. Governorate («الأقاليم», 32 rows) → area/zone («المناطق», e.g. districts), each with a branch.
- **Shipping services**: name, code, shipping days\*, branch, the three revenue/expense accounts, shipment type.
- **Sequences**: 20+ numbering series with segments, prefix, step, length, separator and start type.
- **Lookups** («مراجع النظام»): editable system enums, e.g. payee type, voucher types, account nature/type/class, request status, payment type, price type, request type, reason type, delivery type, commission type.
- **Secondary statuses**: name + parent main status. They are tenant-defined sub-reasons under a fixed main status, and none are configured in this tenant.
- **Warehouse sections**: name + branch. Used by the in-warehouse list and by stocktake.

### 3.16 Settings (selected; 71 fields)
- **Shipments**:
  - default service, default transaction type, default waybill template
  - edit-by-branch rule, create without registration
  - default customer, dimension factor, creation form (simple or advanced)
  - receiver-phone duplicate window («مدة تكرار رقم هاتف المستلم»): a fraud and duplicate guard
  - pay zero-value shipments, return unpaid shipments
  - editable sequences, show return location
  - hide sender phone from …
- **Customers**: default role, auto-activate, hide totals in the customer statement, hide courier data.
- **Daily operations**:
  - default transaction type per manifest
  - courier acceptance for pickup and for delivery
  - back-dated shipments and manifests
- **Accounts**:
  - auto-create courier, custody, customer and individual accounts
  - parent cash account, prepaid-shipments account, tax account and rate, postal commission
- **Other**:
  - country code, default language, terms & conditions
  - phone country-code input, postcode required, multi-country
  - pickup commission, branch separation, courier rating
  - pickup-location pinning, integration message sync

---

## 4. Shipment statuses and reasons (verbatim)

### 4.1 Main statuses: 19 fixed codes
These come from the status filter. They are fixed system codes; tenants extend them through secondary statuses.

| Code | Arabic label | Meaning |
|---|---|---|
| PKR | طلب شحن | Shipment requested (created) |
| PKH | انتظار لاعادة الالتقاط | Waiting for re-pickup |
| PKM | قيد الالتقاط | On pickup manifest |
| PKD | تم الالتقاط | Picked up |
| RJCT | مرفوضة | Rejected (not accepted from sender) |
| PRP | جارى التجهيز | Being prepared (packing/fulfilment) |
| PRPD | تم التجهيز | Prepared |
| RITS | تم الاستلام بالمخزن | **Received in the store/warehouse** |
| STD | قيد الارسال للمندوب | Being dispatched to the courier |
| OTD | قيد التوصيل | Out for delivery |
| DTR | تم التسليم | Delivered |
| DEX | تعذر التسليم | Delivery exception (failed attempt) |
| HTR | انتظار لاعادة التوصيل | Hold for re-delivery |
| RCV | ارتجاع للمخزن | Returned to warehouse (undelivered received back) |
| RTS | ارتجاع للراسل | Return to sender (decided) |
| OTR | قيد الارجاع | Out for return |
| RTRN | تم الارجاع للراسل | Returned to sender |
| BMT | مناولة بين الفروع - صادر | Branch transfer, outgoing |
| BMR | مناولة بين الفروع - وارد | Branch transfer, incoming |

**Corrections to `accurate-courier-app.md`**:
- **`RITS` means "received in warehouse"**, not "returning to shipper". The return-to-shipper code is **`RTS`**.
- **`ONWAY`** does not exist in the web system. Out-for-delivery is **`OTD`**; `ONWAY` is probably an app-only label.
- The lifecycle in that file should be re-read against this table.

### 4.2 Other enumerations
- **Request type** (نوع الطلب):
  - تسليم كامل الطرد: full delivery
  - تسليم جزء من الطرد: partial delivery
  - طرد مقابل طرد - استبدال: exchange
  - استرجاع طرد: reverse pickup
- **Delivery type** (نوع التسليم): تم التسليم بالكامل / تم التسليم جزئيا.
- **Return type** (نوع المرتجع للراسل), which decides who pays fees on a return:
  - استحقاق كامل المصروفات من الراسل: sender pays all
  - بدون تحمل أى مصروفات: no charge
  - تحمل جزء من المصروفات من الراسل: sender pays part
  - تم تحصيل مصاريف الشحن من المستلم: receiver paid shipping
  - تم تحصيل جزء من مصاريف الشحن من المستلم: receiver paid part
  - ارتجاع جزئى: partial return
- **Payment type** (نوع الدفع):
  - COLC واجبة التحصيل: COD
  - VISA تحصيل بالبطاقة المصرفية: card
  - CRDT آجلة: credit / invoiced
  - CASH مسددة نقدا: prepaid cash
- **Price type** (نوع السعر): شامل مصاريف الشحن / غير شامل مصاريف الشحن. Says whether the COD amount includes the shipping fee.
- **Dealing type** (نوع التعامل): MERCHANT / INDIVIDUAL.
- **Collection method** (وسيلة التحصيل): نقدى. More are possible.
- **Merchant payout methods**: حساب بنكى / فودافون كاش / نقدى / مقر الشركة / Instapay.
- **Merchant category**: تاجر / شركة / مصنع / سوبر ماركت / أونلاين ستور.

### 4.3 Reasons: «أسباب الإلغاء», 21 rows in 2 types
**Type «اسباب عدم التوصيل»** (non-delivery reasons, for DEX and HTR):
1. العميل غير متواجد بالمكان
2. العميل طلب تغيير الميعاد
3. العميل طلب تغيير العنوان
4. العميل لم يرد علي الهاتف
5. العميل طلب تأجيل الاستلام
6. العميل رفض الاستلام
7. العميل بيتهرب من الاستلام
8. الهاتف لا يخص العميل
9. الهاتف ناقص
10. الهاتف مغلق
11. الهاتف مشغول
12. الهاتف لا يجمع
13. العميل يرد الاستلام مساءا
14. الهاتف بريد صوتي
20. الشحنه ملغية
26. طلب الغاء من التاجر

**Type «اسباب رفض الشحنات»** (rejection at pickup, for RJCT):
15. شحنه مكرره
16. لم يتم استلامها من العميل
17. شحنه مرفوضه لصعوبه نقلها
18. سبب اخر
19. تم الغها من العميل

Note: the codes have gaps. Deleted reasons keep their numbers, so reasons are soft-deleted.

### 4.4 Transaction types: 36 seeded
Each operational document is a "transaction type" with its own sequence and journal mapping. Examples:
- طلب شحن - بوليصة شحن
- طلب التقاط
- قائمة التقاط
- قائمة استلام الشحنات من العملاء
- قوائم رفض
- استلام بالمخزن
- قوائم التوصيل
- قوائم ما تم تسليمه
- قائمة موانع وتعذر التسليم (Delivery Exceptions)
- انتظار لاعادة التوصيل
- ارتجاع للراسل
- تسليم المرتجعات
- تحصيلات نقدية
- مدفوعات وسداد العملاء
- مناولة ارسال / استلام
- ارتجاع
- طلبات استلام منتجات من العملاء
- اعادة التقاط
- تجهيز
- ارسال لمندوب التوصيل
- استلام المرتجعات بالمخزن
- شحن رصيد / سحب رصيد (wallet top-up and withdraw)
- تمام تجهيز
- قائمة استلام منتجات
- ارتجاع منتجات للعملاء
- فواتير آجلة
- تحويل منتجات بين الفروع ارسال / استلام
- دفع الكترونى

Note: two seeded names show mojibake («ط´ط­ظ† ط±طµظٹط¯»), which points to an encoding bug in their seed data.

---

## 5. UX assessment (against Principle XIII, self-explanatory)

### Worth adopting
1. **The manifest metaphor.** Every physical move is a scanned batch document with an approval step, so there is always a paper trail and nothing moves silently. This is the right model for couriers, branches and returns.
2. **Money milestones on the shipment.** The 4 chips (ordered → collected from courier → paid to merchant → commission paid) answer "where is the money?" at a glance. We should show the same on our order page, in plain words.
3. **Courier clearance.** One end-of-day document ties returned parcels, undelivered parcels and cash handed in to a safe. It closes the courier's custody.
4. **Auto-posting via transaction types.** Operations staff never touch journals. Each document type maps to accounts once, during implementation. This matches our Principles XI and XII: configuration, not code.
5. **Return-type rules.** "Who pays on a return" is an explicit choice, so there are no arguments later.
6. **Price list grid.** Base weight, extra step, COD fee threshold and return fee per destination is the industry standard. Volume-tiered lists are assigned per merchant.
7. **Reasons as soft-deleted, typed lookups**, and secondary statuses under fixed main statuses. Tenants can customise while reports stay correct.
8. **Fine-grained, grouped permissions** with a counter per group (e.g. "0/31"), user expiry and safe-level access.
9. **Receiver-phone duplicate window**: a simple fraud guard.
10. **Event × recipient × channel notification matrix** with editable templates.
11. **Barcode batches**: pre-printed labels for merchants.
12. **Stocktake by scanning** per warehouse section.

### Confusing or cluttered, and what we do instead
| Problem seen | Our approach |
|---|---|
| 85 menu leaves across 17 groups. Ten manifest types sit side by side under «العمليات اليومية» with internal names (rits, std, htr…). | Group by **job to be done**: «استلام» / «توزيع على المناديب» / «مرتجعات» / «تحويل بين الفروع». One "scan station" screen picks the manifest type from context. |
| Shipment list has 30 filters in one panel. | 4 visible filters (status, date, courier, area) plus saved views and a search box that understands codes and phones. |
| Status names mix workflow and location (e.g. RCV «ارتجاع للمخزن» vs RTS «ارتجاع للراسل»). | Show 6 shopper/merchant-facing stages. Every status gets a one-line "what happens next" hint. Internal codes are hidden. |
| Settings: one page with 71 fields, including technical ones (dimension factor, sequences). | A setup wizard for the essentials. Advanced settings sit behind an "Implementer" role, matching our Principle XI. |
| Money documents need you to pick «نوع الحركة» (transaction type) every time. | Defaults come from context. The transaction type stays an implementer concept, never a data-entry field. |
| Reports: only 2 screens. Analysis means Excel exports. | Module 004: KPI dashboards, charts, a report builder and scheduled reports. |
| The dashboard loads for more than 10 s with only a spinner. | Skeletons, per-widget loading, and cached KPIs. |
| Light/dark toggle exists, but the default dark UI has low-contrast small text (about 12 px labels). | Our 13 px floor and AA contrast (Principle X). |
| Seed data has mojibake. A credential field sits on the same settings page as day-to-day options. | Secrets go on a separate, audited integrations screen (spec 003). Seed data is validated by tests. |
| WhatsApp through a device id and token (an unofficial gateway). | The official WhatsApp Business Cloud API only (constitution). |
| Customer and courier phones are visible to many roles. | Our "hide until confirmed" rule and role-based masking. |

---

## 6. Features we must have

Mapping: 002 ERP foundation · 003 integrations · 004 reporting · 005 accounting · 006 invoicing/tax · 007 purchasing/inventory · 008 sales channels/agents · **009 delivery-agents-branches (to be written)**.

| ID | Feature | Spec |
|---|---|---|
| ACC-01 | Branches as a first-class dimension. Origin branch and current branch on every shipment. An optional branch-isolation switch. | 002, 009 |
| ACC-02 | Fixed core status set (the 19 codes in §4.1, renamed in plain Arabic) plus tenant-defined secondary statuses under each. | 009 |
| ACC-03 | Typed, soft-deletable reason lists: non-delivery and pickup-rejection, plus a "merchant cancel" reason. | 009 |
| ACC-04 | Manifest engine: header, then scanned items, then approve. One type each for pickup, prepare, warehouse receive, dispatch to courier, delivery run, re-delivery hold, return decision, undelivered receive-back, return run, return handover, branch transfer out and in. | 009 |
| ACC-05 | "Copy from manifest" («من قائمة») to build the next manifest from the previous one, e.g. undelivered → re-delivery. | 009 |
| ACC-06 | Request types: full, partial, exchange, reverse pickup. Delivery type: full or partial. | 009, 001 |
| ACC-07 | Return-type rules deciding who pays (6 options in §4.2), configurable per merchant. Linked to our D17 refusal setting. | 009, 006 |
| ACC-08 | Price lists: origin × service × destination grid with base weight, extra-weight step and price, return fee, COD fee with threshold and step. Volume tiers. Assigned per merchant and per branch default. | 009, 006 |
| ACC-09 | Surcharges (fixed or percent, basic flag) and tax rate and account. Feeds our admin-configured tax and service fee. | 006 |
| ACC-10 | Volumetric weight (dimension factor) and parcel L/W/H on the shipment. | 009 |
| ACC-11 | Price type: COD "includes shipping" or "excludes shipping". | 009, 006 |
| ACC-12 | Payment types per merchant: COD, card, credit (invoiced), prepaid cash. | 006, 009 |
| ACC-13 | Courier master: route, commission list, commission type (fixed or percent), pickup commission, auto-payout flag, GL account and custody account created automatically. | 009, 005 |
| ACC-14 | Routes (groups of zones, with vehicle and driver) and commission lists by zone. | 009 |
| ACC-15 | Courier COD collection document, posting to a safe. | 009, 005 |
| ACC-16 | **Courier clearance**: end-of-day closing that links warehouse returns, undelivered receipts and cash collections. | 009, 005 |
| ACC-17 | Pending-settlement views: cash still with couriers, and collected but not yet paid to merchants. | 009, 004 |
| ACC-18 | Merchant payout voucher (COD − fees), with payout method (bank, Vodafone Cash, cash at office, InstaPay) and schedule (weekly or monthly). | 005, 006, 009 |
| ACC-19 | Courier commission payout voucher, listing its shipments. | 005, 009 |
| ACC-20 | Credit-merchant invoices (periodic), filtered by weight and code range. | 006 |
| ACC-21 | E-payment transactions log per shipment: provider, reference, status, posted. | 003, 005 |
| ACC-22 | Money milestones on the shipment/order page: ordered → collected → paid to merchant → commission paid. | 001, 009 |
| ACC-23 | Shipment detail tabs: movements (full columns in §3.2), calls, audit log, integration log. | 009, 002 |
| ACC-24 | Global movements log with filters. | 009, 004 |
| ACC-25 | Excel import of shipments, and import of bulk messages. | 009, 003 |
| ACC-26 | Integration entries inbox: inbound API or marketplace records with status. | 003 |
| ACC-27 | Barcode batches: pre-printed waybill labels per merchant. | 009 |
| ACC-28 | Waybill templates and print, bulk "receive and print". | 009, 006 |
| ACC-29 | Warehouse sections, an in-warehouse list, scan-based stocktake. | 009, 007 |
| ACC-30 | Pickup requests: time window, vehicle, expected count, courier acceptance. | 009 |
| ACC-31 | Courier acceptance of a pickup or delivery assignment (setting). | 009 |
| ACC-32 | Courier GPS trail by date range (only during active runs, per CA-10). | 009 |
| ACC-33 | Courier rating, and complaints raised about a courier. | 009 |
| ACC-34 | Merchant self-registration queue: approve or reject, email verified, auto-activate setting. | 002, 008 |
| ACC-35 | Merchant category and tax status (taxable or not). | 006, 008 |
| ACC-36 | Merchant portal requests: payout request, return request, packaging-material request. | 009, 008 |
| ACC-37 | Support desk: tickets, departments, teams. Account-manager teams per merchant and per courier. | NEW (→ 002 module catalogue) |
| ACC-38 | Admin broadcast messages: recipient type, info or warning, channels (in-app, WhatsApp, push, email, SMS). | 002, 003 |
| ACC-39 | Notification matrix: event × recipient (merchant, receiver, courier, staff) × channel, with editable templates. | 002, 003 |
| ACC-40 | SMS-provider adapters (Egypt and KSA: SMSMISR, Victorylink, Msegat…) and SMTP. | 003 |
| ACC-41 | Chart of accounts with auto sub-accounts for each merchant, courier, safe and bank. | 005 |
| ACC-42 | Journal entries with an approve/un-approve lifecycle, journal types, subsidiary journals. | 005 |
| ACC-43 | Receipt and payment vouchers with payee type (general, merchant, courier) and review status. | 005 |
| ACC-44 | Safes with per-user access and allowed operations (deposit, withdraw, transfer in and out). | 005 |
| ACC-45 | Currencies with amount-in-words grammar (Arabic dual and plural, gender). Fiscal years with close. | 005, 006 |
| ACC-46 | GL statement, account statement, trial balance by level, a user-designed financial statements builder, final accounts. | 005, 004 |
| ACC-47 | **Transaction-type → posting map**: each operational document type has its sequence, journal type, account and subsidiary journal. Configured by implementers. | 005, 002 |
| ACC-48 | Service-level revenue accounts: delivery revenue, COD-fee revenue, courier-commission expense. | 005, 009 |
| ACC-49 | Configurable numbering sequences (prefix, segments, length, separator, start). | 002 |
| ACC-50 | Editable lookups (system enums) for implementers. | 002 |
| ACC-51 | Roles typed by user type, with sub-roles and base role. Grouped fine-grained permissions with counters. User expiry. | 002 |
| ACC-52 | Egypt ETA e-invoice integration (test and production environments). | 006, 003 |
| ACC-53 | Wallet top-up and withdrawal requests, with providers. | 005 (wallet), 006 |
| ACC-54 | Fulfilment: merchant products stored, prepared (PRP/PRPD), transferred between branches. | 007, 009 |
| ACC-55 | Receiver-phone duplicate-window guard. | 009, 001 |
| ACC-56 | Back-dating controls (shipments, manifests) as permissions and settings. | 002, 009 |
| ACC-57 | Settings split into 10 tabs, a shipment form mode (simple or advanced) and multi-country options. | 002 |
| ACC-58 | Dashboard: status donut, approvals-waiting counters, support counters, settlement balances (merchants due, couriers due). | 004 |
| ACC-59 | Reports: totals by zone and totals by fee type, reusing the list filter. Ours goes further (004). | 004 |
| ACC-60 | Column chooser and Excel export on every list. | 002 (list pattern) |

---

## 7. Pages not studied in depth

**Not opened or not inspectable**:
- **Merchant portal and courier web views**: not in scope of the admin login.
- **Organization profile** (`/config/organization`): read-only card, no labels exposed.
- **Accounting settings and notification settings**: these routes render tabs of the single settings page.

**Inspected only partly**:
- **Customer and courier detail pages**: they hold personal data, so only the toolbar was inspected.
- **Product, storage, wallet and e-invoice modules**: seen only through the permission tree. Their menus are hidden in this tenant.
- **Secondary statuses, surcharges, warehouse sections and safes**: empty in this demo tenant, so only the forms were read.
- **Dropdown options for switch-type customer fields**: not readable. These are «مشاركة رسوم الإرجاع», «سداد الشحنات الغير محصلة», «كود الشحنة» and «كود الإستلام».
