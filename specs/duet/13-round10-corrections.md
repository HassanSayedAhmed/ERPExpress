# Round 10 corrections · message for Claude Duet

One box, 23 items (R11-01 to R11-23). Copy only the text inside the box. The reasons are in [retest-round10.md](retest-round10.md).

```text
ROUND 10 CORRECTIONS
Start from branch duet/round-10 (commit 8c67d2d). Change ONLY what is listed. Keep every other frame, number and word as it is. Do not add screens.
Each line is: ID · screen: «old» → «new». If you do not find the old text, do not guess: report the ID as "Not found".
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م.
Reply with a table: ID | Done / Partly / Not found | what changed.

A · BROKEN LAYOUT (do these first)

R11-01 · File 9, OP-20 «إعدادات التوصيل»: the HTML has tags closed in the wrong order. From the «كود الاستلام» row on, a </div> closes inside an open <span>. This stretches «اطلب تغيير» across the full card in 3 rows (كود الاستلام, طرق الدفع عند الباب, الموقع). Fix the tags. All 5 «اطلب تغيير» buttons get the same small size, on the left of the row, like the «الوضع» row.
R11-02 · File 8, SH-15 admin dashboard: same problem. An <a> closes while an <li> is still open, in the side menu next to «فريق الإدارة». Close every tag in order.
R11-03 · Frames cut at the bottom. Make each frame at least this tall, and check that nothing is clipped:
  File 3: order detail «ظاهر» (ستايل هاوس #20944) 1500 → 1640 · order detail «جزئي» (تك زون) 1560 → 1620 · orders customer column by mode 1400 → 1540.
  File 7: PA-07 2392 → 2470 · PA-08 levels editor 2092 → 2410 · PA-11 1492 → 1500 · PA-13 1492 → 1500.
  File 8: SH-15 1462 → 1480. File 9: OP-20 2766 → 2880 (measure both again after R11-01 and R11-02).
R11-04 · File 7, PA-08 option editor, frame «إعداد خاص لشركة · توزيع الصفا»: the panel hides its own buttons. Make it about 80 px taller so «إلغاء» and «احفظ» show in full.
R11-05 · File 7, PA-08 (both boards), PA-11 «الحدود» and the customer-data card: radio buttons in different frames share one name, so only the last frame keeps its choice. Give each frame its own radio group name. Then these must show as selected:
  Customer-data card, frame «ستايل هاوس · ظاهر»: ظاهر selected.
  PA-08, every frame that shows them: «من قيمة» and «الأدمن والحساب» selected.
  PA-11 «الحدود»: one choice selected in every row («لحد» where there is a number, «من غير حد» where the field is empty).

B · BUSINESS RULES

R11-06 · File 7, PA-07, group بيانات العملاء, market مصر, «المراجعة القانونية للسوق خلصت»: «لسه · جزئي وظاهر مقفولين» → «خلصت · 1 ديسمبر 2026». Reason: تك زون (جزئي) and ستايل هاوس (ظاهر) are in Egypt and already use these modes. السعودية stays «لسه».
R11-07 · File 7, PA-15, the فولت request: «أقصى عدد محاولات توصيل · 4 · 5 · محتاجين 5 للأقاليم» → «كود الاستلام · من 2,000 ج.م · كل الطلبات · عملاء كتير بيرفضوا الطلبات الصغيرة بعد ما يستلموها». Reason: a company changes its attempts itself (1 to 5), so it never asks for that. This is also the request drawn in SH-12.
R11-08 · فولت delivery attempts, one story everywhere: it was 3, and the owner شريف منير made it 4 today, 16 ديسمبر, 12:30 م. Runs already out keep 3.
  PA-14 log: move the فولت row to second place, «12 ديسمبر 9:00 ص» → «16 ديسمبر 12:30 م», «منى زكي» → «شريف منير».
  PA-12 فولت: «آخر تعديل: منى زكي · 12 ديسمبر» → «آخر تعديل: شريف منير · 16 ديسمبر» (attempts row only).
  SH-12: «آخر تعديل: شريف منير · 12 ديسمبر» → «آخر تعديل: شريف منير · 16 ديسمبر».
  OP-20: value «3» → «4»; «بعد التالتة الشحنة بتبقى» → «بعد الرابعة الشحنة بتبقى»; «منى زكي · 12 ديسمبر» → «شريف منير · 16 ديسمبر».
  AP-02, AP-08, OP-11 and the dispatcher home keep «من 3»: those shipments left before the change.
R11-09 · File 7, PA-07, frame «غيّر لـ 12 شركة»: توزيع الصفا «3 · جاية من: السوق» → «5 · جاية من: الشركة»; فولت «3 · جاية من: السوق» → «4 · جاية من: الشركة».
R11-10 · File 7, PA-08 levels editor, frame «بالسبب · مجدول من 1 يناير»: the new value is the same as the current one (5). New value «5» → «4», reason «بيوصّلوا للأقاليم ومحتاجين محاولات أكتر» → «المحاولة الخامسة نادرًا بتنجح». The current value stays 5.
R11-11 · File 7, PA-11 profile «متجر + ERP», tab الخدمات: «الربط» «مقفولة · بتختفي من القايمة», switch off → «شغالة لكل شركات الملف», switch on. Reason: PA-10 says this profile has كل الخدمات, and فولت uses الربط.
  File 14, ER-11 (مخبز الريف), step «اختار الخدمات»: remove «برّه الملف» from «الربط ومفاتيح API» and make its switch usable (off, not chosen yet). «وضع شركة شحن» keeps «برّه الملف».
R11-12 · File 14, ER-01, frame «خدمة مقفولة · بالشكلين»: title → «سيناريو: خدمة مقفولة · بالشكلين». Open «الربط» («شغالة»). «المبيعات والمناديب» stays مقفول.
R11-13 · File 8, SH-03 and SH-07, the frames where المبيعات is closed for فولت: start each title with «سيناريو:». In these frames only:
  Side menu, search and home show nothing from المبيعات: «3 موافقات» → «2 موافقات», «مستنياك 3» → «مستنياك 2», remove «خصم على QT-2026-0231».
  «35,080» → «15,080» and «3 مناديب» → «2 مناديب», because وليد صبري must hand over the 20,000 before the service can close. The cash safes become «81,070», and the total 673,470 → «693,470».
  SH-03 note: «فمش ظاهرة في القايمة ولا في البحث ولا في التقارير. بياناتها القديمة محفوظة للقراية.» → «فمش ظاهرة في القايمة ولا في البحث. بياناتها القديمة محفوظة للقراية من التقارير.» (the old-link page already says this).
R11-14 · File 7, PA-12 فولت: «فولت بس · 18 مستخدم» → «فولت بس · 9 مستخدمين» (PA-02 says 9). Row «عمولة المندوب»: «جاية من: الشركة» → «جاية من: المنصة», so the count «2 إعدادات خاصة بالشركة دي» is right.

C · ONE VALUE EVERYWHERE

R11-15 · File 9, OP-11, the «محتاج مراجعة» row: «VLT-5530140» → «VLT-5530127», «حسن جمال 1:05 م» → «حسن جمال 12:48 م». Reason: 5530140 is 1,120 ج.م (no code needed) and بوسطة carries it. The code frames in AP-07 use 5530127.
R11-16 · File 10, FN-08, late payment VLT-5530098: «إسلام ممدوح» → «سيد رجب» (إسلام is the dispatcher, not a courier).
R11-17 · File 10, FN-05, rules «دفع مش كاش عند الباب» and «الدفعة وصلت البنك»: «نسخة 1 · من 22 ديسمبر» → «نسخة 1 · من 1 ديسمبر» (both are used on 16 ديسمبر).
R11-18 · File 8, SH-12, row «توزيع تلقائي»: «دينا رشاد (المنفّذ)» → «داليا مراد (المنفّذ)». داليا is the implementer of فولت.
R11-19 · File 7, PA-14 log: add a row «15 ديسمبر 4:20 م · تك زون · بيانات العميل قبل التأكيد · مخفي · جزئي · طلب من الشركة · كريم الشاذلي · وافقت منى زكي». The scheduled commission row for فولت: «منى زكي» → «كريم الشاذلي». File 7, PA-11: «آخر تعديل 14 ديسمبر» → «آخر تعديل 10 ديسمبر» in every frame. PA-14, the 10 ديسمبر row of «متجر + ERP», حد المستخدمين: «20 · 25» → «15 · 20», because the PA-11 dialog is about to change it from 20 to 25.
R11-20 · File 3, orders by mode, تك زون frames: side-menu count «4» → «3» (the list has 3). In the same board, مي طارق's phone «012 6655 4433» → «012 6655 4478» (the old number belongs to a blocked customer of لمسة).
R11-21 · File 2, checkout: add the default privacy line above the order button where it is missing. English states (errors, checkout states): "Your name and number are shown to the store only after you confirm the order." Saudi checkout: «ما يظهر اسمك ورقمك للمتجر إلا بعد ما تأكد الطلب.»
R11-22 · File 7, two boards are both called PA-08. Rename the older one (R9OptionEditor) «قديم · PA-08 option editor (اتستبدل بمحرّر المستويات)». Keep it.
R11-23 · File 1, ClosedFeature, SettingRow and the source chip: the small captions are 12px. Make them 13px (our smallest size).
```

## After this message

Still open from round 10: **R10-27** is only partly done. Duet reported that the settings screens in files 4, 10, 11, 12 and 13 were not checked against the [settings catalogue](https://github.com/HassanSayedAhmed/ERPExpress/blob/main/specs/010-configuration-engine/settings-catalog.md). Ask for it on its own, after this box:

```text
Finish R10-27. Go through the settings screens in files 4, 10, 11, 12 and 13. For each setting, compare it with specs/010-configuration-engine/settings-catalog.md on main: name, default, who may change it. Show the source chip «جاية من», and use LockedSetting with «اطلب تغيير» where the catalogue says الأدمن بس. Reply with a table: screen | setting | ST number | Done / Not in the catalogue.
```
