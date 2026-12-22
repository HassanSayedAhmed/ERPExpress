# Message 04: accounting, invoices, tax and service charges

Send after Duet has finished message 03. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 04 (5th of 8): ACCOUNTING, INVOICES, TAX AND SERVICE CHARGES

CONTEXT
- Every money event in the product (order fee, wallet top-up, cash collected by a courier, hand-over at the branch, carrier settlement, refund, purchase, sales invoice) writes its accounting entry AUTOMATICALLY. Operations staff never type entries; accountants review, reconcile and close the month.
- Owners do not speak accounting. Their view uses business words ("فلوسي فين", "كسبت كام", "فلوس دخلت / فلوس خرجت"); the accountant view (قيود، مدين/دائن، ترحيل) is one click away and only for accountants.
- Invoices come in TWO families: (1) the account's own invoices and receipts to its customers, with ITS logo; (2) the platform's monthly invoice to each merchant for order fees and paid services, with the PLATFORM logo. Tax and service charges are rules set by an admin: a percentage or a fixed amount, included in the price or added on top, mandatory / optional / none, per country, branch or category, with effective dates and rounding.
- Where to draw: NEW file 10 "Accounting, invoices & tax" (workspace shell, sidebar group الحسابات, accountant role). Platform billing goes in file 7 (admin chrome). The merchant's "فواتير المنصة" goes in file 3 next to the wallet.
- Use file 1 components: DocumentPage, LineItemsEditor, DataList, TreeView, ConditionBuilder, CalcBreakdown "إزاي اتحسبت", ApprovalBar, PrintPreview, AmountInWords, KPI tile, ChartCard.

RULES
R1 Posted entries are never edited or deleted; they are reversed ("اعكس القيد") with a reason. A closed month cannot take new entries; reopening needs a reason and approval.
R2 Every entry shows its source document with a link (تسليم فلوس مندوب، فاتورة، رسوم طلب، شحن محفظة، تسوية شركة شحن، قيد يدوي).
R3 Tax and charge amounts are always computed by the rules, never typed. Every amount has "إزاي اتحسبت".
R4 Order of operations (default, editable in settings with a live example): الخصم → رسوم الخدمة → الضريبة. Rounding: per line to the nearest piaster.
R5 When an invoice is issued (defaults): storefront cash-on-delivery → at delivery; card → at payment; wholesale and sales-agent orders → at confirmation. Before that, only a "ملخص الطلب" (not a tax document).
R6 No invoice shows customer details before the order is confirmed.
R7 An account not registered for VAT issues "إيصال" (no tax lines) instead of "فاتورة ضريبية".
R8 Platform invoices: monthly on the 1st; order fees grouped by channel and fee schedule, plus monthly paid services; tax per the platform's admin rule (sample: VAT 14% included); service charge on platform invoices currently "مش مفعّلة".
R9 Words: "قيد" (accountant only), "إشعار دائن" (accountant) / "مرتجع فاتورة" (owner), "رسوم خدمة" (never بقشيش), "الضريبة", "عهدة" (accountant) / "فلوس مع المندوب" (owner).

