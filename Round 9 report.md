# Round 9 report · the admin controls the options

Source: `specs/duet/11-admin-options.md` (R9-01 to R9-15), done on top of main `bb3b913` together with Round 8, in the same branch as Round 10.

| ID | Done / Partly | Frames added or changed |
|---|---|---|
| R9-01 | Done | Page 7 new board R9Options (PA-07): options and limits table with 6 rows, the fixed rules box, 3 frames + states |
| R9-02 | Done | Page 7 new board R9OptionEditor (PA-08): 6 frames (edit with empty reason, with reason, new option, last active method, archive a used option, company override) |
| R9-03 | Done | Page 7 new board R9DoorPayments (PA-09): 5 methods list, add form, no-account error, note, states |
| R9-04 | Done | Page 7 R6Protection: card renamed «كود الاستلام» with limit per market, channel order (واتساب · SMS · إيميل), «الأدمن بس», hint, link to «كل الاختيارات والحدود» |
| R9-05 | Done | Page 9 OP-20: the code row became two read-only rows («كود الاستلام», «طرق الدفع عند الباب») with «بيتحكم فيها مدير المنصة» and «للقراية بس» |
| R9-06 | Done | Page 9 AP-07: the 5 admin methods in order in frame 1; new frames «سيناريو: دفع فوري» (VLT-5530133, 1,290, رقم العملية), «سيناريو: جزء كاش وجزء كارت» (500 + 790 = 1,290), «سيناريو: مفيش نت» (3 methods disabled, «محتاجة نت») |
| R9-07 | Done | Page 9 AP-07: «اطلب من العميل الكود اللي وصله» + «اتبعت على واتساب 10:05 ص»; new frames «الكود من غير نت», «3 محاولات غلط», «واتساب ما وصلش», «ما وصلش خالص» |
| R9-08 | Done | Page 9 AP-03 frame 1: the line «بيانات مراجعة الأكواد نزلت مع الكشف · تقدر تسلّم من غير نت» |
| R9-09 | Done | Page 9 OP-03: timeline lines «كود الاستلام اتبعت على واتساب · 10:05 ص» and «الكود اتراجع · 12:48 م», «رقم العملية 004512» in proof of delivery. OP-11: chip «محتاج مراجعة · 1», group row and one سيناريو row (VLT-5530140) with «وافق» and «كلّم العميل» |
| R9-10 | Done | Page 10 FN-08: tabs «كشف البنك» (as before, «اتطابق 84 من 90» kept) and «مدفوعات عند الباب»; 3 new frames: now (VLT-5530127 · مستني البنك · متوقع بكرة), «سيناريو: الدفعة وصلت البنك» (14,330.76 = 14,549.00 − 218.24, الفرق 0, «طابق»), «سيناريو: اتأخرت» («اسأل المندوب») |
| R9-11 | Done | Page 10 FN-13: row 1340 at 14,549 مدين; 3100 = 1,702,409; totals 3,251,599 = 3,251,599. FN-02: tree 13 opened with 1310 and 1340 |
| R9-12 | Done | Page 10 FN-01 (both frames with tiles): tile «لسه ما وصلتش البنك» 14,549 ج.م «كارت على الماكينة · شحنة واحدة» |
| R9-13 | Done | Page 10 FN-05: rows «دفع مش كاش عند الباب» and «الدفعة وصلت البنك» in the list; new frame with both rules and their lines |
| R9-14 | Done | Page 8 SH-15: new frame «الإعدادات مفتوحة · البحث «الاختيارات»» with the settings inner menu and the palette results «الاختيارات والحدود», «طرق الدفع عند الباب» |
| R9-15 | Done | Spec: new section "The admin controls the options (22 December 2026)"; OP-20b text now says "Only the platform admin changes it", with the new label and hint |

## Checks
- No account other than the platform admin can change the delivery code (merchant OP-20 and file 7 card checked).
- «تحويل محفظة» is gone from AP-07. It stays only on page 7 PA-08 as the example of an archived option.
- No code digits outside the AP-07 code boxes.

## Notes
- No browser could be installed here, so frame heights were raised by estimate (AP-07 +40, OP-03 +100, OP-11 +110, FN-08 +60, FN-02 +90, FN-13 +50, FN-05 +100, R6Protection +100, OP-20 +100), not measured.
- AP-07, FN-08, FN-05 and SH-15 boards got wider because the new frames sit beside the old ones; boards to their right moved.
