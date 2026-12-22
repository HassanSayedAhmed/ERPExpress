# Round 7 corrections · messages for Claude Duet

Send these 5 boxes to Duet in order, one box per message, after it finishes the previous one. Copy only the text inside each box. The reasons are in [Round 7 retest and fixes.md](../../Round%207%20retest%20and%20fixes.md).

## Box 1 of 5 · Rules + files 1–4

```text
RULES FOR ALL BOXES (read once, they apply to every box)
- These corrections come from a retest of your 21 December export. Change ONLY what is listed. Keep every other frame, copy, number and caption as it is. Do not add files or frames (box 5 is the only exception, and says where).
- Each line is: ID · screen: «old» → «new». If you do not find the old text, do not guess: report the ID as "Not found".
- If an older message (round 5, round 6, or the retest fixes) says something different, THIS message wins.
- Sample time is unchanged: الأربع 16 ديسمبر 2026, 1:20 م.
- SHARED VALUES, the same on every screen:
  · «فلوس مع المناديب» for the whole company = 35,080 = حسن جمال 11,870 + سيد رجب 3,210 + وليد صبري 20,000 (sales agent). Screens about delivery couriers only stay 15,080.
  · Shipment VLT-5530127 (order #3171, مروة حسني, 14,549) was delivered 12:48 م and paid by card on the courier's machine. No cash. It never counts in a courier's custody.
  · PO-2026-0119 = الشروق للإكسسوارات: كابل نوفا USB-C متر 300 × 95 = 28,500 + شاحن نوفا 25 وات 150 × 230 = 34,500 = 63,000.
  · Approval owners: PO-2026-0119 نهى الشربيني · discount on QT-2026-0231 هشام لطفي · PV-2026-0412 شريف منير.
  · لمسة has 24 products: فساتين 7 · عبايات 3 · بلوزات 6 · أحذية 4 · طرح وإكسسوارات 4.
- Reply after each box with a table: ID | Done / Partly / Not found | what changed. If you run long, stop at a clean ID and write "continue from ID X".

ROUND 7 CORRECTIONS · BOX 1 OF 5 · FILES 1–4

R7-01 · ALL FILES, frame height: these screens are cut off at the bottom. Make each frame as tall as its content, and check that nothing is clipped:
  File 1: ProductCard, ConfirmDialog, EmptyState, Skeleton, and every ERP component preview except ERPGlossaryTerm.
  File 2: Product page fashion Arabic, fashion English, electronics desktop.
  File 3: Orders confirmation paused, Orders desktop, Order detail (waiting, confirmed, English no reply, desktop), Wallet (Arabic phone, balance states, below the grace limit), Top up.
  File 4: Generated store preview desktop.
  File 5: Home desktop.
  File 6: Overview phone, Product editor, Shipping settings, Products reviews.
  File 7: Merchants, Merchant detail, Fee settings, Wallets and adjustments, Protection limits, SL-16, SL-17 (the «نسخة جديدة» drawer hides its own buttons).
  File 8: SH-07 desktop (last line of the palette is cut), SH-09, SH-19, SH-20.
  File 9: OP-19, OP-20, OP-21. File 10: FN-13, IV-05. File 13: PI-08, SL-02, SL-21.

FILE 1 · Design system
R7-02 · WhatsAppTemplates (AR and EN), also file 5 templates: the review link of order 10452 «lamsa.com/r/k7Qx9…» → «lamsa.com/r/Hm42p…». The tracking link of 10461 stays k7Qx9.
R7-03 · ERPDocumentPage, all states: «JV-2026-004811» → «JV-2026-004815».
R7-04 · ERPLineItemsEditor (AR and EN): retail price «13,900» → «14,499»; line total «69,500» → «72,495».
R7-05 · ERPMoneyMilestones (AR and EN): order «#3175» → «#3142»; ordered «16 ديسمبر 10:50 ص» → «9 ديسمبر 10:50 ص» (16 Dec 10:50 AM → 9 Dec 10:50 AM); collected «16 ديسمبر 12:40 م» → «16 ديسمبر 12:30 م» (16 Dec 12:40 PM → 16 Dec 12:30 PM); «RC-2026-0318» → «RC-2026-1180»; «مستنية تسوية حسن جمال» → «مستنية تسوية وليد صبري» (Waiting for Hassan Gamal's settlement → Waiting for Walid Sabry's settlement).
R7-06 · ERPWhatNextCard (AR and EN): «15,080» → «35,080».

FILE 2 · Storefront product page and checkout
R7-07 · Product page fashion, matching items (AR and EN): the white sneaker «599» → «649»; the bundle old price «948» → «998». The bundle price 890 stays.
R7-08 · Order placed desktop (فولت): order «20931» → «3180» in all 3 places, WhatsApp message included.
R7-09 · Order placed, confirmation delayed (#10531): item «تيشيرت قطن بيزك · أبيض · M · 249» → «كوتشي أبيض كلاسيك · 42 · ×1 · 649»; total «299» → «699»; use the sneaker image.
R7-10 · English electronics and food product pages: the order button must not include shipping before a governorate is chosen: «19,049» → «18,999»; «470» → «420».

FILE 3 · Merchant orders and wallet
R7-11 · Orders confirmation paused, and Order states (#10531): «النهارده 12:20 م» → «النهارده 12:44 م». It must come after the 12:40 م pause.
R7-12 · Wallet below the grace limit: «رسوم كارت #10530» → «رسوم كارت #10534»; its time «1:10 م» → «1:19 م».
R7-13 · Order confirmed #10486: «بيج · S» → «بيج · M».
R7-14 · Order shipped #10461: «بيج · مقاس واحد» → «أسود · L».
R7-15 · IV-11: TP-2026-118163 date «16 ديسمبر» → «15 ديسمبر».

FILE 4 · Onboarding and store design
R7-16 · Store design sections, product button: «الطلب الآن · 799» → «الطلب الآن · 749».
R7-17 · English onboarding, wallet step: «Only on orders the customer confirms or that you reveal.» → «Only on orders the customer confirms, that you reveal, or that are paid by card.»
```

