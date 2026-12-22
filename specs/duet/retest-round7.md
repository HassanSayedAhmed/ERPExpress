# Retest of the round 6 fixes · commit `0b08931` · 22 December 2026

Second retest. It checks the 8 fix boxes in [08-retest-fixes.md](08-retest-fixes.md) against Duet's export, compared with the export before the fixes. What is left is in [09-retest-fixes.md](09-retest-fixes.md) (3 boxes).

**Result:** the 6 P1 rule breaks are fixed. Nearly every line of the 8 boxes is done. What is left: 5 lines that were missed or half done, sample values that contradict each other, and 65 screens cut off at the bottom.

## How it was checked

| Check | Result on `0b08931` |
|---|---|
| Text changes read, before and after, files 1–14 | All read |
| All 435 screens rendered in Chrome and measured | 0 load errors, 0 too wide, **65 cut off at the bottom** |
| 🔊 and ✕ characters left | 0 |
| Buttons that must be disabled (IV-02, SL-16, SL-18, manual order at −500, reveal below the floor, FN-04 unbalanced draft) | Disabled |
| `.bin` and `.txt` copies of files 5 and 6 | Identical |

Screens were measured by script, not looked at one by one. These are static designs, so nothing was clicked through.

## 1. The 6 P1 rule breaks

| # | Rule | Now |
|---|---|---|
| 1 | No customer data before confirmation | Fixed. VLT-5530140 is «مؤكد»; the waiting row is VLT-5530161, «مخفي لحد التأكيد» |
| 2 | The two Paymob roles never share a screen | Fixed. The wallet card has its own icon |
| 3 | Blocking a number | Fixed. New model, no phone digits in the list |
| 4 | A reversed entry cannot be posted again | Fixed. Only «افتح القيد العكسي» |
| 5 | «موقوف لعدم الرصيد» means the balance is not enough | Fixed |
| 6 | Door refusal follows the merchant's setting | Fixed. The fixed sentence is gone |

The two admin settings also arrived: the debt floor (DL-16) with its on/off, amounts, three choices and company override, and the delivery-code threshold (OP-20b).

## 2. Fix lines missed or half done

| Where | What is left |
|---|---|
| File 10 IV-05 | The invoice sample still says 15 December (Arabic and English) |
| File 8 SH-09 and owner homes | The quote discount waits for شريف, but the approver is هشام. Owner homes still list «تسوية عادل كمال» |
| File 7 IN-10, IV-10 | No-permission text says «اطلب من صاحب الحساب»; inside the admin it is «اطلب من مدير المنصة» |
| File 9 OP-20 | The label prints my placeholder: «للطلبات من [2,000] ج.م». The amount field next to it is right |
| Spec document | Three older lines say the −500 floor stops card payment only. The new section is right |

## 3. Values that contradict each other

| Theme | Example |
|---|---|
| Courier cash | حسن holds 11,870, but one parcel he delivered for cash is 14,549 |
| Trial balance | It balances, but has no stock, carrier or wallet accounts, and leaves out وليد's 20,000 |
| Blocked number | Blocked for a fake order that was delivered and reviewed the next day |
| Orders list SL-02 | Shows shipment codes as order numbers |
| Order dates | RP-09 calls three Mondays «الحد» |
| Bestsellers | Three different top-seller lists |
| جملة المعادي | «شغال» at −180 on one page, «قيد المراجعة» at 640 on another |
| PO-2026-0119 | Supplier is النيل in file 8 and الشروق in file 13 |

Two of these came from **our own fix messages**, not from Duet: entry JV-2026-004811 is dated today but numbered below yesterday's, and receipt RC-2026-1175 was given to a customer whose statement does not have it. Box 1 corrects both.

## 4. The other version: commit `b94bdf5`

Another Claude session pushed `b94bdf5` to the branch `claude/fervent-sagan-2ux7df` on 22 December, on top of Duet's commit. It edits the exported files directly. It was compared with `0b08931` and rendered the same way.

| | `0b08931` (Duet) | `b94bdf5` |
|---|---|---|
| Screens cut off | 65 | 6, by 7 to 52 px |
| Section 3 contradictions | Present | Corrected |
| Section 2 lines | 5 left | IV-05 and SH-09 fixed; 3 left |
| New problem found | — | Couriers list OP-16 no longer shows any courier of type «الاتنين» |
| Trial balance | 2,060,650 both sides | 3,237,050 both sides; the sum was rechecked |

- Its own report says 0 screens are cut off; the measurement found 6.
- Its December fees figure, 3.6 million, is an estimate by that session, not a value from the specs.
- **Merged into `main` on 22 December 2026**, approved by the founder. Files `1`–`14` on `main` now hold the corrected version.
- Its corrections are not in Duet's project, so the next Duet export would bring the old values back. The 3 boxes carry them over.

## 5. Open for the founder

1. **Delivery code with no network.** The courier app accepts a delivery offline, but no screen says how the code is checked. Suggestion: download the check with the run sheet.
2. **Card on the courier's machine.** The option exists in the courier app, but no screen matches those payments to the bank. Suggestion: add it to bank matching (FN-08).
3. **Delivery-code threshold.** Today the admin sets the default and each account can change its own. Confirm this, or make it admin only.
4. Legal items still open: C4, C5, C6, B-07, B-08, B-24, X-05–X-12 ([analysis-cross-feature.md](../analysis-cross-feature.md)).
5. Spec 009 still words three next-step lines, and the number of reasons, differently from message 03.
