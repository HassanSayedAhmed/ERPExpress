# Retest fixes, second pass · messages for Claude Duet

Send these 3 boxes in order, one per message, and wait for the full reply each time. Copy only the text inside each box. The report is [retest-round7.md](retest-round7.md).

Send them even if commit `b94bdf5` is merged: Duet's own project does not have those corrections, so its next export would bring the old values back.

## Box 1 of 3 · Business rules and accounting

```text
ROUND 7 · BOX 1 OF 3 · BUSINESS RULES AND ACCOUNTING
Change ONLY what is listed. Keep every other frame, copy and number. Today is الأربع 16 ديسمبر 2026, now 1:20 م. Reply with: ID | Done / Partly | frames changed. If you run long, stop at a clean ID and write "continue from ID X".
For reference, a corrected copy of these pages is on the GitHub branch claude/fervent-sagan-2ux7df. If it differs from this box, this box wins.

R7-01  File 9, shipment VLT-5530127 (14,549 ج.م): حسن holds only 11,870, so this one was paid by card on his machine.
  - OP-03: next step "الدفع كان بالكارت على الماكينة · مفيش كاش مع المندوب"; milestones "اتدفعت بالكارت · 16 ديسمبر 12:48 م · ماكينة حسن جمال" then "وصلت البنك —"; payment method "كارت على الماكينة".
  - OP-09: row 1 "مدفوعة بالكارت على الماكينة · مش من الكاش"; totals "كاش متوقع 21,450" and "كاش اتحصّل لحد دلوقتي 11,870".
  - AP-02 (all frames): "كاش من 8 شحنات · والتاسعة بالكارت"; English "Cash from 8 shipments · the 9th by card".
  - AP-06: «حصّل كاش» → "المطلوب تحصيله".
R7-02  File 9 OP-11 and OP-20, reason «العميل رفض الاستلام»: "هترجع للتاجر · العميل هيدفع الشحن بس: 50 ج.م".
R7-03  File 9 OP-20: the label is "كود الاستلام على واتساب للطلبات من" with no brackets and no number. The amount is only in the field next to it (2,000) with the switch.
R7-04  File 9 OP-16 list: وليد صبري | مبيعات | الدلتا | 20,000 ج.م. تامر عيد | مبيعات | الصعيد | 0. Add one courier who does both: ياسر نبيل | الاتنين | المعادي | 0 ج.م | —.
R7-05  Company-wide «فلوس مع المناديب» = 35,080 = حسن 11,870 + سيد 3,210 + وليد 20,000. Change 15,080 → 35,080 in file 1 ERPWhatNextCard, file 6 and file 12 RP-06, file 8 owner and accountant homes (Arabic, English, phone, and behind the palette), file 10 FN-01, FN-12, FN-13. Oldest amount "من 10:05 ص". KEEP 15,080 on the dispatcher home and in file 9, and label the OP-01 and OP-15 totals "إجمالي مناديب التوصيل".
R7-06  File 10 FN-13 trial balance: 1310 = 35,080. Add "1320 فلوس عند شركات الشحن 27,640", "1330 رصيد محفظة المنصة 2,310", "1400 المخزون 1,126,450" (all debit). 3100 = 1,687,860. Totals 3,237,050 = 3,237,050.
R7-07  Entry for invoice MAD-2026-00042 becomes JV-2026-004815 (was 004811) in file 1 ERPDocumentPage, file 10 FN-03 and the spec. FN-03 order, newest first: 004815 today 11:40 ص, 004814 today 11:10 ص, 004813 yesterday 7:40 م, 004812. Count «الكل 4815».
R7-08  RC-2026-1175 (20,000, 15 ديسمبر) is from مكتبة النور in file 10 FN-08 (bank line and receipt) and file 8 SH-18. SH-18 payment row: "PV-2026-0408 | دفع | الشروق للإكسسوارات | 40,000 ج.م | 14 ديسمبر".
R7-09  File 10 IV-05: the invoice sample date is 16 ديسمبر 2026 / 16 Dec 2026.
R7-10  File 10: add the prefix "سيناريو:" to the FN-04 unbalanced draft, FN-15 revaluation, IV-07 partial return and IV-08 credit note. IV-09 credit row: "CN-2026-0006 | مكتبة النور · مرتجع | إمبارح | 1,140 ج.م".
R7-11  Approvals: the quote discount is approved by هشام لطفي and payment PV-2026-0412 by شريف منير. File 8 owner homes (SH-11, SH-19 English, SH-05): replace «تسوية عادل كمال» / "Adel Kamal settlement" with "دفع PV-2026-0412" / "payment PV-2026-0412". SH-09 note: "نهى بتشوف اللي مستني موافقتها هي بس. خصم عرض السعر مستني هشام لطفي، ودفع نوفا مصر مستني شريف منير."
R7-12  File 13 PI-06 (PO-2026-0117): approved by نهى at 3:12 م, sent to the vendor at 3:40 م. Approval always comes first.
R7-13  File 13 SL-02 rows use order numbers: "#3171 | المتجر | مروة حسني | 14,549 | اتسلمت", "#3168 | المتجر | بوسطة BOS-77812341 | 1,120 | اتشحن", "#3179 | المتجر | مخفي لحد التأكيد | 2,200 | مستني التأكيد".
R7-14  File 7: PA-02 «قيد المراجعة» dialog: "المتجر هيفضل مفتوح والطلبات هتتسجّل، بس رسايل التأكيد والكشف هيقفوا لحد ما تخلّص". Fees: "التأكيد يقف لما الرصيد ينزل عن". Abuse case #91: −55 ج.م. IV-10 empty state: "فواتير الرسوم بتتعمل لوحدها أول كل شهر."
R7-15  File 7 IN-10 and IV-10, no-permission state: "دورك مش بيشوف القائمة دي. اطلب من مدير المنصة يغيّر صلاحياتك."
R7-16  File 4 English wallet step: "Only on orders the customer confirms, that you reveal, or that are paid by card."
R7-17  File 2 English product pages: no shipping before a governorate is chosen: "Order now · EGP 18,999" and "Order now · EGP 420".
R7-18  File 6 "Customers states" and "Store settings": the blocked customer is منى السيد, "من طلب #10449 · حظرها مصطفى عادل 15 ديسمبر 5:10 م · رفض الشحنة على الباب". Same text in the spec.
R7-19  Spec document: the older lines about the −500 floor say card payment only. Make them "الدفع بالكارت والطلبات اليدوية (الافتراضي، والأدمن يقدر يغيّره أو يلغيه)".
```

