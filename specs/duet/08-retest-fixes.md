# Round 6 retest · fix messages for Claude Duet

Send these 8 boxes to Duet in order, one box per message, after it replies to the previous one. Copy only the text inside each box. The full retest is in [retest-round6.md](retest-round6.md).

## Fix 1 of 8 · Master message (files 1–7) + glossary sweep

```text
RETEST RULES FOR ALL 8 FIX MESSAGES (read once, they apply to every box)
- These are fixes found by an independent re-test of your round 6 export. Change ONLY what is listed. Keep every other frame, copy and number as it is.
- Do not add new files. Edit the frame named in each line; if a line says "add a frame", add it inside the same figure.
- Sample rules that settle conflicts between files: today is الأربع 16 ديسمبر 2026, now 1:20 م. Invoice MAD-2026-00042 (#3175, سنتر الهدى للإلكترونيات, 22,857 ج.م) is dated النهارده 16 ديسمبر 2026 everywhere. #10491 is ONLY the manual order (558); the card-pending dress order becomes #10493 everywhere; #10492 stays the blocked-number order.
- All fee and quantity tier numbers are examples of a configurable tier system. The word «شريحة/شرايح» is only for fee tiers; quantity prices say «كمية / مستوى كمية».
- Lists: "the 4 list states" means empty, loading, error and no-permission (or offline in the agent app), drawn next to the list as a states frame, the same pattern you used for ER-07.
- Reply after each box with: ID | Done / Partly | frame captions changed. If you run long, stop at a clean ID and write "continue from ID X".

ROUND 6 RETEST · FIX 1 OF 8
RETEST FIXES · MASTER MESSAGE (keep everything else as is; what-if frames keep the "سيناريو:" caption)
AC-26  File 5 "Store pages · about, privacy, terms", terms section "الرفض عند الاستلام": delete «لو رفضتها، مش بيتحصّل منك أي مبلغ.» and show only the setting-bound sentence "رفض الشحنة عند الباب: من غير أي مصاريف." (after "من حقك تعاين الشحنة قبل ما تدفع.").
AC-27  File 2 "Order placed · Arabic": «عدّله» → "تعديل"; «خطوة أخيرة: أكّد طلبك على واتساب» → "خطوة أخيرة: تأكيد الطلب على واتساب"; «بنشحن بعد ما تأكد» → "بنشحن بعد التأكيد"; «لو مأكدتش» → "لو الطلب ما اتأكدش"; «اتأكد إن واتساب شغال» → "لازم واتساب يكون شغال على الرقم ده".
AC-27  File 5 "Category listing", "Listing · filter sheet" (both buttons), "Category listing · desktop": «امسح الفلاتر» → "مسح الفلاتر". File 4 "Design: store type and address fields", محايد row example: «امسح الفلاتر» → "مسح الفلاتر". File 1 intro text: 'offers "امسح الفلاتر"' → 'offers "مسح الفلاتر"'.
SW-10/S-10  File 5 "Review page" (all 3 frames): «طلب #10489 · اتسلّم 16 ديسمبر» → "طلب #10452 · اتسلّم 15 ديسمبر" and product "تيشيرت قطن بيزك".
AC-37  Replace the 🔊 emoji with the speaker SVG icon (aria-label "صوت") in file 1 "ERPScanStation preview", file 8 "SH-05 Phone shell", file 9 "OP-07 Scan station", "OP-13 Stocktake", "AP-09 Returns", "AP-10 Branch transfer", file 13 "PI-07 Goods receipt (phone)", "PI-11 Stock count". Replace the "✕" text in chips with the close icon.
T222  Quantity prices never use "شريحة/شرايح": file 2 "SL-20" «الشريحة 6–15» → "من 6 لـ 15 قطعة"; file 6 "SL-18" «3 شرايح» → "3 مستويات كمية", «+ أضف شريحة» → "+ أضف كمية", «خلّي الشريحة التانية تبدأ من 6» → "خلّي المستوى التاني يبدأ من 6", «الشريحة 6–15 مش أرخص من 1–5» → "سعر 6–15 مش أرخص من 1–5", «الشرايح بتبدأ من 1» → "الكميات بتبدأ من 1"; file 13 "SL-19" «+ أضف شريحة» → "+ أضف كمية"; "SL-21" «سعر الشريحة 165» → "سعر الكمية 165".
AC-48  File 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending": renumber the card-pending example from #10491 to "#10493" (#10491 is the 01b manual order). File 3 "Top up · paid": add caption "سيناريو: شحنت 500 ج.م" above «رصيدك دلوقتي 1,740 ج.م».
DS-24  File 1 "WhatsAppTemplates preview":
  - Use the SD-10 order for each type, AR and EN: confirm #10486, reminder #10477, confirmed #10486, cancelled #10445, auto-cancel #10440, shipped #10461, delivered #10452, returned #10449.
  - Remove the literal "undefined" before "Valid 30 min".
  - Add the header "9 رسايل × عربي + إنجليزي = 18 قالب متوافق عليه".
  - Add the small voice switch that shows one message in محايد / مؤنث / مذكر.
S-11   File 5 "WhatsApp · every message · Arabic" and "· English": reminder → #10477 at "8:12 ص" / "8:12 AM"; cancelled → #10445 at "11:40 ص" / "11:40 AM".
AC-38  File 1 "ConfirmationTimeline preview", EN column: insert "Read 11:50 AM" and "Confirmed / Cancelled (→ Restored within 30 min) / No reply 11:58 AM · EGP 15 charged · tier 500–2,000 · on EGP 749" between "Message delivered" and "Revealed (if it happens)"; keep the countdown example as a note.
AC-39  File 5 "Home · desktop" footer: show all six links "من إحنا · الخصوصية · الشروط · الشحن والاسترجاع · تواصل معانا · تتبّع الطلب".
AC-47  File 7: add empty, loading, error and offline states for "Merchants" (filter with no results), "Order lookup (new)" ("مفيش طلب بالرقم ده في المتجر ده"), "Integrations" undelivered list ("كل الرسايل وصلت النهارده"), "Audit log (new)", "Adjustment approvals" ("مفيش تسويات مستنية موافقة"), "Abuse cases".
AC-18  File 2 "Product page · fashion · Arabic" «شحن 2 لـ 4 أيام \| لـ 25 محافظة» → "شحن لـ 25 محافظة · 2 لـ 6 أيام"; "Product page · fashion · English" «Every governorate» / «2 to 4 days» → "Ships to 25 governorates · 2 to 6 days"; file 5 "Home" and "Home · English" trust strip «2 لـ 4 أيام» / «2 to 4 days» → "2 لـ 6 أيام" / "2 to 6 days"; file 4 "Design: regenerate, undo, unsaved, contrast, language" «Cash on delivery across Egypt» → "Cash on delivery · Ships to 25 governorates".
AC-36  Move `.tl b`, `.toast`, `.cust dl` and the 2 inline font-size:15px in file 2 to the t-ui class (15/24) or to 16 px.
AC-22  File 2 "Checkout · Saudi Arabia · phone, unserved city…": WhatsApp time «4:05 م» → "12:05 م".
SD-04  File 2 "Order placed · desktop" (فولت): «011 2233 4489» → "012 9876 5432".
SD-03  Add one caption naming the voice of فولت and of بيت العسل (e.g. "فولت: مذكر · بيت العسل: محايد") on their first frame in files 2 and 5.
A-04   File 7 "Protection limits, WhatsApp cost, top-up fee settings": the history row "15 ديسمبر · 6:02 م · تنبيه الرصيد 100 ← 150 ج.م" is by "كريم الشاذلي" (same as "Fee settings" and "Audit log").
M-25   File 6 "Products · reviews (التقييمات)": the #10452 review name must match its customer; publish as "أحمد · الجيزة" (or change #10452's customer to نهى in file 3).
SD-10  File 8 "SH-07 Command palette · desktop": #10489 «1,148 ج.م» → "799 ج.م".
B-13   File 6 "Shipments" «اشحن طلبات مؤكدة» → "اعمل شحنة للطلبات المؤكدة"; file 13 "SL-02" «من موقعك» → "من متجرك الإلكتروني"; file 1 "ERPScanStation preview" «اعتمد» → "وافق".
```

