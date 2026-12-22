# UX & Information Architecture: Whole Product

**Date:** 2026-12-21 · **Governs:** every screen designed in Claude Duet and every module spec (001–009).

**Basis:**
- Constitution XIII (self-explanatory UX), IX (one truth) and X (accessible).
- 002 FR-040…045 and its Information Architecture section, which this document extends and supersedes for navigation.
- The Accurate UX assessment (research/accurate-web-system.md §5).
- The cross-feature glossary ([analysis-cross-feature.md](analysis-cross-feature.md) §4).

**Goal:** anyone (owner, accountant, warehouse keeper, delivery agent, implementer) understands where they are, what they can do and what to do next, without training.

## 1. Ten navigation rules

1. **At most 7 top-level items per role.** Settings and Help live in the footer of the sidebar and do not count.
2. **Labels are outcomes or things the user knows**, in plain Egyptian Arabic: «فلوسي فين», «وزّع على المناديب», never «العمليات اليومية» or «Manifest RITS».
3. **Adaptive navigation.** Only enabled modules appear. A group with one child is promoted to the top level. A store-only tenant sees a store-shaped sidebar (§4.1), and the ERP shape appears only when ERP modules are enabled.
4. **Search is always visible** (header on desktop, a search icon on phones). Ctrl+K opens the command palette from anywhere.
5. **Every page header answers three questions:**
   - a title (what is this);
   - a one-line purpose (what can I do here);
   - one primary action (what is next).
   
   A «?» help link sits next to the title.
6. **Role homes.** Each role lands on its own home: the tasks waiting, alerts, 3–4 KPIs and shortcuts.
7. **Frequent actions take ≤ 2 clicks from the role home or Ctrl+K.** No task in the 3-click table (§10) takes more than 3.
8. **One pattern per job across modules:**
   - DataList for every list;
   - DocumentPage for every document;
   - FormPage for every setting or master record;
   - ApprovalBar for every approval;
   - ScanStation for every scanning job.
9. **Progressive disclosure.** The defaults cover 80% of tenants. Advanced options sit behind «إعدادات متقدمة» and are visible to the implementer and owner only.
10. **Context is always visible.** Account name, branch scope («انت شايف فرع المعادي بس») and environment (sandbox badge in yellow for implementers) appear in the header.

## 2. Product surfaces