## Box 2 of 5 · Files 5 and 6

```text
ROUND 7 CORRECTIONS · BOX 2 OF 5 · FILES 5 AND 6 (same rules as box 1)

FILE 5 · Storefront
R7-18 · Category listing «فساتين» (phone, desktop, filter sheet): count «23 من 48 منتج» → «6 من 7 منتجات». Remove the cards «بلوزة قطن سادة», «تيشيرت قطن بيزك» and «كوتشي أبيض كلاسيك»: this category shows dresses only. The 5 dress cards stay.
R7-19 · Category listing, end of list: phone «شفت 8 من 23 · اعرض 8 كمان» → «شفت 5 من 6 · اعرض 1 كمان» with the progress bar at 83%. Desktop: replace the page numbers (1 · 2 · 3 · التالي) with the same block. Close the empty space above the footer.
R7-20 · Filter sheet button: «اعرض 23 منتج» → «اعرض 6 منتجات». English filter sheet: «Show 9 products» → «Show 6 products».
R7-21 · Desktop filter list and Home desktop categories: فساتين «48» → «7»; عبايات «22» → «3»; بلوزات «31» → «6»; أحذية «14» → «4». On Home write «منتجات» after the number.
R7-22 · Search (suggestions, results, AR and EN): «14» results → «5»: «كل نتايج «فستان ك» (5)», «5 نتايج», «عرض كل النتايج (5)», «All results for “Linen d” (5)», «5 results».
R7-23 · Listing «المتاح بس» frame: remove the blouse and the sneaker. English listing: remove «Plain cotton blouse» and «Classic white sneaker».
R7-24 · Card payment paid (#10484): address «القاهرة، مدينة نصر» → «الجيزة، الدقي».
R7-25 · Review page (#10452 is a T-shirt): «رأيك في الفستان؟» → «رأيك في التيشيرت؟»; «على صفحة الفستان» → «على صفحة التيشيرت».
R7-26 · Home and listing, electronics and food:
  · The second «موبايل نوفا 12، 128 جيجا» card (خصم33%, 21,499) → «موبايل نوفا 11، 128 جيجا», «6.5 بوصة · 128 جيجا · 4500 مللي», 4.5 (88), 10,799 instead of 11,999, «خصم10%».
  · «موبايل لايت 5، 64 جيجا»: specs «128 جيجا» → «6.7 بوصة · 64 جيجا · 5000 مللي».
  · عسل برسيم 1 كجم: «84 ج.م / 100 جم · 3 بـ 1,150 ج.م» → «29 ج.م / 100 جم · 2 بـ 550 ج.م».
  · عسل موالح 500 جم: «38 ج.م / 100 جم · 2 بـ 720 ج.م» → «42 ج.م / 100 جم · 2 بـ 400 ج.م».
R7-27 · English card payment, "your order is confirmed": «Linen midi dress · Beige · M · 749 / 799» → «Printed summer dress · Pink · S · ×1», EGP 949, paid 999, with that dress image.
R7-28 · Tracking #10531 (AR and EN): the linen dress → «كوتشي أبيض كلاسيك · 42 · ×1» (Classic white sneaker), 649, total 699, sneaker image.
R7-29 · Tracking #10458 (AR and EN): the printed dress → «عباية كريب سادة · أسود · L · ×1» (Plain crepe abaya · Black · L · ×1), 799, total 849, abaya image.
R7-30 · English contact: «10 AM to 10 PM» → «10 AM to 8 PM».

FILE 6 · Merchant dashboard
R7-31 · Customers: average order «874» → «875».
R7-32 · Old reports frame, bestsellers: فستان كتان ميدي 64 · 47,936 / بلوزة قطن سادة 51 · 17,799 / فستان صيفي مشجر 33 · 31,317 / تيشيرت قطن بيزك 30 · 7,470 / عباية كريب سادة 19 · 15,181.
R7-33 · Reports «ملخص المتجر» dashboard (also file 12 RP-06): لمسة bestsellers → فستان كتان ميدي 64 · بلوزة قطن سادة 51 · فستان صيفي مشجر 33. In the فولت dashboard «فلوس مع المناديب» «15,080» → «35,080».
R7-34 · Customer states, سارة عبد الرحمن (both frames): delivered «3 من 3» → «2 من 3»; bought for «2,397» → «1,598», because #10486 is not delivered yet.
R7-35 · Blocked number, in Customers states and Store settings: «أحمد فتحي» (#10452 was delivered) → «منى السيد», letter «م», «محظورة», 012 6655 4433, «1 طلب · 12 ديسمبر», 1,024. The line becomes «من طلب #10449 · حظرها مصطفى عادل 15 ديسمبر 5:10 م · رفض الشحنة على الباب».
R7-36 · Products list states: تيشيرت قطن بيزك «المخزون 0 · خلص» → «المخزون 46 · ظاهر».
```