## Fix 2 of 8 · Message 01b · delta

```text
ROUND 6 RETEST · FIX 2 OF 8
ROUND 6 · FIXES FOR MESSAGE 01b. Change only what is listed. Arabic in quotes is final copy.
DL-07 File 6 "Customers states" frames 3–4 and "Store settings" frame 1: replace the old block model with the 21 Dec one. Button "احظر الرقم ده"; dialog "الطلبات الجاية من الرقم ده مش هيتبعتلها رسالة تأكيد ومش هتتحسب عليها رسوم · تقدر تلغي الحظر في أي وقت" with reasons "رفض الشحنة على الباب · طلبات وهمية · غير كده"; delete "مش هيقدر يطلب من متجرك تاني" / "الطلب ما تمّش" / "مش بيقدر يطلب من متجرك"; blocked-list row = name + "من طلب #…" + "حظرها/حظره <user> <date time>" + reason + "إلغاء الحظر" (e.g. "أحمد فتحي · من طلب #… · حظره مصطفى عادل 14 ديسمبر … · طلبات وهمية"), no phone digits in the list.
DL-03 File 3 "Top up · paid": add "دفعت 513 ج.م · دخل محفظتك 500 ج.م · رسوم الدفع 13 ج.م" (card 2.5 %). "Wallet top-up through Paymob" frame 1: add the breakdown "هيدخل محفظتك 500 ج.م · رسوم الدفع (Paymob) 13 ج.م · هتدفع 513 ج.م" and button "اطلع كود فوري بـ 513 ج.م"; frame 2: replace "500 ج.م + رسوم فوري حسب الفرع" with "هتدفع 513 ج.م (فيها رسوم الدفع 13 ج.م)". "English: orders, detail, reveal, wallet, top-up" frame 5: amount 500, add "Goes into your wallet EGP 500 · Payment fee (Paymob) EGP 13 · You pay EGP 513", button "Pay EGP 513".
DL-06 File 3 "Cancel and reveal dialogs" frame 3 "سيناريو: الرصيد −40": use the final copy "رصيدك −40 ج.م · بعد الكشف هيبقى −55 ج.م · أقل من الحد (−50 ج.م)" + "الكشف محتاج رصيدك يفضل −50 ج.م أو أكتر بعد الرسوم", primary "اشحن المحفظة", and a disabled "اكشف البيانات" (same as the R6Orders frame).
DL-02 File 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending": renumber the card-pending order from #10491 to an unused number (e.g. #10493) everywhere it appears; #10491 stays the manual order.
DL-11 File 7 "Merchants": add the filter chip "الكارت متوقف (−500) 3" next to the status tabs (not a tab) and show "الكارت متوقف (−500)" under the status of one sample row; "Merchant detail, move database": add the same line under the status.
DL-09 File 7: make per-store WhatsApp cost identical in "Integrations" and "Protection limits…" (one set of numbers); change the signal "طلبات كتير من غير تأكيد" sample to one that fits the limits, e.g. "38 طلب من 13 رقم في ساعة · 0 اتأكد", on a store other than تك زون; add both new signal types to the "Abuse monitoring" type tabs and case list.
DL-12 Files 4 "English onboarding 1–4" and 6 "English": replace "No subscription." with "No monthly fee for the store."
DL-15 Spec "قرارات 21 ديسمبر 2026": for decisions 3–9, add the exact frame captions created and the exact strings (block dialog, "رقم انت حاظره" row and its 2 actions, −250 / −500 card copy, "حدود الحماية" values, "رسوم شحن المحفظة" table).
DL-16 NEW FOUNDER DECISION · the debt floor is an admin setting, not a fixed rule. (a) File 7 "Protection limits, WhatsApp cost, top-up fee settings": add a card «حد المديونية» with: switch «شغال» (on by default), «تنبيه عند» −250 ج.م, «يقفل عند» −500 ج.م, and «بيقفل إيه» as 3 choices: «الدفع بالكارت والطلبات اليدوية» (selected, «الافتراضي»), «الدفع بالكارت بس», «الطلبات اليدوية بس»; help line «لما الحد يتقفل، الطلبات اللي اتدفعت أو اتسجلت قبل كده مش بتتأثر». Add a second frame with the switch off: «الحد مقفول · التاجر يقدر يفضل يستقبل طلبات كارت ويدوي مهما كان رصيده». (b) File 7 "Merchant detail": add «حد المديونية لـ الشركة دي» with «زي إعداد السوق» / «إعداد خاص» and, when خاص, the same 3 choices + amounts + «السبب (مطلوب)» and the line «العملية دي بتتسجّل باسمك في سجل العمليات». (c) File 3 "سيناريو: الرصيد −500": change the danger card to «الدفع بالكارت والطلبات اليدوية متوقفين · الرصيد وصل −500 ج.م» + «العملاء يقدروا يطلبوا دفع عند الاستلام، ورسايل التأكيد واقفة لحد ما تشحن»; and add one what-if frame «سيناريو: طلب يدوي والرصيد −500» on the manual-order form: «احفظ» disabled, line «لازم تشحن المحفظة علشان تسجّل طلبات يدوي · رصيدك −500 ج.م» + «اشحن المحفظة». (d) File 7 Merchants chip: rename to «وصل حد المديونية (−500) 3». Never add a new store status.
Reply with: ID | Done / Partly | frame captions changed.
```