| Surface | Users | Device | Chrome |
|---|---|---|---|
| Storefront | shoppers | phone first, desktop | the merchant's brand theme |
| Tenant workspace | owner, staff, accountant, warehouse, dispatcher, sales manager | desktop + phone web | neutral dark sidebar (#1a1815) |
| Ops web (inside the workspace) | branch dispatcher, warehouse | desktop + handheld scanner | same as the workspace; ScanStation full screen |
| Agent app (Android, one app) | delivery agents, sales agents (role-based tabs) | phone, offline-capable | light, large targets |
| B2B portal | B2B customers | phone + desktop | the tenant's brand, simplified |
| Implementer console | implementers and partners | desktop | workspace chrome + yellow «بيئة تجربة» badge |
| Platform admin | platform team | desktop | distinct navy chrome (#102a43 / #f0f4f8), so it never looks like a tenant |

**In use since round 6 (X-08):** one agent app with role-based tabs instead of two apps. In Egyptian SMEs one person often sells and delivers, and one app halves training and releases. All accepted designs are drawn this way (OP-16 has the type «الاتنين»).

## 3. Global shell (workspace)

**Desktop header (RTL, from the start edge):**
1. Account switcher: logo, account name, and the storefront name if there is more than one.
2. ScopeSwitcher: company › branch, hidden when there is only one.
3. Search box «دوّر على طلب، منتج، عميل، تقرير أو إعداد… (Ctrl+K)».
4. «+ جديد» quick-create menu, showing role-relevant items only.
5. «مستنياك» (approvals and tasks inbox) with a count.
6. Notifications.
7. Wallet chip «المحفظة 1,240 ج.م · يكفي ~80 طلب», shown only to users with the wallet permission.
8. Help «?».
9. User menu: profile, language AR/EN, sign out.

**Sidebar:** groups with icons, collapsible, with the active group expanded. The footer holds «الإعدادات», «المساعدة» and the «الخدمات اللي شغالة عندك» link to the module catalogue.

**Phone:**
- A bottom bar with 5 items per role (§5); the 5th is always «المزيد».
- The header holds the account name, search and notifications.
- «المزيد» lists the remaining groups with a one-line description each, plus help and support.

## 4. Tenant workspace IA

### 4.1 Store-only tenant (most e-commerce merchants: Store + Orders + Delivery via carriers)

1. **الرئيسية**: role home.
2. **الطلبات**: all orders; saved views for «مستني التأكيد», «من غير رد», «مستني شحنة», «اتشحن», «مرتجع».
3. **التوصيل**: shipments, carriers, zones and prices; «مناديبي» appears if own agents are enabled.
4. **المنتجات**: products, categories, stock, import.
5. **العملاء**: customers (by the company's data mode, Principle III), blocked list.
6. **المتجر**: design, pages and menus, discounts, domain, WhatsApp messages, ad pixels.
7. **التقارير**: store summary, sales, confirmation, delivery, fees.

The wallet is reached from the header chip, and «المحفظة» also appears in «المزيد» and under Settings › الحساب والفلوس.

### 4.2 ERP tenant (modules enabled → groups appear)

1. **الرئيسية**
2. **المبيعات**:
   - الطلبات
   - عروض الأسعار
   - الفواتير والإيصالات
   - العملاء (shoppers and «عملاء الجملة»)
   - مناديب المبيعات
   - قوائم الأسعار وأسعار الكميات
   - المرتجعات
3. **التوصيل** (009):
   - شحنات النهارده
   - وزّع على المناديب
   - استلم من التاجر/الفرع
   - المرتجعات
   - التحويل بين الفروع
   - المناديب
   - فلوس مع المناديب
   - شركات الشحن
   - المناطق والأسعار
4. **المخزون والمشتريات** (007):
   - المنتجات
   - المخزون
   - التحويلات
   - الجرد
   - الموردين
   - طلبات وأوامر الشراء
   - استلام بضاعة
   - فواتير الموردين
5. **الحسابات** (005, 006):
   - فلوسي فين
   - الخزينة والبنوك
   - قبض ودفع
   - أرصدة العملاء والموردين
   - القيود (accountant)
   - الضرايب
   - التقارير المالية
   - إقفال الشهر
6. **المتجر الإلكتروني** (001): design, pages, discounts, domain, WhatsApp messages, ad pixels.
7. **التقارير** (004): library, dashboards, my reports, scheduled.

**Footer «الإعدادات»:** see §7.

**Rules:**
- The order of groups is the order of the money: sell → deliver → stock → money → channels → insight.
- A role sees only the groups its permissions allow. An accountant sees الرئيسية, الحسابات, المبيعات (read), التقارير.

### 4.3 Implementer console

1. **عملائي**: assigned tenants with setup %, go-live date and environment.
2. **معالج الإعداد**: 10 steps (002 FR-031).
3. **القوالب**: industry templates.
4. **الحقول والنماذج**
5. **سير العمل والموافقات**
6. **الأدوار والصلاحيات**
7. **الاستيراد والنقل للإنتاج**: import, packages, diff, promote.

Inside a tenant, the implementer works in the same workspace shell with the yellow «بيئة تجربة» badge and an «اخرج من حساب العميل» button.

### 4.4 Platform admin

1. **الرئيسية**: platform KPIs, alerts, abuse, health, WhatsApp cost vs fee revenue.
2. **الشركات**: tenants; each has storefronts, modules, wallet, team and status (never «العملاء», X-05).
3. **الخدمات والأسعار**: modules, plans/pricing, channel fee schedules (008 FR-040), simulation.
4. **فلوس المنصة**: the platform's own books (005), wallets and adjustments, platform invoices, top-ups.
5. **التشغيل**: cross-tenant overview of stores, branches, vendors, sales, agents and COD; order lookup; abuse monitoring.
6. **الشركاء والمنفّذين**
7. **النظام**: integrations at platform level, system health, databases.

**Footer:** admin team, audit log, settings («الاختيارات والحدود», «ملفات التعاقد», «أنواع النشاط», «سجل الإعدادات», «طلبات التغيير»: feature 010; tax defaults, markets, templates).

### 4.5 Agent app (one app, role tabs)

| Role | Tabs (bottom bar) |
|---|---|
| Delivery agent | النهارده · استلامات · توصيلات · فلوسي · حسابي (scanning is a big button inside each tab) |
| Sales agent | عملائي · طلب جديد · زياراتي · تحصيلاتي · هدفي |
| Both | النهارده · توصيلات · عملائي · فلوسي · حسابي (طلب جديد from «+»; استلامات from a card on النهارده) |

Every shipment card shows the state, the next action as a big button, and a one-line hint («الخطوة الجاية: كلّم العميل قبل ما توصل»).

### 4.6 Storefront

Home · category listing · search · product · cart · checkout (one step) · order placed · track · pages (about, shipping and returns, terms, privacy) · closed/under-review/maintenance pages. Unchanged from 001. Invoice/receipt link on the order page (006). «اشتري أكتر ووفّر» table on the product page when tiers exist (008).

### 4.7 B2B portal

My orders · new order (price list and tiers) · invoices and statement · payments · my account.

## 5. Role homes

| Role | Headline question | Task cards («محتاجة منك») | KPI tiles | Shortcuts | Phone bottom bar |
|---|---|---|---|---|---|
| Store owner | «إيه المطلوب منك النهارده؟» | no-reply orders to reveal; confirmed orders waiting for a shipment; low stock; returned shipment; low wallet | today's orders, confirmed, delivered (7 days), return rate | اعمل شحنة · منتج جديد · اشحن المحفظة | الرئيسية · الطلبات · المنتجات · المحفظة · المزيد |
| ERP owner | «شغلك ماشي إزاي؟» | approvals waiting; cash with agents not handed over; overdue customers; low stock; failed postings | sales this month, «كسبت كام», «فلوسي فين», COD with agents | فاتورة جديدة · قبض · أمر شراء | الرئيسية · الطلبات · فلوسي · مستنياك · المزيد |
| Orders staff | «فيه طلبات مستنياك؟» | to reveal (if permitted); to ship; returns to review | waiting confirmation, to ship today | اعمل شحنة · اطبع البوالص | الرئيسية · الطلبات · امسح · المزيد |
| Accountant | «إيه اللي محتاج يتقفل؟» | agents to hand over; unposted events; bank lines to match; approvals; period close checklist | cash and bank, AR overdue, AP due this week, VAT this month | قبض · دفع · قيد · طابق البنك | الرئيسية · مستنياك · الخزينة · التقارير · المزيد |
| Warehouse | «إيه اللي داخل وخارج النهارده؟» | receipts due; transfers to dispatch/receive; counts scheduled; reorder suggestions | stock value, items below reorder, transfers in transit | امسح · استلم بضاعة · تحويل | الرئيسية · امسح · التحويلات · الجرد · المزيد |
| Dispatcher / branch | «مين هيوصّل إيه النهارده؟» | shipments to assign; agents not back; returns to receive; pickups requested | out for delivery, delivered %, cash with agents, failed attempts | وزّع · امسح · استلم مرتجعات | الرئيسية · امسح · المناديب · المرتجعات · المزيد |
| Sales manager | «الفريق قرّب من الهدف؟» | quotations expiring; orders on credit hold; agents with no visits today | sales vs target, collections, top customers | عرض سعر · طلب جديد | الرئيسية · العملاء · المناديب · التقارير · المزيد |
| Implementer | «عملائك وصلوا لفين؟» | setup steps pending per tenant; packages waiting for approval; access expiring | tenants live / in setup, go-live dates | افتح بيئة التجربة · استورد | — (desktop) |
| Platform admin | «المنصة سليمة؟» | abuse cases; adjustments to approve; stores paused; failed top-ups; health alerts | active stores, confirmations, fee revenue, WhatsApp cost per confirmed order | دوّر على طلب · قيد المراجعة · تعديل رصيد | — (desktop) |

Homes are dashboards (004 FR-021). The implementer may add tiles, but the task cards stay first.

## 6. Global search and command palette

- **Open:** Ctrl+K / ⌘K, the header search box, or the search icon on phones.
- **What it finds**, grouped in this order:
  1. **Actions**: «فاتورة جديدة», «اشحن المحفظة», «اعمل شحنة», «استلم فلوس من مندوب».
  2. **Records**: order number, invoice number, product name/SKU/barcode, customer (confirmed only), vendor, agent, shipment/waybill number.
  3. **Reports and dashboards**: «ميزان المراجعة», «المرتجع حسب المحافظة».
  4. **Settings**: «الضريبة», «ترقيم الفواتير», «رسايل واتساب».
  5. **Help articles**: «الرسوم بتتخصم إمتى؟»
- **Language:** Arabic and English, tolerant of spelling (ة/ه, ي/ى, أ/ا, Arabic and Western digits). «فاتوره» finds «فاتورة».
- **Shortcuts:** `#10489` jumps to the order; `@احمد` to an agent or user; `>` lists actions only.
- **Masking:** an unconfirmed order is found by order number, and by phone or name only if that field is visible in the company's data mode (Principle III). Results respect role scope (Principle XV).
- **Empty state:** «جرّب «فاتورة» أو «مندوب» أو رقم الطلب». Disabled modules show «الخدمة دي مش شغالة عندك · اعرف أكتر».
- **Recent items and pinned actions** appear before typing.
- **Performance:** results within 300 ms for ≤ 1M records per tenant (indexed); actions and settings are indexed locally.

## 7. Settings map (three levels)

**Level 1: Account settings** (footer «الإعدادات», owner/admin):

| Section | Contents |
|---|---|
| الحساب والفلوس | account data, wallet and top-ups, platform invoices, the services you have («الخدمات اللي شغالة عندك») |
| الشركة والفروع | legal entities (hidden if one), branches, warehouses, sales points, storefronts |
| الفريق والصلاحيات | users, roles (templates + «اتفرّج كأنك…»), invitations, sessions |
| الضرايب والرسوم | tax and charge rules (006), with a live example |
| المستندات | numbering series, templates (invoice, receipt, waybill, quotation), logo and stamp |
| الإشعارات | event × channel × recipient matrix; WhatsApp confirmation templates read-only |
| الربط | integrations hub (003): payment for your customers, carriers, marketplaces, accounting export, API keys, webhooks |
| الأمان والسجل | audit log, data export, retention info, closing the account |

**Level 2: Module settings:** inside each module, via a «إعدادات التوصيل» link in the module's header (zones, reasons, routes, commissions), and likewise for المخزون (units, costing, reorder), الحسابات (chart of accounts, periods, posting rules, view-only for non-accountants) and المتجر (voice, checkout options, refusal setting D17).

**Level 3: «إعدادات متقدمة»:** implementer and owner only. Custom fields, form layouts, workflows, posting-rule editor, lookups, numbering resets, sandbox and promote.

**Each setting shows:**
- a label;
- a one-line effect («لو شغّلتها: …»);
- an example;
- who changed it last.

Search inside settings is always on.

## 8. Help system

| Layer | Where | Content rule |
|---|---|---|
| PageHeader purpose line | every screen | one sentence, outcome-based |
| «?» popover | next to titles, fields and KPIs | what it is, an example with real sample numbers, and a link to the article |
| «إزاي اتحسبت» | every computed amount: fee, tax, commission, balance | the step-by-step breakdown |
| Status hint | every StatusBadge | «الخطوة الجاية» line |
| Teaching empty states | every list | what the list is, the first action, and «جرّب ببيانات تجريبية» where safe |
| «خطواتك الجاية» checklist | role home, per module | 4–6 steps; it disappears when done |
| 60-second tours | first visit to a module; replayable from Help | max 5 steps, skippable |
| Validation messages | forms | say how to fix: «الرقم ناقص رقمين · لازم 11 رقم» |
| Help centre | footer «المساعدة» | articles by task, searchable from Ctrl+K |
| «كلّمنا» | help menu | WhatsApp or chat with the current screen and record reference attached (no customer data) |
| «الجديد» | help menu | changelog in plain language |
| Glossary tooltips | dotted-underlined terms (عهدة، قيد، كشف) | definition from the glossary |

## 9. Naming rules

1. Use the glossary in analysis-cross-feature.md §4. One term per concept. No synonyms in the UI.
2. Buttons are verbs plus an object: «اعمل شحنة», «استلم الفلوس», «اكشف البيانات». Never «تنفيذ» or «حفظ التغييرات» alone.
3. Menu items are nouns the user knows («الطلبات») or outcomes («فلوسي فين»), never system terms («المعاملات», «الكيانات»).
4. Statuses are past or present facts: «اتسلّم», «مستني التأكيد», «مع المندوب». Each status has one hint line.
5. Numbers show their unit and base: «15 ج.م · الشريحة محسوبة على 749 ج.م».
6. Accounting words appear only in the accountant view; the owner view uses business words (U-08).
7. The store voice (neutral/feminine/masculine) applies to the storefront and WhatsApp (A3). The workspace uses neutral imperative («اعمل», «اشحن»), which Egyptians read as neutral.
8. English UI: sentence case, plain verbs («Create shipment», «Hand over cash»).

## 10. 3-click test (acceptance gate for every design round)

**Counting rule:** clicks or taps from the role's home until the action's form or confirmation opens. Typing doesn't count. Ctrl+K counts as 1, and choosing a result as 1.

| # | Role | Task | Path | Clicks |
|---|---|---|---|---|
| 1 | Store owner | See what needs me today | home «محتاجة منك» | 0 |
| 2 | Store owner | Reveal a no-reply order | home card → order → «اكشف البيانات» | 2 + confirm |
| 3 | Store owner | Top up the wallet | header wallet chip → «اشحن المحفظة» | 2 |
| 4 | Orders staff | Create shipments for confirmed orders | home card «3 طلبات مستنية شحنة» → select all → «اعمل شحنة» | 3 |
| 5 | Orders staff | Print today's waybills | الطلبات (saved view «اتشحن النهارده») → «اطبع البوالص» | 2 |
| 6 | Store owner | Add a product | «+ جديد» → منتج | 2 |
| 7 | Store owner | Change a product's stock | Ctrl+K → product → stock field | 2 |
| 8 | Store owner | Create a discount code | المتجر → الخصومات → «خصم جديد» | 3 |
| 9 | Store owner | Change store colours | المتجر → تصميم المتجر | 2 |
| 10 | Store owner | Invite a teammate | الإعدادات → الفريق والصلاحيات → «ادعي حد» | 3 |
| 11 | Store owner | Understand a fee | wallet chip → the line → «إزاي اتحسبت» | 3 |
| 12 | Store owner | Download a platform invoice | wallet chip → «فواتير المنصة» → PDF | 3 |
| 13 | Store owner | Block a serial refuser | confirmed order → «…» → «احظر الرقم ده» | 3 |
| 14 | Store owner | Connect a carrier | التوصيل → شركات الشحن → «اربط» | 3 |
| 15 | Store owner | See returns by governorate | التقارير → «المرتجع حسب المحافظة» | 2 |
| 16 | Accountant | Receive cash from an agent | home task «مناديب لسه ما سلّموش» → agent → «استلم الفلوس» | 3 |
| 17 | Accountant | Record a customer receipt | «+ جديد» → «قبض من عميل» | 2 |
| 18 | Accountant | Pay a vendor | «+ جديد» → «دفع لمورد» | 2 |
| 19 | Accountant | Match bank lines | home task «سطور بنك مستنية مطابقة» → «طابق» | 2 |
| 20 | Accountant | See this month's profit | home tile «كسبت كام» | 1 |
| 21 | Accountant | Open the trial balance | Ctrl+K → «ميزان المراجعة» | 2 |
| 22 | Accountant | Close the month | الحسابات → «إقفال الشهر» | 2 |
| 23 | Accountant | Fix a failed posting | home task «حركات ما اتقيدتش» → item → «جرّب تاني» | 3 |
| 24 | Accountant | Approve a manual journal | header «مستنياك» → item → «وافق» | 3 |
| 25 | Warehouse | Receive goods for a PO | home «جاي النهارده» → PO → «استلم» | 3 |
| 26 | Warehouse | Transfer stock between warehouses | «+ جديد» → «تحويل» | 2 |
| 27 | Warehouse | Start a stock count | امسح tab → «جرد» | 2 |
| 28 | Warehouse | Check a product's stock everywhere | Ctrl+K → product | 2 |
| 29 | Dispatcher | Assign today's shipments to agents | home «شحنات مستنية توزيع» → «وزّع» | 2 |
| 30 | Dispatcher | Scan parcels onto a delivery run | «امسح» (type inferred from context) | 1 |
| 31 | Dispatcher | Receive returns from agents | المرتجعات → «استلم من مندوب» | 2 |
| 32 | Dispatcher | See where agents are now | المناديب → map | 2 |
| 33 | Delivery agent | Mark delivered with the customer's code | النهارده → shipment → «اتسلّم» | 2 |
| 34 | Delivery agent | Record a failed attempt with a reason | shipment → «ما اتسلّمتش» → reason | 3 |
| 35 | Delivery agent | See cash I'm holding | «فلوسي» | 1 |
| 36 | Sales agent | New order for a customer | «طلب جديد» → customer | 2 |
| 37 | Sales agent | Record a collection | «تحصيلاتي» → «تحصيل جديد» | 2 |
| 38 | Implementer | Add a custom field | tenant card → الحقول والنماذج → «حقل جديد» | 3 |
| 39 | Implementer | Promote sandbox config | tenant card → «النقل للإنتاج» → «اطلب موافقة» | 3 |
| 40 | Platform admin | Change a channel fee schedule | الخدمات والأسعار → رسوم الطلب → «نسخة جديدة» | 3 |

**Gate:** every row ≤ 3 in the designs, and SC-004 of 002 (95% of frequent actions ≤ 2) is measured in moderated tests.

## 11. Checks for each Duet design round

1. The shell (header, sidebar, phone bar) matches §3–§4 for the role shown.
2. The PageHeader has a title, a purpose line, one primary action and «?».
3. Search is visible. At least one Ctrl+K frame per module shows actions, records, reports and settings.
4. Lists use DataList: 4 visible filters, saved views, column chooser, export, totals, empty/loading/error states.
5. Documents use DocumentPage: header, status + «الخطوة الجاية», lines, totals, timeline, attachments, approvals, related documents.
6. All words come from the glossary. Statuses have hints. Amounts have «إزاي اتحسبت».
7. The 3-click table rows touched by the frame hold.
8. Principle X: 13 px floor, 44 px targets, AA contrast, visible focus ring on dark surfaces.
