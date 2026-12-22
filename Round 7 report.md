# Round 7 report · 22 December 2026

Base: `main` at f5addcc. Every screen that main changed (181 screens and frame heights across files 1–14) was taken back into the Claude Duet project, so the project now matches main. An export made right after that import was identical to main in 13 of 14 files; the one difference is listed at the end.

## Step 1 · checks after loading main

| Check | Result |
|---|---|
| File 10 FN-13: totals 3,237,050 = 3,237,050 | Pass · «الإجمالي · مدين = دائن 3,237,050 ج.م 3,237,050 ج.م» |
| File 10 FN-03: MAD-2026-00042 has entry JV-2026-004815 | Pass · «JV-2026-004815 · النهارده 11:40 ص · MAD-2026-00042 · فاتورة سنتر الهدى · 22,857 ج.م · مرحّل» |
| File 9 OP-09: VLT-5530127 «مدفوعة بالكارت على الماكينة · مش من الكاش» | Pass |
| File 13 SL-02: rows use #3171, #3168, #3179 | Pass |
| File 6 Store settings: blocked customer منى السيد, order #10449 | Pass · «منى السيد · من طلب #10449 · حظرها مصطفى عادل 15 ديسمبر 5:10 م · رفض الشحنة على الباب» |
| File 12 RP-09: Sundays 13 ديسمبر, 6 ديسمبر, 29 نوفمبر | Pass |

## Step 2 · the 7 fixes

| ID | State | Frames changed |
|---|---|---|
| R7-03 | Done | File 9 «OP-20 Delivery settings»: label is now «كود الاستلام على واتساب للطلبات من»; 2,000 stays in the field with the switch |
| R7-04 | Done | File 9 «OP-16 Couriers list and courier page»: new row «ياسر نبيل · الاتنين · المعادي · 0 ج.م · —» after the other rows |
| R7-15 | Done | File 7 «IN-10 Platform integrations (updated)» and «IV-10 Platform billing», no-permission state: «دورك مش بيشوف القائمة دي. اطلب من مدير المنصة يغيّر صلاحياتك.» |
| R7-07 | Done | Spec: JV-2026-004811 → JV-2026-004815 (the only place it appeared) |
| R7-18 | Done | Spec: banner «الرقم ده محظور · من طلب #10449 · حظرها مصطفى عادل 15 ديسمبر 5:10 م · رفض الشحنة على الباب» |
| R7-19 | Done | Spec: "Card floor" decision, the B-10 footnote and the line «تحت −500 ج.م» now say the floor stops «الدفع بالكارت والطلبات اليدوية» by default, and the platform admin can change what it stops, change the amounts or turn it off |
| R7-19 (page 1) | Done | File 1 «States» page, B-10 line under the store-status table: «تحت −500 ج.م: الدفع بالكارت والطلبات اليدوية بيتقفلوا في المتجر لحد ما التاجر يشحن (تنبيه عند −250). ده الافتراضي: مدير المنصة يقدر يغيّر الحد بيوقف إيه، ويغيّر المبالغ، أو يقفله خالص. …». Added on Hassan's request so page 1 matches the spec |
| R7-37 | Done | Frame heights: file 1 ERPDataList 5106 → 5128, ERPFormBuilderFields 2004 → 2018, ERPPermissionMatrix 1288 → 1310; file 7 Merchants 1198 → 1250, Wallets and adjustments 1411 → 1447; file 9 OP-21 1518 → 1525 |

Frames changed in this message, measured again: OP-16 gained one table row of about 49 px; by my estimate the list (header, filters, 6 rows, pages) still fits inside its 900 px frame, so the board height stays 1,400. OP-20 only got a shorter label. These two were checked by layout, not in a browser, because this workspace has no browser to render pages.

## Step 3 · export compared with main

- Files 1–14 exported with the same names; `.bin` and `.txt` copies of files 5 and 6 are identical.
- Spec exported as `.docx` and `.pdf` from the same document.
- A screen-by-screen comparison with main shows only the 7 fixes above and the page 1 B-10 line, plus one difference:
  - **File 2 «Main» (product pages):** on main, this one screen's built-in stylesheet has the dark-mode muted text colour `--ink-3` as `#9b9988`; every other screen and the design system use `#9b9488`. It looks like a find-and-replace of "9488" on main reached the colour code. The project keeps `#9b9488`, so this screen's dark-mode muted text differs very slightly from main. Text and numbers are the same.
