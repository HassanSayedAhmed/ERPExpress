# Retest of round 11 · branch `duet/round-11` (`c80564c`) · 22 December 2026

**Result: ready to merge with our fixes.** Duet delivered 11 of the 18 items complete and 7 in part. We completed the 7 ourselves, directly in the design files (section 5), so there is no message to send to Duet. All 18 items now pass.

Sections 1 to 3 describe what Duet delivered, before our fixes.

The message we tested against is [13-review-fixes.md](13-review-fixes.md). R11-19 was accepted earlier, in [retest-round10-fixes.md](retest-round10-fixes.md).

## 1. The 18 items, as delivered

| ID | Checked | Result |
|---|---|---|
| R11-01 | `--ink-3` is #6a6358 in the light theme in all files. The dark value did not change | Pass |
| R11-02 | Stars use `--rating` on the 4 product pages and the review page. No accent stars are left there | Pass |
| R11-03 | radius-md says 12px. The 15px and 24px sizes are in the guidance | Pass |
| R11-04 | No screen has the automatic dark rule any more | Pass |
| R11-05 | All 10 dark screens are drawn, and text contrast passes on all of them. In files 8, 9 and 10 the side menu turns cream instead of dark, and its gold icon has a contrast of 1.3:1 to 1.6:1 (3:1 is needed). Two boards are cut at the bottom. The «الوضع الليلي» setting is right | Partial |
| R11-06 | 17 countdowns are marked correctly, and the palette announces its result count. 4 countdowns were missed: the Arabic sign-in code and 3 English screens. In the phone orders list, the new markup broke the message line into 3 narrow columns | Partial |
| R11-07 | PA-02 has the 3 new columns, the fifth status, the selection bar and the 4 dialogs with a required reason. The total is still 1,391 | Pass, list seen |
| R11-08 | File 3 is right, but its board is cut at the bottom. In SH-01 the explanation box is hidden, because the frame clips it | Partial |
| R11-09 | Texts, amounts, dates and references are right in file 3 and in tracking, and there is no refund button. The refund filter is on the phone list only. The fully refunded order still says how its waybill will be printed | Partial |
| R11-10 | Both exchange frames are right. VLT-5530201 is used nowhere else. «سلّم» is disabled until the old parcel is scanned | Pass, seen |
| R11-11 | OP-09, OP-14 and OP-15 are right. OP-20 is broken (section 2). The app frame «استلمت فكة 200 ج.م» is under حسن جمال, but the money went to سيد رجب | Partial |
| R11-12 | The settings now show their effect and who changes them. 4 of the names do not match the catalogue | Partial |
| R11-13 | The English frame has the same content as the Arabic one | Pass, seen |
| R11-14 | Year close: 14,380,000 − 11,620,000 − 1,604,000 = 1,156,000. FN-12 and FN-13 show the same profit, and the closing entry balances | Pass, seen |
| R11-15 | The line is there in Arabic and English. The Arabic board needs 28 px more height | Pass |
| R11-16 | Exact text, «كلّمنا», no red | Pass, seen |
| R11-17 | RP-08 has the 2 cards, with formulas and an owner. The branch scenario in RP-05 and RP-06 shows wrong data (section 2), and RP-02 has no scope line | Partial |
| R11-18 | OP-08 states, IN-09 limit and version, and ER-13 export and import are right | Pass, seen |

## 2. The two serious problems

**OP-20.** «كود الاستلام», «طرق الدفع عند الباب», «صورة لو اتسابت مع البواب» and «أقصى عدد محاولات» each appear 3 times. The page is 4,315 px high in a 2,897 px frame, so 1,418 px are cut. The new row «نقل شحنات بعد الخروج» also says it is closed by default, but the catalogue (ST-155) says it is open, with a reason.

**RP-05 and RP-06.** The screen says «انت شايف فرع المعادي بس», but RP-05 still lists «فرع الإسكندرية» with 579,000 ج.م, and its totals cover all branches. RP-06 shows 1,284,000 ج.م, which is the total for all branches, and its filter says «كل الفروع». A developer who copies this could leak one branch's sales to another.

## 3. Compared with `main`

- 468 screens: 457 before, 11 new, 0 lost. 199 old screens changed.
- 141 of those 199 look the same as before, apart from the slightly darker grey text, and 8 more differ by a few dots only. The rest changed because of this round. One of those changes is a new fault: the message line in the phone orders list (R11F-08).
- No new customer phone number is visible on an unconfirmed order.
- 1,391, 15,080, 1,240 and 2,310 are still on every screen that had them.
- Files 5 and 6: the `.bin` and `.txt` copies are identical.
- A trial merge with `main` has no conflicts.
- Outside the message: 2 new colour tokens (`--inverse-tint`, `--inverse-line`) and one new sample company, مكتبة الشروق. Duet reported both.