## Box 3 of 5 · Files 7 and 8

```text
ROUND 7 CORRECTIONS · BOX 3 OF 5 · FILES 7 AND 8 (same rules as box 1)

FILE 7 · Platform admin
R7-37 · Dashboard (both frames: Dashboard and «Dashboard · new admin shell», and file 8 SH-15): «9 حالات تلاعب مفتوحة · 4 منهم قيد المراجعة · 2 جديدة من نفس الصاحب أو الجهاز» → «11 حالة تلاعب مفتوحة · 4 منهم قيد المراجعة · 7 جديدة». Side menu badge «مراقبة التلاعب 9» → «11» on every page.
R7-38 · Dashboard: «أكبر المتاجر · آخر 30 يوم» → «أكبر المتاجر على القاعدة المشتركة · آخر 30 يوم».
R7-39 · Fee settings: «التأكيد يقف لما الرصيد يوصل» → «التأكيد يقف لما الرصيد ينزل عن». At exactly −50 confirmation still works.
R7-40 · Wallets: move the 1:14 م row (ستايل هاوس, #20931) to the top; the list is newest first.
R7-41 · Abuse monitoring, شنط ليالي: «لحد −50 ج.م» → «لحد −55 ج.م».
R7-42 · Protection limits: delete «قرارات 21 ديسمبر 2026 · » and keep «كل القيم أمثلة بتتظبط من هنا».
R7-43 · IV-10: «آخر كل شهر» → «أول كل شهر».
R7-44 · SL-17: «46 شركة» → «22 شركة» in both frames (the number using «مندوب مبيعات»).
R7-45 · PA-01 «محتاج منك»: «3 حالات إساءة مستنية مراجعة» → «11»; «5 متاجر متوقفة» → «37 متاجر التأكيد متوقف عندها»; «4 شحنات محفظة فشلت النهارده» → «9».
R7-46 · PA-02: لمسة start date «2 مارس 2026» → «4 مايو 2026»; جملة المعادي «شغال · -180» → «قيد المراجعة · 640».
R7-47 · PA-02 review dialog: «المتجر هيفضل ظاهر بس الطلبات الجديدة هتتوقف لحد ما تخلّص» → «المتجر هيفضل مفتوح والطلبات هتتسجّل، بس رسايل التأكيد والكشف هيقفوا لحد ما تخلّص».
R7-48 · PA-06: merchant wallets «2.84 مليون» → «2.96 مليون»; December order fees «2.04 مليون» → «3.6 مليون» (sample estimate); «تعديل رصيد · لمسة · 50» → «تعديل رصيد · ستايل هاوس · 45».

FILE 8 · App shell
R7-49 · Every فولت owner home frame (SH-11b and the frames that reuse it: SH-06, SH-07 desktop, SH-08, SH-10, SH-13, SH-19 English), SH-05 phone, SH-11d accountant and the SH-13 tour: «15,080» → «35,080». Oldest amount «من 9:10 ص» → «من 10:05 ص» (since 9:10 AM → since 10:05 AM). SH-11f dispatcher stays 15,080.
R7-50 · Same frames, approvals card: «تسوية عادل كمال» → «دفع PV-2026-0412» (Adel Kamal settlement → payment PV-2026-0412). SH-05: «أمر شراء · خصم · تسوية» → «أمر شراء · خصم · دفع».
R7-51 · Same frames, low stock: «فاضل منه 3 في المعادي» → «متاح منه 8 في سموحة» (has 3 left in Maadi → has 8 available in Smouha).
R7-52 · SH-09: supplier «مؤسسة النيل للموبايلات» → «الشروق للإكسسوارات»; replace the phone line (5 × 12,600) with the 2 lines of PO-2026-0119 from box 1; note → «خصم عرض السعر مستني هشام لطفي، ودفع نوفا مصر مستني شريف منير».
R7-53 · SH-10 notifications: «حسن جمال قفل مشواره · 14 شحنة» → «حسن جمال سلّم 9 من 18 شحنة · لسه في المشوار · معاه 11,870 ج.م»; «موبايل نوفا 12 فاضل منه 3 · مخزن المعادي» → «موبايل نوفا 12 متاح منه 8 · مخزن سموحة · تحت حد الطلب».
R7-54 · SH-11e warehouse: «من مؤسسة النيل للموبايلات · 120 قطعة» → «من شركة نوفا مصر للتوزيع · 40 قطعة · وصلت 11:40 ص»; incoming today «120 قطعة» → «40 قطعة»; «TR-2026-0044» → «TR-2026-0045» (0044 already left yesterday).
R7-55 · SH-11f dispatcher: «3 مدينة نصر» → «3 حلوان»; out for delivery «31 · 3 مناديب» → «15 · مندوبين»; delivered today «22» → «14».
R7-56 · SH-11g sales manager: QT-2026-0231 «وليد صبري» → «تامر عيد»; target «68% · 612,000 من 900,000» → «59% · 380,300 من 650,000»; وليد «341,000 · 76%» → «262,300 · 66% من هدفه»; تامر «271,000 · 60%» → «118,000 · 47% من هدفه»; alert «تامر عيد ما زارش حد النهارده · آخر زيارة إمبارح 4:10 م» → «تامر عيد عند 47% من هدفه · باقي 15 يوم في ديسمبر».
R7-57 · SH-12 photo setting example: «شحنة #3175» → «شحنة VLT-5530119».
R7-58 · SH-17 portal: #3142 «42,400» → «20,000».
R7-59 · SH-18 vouchers: «RC-2026-0311 · سنتر الهدى للإلكترونيات · 22,857» → «RC-2026-1175 · مكتبة النور · 20,000»; «PY-2026-0127 · مؤسسة النيل للموبايلات» → «PV-2026-0408 · الشروق للإكسسوارات» (40,000 stays).
```

