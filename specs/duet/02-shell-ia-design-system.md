# Message 02: app shell, navigation and ERP design-system components

Send after Duet has finished 01b. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 02 (3rd of 8): APP SHELL, NAVIGATION AND ERP COMPONENTS

CONTEXT
- The product is growing from a store builder into a configurable ERP. Every client account ("الشركة" / "حسابك") turns on only the services it needs: online store, accounting, inventory and purchasing, delivery with its own couriers, sales agents and wholesale, reports, integrations. Implementers set it up without code.
- Today's merchant frames have a flat 10-item sidebar and no search. This message builds ONE shell for every role and the shared components every later message will use. Later messages (03–07) only draw pages inside this shell.
- Where to draw:
  - file 1 "Design system": new component previews (section A);
  - NEW file 8 "App shell & navigation": the shells, homes, search, inbox, settings and help (section B).
- Principle: anyone (owner, accountant, warehouse keeper, courier, implementer) must understand where they are, what they can do and what to do next, without training.

DO NOT CHANGE
Tokens, colours, fonts (IBM Plex Sans Arabic + IBM Plex Sans), 13 px floor, 44 px targets, focus ring, StatusBadge with icon + words, ConfirmDialog, ConfirmationTimeline, MaskedCustomer, store frames, the sample data of the master message (لمسة, هالة منصور, balance 1,240, "4 طلبات ≈ 50 ج.م", today الأربع 16 ديسمبر 2026, now 1:20 م). Workspace chrome stays ink #1a1815; platform admin chrome is #102a43 / #f0f4f8 with the "إدارة المنصة" band.

TEN NAVIGATION RULES (apply to every frame)
1. At most 7 top-level items per role; "الإعدادات" and "المساعدة" sit in the sidebar footer and do not count.
2. Labels are things the user knows or outcomes, in plain Egyptian Arabic ("فلوسي فين", "وزّع على المناديب"), never system words ("العمليات اليومية", "المعاملات", "الكيانات").
3. Only enabled services appear. A group with one child becomes a top-level item.
4. Search is always visible (header box on desktop, icon on phones). Ctrl+K opens the command palette everywhere.
5. Every page header = title + one-line purpose + ONE primary action + «?».
6. Each role lands on its own home: tasks waiting ("محتاجة منك"), alerts, 3–4 KPIs, shortcuts.
7. Frequent actions ≤ 2 clicks from the home or Ctrl+K; nothing in the 3-click table below takes more than 3.
8. One pattern per job: DataList for lists, DocumentPage for documents, FormPage for settings and master records, ApprovalBar for approvals, ScanStation for scanning.
9. Advanced options hide behind "إعدادات متقدمة" (implementer and owner only).
10. Context is always visible: account name, branch scope ("انت شايف فرع المعادي بس"), and the yellow "بيئة تجربة" badge in a sandbox.

SAMPLE DATA (new, use exactly)
- Store-only account: لمسة (هالة منصور, مصطفى عادل, يوسف طارق) as in the master message. Wallet chip: "المحفظة 1,240 ج.م · يكفي ~80 طلب".
- ERP account: فولت (إلكترونيات · مصر · ج.م · شغال من 1 ديسمبر 2026). Branches: فرع المعادي (MAD, الرئيسي) with مخزن المعادي and مخزن التجمع; فرع الإسكندرية (ALX) with مخزن سموحة. Services on: المتجر الإلكتروني · الحسابات · المخزون والمشتريات · التوصيل ومناديبي · المبيعات والمناديب · التقارير · الربط. Wallet chip: "المحفظة 2,310 ج.م · يكفي ~150 طلب".
- فولت people: شريف منير (المالك) · نهى الشربيني (المحاسبة) · رامي عزت (أمين المخزن) · إسلام ممدوح (الموزّع) · إيهاب سالم (مدير فرع المعادي) · هشام لطفي (مدير المبيعات) · وليد صبري و تامر عيد (مناديب مبيعات) · حسن جمال و سيد رجب و عادل كمال (مناديب توصيل). Implementer: داليا مراد (شركة النخبة للتنفيذ).
- فولت today: 9 شحنات مستنية توزيع · فلوس مع المناديب 15,080 ج.م · مستنياك 3 (أمر شراء PO-2026-0119 بـ 63,000 مستني نهى · خصم 7% على عرض سعر QT-2026-0231 مستني هشام · إقفال تسوية عادل كمال) · مبيعات ديسمبر لحد النهارده 1,284,000 ج.م (أعلى من نفس الفترة الشهر اللي فات 12%) · "كسبت كام" 96,400 ج.م · نسبة التسليم من أول مرة 87%.
- Order #3175 (فولت, مندوب مبيعات) · سنتر الهدى للإلكترونيات · 19,800 ج.م; invoice MAD-2026-00042; product "موبايل نوفا 12، 128 جيجا" (14,499 ج.م).