SAMPLE DATA (today الأربع 16 ديسمبر 2026, now 1:20 م)
- فولت · Chart of accounts template "مصري · تجارة" · 5 roots: الأصول · الخصوم · حقوق الملكية · الإيرادات · المصروفات. Periods: نوفمبر 2026 مقفول (قفلته نهى الشربيني 5 ديسمبر) · ديسمبر 2026 مفتوح.
- "فلوسي فين" (owner tiles): الخزن 61,070 (خزينة فرع المعادي 48,320 + خزينة فرع الإسكندرية 12,750) · البنك 612,400 (بنك مصر – جاري) · مع المناديب 15,080 · عند شركات الشحن 27,640 (بوسطة) · محفظة المنصة 2,310 · ليك عند العملاء 184,500 · عليك للموردين 236,900. "كسبت كام" ديسمبر لحد النهارده: مبيعات 1,284,000 · صافي 96,400.
- Entry JV-2026-004812 (from hand-over TS-MAD-2026-0611, إمبارح 7:40 م): مدين خزينة فرع المعادي 14,100 · مدين مديونية مندوب – حسن جمال 200 · دائن عهدة المندوب حسن جمال 14,300 → "القيد ده متوازن ✓". Entry JV-2026-004813: مدين مصروف عمولات التوصيل 130 · دائن مستحقات المندوب حسن جمال 130.
- Posting rule example "لما المندوب يسلّم فلوس": من الخزنة اللي استلمت ← على عهدة المندوب; العجز على "مديونية مندوب" بموافقة.
- Not-posted events (2): "تسوية بوسطة BS-1127 · مفيش حساب لشركة الشحن دي · اربط الحساب" · "رسوم طلب #3181 (ماركت بليس) · مفيش قاعدة قيد للقناة دي · اعمل القاعدة".
- Bank matching: "اتطابق 84 من 90" (6 left).
- Carrier settlement BS-1127 (بوسطة): 46 شحنة · 27,640 ج.م · 44 اتطابقوا · 2 فيهم فرق.
- Customers: سنتر الهدى للإلكترونيات (طنطا) رصيد 65,257 · حد ائتمان 100,000 · متاح 34,743. Receipt RC-2026-1180: 20,000 من سنتر الهدى حصّلها وليد صبري النهارده 12:30 م على فاتورة MAD-2026-00031.
- Vendors: شركة نوفا مصر للتوزيع 180,000 · الشروق للإكسسوارات 56,900. Payment PV-2026-0412: 150,000 لنوفا مصر · خصم وإضافة 1% = 1,500 · هيتدفع 148,500 · مستني موافقة شريف منير.
- VAT ديسمبر لحد النهارده: ضريبة المبيعات 157,690 · ضريبة المشتريات 129,400 · المستحق 28,290. E-invoice: 3 اتبعتوا النهارده · 1 اترفض "الرقم الضريبي للعميل غلط".
- Budget: مصروفات التسويق ديسمبر · الميزانية 40,000 · الفعلي 31,200. Currency: مورد بالدولار "شنتشن نوفا" 12,000 دولار · "سعر مثال: 1 دولار = 49.50 ج.م".
- Tax rules فولت: "ضريبة القيمة المضافة 14% · شاملة في أسعار القطاعي · مضافة على الجملة · إجباري · كل الفروع" and "رسوم خدمة 12% · مضافة · اختيارية (الكاشير يقدر يشيلها) · فرع المعادي بس · من 1 يناير 2027" (scheduled). Exemption: "جمعية الأمل الخيرية · معفاة · الشهادة بتخلص 31 ديسمبر 2026".
- Invoice MAD-2026-00042 (فاتورة ضريبية, فولت logo): سنتر الهدى للإلكترونيات · طلب #3175 · 120 × كابل نوفا USB-C × 165 ("جملة · 50–199") = 19,800 · شحن 250 · ضريبة 14% = 2,807 · الإجمالي 22,857 ج.م · "فقط اثنان وعشرون ألفًا وثمانمائة وسبعة وخمسون جنيهًا مصريًا لا غير" · QR · "اتبعتت لمنظومة الفاتورة الإلكترونية ✓".
- What-if "سيناريو: فاتورة 2 يناير 2027" (service rule active): 19,800 + رسوم خدمة 12% 2,376 + شحن 250 = 22,426 · ضريبة 14% = 3,139.64 · الإجمالي 25,565.64.
- Credit note CN-2026-0007 on MAD-2026-00042: 10 × 165 = 1,650 + ضريبة 231 = 1,881 · السبب "تالف".
- فولت storefront receipt (delivered order, VLT-5530127): MAD-R-2026-00517 · موبايل نوفا 12، 128 جيجا 14,499 + شحن 50 = 14,549 · "شامل ضريبة القيمة المضافة 14%: 1,786.72" · issued at delivery 12:48 م.
- لمسة receipt (not VAT registered): LAM-R-2026-00311 · #10452 · تيشيرت قطن بيزك ×1 249 + شحن 50 = 299 · issued 15 ديسمبر 4:12 م · no tax lines.
- Platform invoices (platform logo "[اسم المنصة]"): PF-2026-11-0418 لمسة نوفمبر · رسوم طلبات المتجر 4,210 ج.م (شامل ضريبة 14%: 517.02). PF-2026-11-0419 فولت نوفمبر · رسوم طلبات المتجر 2,145 (شامل ضريبة: 263.42). فولت's wallet line "1 ديسمبر · الخدمات الشهرية · ديسمبر · −1,140" will appear on the December invoice. Top-up receipt TP-2026-118163: دفعت 1,020 · دخل المحفظة 1,000 · رسوم الدفع 20.

