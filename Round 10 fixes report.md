# Round 10 fixes after the retest

Branch: duet/round-10. Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م.

The 16 items are done. R10F-02 is marked Partly: there is no browser on this machine, and installing one was blocked. I could not measure the real content height or look at each board's bottom edge, so I set each board to at least your number plus 24 px.

| ID | Status | Frames changed |
|---|---|---|
| R10F-01 | Done | File 2 · ProductInline, all 3 frames: the privacy line is out of the sticky bar and now sits in the form, right above the form's own order button. The bar button is full width again. Board +32 px for the moved line. |
| R10F-02 | Partly | Board heights set at or above your numbers (+24 px): file 7 R9Options 2545 (+80 for the new «شغال» column), R10SettingEditor 2429, R10CloseService 1520, R10Profile 1520 · file 3 R10VisibleData 1660, R10PartialData 1641, R10OrdersModes 1560 · file 8 SH15Admin 1500 · file 9 OP20Settings 2897. Not measured in a browser. |
| R10F-03 | Done | File 7 · R9OptionEditor «إعداد خاص لشركة»: the panel body scrolls and «احفظ» / «إلغاء» stay fixed at the bottom of the panel. |
| R10F-04 | Done | File 8 · SH-15 «إعداد»: the 5 results show only name and path. «فريق الإدارة» is no longer highlighted, so only «الاختيارات والحدود» is. The first result's path reads «الإعدادات · كانت «طرق الدفع عند الباب»», so a search for "الدفع" finds it. |
| R10F-05 | Done | Each frame has its own radio names: R10CustomerData, R10Profile, R10SettingEditor, R9OptionEditor, IN17Sync, PI04, OrderDialogs, R6Wallet, OnbEnA. Every group has one choice selected. |
| R10F-06 | Done | File 7 · PA-07 مصر: «المراجعة القانونية للسوق خلصت» now reads «خلصت». The Saudi scenario still says «لسه». |
| R10F-07 | Done | فولت = 4, منى زكي, 16 ديسمبر, from the next run: SH-12 (3 frames), OP-20 ("بعد الرابعة", value 4), PA-07 bulk list, PA-12 (2 frames), PA-14 (the row moved to 16 ديسمبر 10:15 ص in all 3 frames). AP-08 still says «3 من 3». |
| R10F-08 | Done | PA-07 bulk list: توزيع الصفا 5 and فولت 4, both «جاية من: الشركة». The broken «· الشركات إعدادات» is removed. «17 إعداد» and «22 إعداد» (also «3 من 22 إعداد»). |
| R10F-09 | Done | PA-11 «متجر + ERP» · «الخدمات»: «الربط» is on, «شغالة لكل شركات الملف · فولت بتستخدمها». |
| R10F-10 | Done | PA-12 فولت: «3 إعدادات خاصة بالشركة دي» and the filter chip «خاص بالشركة دي · 3». The filter frame now lists the 3rd row «عمولة المندوب». Board +100 px. |
| R10F-11 | Done | OP-11: the code-problem row is VLT-5530171 (not used anywhere else), 2,450 ج.م. |
| R10F-12 | Done | FN-05: both rules «من 1 ديسمبر». R10PartialData: headphones picture in both frames. SH-14: «أنواع النشاط». ER-11 «خطوة 2 · الخدمات»: مخبز الريف at the top. PA-15: فولت «كود الاستلام · من 2,000 ج.م → كل الطلبات» (2 frames). |
| R10F-13 | Done | File 4 · DesignDesktop and DesignCategory: the small button is back to «الطلب الآن · 799 ج.م». |
| R10F-14 | Done | `.badge`: align-self:flex-start removed, height:max-content added; width:max-content and justify-self:start kept (bundle.css, mirrored in src/components.css). |
| R10F-15 | Done | OP-20: «اطلب تغيير» keeps its normal width at the side of all 5 rows. AP-07 «مفيش نت»: فوري, محفظة موبايل and إنستاباي look disabled. PA-07: «شغال» column back beside «جاية من» in the 4 setting tables. |
| R10F-16 | Done | Spec «The admin controls the options»: the sentence now reads "Each list has a default for the market. The platform admin can change it for one company." The «للقراية بس» badge is removed from the OP-20 text. Word and PDF re-exported. |

## Changes outside the message

- PA-07 bulk list: the summary line now reads «10 شركات هتاخد 4 بدل 3 · توزيع الصفا هتاخد 4 بدل 5 · فولت فاضلة 4». The old «12 شركة هتاخد 4 بدل 3» no longer matched the rows after R10F-08.
- PA-12 filter frame: the added «عمولة المندوب» row (R10F-10) makes the list match the count of 3.
- R10F-14: 33 badges in 12 boards had align-self:flex-start inline. I removed it there too, so they also sit in the middle of their row: WalletPaused, WalletStates, BackInStock, Cart, EnTrack, EnTrack2, StoreEnA, StoreEnB, TrackStatesA, TrackStatesB, TrackStatesC, SettingsMore.
- The badge change is in the shared CSS, so all 14 exported files changed.

## Checks

- لمسة still hides customer data before confirmation (R10CustomerData «لمسة · مخفي», checkout line unchanged).
- Still 457 screens. 1,391 and 15,080 unchanged.
- No board overlaps another on any page.
- Not done: opening every changed board in a browser. Please check the 9 boards in R10F-02 and the PA-07 tables, which got a new column.

## R11-19 · Round 10 leftovers

| ID | Status | Frames changed |
|---|---|---|
| R11-19 a | Done | File 3 · R10OrdersModes: the 4 desktop frames have height:1000px in place of min-height:100vh. R10VisibleData desktop frame: height:1300px. |
| R11-19 b | Done | File 9 · OP-20: the value text now closes before the lock hint in «كود الاستلام», «طرق الدفع عند الباب» and «الموقع», so «اطلب تغيير» sits at the side, as in the other 2 rows. |
| R11-19 c | Done | File 8 · SH-15: the first result reads «الإعدادات · فيها طرق الدفع عند الباب». |
| R11-19 d | Done | File 7 · PA-12: 8 counts from 11 up now say «إعداد» (11, 12, 14, 16, 17, 22). |
| R11-19 e | Done | File 3 · R10VisibleData desktop frame: «فستان سهرة ستان» shows the same dress as the phone frames. |