A. FILE 1 "Design system": NEW COMPONENT PREVIEWS (AR + EN, light + dark, every state)
DSX-01 PageHeader: title, purpose line, primary action, «?» link, optional breadcrumbs, scope chip. Example "الشحنات · كل شحنة من ساعة ما تتطلب لحد ما توصل · [اعمل شحنة] ?".
DSX-02 HelpPopover «?»: what it is, an example with real numbers, "اعرف أكتر" link. Example on "فلوس مع المناديب": "الكاش اللي المناديب حصّلوه ولسه ما سلّموهوش للخزنة · مثال: حسن جمال معاه 11,870 ج.م من الصبح".
DSX-03 CalcBreakdown "إزاي اتحسبت": step list for any computed amount (fee, tax, commission, balance). Example fee: "المنتجات 749 − الخصم 0 = 749 · الشريحة من 500 لحد 2,000 = 15 ج.م · جدول: المتجر".
DSX-04 StatusChip + "الخطوة الجاية" hint line under/next to every status: e.g. "خرجت للتوصيل · المندوب هيكلم العميل قبل ما يوصل".
DSX-05 WhatNextCard (task card for homes): icon, count, one-line reason, one action. "3 طلبات مستنية شحنة · اعمل شحنة".
DSX-06 SetupChecklist "خطواتك الجاية": 4–6 steps, progress, skip, disappears when done.
DSX-07 EmptyState (teaching): what this list is, the first action, and "جرّب ببيانات تجريبية" where safe; plus filtered-empty "مفيش نتايج بالفلاتر دي · مسح الفلاتر".
DSX-08 DataList: 4 visible filters + "فلاتر أكتر" drawer, smart search, saved views (tabs), column chooser, density toggle, totals row, frozen first column, export (permission), bulk bar, pagination, row hover actions; loading skeleton, error, offline, no-permission states.
DSX-09 FiltersDrawer: grouped filters, applied chips, "مسح الكل", count of results live.
DSX-10 DocumentPage: header (number, party, date, branch, StatusChip + الخطوة الجاية), action bar (primary + "…"), LineItemsEditor area, totals with CalcBreakdown, tabs (التفاصيل · السجل الزمني · المرفقات · الموافقات · مستندات مرتبطة · السجل), ApprovalBar, related-documents strip (طلب → فاتورة → شحنة → قيد). States: مسودة · مستني موافقة · معتمد · ملغي.
DSX-11 LineItemsEditor: product search with barcode, qty, unit, price (with tier label "جملة · 50–199"), discount, tax chip, line total; keyboard friendly; row errors inline.
DSX-12 ApprovalBar: "مستني موافقة نهى الشربيني من 2 س · السبب: أمر شراء فوق 50,000" + وافق / ارفض (reason required) / حوّل لحد تاني.
DSX-13 Timeline (generic, generalises ConfirmationTimeline): actor, time, event, link, reason; grouped by day.
DSX-14 TreeView (chart of accounts, zones, company → branch → warehouse): expand/collapse, search, drag to reorder, "مستخدم" lock.
DSX-15 PermissionMatrix: rows = services/screens, columns = شوف · أضف · عدّل · وافق · رحّل · صدّر · امسح · اطبع; field rules; record scope (بتاعه · الفرع · الشركة · الكل); "اتفرّج كأنك…" preview.
DSX-16 ConditionBuilder: plain-language rows "لو المبلغ أكبر من 50,000 و الفرع = المعادي" + live summary sentence.
DSX-17 MappingTable: two columns (هنا ↔ هناك), unmapped warnings, transform picker, sample record preview.
DSX-18 FormBuilder field types: نص · رقم · فلوس · تاريخ · قايمة · اختيار متعدد · أيوه/لأ · ملف · ربط بسجل · محسوب; each with required/unique/default/help AR+EN; visibility per role.
DSX-19 ScanStation: job picker (استلام · توزيع · مرتجعات · تحويل · جرد), huge scan input "امسح الباركود أو اكتب الكود", running counter "اتعدّ 12 من 18", last-scan card, success/duplicate/wrong-branch/unexpected states with sound icon and colour, "اعتمد" bar.
DSX-20 MoneyMilestones: 4 steps "اتطلبت → اتحصّلت من المندوب → دخلت الخزنة → عمولة المندوب اتصرفت" with date and document link per step.
DSX-21 KPI tile: value, unit, comparison text ("أعلى من الشهر اللي فات 12%"), sparkline, «?» definition, drill link.
DSX-22 ChartCard: bar, line, stacked bar, donut (≤ 6 slices), with "اعرض كجدول" toggle, legend, tooltip, empty/loading/error. RTL rules: in Arabic the time axis starts on the RIGHT (oldest right, newest left), value axis on the right, legends and tooltips right-aligned, Western digits with tabular figures, numbers never mirrored; in English the reverse. Max 6 series; status colours only for status meaning.
DSX-23 PrintPreview: A4 and 80 mm thermal side by side, logo, QR, page break, "اطبع" / "PDF" / "ابعت واتساب".
DSX-24 AmountInWords (formal Arabic, as on printed invoices): "فقط اثنان وعشرون ألفًا وثمانمائة وسبعة وخمسون جنيهًا مصريًا لا غير" for 22,857; EN "Twenty-two thousand eight hundred fifty-seven Egyptian pounds only".
DSX-25 SandboxBadge (yellow "بيئة تجربة · التغييرات هنا مش بتأثر على الشغل الحقيقي") and SupportMode banner ("انت داخل حساب فولت كدعم · السبب: … · الجلسة بتخلص 1:50 م").
DSX-26 ModuleState banner "موقوف لعدم الرصيد": "خدمة الحسابات موقوفة لعدم الرصيد · تقدر تشوف وتصدّر، بس مش هتقدر تعمل حاجة جديدة · اشحن المحفظة وهترجع على طول" + "اشحن المحفظة". Also "الخدمة دي مش شغالة عندك · اعرف أكتر".
DSX-27 GlossaryTerm: dotted underline on accountant words (عهدة · قيد · كشف) with a one-line definition.
DSX-28 TourStep: 60-second tour bubble, "1 من 5", تخطّي / التالي.