## Fix 3 of 8 · Message 02 · shell, navigation, ERP components

```text
ROUND 6 RETEST · FIX 3 OF 8
ROUND 6 · MESSAGE 02 FIXES (retest found these; change only what is listed)
SAMPLE RULE: today is الأربع 16 ديسمبر 2026, now 1:20 م. Order #3175 (سنتر الهدى للإلكترونيات) is confirmed; its invoice MAD-2026-00042 is dated النهارده 16 ديسمبر 2026 (issued when #3175 was confirmed), products 19,800 + shipping 250 + VAT 2,807 = 22,857, status «مستحقة», shipment and entry numbers must match file 10 IV-07 (VLT-5530090, JV-2026-004811). Use this everywhere.
SH-17 · file 8 «SH-17 B2B portal shell»: row #3175 = «16 ديسمبر · 22,857 ج.م · مؤكد · الخطوة الجاية: الفاتورة MAD-2026-00042»; give #3142 a different amount; keep «رصيدك المستحق 65,257» and «متاح لك 34,743».
DSX-10 · file 1 «ERPDocumentPage»: add 3 more states (AR+EN, light+dark): «مسودة» (editable lines, primary «اعتمد»), «مستني موافقة» (with ApprovalBar «مستني موافقة نهى الشربيني…»), «ملغي» (read-only, reason). Under totals add the CalcBreakdown «إزاي اتحسبت»: «المنتجات 19,800 + الشحن 250 = 20,050 · الضريبة 14% = 2,807 · الإجمالي 22,857». Change the related strip to «شحنة VLT-5530090 · قيد JV-2026-004811».
DSX-11 · file 1 «ERPLineItemsEditor»: make the tier label match the qty: either qty 60 with «جملة · 50–199», or qty 5 with «قطاعي». Use one line-total rule for both editors (before tax), with tax only in the totals.
SH-18 · file 8 «SH-18» الحسابات-paused frame: wallet chip «المحفظة −40 ج.م · اشحن» (red) so it matches «موقوفة لعدم الرصيد».
SH-09 · file 8 «SH-09 مستنياك»: draw the inbox as the owner شريف منير (avatar «ش», full 7-group sidebar, «مستنياك | 3»), or keep نهى and show only PO-2026-0119 with «مستنياك | 1».
SH-16 · file 8 «SH-16 Agent app shell»: FOUNDER DECISION: the delivery bar stays exactly as you drew it (spec 009: «النهارده · استلامات · توصيلات · فلوسي · حسابي»). Change the «both» bar to «النهارده · توصيلات · عملائي · فلوسي · حسابي» with the «+» button for «طلب جديد»; استلامات opens from a card on النهارده; scanning is a big button inside each tab, never a tab called «امسح». Login sample code «VOLT-24».
DSX-19 · file 1 «ERPScanStation»: translate EN fully («Receive · Dispatch · Returns · Transfer · Count», «Scan the barcode or type the code», «Counted 12 of 18», «Done · counted», «Not this branch», «Approve», «Pause and save») and add EN duplicate + unexpected states.
DSX-20 · file 1 «ERPMoneyMilestones»: «اتطلبت 15 ديسمبر 10:02 ص · طلب #3175», «اتحصّلت من المندوب 16 ديسمبر 12:40 م · إيصال RC-2026-0318»; keep the other two steps.
DSX-08 · file 1 «ERPDataList»: EN states use «Search by number, name or barcode» and «Your role can't see this list.»; add EN filtered-empty; show a hovered row with actions («افتح · وزّع · اطبع البوليصة»); make the bulk bar «2 مختارين».
Q-08 · file 8 SH-09 and SH-10, file 1 TreeView and Timeline: add loading, error, offline (and empty for notifications «مفيش إشعارات جديدة») states.
DSX-22 · file 1 «ERPChartCard»: draw one hover tooltip (right-aligned in AR); add the EN stacked bar and the EN loading/empty/error states.
DSX-23 · file 1 «ERPPrintPreview»: draw the page-break marker on A4; give EN the same A4 + 80 mm content in English.
DSX-25 · file 1 «ERPSandboxAndSupport»: add EN «You are inside Volt's account as support · Reason: … · Session ends 1:50 PM · Leave now».
DSX-15 · file 1 «ERPPermissionMatrix»: add «بتاعه» as a scope option and a field-rules row («حد الائتمان: شوف بس · سعر التكلفة: مخفي»).
DSX-18 · file 1 «ERPFormBuilderFields»: add a help column (AR + EN) per field.
DSX-14 · file 1 «ERPTreeView»: add a search box «دوّر في الشجرة».
DSX-09 · file 1 «ERPFiltersDrawer»: group filters under headings (الحالة · المكان · المندوب · التاريخ); change the sample to «مع المناديب» + «حسن جمال».
DSX-06 · file 1 «ERPSetupChecklist»: add a done state «خلصت كل الخطوات · الكارت ده هيختفي».
SH-07 · file 8 «SH-07 Command palette»: add one query frame showing «ميزان المراجعة» and «المرتجع حسب المحافظة» (تقارير), «الضريبة» and «رسايل واتساب» (إعدادات), «الرسوم بتتخصم إمتى؟» (مساعدة), plus product/SKU/barcode, supplier and shipment records.
SH-10 · file 8 «SH-10 Notifications»: change «فاتورة MAD-2026-00042 اتدفعت» to «فاتورة MAD-2026-00042 اتعملت · 22,857 ج.م · النهارده»; add an empty state.
SH-11 · file 8 homes: add a first-day frame (SetupChecklist only) for at least the accountant and warehouse homes, or one combined frame showing the per-role checklists.
SH-13 · file 8 «SH-13 الجديد»: date the items «16 ديسمبر» and «9 ديسمبر».
SH-19 · file 8 «SH-19 English LTR»: avatar «S», logo initial «V», aria-label «Search».
Reply with the same table format, marking only these IDs.
```

