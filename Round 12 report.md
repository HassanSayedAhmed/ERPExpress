# Round 12 report

Branch `duet/round-12-from-main`, made from `main` at 7b49fda.
The design files on main (the 14 exported pages and the design spec) are the same at 7b49fda as at 256686f, where Round 11 and its retest fixes R11F-01 to R11F-11 landed; the commits after it change only the web app, tests and the specs folder. The design source was checked against main before any change: every page exported from it matched main byte for byte. Round 12 was then built on top of that.

Compared with the earlier branch `duet/round-12` (2b17b18): the screens, the spec and this report are the same. The only difference is the starting commit (7b49fda instead of 256686f), so this branch also carries main's newer web app, test and spec changes.

Status: R12-01 to R12-16 are done. Round 13 is not started: it asks for Round 12 on main first.

| ID | Status | Frames added or changed |
|---|---|---|
| R12-01 | Done | File 14 ER-01: main frame says "الخصم يوم 1 بيبقى عن الشهر اللي خلص" under the total. Sheet "تشغّل الدعم والشكاوى؟": 200 × 16 ÷ 31 = 103.23 as "المتوقع عن ديسمبر · مفيش حاجة بتتخصم دلوقتي"; "بعد التشغيل 2,206.77" removed, رصيدك stays 2,310; "الخصم الجاي 1 يناير 2027 · 1,243.23 ج.م" with "عن ديسمبر: 1,140 + 103.23"; row "من يناير: 1,340 ج.م في الشهر · بتتخصم يوم 1 فبراير". |
| R12-02 | Done | File 7 IV-10: "(1,140 هتتخصم من المحفظة 1 يناير)", November unchanged. PA-06 card 41,860: "هتتخصم من المحافظ 1 يناير". |
| R12-03 | Done | File 10 IV-11 December row: "(هتتخصم 1 يناير · 1,140 من المحفظة)". |
| R12-04 | Done | File 6 WhatsApp messages: "المدة دي بتحددها إدارة المنصة."; Mobile A: "بتحددها إدارة المنصة." 6 ساعات stays read-only. |
| R12-05 | Done | File 7 SL-16, the 3 frames of card المتجر: chips removed, "شرايح ثابتة" + "النوع ده ثابت للمتجر"; charge text replaced with the given sentence (also the 2 short "بتتخصم إمتى" lines). Tiers editing and card "يدوي" unchanged. |
| R12-06 | Done | File 12 RP-08: the 3 texts as given, plus the line on orders that are not counted. Same wording now in RP-06 (file 12) and ملخص المتجر (file 6): "322 من الطلبات اللي كان ممكن تتأكد". No other «؟» in files 6, 7, 8, 10, 12 had the old formulas. |
| R12-07 | Done | File 7 PA-07: the 12 group counts from settings-catalog (total 197, also in the subtitle). New row ST-178 "متابعة كمية المنتجات" in المتجر (switch on, effect, السوق ← الشركة, الأدمن بس). PA-12: same counts, and a new frame "فولت · المتجر · متابعة كمية المنتجات" with the switch on and disabled, reason "خدمة المخزون شغالة، والكمية لازم تتابع". |
| R12-08 | Done | Vertical-axis numbers now start inside the chart and the chart is wider where needed: FN-01 (560 → 595), FN-14 (640 → 652), file 12 RP-03 (640 → 660), file 8 charts (520 → 540), and the other charts in files 8, 10, 12 that had the same fault (13 boards in all). |
| R12-09 | Done | File 3 new board "سيناريو: اتأكد والمخزون خلص" on #10541 (هالة يسري): phone and desktop, before and after "استنى توريد" (chip "مستني توريد", "أول ما الكمية تيجي، الأقدم بياخد الأول", "اعمل الشحنة" disabled with its reason). "إلغاء وإبلاغ العميل" opens the normal cancel dialog. Desktop orders list frame with the chip on the row and filter "المخزون: مفيش مخزون كفاية". New phone list board with the chip. OrdersMobileTools filter sheet: group "المخزون" with "مفيش مخزون كفاية". |
| R12-10 | Done | File 9 OP-03: 3 frames on VLT-5530202 (order #3195): open conflict, closing with "سبب (مطلوب)", closed "اتقفل · إسلام ممدوح · 1:15 م · السبب" with the log entry. OP-02: frame with the row and both chips. File 3 new board: order detail with the same chip, read-only. |
| R12-11 | Done | File 7 PA-12: "سيناريو: قفل تأكيد واتساب والبيانات مخفية" (not saved, message, 2 linked steps) and the other direction "سيناريو: بيانات العميل مخفي وتأكيد واتساب مقفول". |
| R12-12 | Done | "سيناريو: شركة عندها متجرين" on فولت with فولت أوتلت · outlet.volt.store: file 14 new board المتاجر (list, "ضيف متجر" sheet, limit frame "وصلت لأقصى عدد متاجر · اطلب زيادة"); file 8 SH-08 frame with the store picker (separate from the branch scope); file 3 new board orders list with filter "المتجر" and the store name on each row, one wallet; file 7 PA-02 frame on tab المتاجر. Normal frames keep one storefront. |
| R12-13 | Done | File 7 PA-07: new frame for group الرسوم والمحفظة with ST-176 (متتحسبش (الافتراضي) · تتحسب, effect, السوق ← الشركة, الأدمن بس). |
| R12-14 | Done | File 14 new board "صدّر كل بيانات الشركة" (owner only): before, بيتجهّز, جاهز "نزّله · هيتمسح يوم 23 ديسمبر 2026", فشل "جرّب تاني", اتمسح, and one frame each for موقوف لعدم الرصيد and مقفولة بطلب الشركة. ER-08: frame with the export and the download in the log. |
| R12-15 | Done | File 8 SH-07: the frame "خدمة مش شغالة" now shows no result and no hint; the old frame is kept as "سيناريو: خدمة «تبان ومقفولة»". |
| R12-16 | Done | Design spec .docx and .pdf: 474 screens, the per-page table, the monthly charge rule, and sections "Round 11 changes" and "Round 12 changes". |

## Checks before export

- "بتتخصم دلوقتي": only inside the new sentence "مفيش حاجة بتتخصم دلوقتي" asked for in R12-01. "2,206.77", "1 ديسمبر · −1,140" and "ثابتة لكل المتاجر": none left.
- Radio names: no name is shared between frames in any board.
- لمسة still hides customer data before confirmation in the new frames (the new orders are confirmed ones).
- 1,391 · 15,080 · 1,240 · 2,310 unchanged outside scenarios. In the two-storefront scenario the orders split 1,312 + 79 = 1,391.
- No text under 13px in the new boards, dropdowns use the styled select, light theme only.
- Heights were NOT measured in a browser: no browser can run here. Heights of new and changed frames were set by estimate; please check that nothing is cut in: R12OutOfStock, R12OutOfStockList, R12Conflict, R12TwoStores (file 3), OP-03 (file 9), ER-14, ER-15, ER-01 (file 14), RP-08 (file 12), PA-07, PA-12, PA-02 (file 7).

## Differences from main

- Screens: 468 → 474 (6 new boards: 4 in file 3, 2 in file 14). Other cases are extra frames in existing boards.
- Chart SVG widths changed as listed in R12-08.
- Files 1, 2, 4, 5, 11 and 13 are unchanged.