## Box 4 of 5 · Files 9–14

```text
ROUND 7 CORRECTIONS · BOX 4 OF 5 · FILES 9–14 (same rules as box 1)

FILE 9 · Delivery and courier app
R7-60 · OP-01 and OP-15 table total: «الإجمالي · 15,080» → «إجمالي مناديب التوصيل · 15,080».
R7-61 · OP-03 VLT-5530127: next step «الفلوس مع المندوب لحد ما يسلّمها للخزنة» → «الدفع كان بالكارت على الماكينة · مفيش كاش مع المندوب». Milestones «اتحصّلت من المندوب · حسن جمال» → «اتدفعت بالكارت · 16 ديسمبر 12:48 م · ماكينة حسن جمال»; «دخلت الخزنة» → «وصلت البنك —». Proof «الدفع: كاش» → «كارت على الماكينة».
R7-62 · OP-09 run sheet, row 1: → «مدفوعة بالكارت على الماكينة · مش من الكاش». «تحصيل متوقع» → «كاش متوقع» (21,450); «اتحصّل لحد دلوقتي» → «كاش اتحصّل لحد دلوقتي» (11,870).
R7-63 · OP-11 row VLT-5530131, and OP-20 reasons list, «العميل رفض الاستلام»: next step «العميل هيدفع الشحن بس: 50 ج.م» → «هترجع للتاجر · العميل هيدفع الشحن بس: 50 ج.م».
R7-64 · OP-16: وليد صبري → zone «الدلتا», holds «20,000»; تامر عيد role «الاتنين», zone «المعادي» → «مبيعات», «الصعيد».
R7-65 · AP-02 (all frames): «من 9 شحنات اتسلمت» → «كاش من 8 شحنات · والتاسعة بالكارت» (From 9 delivered shipments → Cash from 8 shipments · the 9th by card).
R7-66 · AP-06: «حصّل كاش» → «المطلوب تحصيله».
R7-67 · AP-07 first frame: the selected payment method is «كارت على الماكينة», not «كاش».

FILE 10 · Accounting and invoices
R7-68 · FN-01 (owner and accountant), FN-12 and FN-13: «15,080» → «35,080». FN-01 subtitle → «حسن 11,870 · سيد 3,210 · وليد 20,000».
R7-69 · FN-03: «JV-2026-004811» → «JV-2026-004815», «الكل 4812» → «4815», newest first: 4815, 4814, 4813, 4812.
R7-70 · FN-04: caption «مسودة فيها فرق 200» → «سيناريو: مسودة فيها فرق 200».
R7-71 · FN-08: «تحويل من سنتر الهدى» → «تحويل من مكتبة النور», and RC-2026-1175 → «تحويل بنكي · مكتبة النور».
R7-72 · FN-13 trial balance: after 1310 add 3 debit rows «1320 فلوس عند شركات الشحن 27,640», «1330 رصيد محفظة المنصة 2,310», «1400 المخزون 1,126,450», each with a «?» hint. 3100 «511,460» → «1,687,860». Both totals «2,060,650» → «3,237,050».
R7-73 · FN-15: caption → «سيناريو: إعادة التقييم · شنتشن نوفا».
R7-74 · IV-05 previews: MAD-2026-00042 «15 ديسمبر 2026» → «16 ديسمبر 2026» (15 Dec 2026 → 16 Dec 2026).
R7-75 · IV-07 return frame: caption → «سيناريو: مرتجع جزئي · CN-2026-0007». IV-08: caption → «سيناريو: مرتجع فاتورة · 10 قطع تالفة».
R7-76 · IV-09 credit note row: → «CN-2026-0006 · مكتبة النور · مرتجع · إمبارح · 1,140 ج.م».

FILE 11 · Integrations
R7-77 · IN-08: delivery event of VLT-5530127 and the last delivery time «12:40 م» → «12:48 م».
R7-78 · IN-18 #3181, both frames: accepted by «نهى الشربيني» → «هشام لطفي · 11:05 ص».

FILE 12 · Reports
R7-79 · RP-06: same two changes as R7-33 in box 2 (لمسة bestsellers 64 / 51 / 33; فولت «35,080»).
R7-80 · RP-09, Sundays: «الحد 14 ديسمبر» → «الحد 13 ديسمبر»; «الحد 7 ديسمبر» → «الحد 6 ديسمبر»; «الحد 30 نوفمبر» → «الحد 29 نوفمبر».

FILE 13 · Purchasing, inventory, sales
R7-81 · PI-02, PI-03 and PI-14, sale of VLT-5530127: «1:05 م» → «12:48 م». In PI-03 the location «المعادي» → «مع المناديب».
R7-82 · PI-05: PR-2026-0051 «20 × سماعة نوفا بودز» → «20 × جراب نوفا 12 شفاف».
R7-83 · PI-06 PO-2026-0117 timeline, newest first: «اتبعت للمورد · PDF · رامي عزت · 3:40 م», then «وافقت · نهى الشربيني · 3:12 م». Approval always comes before sending.
R7-84 · PI-15: الشروق للإكسسوارات «كاش · 0» → «15 يوم آجل · 56,900».
R7-85 · SL-01 and SL-04, QT-2026-0231 waiting time: «من 5 س» → «من 1 س»; «من 5 س 20 د» → «من 1 س 20 د».
R7-86 · SL-02, order numbers instead of shipment numbers: «VLT-5530127 · منى ح. · 14,499 · اتشحن» → «#3171 · مروة حسني · 14,549 · اتسلمت»; «VLT-5530140 · مؤكد» → «#3168 · بوسطة BOS-77812341 · 1,120 · اتشحن»; «VLT-5530161» → «#3179» (still «مخفي لحد التأكيد»).
R7-87 · SL-22 #3175: created «10:50 ص» → «11:15 ص», after the 11:10 visit.
R7-88 · SL-11: كابل نوفا USB-C متر «متاح 640» → «متاح 220».

FILE 14 · ERP setup
R7-89 · ER-08: the 14 ديسمبر 1:02 م row «مصطفى عادل» → «إسلام ممدوح» (مصطفى works at لمسة).

Do not export yet. Box 5 comes next.
```