## Fix 4 of 8 · Message 03 · delivery ops and courier app

```text
ROUND 6 RETEST · FIX 4 OF 8
ROUND 6 · FIXES FOR MESSAGE 03 (file 9, plus one line in file 8). Change only what is listed.
AP-07 (Deliver): add two proof-step frames after the code step. First, a signature pad titled "خلّي العميل يمضي" with "امسح" and "تمام". Second, the doorman photo step "صوّر الشحنة مع البواب" with a camera tile and "اتصورت · 1:05 م". Show the step row "الكود · الإمضاء · الصورة" on VLT-5530127. Keep "مبلغ صغير: مفيش كود" on VLT-5530129.
OP-03 (all 3 frames): replace the generic DocumentPage tabs with exactly "السجل الزمني · المحاولات والمكالمات · إثبات التسليم · الفلوس · سجل التعديلات · الربط". On VLT-5530127 change the cost row to "تكلفة التوصيل عليك | 160 ج.م" with breakdown "القاهرة ← القاهرة لحد 5 كجم = 45 · تحصيل 1% من 11,549 (اللي فوق 3,000) = 115".
OP-19: set the حلوان row to "10 ج.م | 5 ج.م" (if you want per-zone variety, vary the pickup instead, e.g. "7 ج.م"), so OP-14 "5 × 10 = 50 ج.م" stays true.
OP-04 (both frames): make the breakdown match the form (المعادي, 1,148 ج.م, 7 كجم): "القاهرة ← القاهرة · لحد 5 كجم = 45" · "كيلوين زيادة × 8 = 16" · "تحصيل: 1,148 تحت 3,000 = 0" · "النتيجة 61 ج.م · تكلفة التوصيل عليك · مش هي الشحن اللي العميل بيدفعه (50 ج.م)".
Q-08: add the 4 list states (فاضية · بتحمّل · خطأ · مفيش نت) to OP-09 parcels, OP-23 "شحناتي", OP-24 inbox, AP-04, AP-05 and AP-12. Copy for the app empties: AP-04 "مفيش استلامات النهارده", AP-05 "مفيش توصيلات لسه · استنى الكشف", AP-12 "مفيش إشعارات جديدة".
X-01: add English LTR frames for AP-01 Login and AP-02 Today (Today · Pickups · Deliveries · My money · Account), same numbers as the Arabic frames.
OP-02: add saved-view chips "«متسلمتش النهارده» · «فوق 2,000 ج.م» · احفظ العرض", and a selected state "3 مختارين · وزّع · اطبع البوالص · صدّر".
AP-05 (all-done frame): change to "معاك 21,002 ج.م و 1 شحنة راجعة (VLT-5530124) · سلّمهم للخزنة في الفرع."
X-02: in AP-05, AP-12 and AP-14 use parcels from KD-MAD-2026-01842 (e.g. VLT-5530132, VLT-5530133, VLT-5530135), not the unassigned VLT-5530150–5530157. In OP-02 change the VLT-5530140 row to "التجمع الخامس · خرجت للتوصيل · بوسطة".
OP-20: add the block "أسباب رفض الاستلام" with "شحنة مكررة · ما اتسلمتش من التاجر · صعب تتنقل · سبب تاني". The next step on each is "يتصلّح السبب ويتطلب استلام تاني".
AP-08: show all 13 reasons (a scrolled second frame is fine), adding "الرقم ناقص · الموبايل مقفول · الخط مشغول · العميل عايز يستلم بالليل · الشحنة اتلغت · التاجر طلب إلغاء", each with its next step from OP-20.
AP-03: add a pickup variant "استلام جديد PK-2026-0389 · مؤسسة النيل · 6 شحنات · 2 م – 5 م" with "اقبل الاستلام" / "ارفض", where ارفض requires a reason.
OP-09: change row 4 from VLT-5530131 "هترجع للتاجر" to an out-for-delivery parcel (e.g. "VLT-5530133 · المعادي · خرجت للتوصيل") so the rows match "متسلمتش 1".
OP-11: group the rows under reason headers: "العميل ما ردش · 1", "العميل رفض الاستلام · 1", "العميل مش موجود · 1".
Q-03: add a "الخطوة الجاية: …" line under the status on OP-09 rows and OP-23 portal rows (stage plus next step).
OP-01: replace the alert "إقفال تسوية عادل كمال · فرق 120 ج.م" with "تسليم سيد رجب مفتوح · 3,210 ج.م · بيتعدّ" (عادل has 0 ج.م in OP-15).
OP-08: change "فاضل عنده مكان لـ 10" to "فاضل عنده مكان لـ 17".
OP-18: change the calc line to "تحصيل 1% من 1,000 (اللي فوق 3,000) = 10". Apply the same wording anywhere else this line appears.
OP-07: change the wrong-route title from "مش بتاعة الفرع ده" to "خط تاني".
X-03 (file 8, SH-16): change the login sample company code "VOLT-7731" to "VOLT-24".
X-04 (OP-22, OP-24): change the sidebar note to "(P3 · وضع شركة شحن) · حساب «سريع للتوصيل» · الصفحة دي مش في قايمة فولت".
OP-20b NEW FOUNDER DECISION · the delivery code threshold is a setting. File 9 "OP-20 Delivery settings" proof block: make it an editable row «كود الاستلام على واتساب للطلبات من [2,000] ج.م» with a switch and the hint «الافتراضي من المنصة 2,000 ج.م · غيّره براحتك أو اقفله». File 7 "Protection limits…" (or the market settings page): add «كود الاستلام الافتراضي» per market: switch + «من 2,000 ج.م» + «الحسابات تقدر تغيّره». Keep VLT-5530127 (14,549) asking for the code.
Reply with: ID | Done | frame caption changed.
```

