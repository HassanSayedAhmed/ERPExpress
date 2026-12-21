# Message 06: purchasing, inventory, sales channels, quantity pricing and sales agents

Send after Duet has finished message 05. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 06 (7th of 8): PURCHASING, INVENTORY, SALES CHANNELS, QUANTITY PRICING, SALES AGENTS

CONTEXT
- Inventory and purchasing: stock per warehouse (and in each courier's hands), purchase requests → purchase orders with approvals → goods receipt by scanning → vendor bill with 3-way match → landed cost; transfers, counts, adjustments, reorder suggestions, batches/expiry and serials (IMEI).
- Sales: one order list for all channels (المتجر · يدوي · مندوب مبيعات · بوابة الجملة · ماركت بليس), quotations, wholesale customers with price lists and credit, sales agents with territories, targets, commission, visits and cash collection.
- Quantity pricing ("أسعار الكميات"): a product or a price-list line can have quantity tiers (e.g. 1–5 = 249, 6–15 = 225, 16+ = 199), shown on the storefront as "اشتري أكتر ووفّر", in the agent app, the wholesale portal, quotations and invoices.
- Order fee per channel: each channel has its own fee schedule set by the platform admin. Agents and wholesale customers NEVER see the fee.
- Where to draw: NEW file 13 "Purchasing, inventory, sales & agents" (workspace shell; sales-agent app uses the agent app shell SH-16 with sales tabs, same app as the courier app; wholesale portal uses SH-17). Admin fee schedules go in file 7. The storefront tier table goes in file 2. The لمسة product editor tiers go in file 6. The لمسة manual order and not-yet-charged fee panel go in file 3.
- Use file 1: DataList, DocumentPage, LineItemsEditor (tier label), ApprovalBar, ScanStation, ConditionBuilder, CalcBreakdown, KPI tile, EmptyState.

RULES
R1 Price resolution: customer's own list → customer group list → channel list → product default tiers → base price. The line stores the source and shows the tier label ("جملة · 50–199").
R2 Tiers: ranges start at 1 (or the list minimum), no gaps or overlaps, the last one open ("16+"). Save is blocked on gaps/overlaps; a warning (not a block) when a higher tier is not cheaper or below cost.
R3 Discounts and coupons apply after the tier price. Quotations lock prices until they expire. Offline agent orders flag price changes on sync for the manager.
R4 Fee per channel: المتجر 5 / 15 / 30 (<500 · 500–2,000 · >2,000) charged at confirmation, reveal or card payment; يدوي = same tiers, charged when the order is saved; مندوب مبيعات and بوابة الجملة 10 / 40 / 75 (<5,000 · 5,000–25,000 · >25,000, starting values) charged when the order is confirmed after approvals; ماركت بليس 5 / 15 / 30 at import acceptance. Base always = products after discount, without shipping and tax. Fee never changes after it is charged.
R5 Wholesale needs a registered business customer (commercial registry or tax card). Wholesale customers and agents' customers are known parties: their data follows role permissions (the confirmation-hiding rule is for storefront shoppers and orders waiting for WhatsApp confirmation).
R6 Agent discount allowance per agent; above it needs the manager's approval. Credit limit above → credit hold with approval.
R7 Own goods move to the courier's location when the dispatch document is approved; cost and revenue post at delivery; returns move them back.

SAMPLE DATA (فولت · today الأربع 16 ديسمبر 2026, now 1:20 م)
- Products: موبايل نوفا 12، 128 جيجا (قطاعي 14,499 · تكلفة 12,300 · بالـ IMEI) · كابل نوفا USB-C متر (قطاعي 199 · تكلفة 95) · شاحن نوفا 25 وات (قطاعي 450 · تكلفة 230) · سماعة نوفا بودز (1,198).
- Stock موبايل نوفا 12: مخزن المعادي عندك 23 · محجوز 4 · متاح 19 · جاي 40 · مخزن سموحة عندك 9 · محجوز 1 · متاح 8 · مع المناديب 2. Reorder: المعادي 15 · سموحة 10.
- PO-2026-0117 · شركة نوفا مصر للتوزيع · 40 × 12,300 = 492,000 · وافقت نهى الشربيني 14 ديسمبر · "مستني الاستلام". PO-2026-0119 · الشروق للإكسسوارات · 300 كابل × 95 + 150 شاحن × 230 = 63,000 · مستني موافقة نهى (فوق 50,000). PR-2026-0052 from reorder.
- GRN-2026-0098 (رامي عزت, in progress): "اتعدّ 38 من 40" with IMEI capture. Vendor bill VB-2026-0233: 12,350 بدل 12,300 → فرق 50 × 38 = 1,900 → needs approval. Landed cost: شحن وجمارك 9,500 على 38 قطعة = 250 للقطعة.
- Transfer TR-2026-0044: 10 × موبايل نوفا 12 · المعادي → سموحة · في الطريق. Count: "جرد الإكسسوارات · مخزن المعادي · من غير ما تشوف الكمية" → فرق −3 كابل. Adjustment: تالف 2 × شاحن = −460 ج.م. Serial: IMEI 35-209900-176148-1 → اتباع على VLT-5530127.
- Vendor نوفا مصر: 30 يوم آجل · رصيد 180,000 · "السجل التجاري بيخلص 10 يناير 2027".
- Sales: مدير المبيعات هشام لطفي. Agents: وليد صبري (الدلتا: طنطا، المنصورة، الزقازيق · هدف ديسمبر 400,000 · اتحقق 262,300 = 66% · معاه 20,000 ج.م) · تامر عيد (الصعيد: أسيوط، سوهاج · 250,000 · 118,000 = 47%). Plan "خطة مبيعات 2026": 1.5% لحد الهدف · 2% فوق الهدف · شهري → وليد لحد دلوقتي 3,934.50.
- Customers: سنتر الهدى للإلكترونيات · طنطا · سجل تجاري 84512 · بطاقة ضريبية 512-334-871 · قايمة "جملة" · حد ائتمان 100,000 · رصيد 65,257 · متاح 34,743 · مندوبه وليد. محل الأمل للموبايلات · أسيوط · مندوبه تامر.
- Price lists: "قطاعي" (شامل الضريبة) · "جملة" (من غير الضريبة · لعملاء الجملة المسجلين). جملة tiers on كابل: 1–49 = 180 · 50–199 = 165 · 200+ = 150 · أقل طلب 10.
- Order #3175 · مندوب مبيعات (وليد) · سنتر الهدى · 120 × كابل × 165 = 19,800 + شحن 250 · عمله وليد 10:50 ص · وافق هشام 11:40 ص · مؤكد · رسوم الطلب 40 ج.م (جدول مندوب مبيعات · نسخة 1 · على 19,800) · فاتورة MAD-2026-00042. Visit: سنتر الهدى 11:10 ص · "طلب جديد". Collection RC-2026-1180: 20,000 كاش من سنتر الهدى 12:30 م على MAD-2026-00031.
- Quotation QT-2026-0231 · تامر · محل الأمل · 10 × موبايل نوفا 12 × 13,200 (جملة) = 132,000 · خصم مطلوب 7% → 122,760 · صلاحية تامر 5% → مستني هشام · صالح لحد 23 ديسمبر.
- Today by channel: المتجر 14 طلب · مناديب 6 · ماركت بليس 3.
- لمسة quantity tiers (storefront): تيشيرت قطن بيزك 1–5 = 249 · 6–15 = 225 · 16+ = 199 · "لو اشترى 12: 12 × 225 = 2,700 ج.م · وفّر 288". Nudge at 12: "زوّد 4 كمان وتوصل لسعر 199".

INVENTORY AND PURCHASING (file 13)
PI-01 Inventory home: tiles (قيمة المخزون · تحت حد الطلب 4 · قرب يخلص صلاحيته · في الطريق · جرد مستني), tasks; first-time "ابدأ باستيراد المخزون".
PI-02 Stock by product: product → variants × warehouses grid (عندك · محجوز · متاح · جاي), «?» per column, courier location row "مع المناديب 2".
PI-03 Stock movements: filters, movement types, source links (GRN, transfer, sale, adjustment, delivery).
PI-04 Product form › inventory tab (فولت): tracking (كمية · IMEI · دفعة وصلاحية), unit, reorder per warehouse, preferred vendor, cost method note "طريقة التكلفة: المتوسط · مش بتتغير بعد أول حركة". Sections appear only when their service is on.
PI-05 Purchase requests: list, create from reorder suggestions (PR-2026-0052), convert to PO.
PI-06 Purchase order PO-2026-0117 (DocumentPage): vendor, lines with last price, ApprovalBar, send PDF/WhatsApp, receipt status; PO-2026-0119 in "مستني موافقة"; states draft, pending, approved, partly received, closed.
PI-07 Goods receipt GRN-2026-0098 (phone-first, big targets): scan, quantities, IMEI / batch / expiry capture, photos, "اتعدّ 38 من 40", over-receipt warning.
PI-08 Vendor bill + 3-way match VB-2026-0233: PO / receipt / bill panel with the 1,900 variance and approval.
PI-09 Landed cost: costs, basis, receipts, preview "250 ج.م زيادة على كل قطعة", posting preview.
PI-10 Transfers TR-2026-0044: create, dispatch, receive, discrepancies; in-transit state.
PI-11 Stock count (phone): scope, scan, counted quantities, blind mode, variance review (−3 كابل).
PI-12 Adjustments: reason codes (تالف · فقد · تصحيح), value impact −460, approval.
PI-13 Reorder suggestions: rows with quantity, vendor, "ليه بنقترح كده" (متاح 8 أقل من حد 10 في سموحة), bulk create request; none state.
PI-14 Batches & serials: search IMEI, history to VLT-5530127, expiry list (empty for phones).
PI-15 Vendors list + vendor page نوفا مصر: profile, terms, price lists, POs, bills, balance 180,000, performance, documents with the expiring-registry alert.

SALES, CHANNELS AND AGENTS (file 13 unless noted)
SL-01 Sales home (هشام): channel tiles, targets progress (66% / 47%), approvals (خصم 7% QT-2026-0231), agents' visits today.
SL-02 Orders, all channels: channel chips (المتجر · يدوي · مندوب مبيعات · بوابة الجملة · ماركت بليس) with a legend, status filters, saved views, bulk; empty state per channel that teaches.
SL-03 Manual order form: (a) فولت variant (customer search/create, lines with price list and tiers, tax preview, delivery choice, credit-hold state); (b) لمسة variant in file 3 (simple: products, governorate/city, shipping, "رسوم الطلب 5 ج.م · هتتخصم أول ما تحفظ الطلب") that produces #10491 from message 01b.
SL-04 Quotation QT-2026-0231 (DocumentPage): lines with tier, validity, send, accept, convert to order, ApprovalBar for the 7% discount; expired state "خلص · جدّده".
SL-05 Customers list + customer page سنتر الهدى: profile, registry/tax numbers, price list, credit 100,000 / balance 65,257 / متاح 34,743, orders, visits, notes; storefront shoppers in the same list show the banner "عملاء المتجر بيظهروا بعد التأكيد بس".
SL-06 Price lists: قطاعي / جملة, lines with tiers, customer and channel assignment, validity; overlapping-lists warning; example "العميل ده هياخد 165 لأن قايمته «جملة» والكمية 120".
SL-07 Sales agents list + agent page وليد صبري (same agent list as couriers, role chip مبيعات): territories, customers (23), target, commission plan, cash with him 20,000 (handed over with the same "تسليم الفلوس" document as couriers), performance; deactivation blocked while he holds cash.
SL-08 Territories: list + map drawing, overlap warning.
SL-09 Targets & commission plans: plan editor with tiers, plain summary "1.5% لحد الهدف و 2% على اللي فوقه", preview on last month, statements, approvals.
SL-10 Agent app › home (وليد): visits today 4, target 66%, "معاك 20,000 ج.م", "+ طلب جديد"; offline banner, "مستني نت".
SL-11 Agent app › new order / quotation: customer picker, catalog with stock, cart with tiers, discount within allowance (above → "محتاج موافقة هشام"), submit; offline queued.
SL-12 Agent app › visit check-in: check-in at سنتر الهدى 11:10 ص, outcome (طلب جديد · تحصيل · مفيش طلب · مقفول), notes, photo; location off state.
SL-13 Agent app › collection + receipt: invoices to allocate (MAD-2026-00031), amount 20,000, method, receipt RC-2026-1180 print / WhatsApp.
SL-14 Agent app › my commission: earned, pending, rules in plain words.
SL-15 Branches as sales points: فرع المعادي: warehouse, cash box, numbering MAD-, templates, taxes.
SL-16 Platform admin › "رسوم الطلب حسب القناة" (file 7): one card per channel (R4) with "بتتخصم إمتى" line; المتجر keeps its charge moments but its tiers are editable like every channel; يدوي "نفس جدول المتجر"; مندوب مبيعات / بوابة الجملة; نقاط البيع "قريبًا"; schedule types (شرايح ثابتة · نسبة بحد أدنى وأقصى · مجاني). TIER EDITOR (all channels): rows «من · لحد · الرسوم», "+ أضف شريحة", delete row, any number of tiers, last row "وأكتر"; inline errors for gaps/overlaps ("فيه فجوة بين 2,000 و 2,001"); help line "الأرقام دي أمثلة، غيّرها براحتك". All numbers on this screen are sample data. Version history with effective date; calculator "جرّب على طلب" (19,800 → 40; 0.25% min 10 max 100 → 49.50). Optional setting card "أقل رسوم للقناة" (off by default; % of the storefront fee; mode تحذير / منع); show one frame with it on in تحذير mode: "الشريحة الأولى (10 ج.م) أقل من 50% من رسوم المتجر لطلبات من 2,000 لـ 5,000 (30 ج.م)".
SL-17 Fee schedule new version sheet + confirm (file 7): مندوب مبيعات middle tier 40 → 35 from 1 فبراير 2027, "46 شركة هتتأثر", notice preview "رسوم طلبات المناديب هتبقى 35 من 1 فبراير", ConfirmDialog with required reason, "الطلبات القديمة مش هتتغير"; past date blocked.
SL-18 Product editor › "أسعار الكميات" (file 6, لمسة تيشيرت قطن بيزك): rows (من · لحد · سعر القطعة · توفير % auto), add row, open last row, "احسب الكمية على كل المقاسات", "اعرضها في المتجر", live example; gap error "فيه فجوة بين 5 و 7", not-cheaper warning, below-cost warning.
SL-19 Price list line › tiers (فولت "جملة" كابل): same editor, minimum 10, inherited product tiers greyed, precedence note.
SL-20 Storefront tier table (file 2, لمسة product page + cart): "اشتري أكتر ووفّر" table, selected tier highlighted, nudge, cart line "سعر الكمية · 6+ · وفّرت 288 ج.م", price-changed banner at checkout; AR + EN; neutral voice.
SL-21 Agent app / wholesale portal catalog & cart with tiers: chips "1–49: 180 · 50–199: 165 · 200+: 150", line "جملة · 50–199", hint "زوّد 80 وتوصل لسعر 150", allowance check vs tier price, offline price-changed flag.
SL-22 Order page › fee panel (merchant users with wallet permission only): #3175 "رسوم الطلب 40 ج.م · جدول مندوب مبيعات (نسخة 1) · الشريحة محسوبة على 19,800 ج.م (من غير الشحن والضريبة)" + wallet line link; not-yet-charged variant in file 3 for #10489 "هتتخصم لما الطلب يتأكد · 15 ج.م".

WHOLESALE PORTAL (file 13, SH-17 shell, سنتر الهدى logged in; the fee never appears)
BP-01 طلباتي + طلب جديد: #3175 "مؤكد · الفاتورة MAD-2026-00042"; new order with the جملة tiers and "متاح ليك 34,743 ج.م"; over-credit state "الطلب ده محتاج موافقة لأنه أكبر من المتاح".
BP-02 فواتيري وكشف الحساب: invoices, statement with balance 65,257, download PDF.
BP-03 مدفوعاتي + حسابي: RC-2026-1180 20,000, payment methods, company data and users.

ACCEPTANCE CHECKS
Q-01 Every line using a tier shows its label and source; 120 × 165 = 19,800 and 12 × 225 = 2,700 are correct.
Q-02 Gap/overlap blocks save; not-cheaper and below-cost only warn.
Q-03 No agent-app, wholesale-portal or shopper frame shows the order fee.
Q-04 Fee lines always show channel, schedule, version and base without shipping and tax.
Q-05 Stock numbers agree: المعادي 23/4/19/40, سموحة 9/1/8, مع المناديب 2.
Q-06 Approvals appear in "مستنياك" (PO-2026-0119, QT-2026-0231 discount, VB-2026-0233 variance).
Q-07 سنتر الهدى credit numbers agree everywhere (100,000 / 65,257 / 34,743).
Q-08 Agent app frames reuse the file 8 agent shell with sales tabs; offline states exist.
Q-09 Every list has empty, loading, error and no-permission states.

REQUIRED REPLY FORMAT
1. Table: ID (PI-01 … PI-15, SL-01 … SL-22, BP-01 … BP-03) | Done / Partly / Not done | file and frame captions created.
2. Q-01 … Q-09 Pass / Fail.
3. Screen count per file (2, 3, 6, 7, 13) and total.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. If not finished, end with "continue from ID X".
```