## 4. How it was checked

All 468 screens were opened in Chrome and measured: height, cut text, overlaps, lost choices, page errors and text contrast. About 30 of the new or changed frames were viewed by eye, some of them only in part. Screen-reader markup was read in the code, not tried with a screen reader. Duet could not measure heights, and says so in its report.

The fixes for OP-20 rows, SH-01, the dark side menu, the orders list line, the resend button and the 5 heights were tried on copies of the boards, and they work.

**Our part in this:** the sample in R11-09, 949 of 999, refunds the whole price of the only product. That leaves nothing to ship, so «اعمل الشحنة» makes no sense there. R11F-09 corrects it.

## 5. The fixes we made

23 boards changed. The other 445 changed only in the shared style block, where the dark side menu is defined.

| ID | Item | What changed |
|---|---|---|
| R11F-01 | R11-11 | OP-20: the 8 repeated rows are gone, 12 rows are left, and the page fits. «صرف فكة» is closed by default, up to 500 ج.م, from the market. «نقل شحنات» is open by default with a required reason, from the company. The company changes both with a switch, as in ST-153 and ST-155 |
| R11F-02 | R11-17 | RP-05 and RP-06: the branch manager sees فرع المعادي only (December 869,000 ج.م), with no row or total from another branch. RP-02 has a new frame for the same case. In these 3 frames the account picture is the branch manager's and the company wallet is hidden, as in OP-08 |
| R11F-03 | R11-08 | SH-01: the box «بنحسبها إزاي؟» is visible |
| R11F-04 | R11-05 | The side menu stays dark in the dark theme. The value is fixed in the shared style of all 468 boards |
| R11F-05 | R11-05, R11-08, R11-15 | Heights: 3 R11WalletEstimate 2202 · 3 R11DarkMode 2094 · 6 R11DarkMode 1460 · 4 OnbWallet 872. OrderStatesB fits in 1200 after R11F-09 |
| R11F-06 | R11-11 | AP-02: the change money is under سيد رجب |
| R11F-07 | R11-12 | IV-03 (order and rounding), FN-05 and IN-04 say المنفّذ, as in the catalogue. IV-03 and IN-04 are read-only for the company. IN-04 now says «آخر 15 دقيقة», as in ST-149, not «آخر ساعة» |
| R11F-08 | R11-06 | The orders list line is one sentence again. The 4 missed countdowns are marked |
| R11F-09 | R11-09 | Order #10484: no waybill text after a refund, and no «اعمل الشحنة» when the product price went back |
| R11F-10 | R11-09 | Desktop orders list: new filter «ترجيع الفلوس» |
| R11F-11 | R11-06 | Order placed on the phone: the resend button fits its text |

Also fixed in RP-02: the numbers on the chart axis were cut. The same old fault is in FN-14 and RP-03 and was left as it is.

**Checked after the fixes:** all 468 screens were opened and measured again. None is cut, and there is no new overlap, clipped text, low contrast or page error. The fixed frames were viewed by eye. A comparison of the files shows that only the 23 boards and the shared style changed. The `.bin` and `.txt` copies of files 5 and 6 are identical. A trial merge of the branch with `main` has no conflicts. The new screen-reader markup was not tried with a screen reader.

**For the next Duet round:** Duet must start from `main` after the merge. If it exports from its own old copy, these fixes are lost.

## 6. The GLM review and Claude's answer to it

The 18 items of round 11 come from that review. This time we also read GLM's own files, not only Claude's answer in `specs/review-glm-2026-12-22.md` on `main`.

- Every numbered GLM finding has a decision in Claude's answer. No finding was lost.
- The accepted design findings are items R11-01 to R11-18. The accepted rule findings are in the specs.
- We checked these rejected findings against the screens or the text, and the rejection is right: FL-01, FL-10, DC-07, D3-01, D4-01, D10-02 and D11-02.
- One small detail is not drawn: the journal entry for the change money (part of FL-03). The rule is in 009 FR-078.
- Still open, because they need the owner's decision and not a drawing: the legal, feature, technical and general points L, F, A and G in `specs/open-items.md`.

## 7. التوصية

**الجولة 11 جاهزة للـ merge بعد تعديلاتنا.** الـ 18 بند تمام، ومفيش رسالة تتبعت لـ Duet.

لما نعمل merge، لازم نحدّث صفحات الحالة على `main` (468 شاشة بدل 457)، ولازم Duet يبدأ الجولة الجاية من `main`.
