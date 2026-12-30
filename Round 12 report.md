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

## Round 12 fixes · R12F-01 to R12F-10 (branch `duet/round-12-fixes`, from `duet/round-12-from-main` 44c083d)

Every check below was run on the exported files (the `.txt` pages and the spec), by reading the board HTML inside them, not on the design source. None of the boards was opened in a browser: no browser can run here. Heights are set larger than the retest's measured needs, so some boards have empty space at the bottom.

| ID | Status | What I checked in the exported file |
|---|---|---|
| R12F-01 | Done · not opened in a browser | File 9, OP-03: the 3 conflict frames are copies of "شحنة اتسلمت", each with the side menu, "شحنة VLT-5530202", 6 tabs, the stage line, طلب #3172, هدى منير, "الكاش 1,290 ج.م محسوب مع المندوب", the 4 milestones, proof of delivery (code not needed, offline, cash 1,290), the 5 log lines newest first (frame 3 starts with "التعارض اتقفل · إسلام ممدوح · 1:15 م"), 45 ج.م with no collection line, and money 1,240 · 50 · 1,290 · 45. None has 14,549, 14,499, 11,549, 160, 12:48 م, 12:31 م, #3171, مروة حسني, 004512, "الكود صح" or a card payment. Every tag in the 6 frames is closed, and no stray "&gt;" is left. Board height 2400. |
| R12F-02 | Done · not opened in a browser | File 3, "اتأكد والمخزون خلص" and "شركة عندها متجرين · الطلبات": both carry the whole style block of "Orders · desktop, filters and bulk actions" (.thumbs, .flt, .bulk). The filters sit in a 4-column grid, so "ترجيع الفلوس" has the same width as the others. The #10541 row has the picture of فستان كتان ميدي. |
| R12F-03 | Done · not opened in a browser | File 3, "شركة عندها متجرين · الطلبات": the فولت top bar (المحفظة 2,310 ج.م), the ERP side menu with المبيعات open and الطلبات current, the filter "المتجر", the 6 rows #3198 to #3149 with the given data and the store name on each, tabs 41 · 3 · 2 · 6 · 2 · 9 · 14 · 1 · 2 · 2, #3197 and #3196 selected, "عرض 1 لـ 6 من 41 · آخر 7 أيام". 0 results for "لمسة", "lamsa.com" and "#104". The two unconfirmed orders show "الرقم يظهر بعد التأكيد". Board height 2530. |
| R12F-04 | Done · not opened in a browser | File 3: the two #10541 phone frames have 12:40 · 12:40 · 12:40 · 12:52 · 1:05 in the WhatsApp card, and 12:40 / 1:05 in the log. The conflict order is #10482 with 9:30 · 9:30 · 9:30 · 9:38 · 9:41, then اتشحن 10:10 ص and اتسلّم 11:05 ص. 0 results for "10542" in file 3. The 3 pages have no "11:46 ص" or "11:58 ص". The desktop list frame of the out-of-stock board still has #10486 at 11:46 ص, which is the unchanged sample row of that order. |
| R12F-05 | Done · not opened in a browser | Phone list: #10541 has "اعمل شحنة" disabled with "مفيش مخزون كفاية للطلب ده", the picture time is 1:20 م, and the waits are 5 س 0 د (#10489) and 4 س 38 د (#10488). Desktop list: الكل 97 · مؤكد 7, the same waits. The stock filter now shows الكل, so the list matches it. The normal lists still say 96 and 6. |
| R12F-06 | Done · not opened in a browser | File 14: بيتجهّز "بدأ 1:05 م", جاهز "اتجهّز 1:12 م" in both frames, the frame for موقوف لعدم الرصيد shows "المحفظة 0 ج.م". ER-08: 1:05 م · 1:12 م · 1:15 م. 0 results for "1:34 م" and "1:36 م" in files 7 and 14. |
| R12F-07 | Done · not opened in a browser | File 7, PA-02 tab المتاجر: 118 and 23. 0 results for "1,312". File 14, المتاجر: "متجرين", "متجر واحد", "2 من 2 متاجر". Design spec .docx and .pdf: the confirmation-rate line says "sales agent". |
| R12F-08 | Done · not opened in a browser | File 7, PA-07: ".tbl input.switch{width:44px;height:26px}" is in the board, and "متتحسبش (الافتراضي)" has white-space:nowrap. PA-12: the ST-178 switch is shown muted with a lock icon, and the "الكل" button next to "السوق ← الشركة" is gone. |
| R12F-08b | Done · not opened in a browser | File 7, PA-12, second direction ("بيانات العميل مخفي وتأكيد واتساب مقفول"): after the refused save, the row shows the saved value «جزئي». Added on Hassan's yes from the retest report. |
| R12F-09 | Done · not opened in a browser | File 8, SH-19: both English charts start the grid at x = 64, with the numbers ending at x = 56. The bars and week labels were moved to fit. File 1, ERPChartCard: the 6 left-axis samples use the same 64 / 56, and the 6 right-axis samples end the grid at x = 356, so 600,000 fits. |
| R12F-10 | Done · not opened in a browser | Heights in the exported iframes: 3 · out-of-stock phone list 3300 · conflict order 2600 · out-of-stock board 3200 · two-storefront list 2530 · 7 · PA-12 2900 · SL-16 2140 · 9 · OP-03 2400. Each is above the height the retest measured, or at the height Hassan gave. They were not measured again. |