ACCOUNTING PAGES (file 10)
FN-01 Accounting home "فلوسي فين" (owner + accountant variants): the 7 tiles, each with «?» saying what it includes; tasks (حركات ما اتقيدتش 2 · سطور بنك 6 · موافقات · إقفال الشهر); P&L this month chart; first-time SetupChecklist (دليل الحسابات · الخزن والبنوك · الأرصدة الافتتاحية · الضرايب · الترقيم).
FN-02 Chart of accounts: TreeView + table, search, account sheet (type explained in words), template import; state "الحساب ده عليه حركات · تقدر توقفه بس".
FN-03 Entries list (accountant): DataList with filters (التاريخ · النوع · المصدر · الحالة · الحساب), source icon linking to its document, saved views; empty state.
FN-04 Entry page JV-2026-004812 (DocumentPage): header, lines grid with live balance "القيد ده متوازن ✓" (and an unbalanced draft showing "فيه فرق 200"), cost center, attachments, timeline, "اعكس القيد"; states draft / posted (locked) / reversed.
FN-05 Posting rules: list of events, rule editor (conditions → lines), "جرّب على حركة" test, versions, plain preview "لما المندوب يسلّم فلوس: …"; missing-rule warning.
FN-06 Not-posted queue: the 2 events with cause, fix link, "جرّب تاني"; empty "كل حاجة متسجلة".
FN-07 Cash & bank: accounts with balances, actions (قبض · دفع · تحويل بين خزن · جرد خزنة); per-user access note.
FN-08 Bank matching: statement lines vs ledger side by side, suggestions, "اعمل قيد من السطر ده", difference meter, progress "اتطابق 84 من 90"; finish blocked while a difference ≠ 0.
FN-09 Carrier settlements: import BS-1127, match by tracking number, 2 differences, post.
FN-10 Customer and vendor balances: aging buckets (0–30 · 31–60 · 61–90 · +90), statement, receipt/payment with allocation.
FN-11 Receipt / payment voucher: RC-2026-1180 and PV-2026-0412 (withholding line, ApprovalBar "مستني موافقة شريف منير"), attachments, print.
FN-12 Month close: checklist per item with status and a link to its fix screen (تسليم فلوس المناديب · مطابقة البنك · حركات ما اتقيدتش · جرد آخر الشهر · مراجعة الضرايب), exceptions with approvals, "اقفل ديسمبر" disabled until done; reopen needs a reason.
FN-13 Financial statements hub: ميزان المراجعة · الأرباح والخسائر · الميزانية · التدفقات النقدية · أعمار الديون; period and comparison pickers, cost-center filter, drill-down to entries, export; banner "الأرقام دي من القيود المرحّلة بس" and "الفترة لسه مفتوحة"; glossary «?» per line; owner view P&L in business words.
FN-14 Budgets: account × month grid, import, variance view (مصروفات التسويق 40,000 vs 31,200).
FN-15 Currencies & revaluation: rates table, revaluation run with preview for the dollar vendor.
FN-16 Tax reports: VAT summary by rate (157,690 / 129,400 / 28,290), withholding by vendor, export.
FN-17 E-invoice submissions: list with status, the rejected one with its reason and "عدّل وابعت تاني".