## Fix 5 of 8 · Message 04 · accounting, invoices, tax

```text
ROUND 6 RETEST · FIX 5 OF 8
ROUND 6 · MESSAGE 04 FIXES. Change only what is listed; keep every other frame as is.
FN-04 (file 10 «FN-04 Entry page JV-2026-004812»): reversed frame: remove the «رحّل» button; the only action is a link «افتح القيد العكسي JV-2026-004820». Draft frame: timeline "اتعمل من تسليم الفلوس · مسودة" (not "ورحّل"). Change the reversal reason to «اتسجل على الخزنة الغلط».
FN-10 (file 10): aging row for سنتر الهدى = 0–30 "22,857" · 31–60 "42,400" · total 65,257 (MAD-2026-00042 is 1 day old). Add a vendor-tab frame (نوفا مصر 180,000 · الشروق 56,900 with buckets).
IV-07 (file 10, plus FN-03, FN-10 statement, IV-05, IV-09): date MAD-2026-00042 «النهارده 16 ديسمبر 2026» (issued at confirmation, matching file 13); JV-2026-004811 "النهارده". Add the QR next to the totals on the invoice page. Owner frame: action «اعمل مرتجع فاتورة», draft step «راجع ووافق».
IV-12 (file 5 «Tracking … delivered», order #10452): add a row «الإيصال · LAM-R-2026-00311 · نزّل» that opens the لمسة receipt.
IV-11 (file 3 wallet frames + wallet chip popover): add the link «فواتير المنصة» next to «اشحن المحفظة».
IV-02 (file 10): add a state frame with the warning «فيه قاعدة تانية على فرع المعادي في نفس التواريخ: رسوم خدمة 10% · اختار واحدة» and the save button disabled.
Q-09: add the 4 list states (فاضية · بتحمّل · خطأ · مش متاح ليك) to FN-05, FN-07, FN-08, FN-09, FN-14, FN-15, FN-16, FN-17, IV-01 (a), IV-04, IV-06 (file 10), IV-10 (file 7), IV-11 (file 3).
FN-08 (file 10): match the bank line "تحويل من سنتر الهدى 20,000" with a bank receipt «RC-2026-1175 · تحويل بنكي · 15 ديسمبر», not with the cash receipt RC-2026-1180.
FN-09 (file 10): add «استورد كشف بوسطة» (file upload) with the step "اتقرا 46 شحنة من الملف".
FN-13 (file 10): give every trial-balance line its «?» definition; add 1102 خزينة فرع الإسكندرية 12,750 and a total row where مدين = دائن (add equity and revenue lines as needed).
FN-16 (file 10): نوفا مصر withholding row → «150,000 · مستني موافقة · 1,500 (لما يتدفع)», or replace it with an already-paid voucher.
IV-01 (file 10, a): add a third row «رسوم تغليف 5 ج.م · منتهية · لحد 30 نوفمبر 2026».
Q-02 (file 10 owner frames, avatar ش): hide the sidebar item «القيود» for the owner; IV-06 owner row label «مرتجع فاتورة».
Q-03: add «إزاي اتحسبت» to the VAT lines: PF-2026-11-0418 "4,210 × 14 ÷ 114 = 517.02" and PF-2026-11-0419 "2,145 × 14 ÷ 114 = 263.42" (file 7 IV-10, file 3 IV-11); receipt "14,549 × 14 ÷ 114 = 1,786.72" (file 10 IV-12 screen view).
FN-01 (file 10, accountant): tasks tile «موافقات 2 · PO-2026-0119 · PV-2026-0412».
Cross-file: file 8 accountant home → «حركات ما اتقيدتش 2 · بوسطة BS-1127 · رسوم طلب #3181» and «إقفال ديسمبر · 2 من 5 خطوات»; label 96,400 «صافي الربح لحد النهارده» (not مجمل الربح). File 1 DocumentPage chain → «شحنة VLT-5530090 · في الحسابات JV-2026-004811». File 14 ER-06 → «الجاي: MAD-2026-00045».
Reply with: ID | Done | frame caption changed.
```

