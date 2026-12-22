# Retest of the 16 fixes to round 10 · branch `duet/round-10` (`61a9f0f`) · 22 December 2026

**Result: accepted.** 13 of the 16 fixes pass and 3 are partly done. The 3 leftovers are small layout and wording points: no text is cut and no rule or number is wrong. It is merged into `main`, and the leftovers go out with round 11 (section 4).

The first retest is in [retest-round10.md](retest-round10.md).

## 1. The 16 fixes

| ID | Checked | Result |
|---|---|---|
| R10F-01 | ProductInline, 3 frames: the privacy line is above the form's order button, and both order buttons have their full width | Pass, seen |
| R10F-02 | 7 of the 9 boards fit. R10OrdersModes and R10VisibleData still run 136 px past the edge, but only empty background is cut | Partial |
| R10F-03 | «احفظ» and «إلغاء» stay visible at the bottom of the panel, and the panel scrolls | Pass, seen |
| R10F-04 | SH-15: results are clean and one menu item is highlighted. The first result says «كانت «طرق الدفع عند الباب»», a note about our history that a user will not understand | Partial |
| R10F-05 | All 9 boards: every choice that should be selected is selected | Pass |
| R10F-06 | مصر «خلصت», السعودية still «لسه» | Pass |
| R10F-07 | فولت = 4, منى زكي, 16 ديسمبر, in SH-12, OP-20, PA-07, PA-12 and PA-14. AP-08 still says «3 من 3» | Pass |
| R10F-08 | توزيع الصفا 5, فولت 4, both from «الشركة». The broken text is gone | Pass |
| R10F-09 | «الربط» is open in «متجر + ERP» | Pass |
| R10F-10 | «3 إعدادات خاصة», and the filter shows 3 rows | Pass, seen |
| R10F-11 | VLT-5530171, 2,450 ج.م, not used anywhere else | Pass |
| R10F-12 | All 5 small corrections | Pass |
| R10F-13 | The button is back to 799 on both boards | Pass |
| R10F-14 | 1,519 chips measured: 0 stretched, and they sit where they did in `main` | Pass |
| R10F-15 | AP-07 and PA-07 are right. In OP-20 the buttons have normal width, but 3 of the 5 still sit under the row, not at its side | Partial |
| R10F-16 | The sentence and the badge are corrected in the Word file. The PDF has the new sentence too | Pass |

**R10F-02 is partly our mistake.** We asked for taller boards. The real cause is `min-height:100vh` inside the frames: they grow with the board, so more height never helps.

## 2. Compared with the last export

- 457 screens, 0 lost, 0 new. 40 screens changed beyond the shared chip style.
- Every text change belongs to one of the 16 items or is listed in Duet's report. Nothing was hidden this time.
- No customer phone number was added or removed on any screen.
- Files 5 and 6: the `.bin` and `.txt` copies are identical.
- A trial merge with `main` has no conflicts.

## 3. How it was checked

All 457 screens were opened in Chrome and measured. The old export was measured again on 5 boards and gave the same numbers as the first retest. 15 of the 40 changed boards were viewed by eye, some of them only in part.

## 4. Leftovers for round 11

This item is now in [13-review-fixes.md](13-review-fixes.md). The first two fixes were tested on copies of the boards, and they work.

```text
R11-19  Leftovers from round 10:
  - File 3, R10OrdersModes and R10VisibleData: replace min-height:100vh inside the frames with a fixed height (1000px and 1300px). The frames grow with the board, so making the board taller does not help.
  - File 9, OP-20, rows كود الاستلام, طرق الدفع عند الباب and الموقع: a closing </span> is missing after the value text, so «اطلب تغيير» falls inside the text column. Close it before the lock hint. The button then sits at the side, as in the other 2 rows.
  - File 8, SH-15, first search result: "الإعدادات · كانت «طرق الدفع عند الباب»" becomes "الإعدادات · فيها طرق الدفع عند الباب".
  - File 7, PA-12: numbers from 11 up take "إعداد", not "إعدادات" (17 إعداد, 22 إعداد).
  - File 3, R10VisibleData, desktop frame: the picture of «فستان سهرة ستان» is a dress, as in the phone frames.
```

## 5. التوصية

**اتعمل merge.** المشاكل الكبيرة كلها اتصلّحت: زرار «الطلب الآن» رجع لحجمه، وزراير الحفظ باينة، والأرقام بقت متفقة مع بعضها.

فاضل 3 حاجات صغيرة في الشكل والكلام، مش مستاهلة جولة لوحدها. اتضافوا لرسالة الجولة 11 (الجزء 4)، وهي جاهزة تتبعت لـ Duet.