INVOICES, TAX AND CHARGES (file 10 unless noted)
IV-01 Taxes & charges list, two variants: (a) account فولت with the 2 rules (status: شغالة / مجدولة / منتهية, scope chips, dates, example calculation on each row); (b) لمسة empty state "مفيش ضرايب · الفواتير هتطلع إيصالات"; (c) platform variant in file 7 (admin chrome) "ضريبة القيمة المضافة 14% على رسوم الطلب والخدمات · شاملة" + "رسوم خدمة · مش مفعّلة · فعّل".
IV-02 Rule editor (step form): النوع (ضريبة · رسوم خدمة · رسوم تانية) → الحساب (نسبة · مبلغ ثابت) → شاملة أو مضافة → إجباري / اختياري / مش موجود → النطاق (البلد · الفرع · القسم · القناة) → على إيه بتتحسب → التواريخ → التقريب → الحسابات → الاسم AR/EN; live example invoice; plain summary "هتتضاف 12% خدمة على فواتير فرع المعادي من 1 يناير، والكاشير يقدر يشيلها"; states conflict warning, scheduled version.
IV-03 Calculation settings: order of operations (R4) with drag, rounding mode, issue moments per channel (R5), live example.
IV-04 Exemptions: list, certificate upload, expiry alert for جمعية الأمل.
IV-05 Template designer: upload logo, colours, font, field toggles (QR, المبلغ بالحروف, سياسة الاسترجاع, ختم وتوقيع), A4 / 80 mm / عربي / English previews side by side, versions; locked e-invoice fields with a lock icon "مطلوبة للفاتورة الإلكترونية". Hint "غيّر هنا وشوف النتيجة على اليمين".
IV-06 Templates list: default per branch / channel / document type (فاتورة · إيصال · إشعار دائن · بوليصة · عرض سعر).
IV-07 Invoice page MAD-2026-00042 (DocumentPage): lines with tier label, tax and charge breakdown with "إزاي اتحسبت", totals, AmountInWords, status, e-invoice badge, timeline, actions (اطبع · PDF · ابعت واتساب · إيميل · اعمل إشعار دائن); states draft, issued, partly credited, credited, e-invoice rejected; the what-if January frame with the 12% service line and the cashier's "شيل رسوم الخدمة" (logged).
IV-08 Credit note CN-2026-0007: lines from the invoice with returnable quantities, reason.
IV-09 Invoices list: filters (النوع · الحالة · الفرع · القناة · الفاتورة الإلكترونية), bulk send/print; empty state teaching R5.
IV-10 Platform billing (file 7): cycle settings (monthly on the 1st), run preview "1,391 فاتورة · نوفمبر 2026", issued list, credit notes, per-merchant statement; PF-2026-11-0418 and PF-2026-11-0419 with the platform logo, fees grouped by channel and schedule, services line, VAT included line.
IV-11 Merchant "فواتير المنصة" (file 3, next to the wallet; reached from the wallet chip): لمسة list (PF-2026-11-0418, top-up receipts like TP-2026-118163 with "رسوم الدفع 20"), download PDF; plus a فولت variant frame in file 10 showing the services line.
IV-12 80 mm receipt preview: MAD-R-2026-00517 with monochrome logo, items, "شامل ضريبة 14%: 1,786.72", QR, return policy; plus the لمسة A4/phone receipt LAM-R-2026-00311 without tax lines, linked from the storefront order/tracking page ("الإيصال").

ACCEPTANCE CHECKS
Q-01 JV-2026-004812 balances (14,300 = 14,100 + 200) and links to TS-MAD-2026-0611; posted entries show no edit/delete, only "اعكس القيد".
Q-02 Owner frames use business words only; accountant words appear only in accountant frames or glossary tooltips.
Q-03 Every computed amount (tax, service, totals, withholding) has "إزاي اتحسبت"; 22,857 and 25,565.64 are correct to the piaster.
Q-04 The service-charge rule is shown as scheduled (from 1 يناير 2027) and is absent from MAD-2026-00042 dated today.
Q-05 لمسة documents say "إيصال" and show no tax lines; فولت retail receipt says "شامل".
Q-06 Platform invoices use the platform logo; account invoices use the account logo; both families exist.
Q-07 The month-close button is disabled while checklist items are open.
Q-08 Tiles on FN-01 add up as listed (61,070 = 48,320 + 12,750; 15,080 matches message 03).
Q-09 Every list has empty, loading, error and no-permission states.
Q-10 No invoice or receipt shows customer data for an unconfirmed order.

REQUIRED REPLY FORMAT
1. Table: ID (FN-01 … FN-17, IV-01 … IV-12) | Done / Partly / Not done | file and frame captions created.
2. Q-01 … Q-10 Pass / Fail.
3. Screen count per file (3, 7, 10) and total.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. If not finished, end with "continue from ID X".
```