## Fix 6 of 8 · Message 05 · integrations and reports

```text
ROUND 6 RETEST · FIX 6 OF 8
ROUND 6 · FIXES FOR MESSAGE 05 (keep everything else unchanged)
Q-01  File 7 "IN-10 Platform integrations (updated)": give "Paymob · شحن المحفظة" a wallet icon (not the "PM" tile) on a different tile color; keep "PM" + card icon only for "Paymob · استلام فلوس عملائك بالكارت" in file 11. File 7 old "Integrations" frame: delete it or move the "بوابات الدفع بالكارت للتجار" block out, so no screen shows both Paymob roles.
Q-07/IN-05  File 13 orders list: keep VLT-5530140 as "مؤكد" (it ships with بوسطة BOS-77812341 in files 9 and 10) and use a new number "VLT-5530152" for the "مخفي لحد التأكيد · مستني التأكيد" row. File 11 "IN-05 Logs": set the "اعمل شحنة" row time to "9:12 ص" so it comes before pickup 9:30 ص.
IN-05  File 11 "IN-05 Logs": retention line → "السجل بيتمسح بعد 90 يوم" (also in the empty state "بنحتفظ بالسجل 90 يوم").
IN-12  File 11 "IN-12": WooCommerce chips → "منتجات · مخزون · طلبات · عملاء" + small note "أسعار الكميات محتاجة إضافة · بنبعت السعر الأساسي"; add "أسعار كميات" chip to PrestaShop and Bagisto.
RP-02  File 12 "RP-02" Cairo drill-down: replace #10449 and #10402 with two Cairo orders not used elsewhere (e.g. #10461 "رفض الشحنة على الباب", #10409 "مقاس"); add an error state "التقرير ما حمّلش · جرّب تاني".
RP-06  File 6: remove or retire the old "Reports" frame (or relabel it "قديم · اتستبدل بملخص المتجر"); in the new "ملخص المتجر" add widgets "رسوم الطلبات حسب الشريحة" (41×5 + 266×15 + 15×30 = 4,645), "تأكيد مقابل كشف" (4,330 + 315), "أكتر المنتجات مبيعًا", and an empty-dashboard state; under نسبة التأكيد write "322 من الطلبات اللي رسالتها وصلت + المدفوعة بالكارت".
IN-14  File 11 "IN-14": add rows "أسعار الكميات" (هنا/هناك), "حالة الدفع" (default هناك), "حالة التوصيل والتتبع" (default هنا), "العملاء" (default هناك), each with an effect line.
RP-03  File 12 "RP-03": open the source select showing "الطلبات · الشحنات · الفواتير · المخزون · القيود"; add a field search "دوّر على حقل" and group headers (التاريخ · القناة والفرع · الأرقام); add a chart picker (أعمدة · خطوط · دايرة · جدول) with "أعمدة" selected.
Q-02  File 11: add the connector header (تجربة/حقيقي, "اختبر الاتصال", tabs الإعداد · الحالات والحقول · الصحة · السجل · إعادة المحاولة) to the WooCommerce frames IN-16 and IN-17, plus tabs "الصحة · السجل" on the custom connector IN-07.
IN-17  File 11 "IN-17": add block "روابط اتقطعت · 1" ("جراب نوفا 12 شفاف اتمسح من WooCommerce · المنتج هنا محفوظ · اربطه تاني / سيبه") and a degraded state "المزامنة متأخرة · آخر مزامنة من 25 دقيقة".
Q-09  Add the shared list states (فاضية · بتحمّل · خطأ · مش متاح ليك) to file 11 IN-01, IN-08, IN-09, IN-17, file 7 "صحة الربط عند الشركات", and file 12 RP-08 and RP-09.
IN-13  File 11 Odoo step frame: title "اربط Odoo" with fields "عنوان السيرفر · قاعدة البيانات · المستخدم · مفتاح الـ API".
IN-01  File 11 "IN-01": add a countries line on each card (e.g. "مصر · السعودية · الإمارات" for Paymob, "مصر" for بوسطة).
IN-02  File 11 "IN-02": draw a small thumbnail of the بوسطة API page next to the API key field.
IN-08  File 11 "IN-08": add a "التسليمات" list (time · event · HTTP code · duration) with "ابعت تاني" on failed rows.
RP-04  File 12 "RP-04": add one Arabic example under each function (جمع(المبيعات) · متوسط(قيمة الطلب) · عدد(الطلبات) · لو(اتشحن = 0، 0، المرتجع ÷ اتشحن)) and a field picker list.
RP-05  File 12 "RP-05": show "▾ المتجر" expanded into its branches with subtotals.
RP-09  File 12 "RP-09": add "سجل التشغيل" (date · status · recipients) with the failed run row.
IN-06  File 11 "IN-06": pagination "صفحة 1 من 1"; search placeholder "دوّر برقم الشحنة أو المرجع".
```