## Box 2 of 3 · One value everywhere

```text
ROUND 7 · BOX 2 OF 3 · ONE VALUE EVERYWHERE
Same rules as box 1. Only sample values change here.

R7-20  PO-2026-0119 is from الشروق للإكسسوارات everywhere (file 8 SH-07, SH-09): 300 × كابل نوفا USB-C متر at 95 = 28,500, and 150 × شاحن نوفا 25 وات at 230 = 34,500. Total 63,000. File 13 PI-15: الشروق "15 يوم آجل | 56,900 ج.م". PI-05: PR-2026-0051 is 20 × جراب نوفا 12 شفاف.
R7-21  File 8 warehouse home: PO-2026-0117 is from شركة نوفا مصر للتوزيع, 40 قطعة; the transfer is TR-2026-0045.
R7-22  File 8 dispatcher home: with couriers 15 (مندوبين), delivered 14, waiting "5 المعادي · 3 حلوان · 1 التجمع".
R7-23  File 8 sales manager home: discount by تامر عيد; team 380,300 of 650,000 (59%); وليد 262,300 (66%); تامر 118,000 (47%); third card "تامر عيد عند 47% من هدفه · باقي 15 يوم في ديسمبر". File 13 SL-01 and SL-04: waiting from 1 س and 1 س 20 د.
R7-24  File 8 notifications: "حسن جمال سلّم 9 من 18 شحنة · لسه في المشوار · معاه 11,870 ج.م" and "موبايل نوفا 12 متاح منه 8 · مخزن سموحة · تحت حد الطلب"; the low-stock cards say the same. SH-12 photo example uses VLT-5530119. SH-17: #3142 is 20,000.
R7-25  VLT-5530127 was sold at 12:48 م in file 13 PI-02, PI-03 (from "مع المناديب") and PI-14, and file 11 IN-08. SL-11: the cable has 220 available. SL-22 (a): #3175 fee at 11:15 ص.
R7-26  File 11 IN-18: #3181 accepted by هشام لطفي. File 14 ER-08: the address change was by إسلام ممدوح.
R7-27  Bestsellers in file 6 (old report and RP-06) and file 12 RP-06: فستان كتان ميدي 64, بلوزة قطن سادة 51, فستان صيفي مشجر 33. Old report money: 47,936 / 17,799 / 31,317, then تيشيرت قطن بيزك 30 (7,470) and عباية كريب سادة 19 (15,181).
R7-28  File 12 RP-09 Sundays: 13 ديسمبر, 6 ديسمبر, 29 نوفمبر.
R7-29  File 7 counts: abuse cases 11 (4 قيد المراجعة · 7 جديدة) in the menu and all dashboards; PA-01 stores with stopped confirmation 37 («متاجر التأكيد متوقف عندها»), failed top-ups 9; SL-17 22 شركة. PA-02: جملة المعادي is قيد المراجعة with 640 ج.م; لمسة joined 4 مايو 2026. PA-06: wallets 2.96 مليون, December fees 3.6 مليون (sample), adjustment "ستايل هاوس · 45 ج.م".
R7-30  File 5 store size: 24 products = فساتين 7, عبايات 3, بلوزات 6, أحذية 4, and the rest. Dresses list shows dresses only: "6 من 7 منتجات", "شفت 5 من 6", "اعرض 1 كمان". Search «فستان ك» has 5 results. Same in English.
R7-31  File 5 review page is about the T-shirt: "رأيك في التيشيرت؟" and "صفحة التيشيرت". Review link for #10452 is lamsa.com/r/Hm42p… in files 1 and 5.
R7-32  Same order, same item: #10531 is كوتشي أبيض كلاسيك 42, 649 + 50 = 699 (files 2 and 5); the store-cancelled order in file 5 is عباية كريب سادة أسود L, 799 + 50 = 849; the English card order is Printed summer dress Pink S, 949 + 50 = 999; the paid-by-card address is الجيزة، الدقي.
R7-33  File 3: #10531 came at 12:44 م; the grace-limit card order is #10534 at 1:19 م; #10486 dress is size M; #10461 abaya is أسود · L; TP-2026-118163 is 15 ديسمبر. File 2: the desktop order number is #3180; the matching sneaker is 649 and the pair is 890 instead of 998.
R7-34  File 6: سارة عبد الرحمن received 2 of 3 orders, 1,598 ج.م; تيشيرت قطن بيزك has stock 46 and is visible; average order 875. File 4 preview button: 749 ج.م.
R7-35  File 1 ERPLineItemsEditor: Nova 12 retail 14,499, line 72,495. ERPMoneyMilestones: #3142 ordered 9 ديسمبر 10:50 ص, collected 16 ديسمبر 12:30 م, RC-2026-1180, waiting for وليد صبري's settlement.
R7-36  File 5 store types page, electronics: do not repeat the same phone twice. Use "موبايل نوفا 11، 128 جيجا" at 10,799 instead of 11,999 (خصم 10%).
```