B. NEW FILE 8 "App shell & navigation"
SH-01 Desktop header (RTL, from the right): account switcher (logo + account name + storefront name if more than one) · ScopeSwitcher (شركة › فرع, hidden with one branch) · search box "دوّر على طلب، منتج، عميل، تقرير أو إعداد… (Ctrl+K)" · "+ جديد" · "مستنياك" with count · notifications · wallet chip (only for users with the wallet permission) · «?» help · user menu (حسابي · اللغة · خروج). Draw for لمسة and فولت.
SH-02 Sidebar, store-only account (لمسة), 7 items: الرئيسية · الطلبات · التوصيل · المنتجات · العملاء · المتجر · التقارير. Footer: الإعدادات · المساعدة · "الخدمات اللي شغالة عندك". Redraw file 6 "Overview, desktop" inside this shell as the reference frame (content unchanged).
SH-03 Sidebar, ERP account (فولت), 7 groups in money order: الرئيسية · المبيعات (الطلبات، عروض الأسعار، الفواتير والإيصالات، العملاء، مناديب المبيعات، قوائم الأسعار وأسعار الكميات، المرتجعات) · التوصيل (شحنات النهارده، وزّع على المناديب، استلم من التاجر/الفرع، المرتجعات، التحويل بين الفروع، المناديب، فلوس مع المناديب، شركات الشحن، المناطق والأسعار) · المخزون والمشتريات (المنتجات، المخزون، التحويلات، الجرد، الموردين، طلبات وأوامر الشراء، استلام بضاعة، فواتير الموردين) · الحسابات (فلوسي فين، الخزينة والبنوك، قبض ودفع، أرصدة العملاء والموردين، القيود، الضرايب، التقارير المالية، إقفال الشهر) · المتجر الإلكتروني · التقارير. Collapsible; active group expanded.
SH-04 Sidebar by role: the same فولت account seen by نهى (accountant: الرئيسية، الحسابات، المبيعات للقراية، التقارير) and by رامي (warehouse: الرئيسية، المخزون والمشتريات، التوصيل للقراية).
SH-05 Phone shell: header (account name, search icon, notifications) and a 5-item bottom bar per role, the 5th always "المزيد": owner لمسة "الرئيسية · الطلبات · المنتجات · المحفظة · المزيد"; ERP owner "الرئيسية · الطلبات · فلوسي · مستنياك · المزيد"; accountant "الرئيسية · مستنياك · الخزينة · التقارير · المزيد"; warehouse "الرئيسية · امسح · التحويلات · الجرد · المزيد"; dispatcher "الرئيسية · امسح · المناديب · المرتجعات · المزيد". Draw "المزيد" listing the other groups with one-line descriptions.
SH-06 "+ جديد" quick-create menu, role-filtered: فاتورة جديدة · قبض من عميل · دفع لمورد · أمر شراء · اعمل شحنة · منتج · تحويل · طلب يدوي.
SH-07 Command palette (002 screen 2), desktop + phone: before typing = recent items + pinned actions; results grouped in this order: أوامر ("فاتورة جديدة", "اشحن المحفظة", "اعمل شحنة", "استلم فلوس من مندوب") · سجلات (طلب، فاتورة، منتج/SKU/باركود، عميل مؤكد، مورد، مندوب، شحنة) · تقارير ("ميزان المراجعة", "المرتجع حسب المحافظة") · إعدادات ("الضريبة", "ترقيم الفواتير", "رسايل واتساب") · مساعدة ("الرسوم بتتخصم إمتى؟"). Shortcuts shown under the box: "#10489" jumps to the order, "@حسن" to a person, ">" actions only. Spelling-tolerant: typing "فاتوره" finds "فاتورة". States: no results "جرّب «فاتورة» أو «مندوب» أو رقم الطلب"; disabled service "الخدمة دي مش شغالة عندك · اعرف أكتر". Masking: an unconfirmed order is found by its number only and shows no name or phone.
SH-08 ScopeSwitcher + scope banner (002 screen 22): "فولت › فرع المعادي"; banner "انت شايف فرع المعادي بس · غيّر"; hidden for لمسة (one branch).
SH-09 "مستنياك" approvals inbox (002 screen 10): list with why each item needs you, document preview side panel, وافق / ارفض (reason) / حوّل; the 3 فولت items; empty "مفيش حاجة مستنياك"; overdue chip "متأخر 5 س".
SH-10 Notifications panel: grouped by today/earlier, unread dot, link to record, "اعلّم الكل مقروء".
SH-11 Role homes (002 screen 1), each with headline question, "محتاجة منك" cards first, 3–4 KPI tiles, shortcuts, and first-day state (SetupChecklist only):
  a) Store owner لمسة "إيه المطلوب منك النهارده؟" (keep today's overview cards and numbers).
  b) ERP owner فولت "شغلك ماشي إزاي؟": cards (3 موافقات مستنياك · فلوس مع المناديب 15,080 · عملاء متأخرين · مخزون قليل 4 منتجات); KPIs (مبيعات ديسمبر 1,284,000 · كسبت كام 96,400 · فلوسي فين · فلوس مع المناديب).
  c) Orders staff "فيه طلبات مستنياك؟".
  d) Accountant نهى "إيه اللي محتاج يتقفل؟": cards (مناديب لسه ما سلّموش · حركات ما اتقيدتش 2 · سطور بنك مستنية مطابقة 6 · إقفال ديسمبر).
  e) Warehouse رامي "إيه اللي داخل وخارج النهارده؟": cards (استلام PO-2026-0117 · تحويل TR-2026-0044 · جرد الإكسسوارات).
  f) Dispatcher إسلام "مين هيوصّل إيه النهارده؟": cards (9 شحنات مستنية توزيع · مرتجعات تستلمها 4).
  g) Sales manager هشام "الفريق قرّب من الهدف؟": cards (خصم مستني موافقتك · عرض سعر بيخلص بكرة).
