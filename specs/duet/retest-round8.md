# Retest of Duet's round 7 export · branch `duet/round-7` (`4ace364`) · 22 December 2026

**Result: accepted.** All 7 fixes are done, nothing old came back, and no screen is cut off. It is merged into `main`. A first visual pass then found 4 older problems of appearance; they are in [10-visual-polish.md](10-visual-polish.md) (1 box). None of them changes a rule, a number or a workflow.

## 1. The 7 fixes

| ID | Checked | Result |
|---|---|---|
| R7-03 | OP-20 label has no brackets; 2,000 stays in the field with its switch | Pass |
| R7-04 | OP-16 has ياسر نبيل, «الاتنين», and the list still fits | Pass, seen in a screenshot |
| R7-15 | IN-10 and IV-10 say «اطلب من مدير المنصة» | Pass |
| R7-07 | Spec uses JV-2026-004815; 004811 is gone from the Word file and the PDF | Pass |
| R7-18 | Spec banner uses منى السيد's order #10449 | Pass |
| R7-19 | Three spec lines on the −500 floor; Duet also fixed the same line in file 1 | Pass |
| R7-37 | All 435 screens measured: 0 cut off | Pass |

## 2. Compared with `main`

Every difference was read. Only files 1, 2, 7 and 9, the spec and the new report changed. Files 5 and 6 have identical `.bin` and `.txt` copies.

One difference was not requested, and Duet is right: in 2 places in file 2, `main` had the dark-mode grey `#9b9988` where the design system uses `#9b9488`. The mistake came with the `b94bdf5` corrections merged earlier. Duet's export restores the right colour.

## 3. Older problems of appearance

These were in the earlier exports too. The earlier retests compared text and frame heights, so they missed them.

| ID | Problem | Size |
|---|---|---|
| R8-01 | Dropdowns look like raw browser controls: the style class is on the wrong element. On phones their text is cut | 176 dropdowns, 68 screens |
| R8-02 | Status chips stretch across the card | 124 chips, 37 screens |
| R8-03 | The side menu highlights the wrong page, mostly settings pages that highlight «الرئيسية» | about 25 screens |
| R8-04 | Internal codes «(D17)» and «(D16)» are visible | 2 screens |

A script searched all 435 screens for these patterns, and 8 screens were viewed as pictures. The other screens were not viewed by eye, so other visual problems are possible.

## 4. Open for the founder

The 5 items in [retest-round7.md](retest-round7.md) section 5 are still open.