## Fix 7 of 8 · Message 06 · purchasing, inventory, sales, agents

```text
ROUND 6 RETEST · FIX 7 OF 8
ROUND 6 · FIXES FOR MESSAGE 06 (edit in place; keep everything else)
SL-16 (file 7 "SL-16 Order fee per channel"): in the first frame add the card "أقل رسوم للقناة" with its switch OFF and the line "مقفول · اختياري"; keep the existing warn frame as the ON example. Move the type selector "شرايح ثابتة · نسبة بحد أدنى وأقصى · مجاني" inside each channel card. Add one overlap frame: المتجر rows 0–499 / 450–2,000 with the inline error "فيه تداخل بين 450 و 499" and Save disabled. In the old "Fee settings" frame, add a link "بقت في «رسوم الطلب حسب القناة»" (or remove its tier editor).
SL-18 (file 6 "SL-18"): in frame "2. فجوة · مش هيتحفظ" make "احفظ" disabled; add frame "تداخل · مش هيتحفظ": rows 1–5 / 5–15 with "فيه تداخل عند 5 · خلّي المستوى التاني يبدأ من 6" and Save disabled.
SL-13 + BP-02 (file 13): use the file 10 values. SL-13 invoice row = "MAD-2026-00031 · 20,000 ج.م · فاضل 20,000 ج.م". BP-02 row = "MAD-2026-00031 | 9 ديسمبر | 20,000 ج.م | اتدفع · RC-2026-1180".
BP-02 (file 13): add a statement table under the tiles: "رصيد أول المدة 42,400" → "9 ديسمبر · MAD-2026-00031 · 20,000 · 62,400" → "النهارده · MAD-2026-00042 · 22,857 · 85,257" → "النهارده 12:30 م · RC-2026-1180 · −20,000 · 65,257". Use the same dates as file 10 after its MAD-2026-00042 date fix (today).
SL-03 (file 3 "Order detail: … card pending"): renumber the card-pending order from #10491 to #10493 (same number as in the master and 01b fixes; #10492 is the blocked-number order) everywhere it appears in that frame; #10491 stays the manual order (558). In "SL-03 b / SL-22 b" frame 1 change the fee line to "رسوم الطلب 5 ج.م · هتتخصم أول ما تحفظ الطلب · جدول «يدوي» (نسخة 1) = نفس جدول المتجر · محسوبة على 498 ج.م (من غير الشحن)".
Q-09 (file 13): add loading / error / no-permission states to "PI-13 Reorder suggestions" and "PI-14 Batches and serials"; add empty + loading + offline-error states to the agent-app lists in SL-10 (visits: "مفيش زيارات النهارده"), SL-11 (catalog) and SL-13 (invoices: "مفيش فواتير مستحقة على العميل ده").
SL-02 (file 13): add per-channel empty states for "المتجر" ("لسه مفيش طلبات من متجرك الإلكتروني · شارك لينك المتجر"), "يدوي" ("سجّل طلب جالك بالتليفون · طلب يدوي") and "مندوب مبيعات" ("ضيف مندوب علشان طلباته تيجي هنا"); show the bulk bar "2 مختار · اطبع · غيّر الحالة · صدّر".
SL-04 (file 13): rename the DocumentPage field "الفرع" to "المندوب" (value "تامر عيد"); add the action "العميل قبل العرض" and a small accepted state "اتقبل · حوّله لطلب".
SL-10 (file 13): make the visits match SL-01: "زيارات النهارده 4 · 2 خلصت" with "مكتبة النور · 1:00 م · مقفول ✓".
PI-10 (file 13): add a create frame "تحويل جديد": من "مخزن المعادي" لـ "مخزن سموحة", line "موبايل نوفا 12، 128 جيجا × 10", button "ابعت التحويل".
BP-03 (file 13): change "المحافظة: طنطا" to "المحافظة: الغربية · المدينة: طنطا".
Cross-file (out of message 06, keep samples aligned): file 10 IV-07 date MAD-2026-00042 = "16 ديسمبر 2026" (today); file 1 timeline "اتطلبت 16 ديسمبر 10:50 ص · طلب #3175".
```