## Box 5 of 5 · Two founder decisions

```text
ROUND 7 · BOX 5 OF 5 · TWO NEW DECISIONS (sample data and reply format as in box 1)
Unlike boxes 1–4, this box ADDS content. Put every new frame inside the existing figure of its screen, not in a new file. Every frame that is not the live 1:20 م state gets the "سيناريو:" caption.

DECISION A · THE DELIVERY CODE WORKS WITHOUT INTERNET
Rules:
- When the courier accepts the run sheet, the app downloads a protected check for each shipment that needs a code. The code itself is never shown to the courier or to anyone in the team, on any screen.
- Without internet the phone checks the code itself. A correct code completes the delivery; it is sent when the internet is back.
- The limit is the same with or without internet: 3 tries per shipment. After 3 wrong tries, or if the check was not downloaded, the courier cannot press «أكّد التسليم». They call the branch or record «متسلمتش».
- When the delivery syncs, the system checks the code again. If it does not match, the dispatcher gets a review task; nothing is changed silently.

R7-90 · AP-03 «كشف جديد» and AP-02 «عادي»: add one quiet line «أكواد التسليم اتحمّلت · هتشتغل من غير نت». Add a scenario frame to AP-02: «سيناريو: أكواد 2 شحنات لسه ما اتحمّلتش · افتح النت قبل ما تتحرك» with the button «حمّلها دلوقتي».
R7-91 · AP-07: add 3 frames for VLT-5530127, each with the bar «مفيش نت»:
  · «سيناريو: مفيش نت · الكود صح»: 4 digits filled, green line «الكود صح · اتراجع على الموبايل», «أكّد التسليم» enabled.
  · «سيناريو: مفيش نت · الكود غلط 3 مرات»: «الكود غلط 3 مرات · كلّم الفرع أو سجّلها متسلمتش», buttons «كلّم الفرع» and «متسلمتش»; «أكّد التسليم» disabled.
  · «سيناريو: مفيش نت · الكود مش متحمّل»: «الكود مش متحمّل على الموبايل · افتح النت أو كلّم الفرع», same buttons, «أكّد التسليم» disabled.
  In the existing frame «الكود غلط», when there is no internet «ابعت الكود تاني للعميل» is disabled with the reason «محتاجة نت».
R7-92 · AP-07 «مفيش نت» and AP-14 «مستني نت»: captions → «سيناريو: مفيش نت» and «سيناريو: مستني نت». In AP-14 the row «تسليم VLT-5530127» gets «الكود صح».
R7-93 · OP-03: add frame «سيناريو: الكود محتاج مراجعة» for the dispatcher: «الكود اللي اتسجل من غير نت مش مطابق · راجع التسليم مع حسن جمال والعميل», buttons «التسليم سليم · بالسبب» and «كلّم المندوب», note «القرار بيتسجّل باسمك». Timeline line: «الكود اتراجع على الموبايل 12:48 م · وصل السيستم 1:19 م».
R7-94 · OP-20, under «كود الاستلام على واتساب», read-only hint: «الكود بيشتغل من غير نت: بيتحمّل مع الكشف، وليه 3 محاولات».

DECISION B · CARD PAYMENTS AT THE DOOR ARE MATCHED IN BANK MATCHING (FN-08)
Rules:
- A card payment on the courier's machine is never courier cash. From 12:48 م it sits in the account «فلوس كارت لسه ما وصلتش البنك» until the bank receives it.
- The courier writes the operation number from the machine receipt. FN-08 uses that number, the amount and the date (±3 days) to suggest the match.
- The bank pays the amount minus the machine fee. The fee posts to «مصاريف ماكينة الكارت». The percentage is a setting; 2% here is an example only.
- Call it «ماكينة الكارت». Do not write Paymob on these screens.

R7-95 · AP-07 first frame, «كارت على الماكينة» selected: add the required field «رقم العملية من إيصال الماكينة» = 482913. Empty state: «اكتب رقم العملية علشان الحسابات تطابقها».
R7-96 · OP-03 VLT-5530127: proof row «الدفع» → «كارت على الماكينة · عملية 482913»; milestone «وصلت البنك» → «مستنية مطابقة البنك». OP-09 totals: add «كارت على الماكينة 14,549 ج.م · مش من الكاش».
R7-97 · FN-01 (owner and accountant): add the tile «كارت لسه ما وصلش البنك» 14,549 ج.م, «فيه: مدفوعات ماكينة الكارت اللي البنك لسه ما حوّلهاش».
R7-98 · FN-02 and FN-13: add account «1340 فلوس كارت لسه ما وصلتش البنك» 14,549 debit, after 1330. In FN-13: 3100 «1,687,860» → «1,702,409»; both totals «3,237,050» → «3,251,599». These replace the totals in R7-72.
R7-99 · FN-05: add 2 rules, both «شغالة»:
  · «لما العميل يدفع بالكارت على الماكينة»: مدين «فلوس كارت لسه ما وصلتش البنك» / دائن «المبيعات» و«ضريبة القيمة المضافة المستحقة» و«إيراد الشحن».
  · «لما البنك يحوّل فلوس الماكينة»: مدين «بنك مصر – جاري» و«مصاريف ماكينة الكارت» / دائن «فلوس كارت لسه ما وصلتش البنك».
R7-100 · FN-08: the live frame «اتطابق 84 من 90» stays as it is. Add 3 frames:
  · «سيناريو: 17 ديسمبر · تحويل ماكينة الكارت»: bank line «تحويل ماكينة الكارت · 17 ديسمبر · 14,258.02 ج.م» next to «VLT-5530127 · عملية 482913 · 16 ديسمبر · 14,549 ج.م», badge «مقترح», button «طابق».
    «إزاي اتحسبت»: 14,549 × 2% = 290.98 مصاريف الماكينة · 14,549 − 290.98 = 14,258.02.
    Entry preview: مدين بنك مصر 14,258.02 · مدين مصاريف ماكينة الكارت 290.98 · دائن فلوس كارت لسه ما وصلتش البنك 14,549 ✓.
  · «سيناريو: المبلغ مختلف»: the bank received 14,000, so 258.02 is missing after the fee: «فرق 258.02 ج.م · راجع كشف الماكينة». It cannot be matched until the accountant writes a reason and it is approved.
  · «سيناريو: البنك لسه ما حوّلش»: payment older than 3 days: «عدّى 3 أيام والبنك لسه ما حوّلش · كلّم البنك برقم العملية 482913».
R7-101 · FN-12, item «مطابقة البنك»: the subtitle becomes «اتطابق 84 من 90 · وكارت لسه ما وصلش البنك 14,549». The checklist stays at 5 steps.

LAST STEP · update your design spec document: MAD-2026-00042 now goes with «JV-2026-004815»; add decisions A and B; and add a section "Round 7 corrections" listing all IDs R7-01 to R7-101. Then export all 14 files and the spec.
```