## Box 3 of 3 · Cut-off screens

```text
ROUND 7 · BOX 3 OF 3 · SCREENS CUT OFF AT THE BOTTOM
R7-37  65 screens are taller than their frame, so the bottom is hidden. Set each frame's height to the full height of its content. Do not remove, shrink or scroll content. Apply this to every frame you change from now on, and check it before you export.
The list below is: frame, current height → height needed. If boxes 1 and 2 changed a frame, measure it again.
File 1: ProductCard preview 470→483 | ConfirmDialog preview 640→727 | EmptyState preview 380→642 | ERPAmountInWords preview 240→300 | ERPApprovalBar preview 260→624 | ERPCalcBreakdown preview 380→450 | ERPChartCard preview 2040→5120 | ERPConditionBuilder preview 340→712 | ERPDataList preview 1840→5128 | ERPDocumentPage preview 3340→7746 | ERPFiltersDrawer preview 800→1760 | ERPFormBuilderFields preview 680→2018 | ERPHelpPopover preview 340→544 | ERPKpiTile preview 280→768 | ERPLineItemsEditor preview 460→1054 | ERPMappingTable preview 380→606 | ERPModuleState preview 280→454 | ERPMoneyMilestones preview 300→460 | ERPPageHeader preview 460→624 | ERPPermissionMatrix preview 660→1310 | ERPPrintPreview preview 680→1088 | ERPSandboxAndSupport preview 240→392 | ERPScanStation preview 940→3038 | ERPSetupChecklist preview 680→1112 | ERPStatusChip preview 340→648 | ERPTeachingEmpty preview 460→1200 | ERPTimeline preview 940→1552 | ERPTourStep preview 300→452 | ERPTreeView preview 1000→1696 | ERPWhatNextCard preview 300→480
File 2: Product page · fashion · Arabic 2280→2660 | Product page · fashion · English 2020→2196 | Product page · electronics · desktop 1680→1753
File 3: Orders · confirmation paused 1080→1221 | Orders · desktop, filters and bulk actions 1360→1818 | Order detail · waiting for WhatsApp 1260→1277 | Order detail · confirmed, choose carrier 2300→2440 | Order detail · no reply · English 1200→1313 | Order detail · desktop 1040→1192 | Wallet · Arabic phone 1690→1892 | Wallet · balance card states 1900→1984 | Wallet · below the grace limit 1120→1238 | Top up 860→1020
File 4: 5 · Generated store preview · desktop 800→807
File 5: Home · desktop 2700→2754
File 6: Overview, phone 1240→1258 | Product editor 2260→2631 | Shipping settings 1700→1978 | Products · reviews (التقييمات) 1300→1340
File 7: Merchants 1080→1250 | Merchant detail, move database 2200→2628 | Fee settings 1020→1047 | Wallets and adjustments 1220→1447 | Protection limits, WhatsApp cost, top-up fee settings 2340→2875 | SL-16 Order fee per channel 1692→2075 | SL-17 Fee schedule new version 1020→1056
File 8: SH-19 English LTR · header, ERP sidebar, palette, owner home 1120→1168 | SH-20 3-click check 1020→1081
File 9: OP-19 Commission lists 1020→1037 | OP-20 Delivery settings 2260→2298 | OP-21 Notification matrix (the one for the whole account) 1420→1525
File 10: IV-05 Template designer 1220→1518
File 13: PI-08 Vendor bill and 3-way match 1020→1131 | SL-02 Orders (all channels) 1680→1856 | SL-21 Agent app and portal › catalog and cart with tiers 760→918

When all 3 boxes are done, push the export to a new GitHub branch and add a short report: ID | Done / Partly | frames changed.
```