## Fix 8 of 8 · Message 07 · ERP setup, implementer, platform admin

```text
ROUND 6 RETEST · FIX 8 OF 8
ROUND 6 · FIX FOR MESSAGE 07 (do only these; keep all other copy and numbers)
ER-01 · file 14 «سيناريو: الرصيد مش هيكفي»: set header chip to "المحفظة 600 ج.م" and total card to "1,140 ج.م في الشهر · 300 + 360 + 240 + 240 · الخصم الجاي 1 يناير 2027 · رصيدك 600 ج.م مش هيكفي".
ER-01 · file 14 «سيناريو: موقوف لعدم الرصيد» and file 8 SH-18 «الحسابات موقوفة لعدم الرصيد»: header chip "المحفظة 0 ج.م"; total card "… · الخصم اللي ما اتدفعش 300 ج.م · اشحن المحفظة" (no "يكفي").
ER-01 · file 8 SH-18 «الخدمات اللي شغالة عندك»: change to "الحسابات · مثال: 150 ج.م لكل مستخدم في الشهر" and "المبيعات والمناديب · مثال: 120 ج.م لكل مندوب في الشهر".
ER-03 · file 14: add frame «صلاحية المنفّذ» in المستخدمين والأدوار (owner view): row "داليا مراد · شركة النخبة للتنفيذ · بيئة تجربة + حقيقي · لحد 31 ديسمبر" with actions "مدّد" and "اسحب الصلاحية"; confirm sheet "تسحب صلاحية داليا مراد دلوقتي؟ · هتخرج من الحساب فورًا · العملية بتتسجّل في سجل العمليات".
Q-04 · file 14 ER-04 preview: replace "سنتر الهدى للإلكترونيات" with "عميل تجربة 1" and add caption "بيانات تجربة مخفية".
Q-03 · file 14 ER-12: add account picker under the title "هتطبّق على: توزيع الصفا · بيئة تجربة"; in «اتطبّق · فيه تعارض» show the yellow bar "بيئة تجربة · التغييرات هنا مش بتأثر على الشغل الحقيقي".
PA-04 · file 7: add frame «الشركاء» list (شركة النخبة للتنفيذ · 3 منفّذين · 11 شركة, plus 2 more partners); in «شركة النخبة للتنفيذ» list all 3 implementers; add «مدّد · بالسبب» sheet with "السبب (مطلوب)" and "لحد" date + "العملية دي بتتسجّل باسمك في سجل العمليات".
PA-02 · file 7 «القايمة»: add column "المحفظة" (فولت 2,310 ج.م) and show service state chips in الخدمات (e.g. one company "1 موقوف لعدم الرصيد"); draw tab «الخدمات» for فولت with شغالة / مش شغالة / موقوف لعدم الرصيد and 1,140 ج.م.
PA-03 · file 7: in «سعر جديد · بالسبب» add "هيأثر على 46 شركة · +X ج.م في الشهر"; in «الخدمات» show the 1 فبراير 2027 row as "متجدول"; add hint "الرسوم بتتخصم من المحفظة يوم 1 في الشهر"; add "السوق: مصر · ج.م".
Q-08 · files 14 and 7: add the 4 list states (فاضية · بتحمّل · خطأ · مش متاح ليك) to ER-01, ER-02, ER-06, ER-12, ER-13, PA-03, PA-05, PA-06 using the same copy as ER-07.
P3 · files 7 and 14 no-permission state: in admin shell use "اطلب من مدير المنصة يغيّر صلاحياتك"; in implementer shell use "اطلب من شركتك أو صاحب الحساب".
Q-09 · file 8 SH-12 and SH-20: rename "الفريق والصلاحيات" to "المستخدمين والأدوار" (or rename ER-03 title to match); keep 3 clicks.
```