SH-12 Settings hub, 3 levels, with a search box at the top:
  Level 1 (الإعدادات): الحساب والفلوس · الشركة والفروع · الفريق والصلاحيات · الضرايب والرسوم · المستندات (الترقيم والقوالب واللوجو) · الإشعارات · الربط · الأمان والسجل.
  Level 2: each service has "إعدادات التوصيل" / "إعدادات المخزون" / "إعدادات الحسابات" / "إعدادات المتجر" in its own header.
  Level 3: "إعدادات متقدمة" (owner + implementer): الحقول والنماذج · سير العمل · قواعد القيود · الترقيم المتقدم · بيئة التجربة.
  Every setting row = label + one-line effect ("لو شغّلتها: …") + example + "آخر تعديل: نهى الشربيني · 14 ديسمبر".
SH-13 Help system: help menu (مقالات · جولة سريعة للصفحة دي · الجديد · كلّمنا), help centre searchable by task, "كلّمنا" sends the current screen and record reference (never customer data), "الجديد" changelog in plain words, a TourStep frame on الحسابات first visit.
SH-14 Implementer shell: same workspace shell + yellow SandboxBadge + "اخرج من حساب العميل"; implementer console sidebar: عملائي · معالج الإعداد · القوالب · الحقول والنماذج · سير العمل والموافقات · الأدوار والصلاحيات · الاستيراد والنقل للإنتاج.
SH-15 Platform admin shell (file 7 chrome, #102a43 + "إدارة المنصة" band), 7 groups: الرئيسية · الشركات · الخدمات والأسعار · فلوس المنصة · التشغيل · الشركاء والمنفّذين · النظام; footer: فريق الإدارة · سجل العمليات · الإعدادات. Redraw ONE existing file 7 frame ("Dashboard") inside it; the other admin pages come in later messages.
SH-16 Agent app shell (Android, one app for both agent types, light, big targets): tabs per role: delivery "النهارده · استلامات · توصيلات · فلوسي · حسابي" (spec 009; scanning is a big button inside each tab); sales "عملائي · طلب جديد · زياراتي · تحصيلاتي · هدفي"; both "النهارده · توصيلات · عملائي · فلوسي · حسابي" with "+" for طلب جديد. Draw the 3 tab bars and the company-code login header only.
SH-17 B2B portal shell (wholesale customers, the account's brand, simplified): طلباتي · طلب جديد · فواتيري وكشف الحساب · مدفوعاتي · حسابي.
SH-18 Account and service states in the shell: account "قيد المراجعة" banner; service "موقوف لعدم الرصيد" on the الحسابات group (DSX-26) with read-only pages; service not enabled shows a ModuleCard teaser only from "الخدمات اللي شغالة عندك".
SH-19 English LTR versions of SH-01, SH-03, SH-07 and SH-11 b).

SH-20 3-CLICK TABLE (count clicks from the role home until the form or confirmation opens; Ctrl+K = 1, choosing a result = 1). Draw a small annotated frame "3-click check" in file 8 listing these and the path drawn:
Top up the wallet (chip → اشحن المحفظة) 2 · Create shipments for confirmed orders 3 · Add a product (+ جديد → منتج) 2 · Receive cash from an agent (home task → المندوب → استلم الفلوس) 3 · Record a customer receipt (+ جديد → قبض من عميل) 2 · Open the trial balance (Ctrl+K → ميزان المراجعة) 2 · Approve a request (مستنياك → item → وافق) 3 · Scan parcels onto a run (امسح) 1 · Assign today's shipments (home → وزّع) 2 · See this month's profit (home tile) 1 · Invite a teammate (الإعدادات → الفريق والصلاحيات → ادعي حد) 3.

ACCEPTANCE CHECKS
Q-01 File 1 has DSX-01 … DSX-28 in AR + EN with their states.
Q-02 No role sidebar has more than 7 top-level items; لمسة shows exactly the 7 of SH-02.
Q-03 A search box (desktop) or search icon (phone) is visible on every new frame; Ctrl+K palette exists desktop + phone with the 5 result groups.
Q-04 Every new page frame has PageHeader with purpose line, one primary action and «?».
Q-05 The palette never shows a name or phone for an unconfirmed order.
Q-06 Admin chrome is #102a43 with the band; workspace chrome is ink; implementer frames show the yellow badge.
Q-07 Charts follow the RTL rules and every ChartCard has "اعرض كجدول".
Q-08 Every list component shows empty, loading, error, offline and no-permission states.
Q-09 All 11 rows of the 3-click table hold in the drawn paths.
Q-10 No new frame uses "اشتراك", "رسوم المنصة", "العملاء" for client accounts, "مانيفست" or "العمليات اليومية".

REQUIRED REPLY FORMAT
1. Table: ID (DSX-01 … DSX-28, SH-01 … SH-20) | Done / Partly / Not done | file and frame captions created.
2. Q-01 … Q-10 Pass / Fail.
3. Screen count per file (1 and 8) and total.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. If not finished, end with "continue from ID X".
```