Other checks in the exported files: 474 screens. Every figure in the changed boards has all its tags closed. Files 2, 4, 5, 6, 10, 11, 12 and 13 are unchanged. The `.bin` copies equal their `.txt`.

## Round 12 last fixes · R12G-01 to R12G-06 (branch `duet/round-12-final`, from `duet/round-12-fixes` 14af5e0)

Each check was run on the exported files (the `.txt` pages and their `.bin` copies), by reading the board HTML inside them. None of the boards was opened in a browser.

| ID | Status | What I found in the exported file |
|---|---|---|
| R12G-01 | Done · not opened in a browser | File 1, ERPChartCard preview: 0 `<text x="416">` with text-anchor="end", 18 with text-anchor="start". x stays 416 and the grid is unchanged. The English samples are unchanged. |
| R12G-02 | Done · not opened in a browser | File 3, "سيناريو: اتأكد والمخزون خلص": 0 results for "100vh". The 3 desktop frames have min-height:900px. The board's min-height is 2760 and the iframe height is 2760. |
| R12G-03 | Done · not opened in a browser | File 3, "سيناريو: شركة عندها متجرين · الطلبات": 6 checkboxes, 4 disabled (#3198, #3163, #3158, #3149, each with the given markup) and 2 checked (#3197, #3196). |
| R12G-04 | Done · not opened in a browser | File 7, PA-12: 0 results for "رجّع القيمة". In frame a, the WhatsApp confirmation switch is checked, the line "كانت: شغال · غيّرتها لـ: مقفول" stays, and its «مخفي» and «مقفول» badges are unchanged. In frame b, the row "بيانات العميل قبل التأكيد" under «بيانات العملاء» shows «جزئي» with no lock and no «مقفول» badge, so the frame has 0 badges «مخفي» or «مقفول». «احفظ» stays disabled in both. |
| R12G-05 | Done · not opened in a browser | The shared stylesheet rule is now `.tl time{font:500 13px/28px var(--font-en);color:var(--ink-2)}`. 0 results for "color:var(--ink-2);direction:ltr}" in all 14 pages and both `.bin` copies. |
| R12G-06 | Done · not opened in a browser | File 9, OP-03: board min-height and iframe 1700. File 3, two-storefront list: 1500. |

Other checks in the exported files: 474 screens. Apart from the stylesheet rule of R12G-05, only these boards differ from 14af5e0: ERPChartCard preview (file 1), "سيناريو: اتأكد والمخزون خلص" and "سيناريو: شركة عندها متجرين · الطلبات" (file 3), PA-12 (file 7) and OP-03 (file 9). The `.bin` copies of files 5 and 6 equal their `.txt`. The settings group counts in PA-07 and PA-12 are unchanged.
