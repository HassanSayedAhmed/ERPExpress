# Round 10 · everything is configured · message for Claude Duet

One box, 29 items (R10-01 to R10-29). Send it after [10-visual-polish.md](10-visual-polish.md) and [11-admin-options.md](11-admin-options.md). Copy only the text inside the box.

It carries the founder's rule of 22 December 2026: every feature, rule, limit and number can be opened, closed, added or edited, so the product fits any contract and any business. Rules: [feature 010](../010-configuration-engine/spec.md). Settings list: [catalogue](../010-configuration-engine/settings-catalog.md).

```text
ROUND 10 · EVERYTHING IS CONFIGURED
Start from main. Finish rounds 8 and 9 first (specs/duet/10-visual-polish.md, then specs/duet/11-admin-options.md). Do not repeat IDs you already delivered.
Read these on GitHub, main, before you draw:
- .specify/memory/constitution.md: Principle XVI (Everything Is Configured) and Principle III
- specs/010-configuration-engine/spec.md: rules and screens
- specs/010-configuration-engine/settings-catalog.md: every setting with its default, level and who may change it. Take the content of the settings screens from here.
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Admin user: كريم الشاذلي. All numbers are samples.

THE CONCEPT, FOR THIS ROUND AND EVERY ROUND AFTER IT
The product is growing into an ERP that must fit any contract and any business. So every feature, screen, step, field, rule, limit, method, reason, message and number is a setting. The platform admin can open it, close it, add to it or edit it, without code.
Only 4 rules have no switch: رسوم الطلب مرة واحدة للطلب المؤكد · القيود متوازنة ومش بتتمسح · سجل العمليات · أي تخصيص لعميل بالإعدادات، مش بكود خاص بيه. The amounts and lists inside them are still editable.
When you draw anything new, also draw: where it is switched on, who may change it, and what people see when it is closed.

A · FILE 1 · SHARED COMPONENTS (use them in every screen below)

R10-01  SettingRow: name, one-line effect ("لو قفلتها: …"), value or switch, source chip, "آخر تعديل: الاسم · التاريخ". States: عادي · خاص بالشركة دي · مقفول · مجدول من 1 يناير · مستني موافقة تانية · قيمة غلط.
R10-02  Source chip «جاية من»: المنصة · السوق · نوع النشاط · التعاقد · الشركة · الفرع. A tap opens a small panel with the value at each level, the value in force marked, and "ارجع للموروث".
R10-03  LockedSetting: value, lock icon, "بيتحكم فيها مدير المنصة", button "اطلب تغيير".
R10-04  EffectBox: what will change, how many companies and users, what stops, then "من يوم" and "سبب التغيير (مطلوب)". The save button is disabled until the reason is written.
R10-05  ClosedFeature, 2 styles: page message "الخدمة دي مش متاحة في حسابك" + "ارجع للرئيسية"; and a locked card with a lock and "اطلبها".
R10-06  DataMode chip: مخفي · جزئي · ظاهر. Each has an icon and text, never colour alone.

B · FILE 7 · PLATFORM ADMIN
«الإعدادات» in the footer opens an inner menu: الاختيارات والحدود · ملفات التعاقد · أنواع النشاط · طلبات التغيير · سجل الإعدادات.

R10-07  PA-07 «الاختيارات والحدود» (drawn in round 9): the groups become the 12 groups of the catalogue: الخدمات والمميزات · بيانات العملاء · تأكيد الطلبات · الرسوم والمحفظة · المتجر · التوصيل والدفع عند الباب · المبيعات والمناديب · المخزون والمشتريات · الحسابات والفواتير · الفريق والموافقات · الرسايل والتقارير والربط · السوق والنشاط والكلام.
  - Add the level switch: المنصة · السوق · نوع النشاط · التعاقد · الشركة. Add the column «جاية من».
  - Draw 3 groups full from the catalogue: بيانات العملاء, تأكيد الطلبات, التوصيل والدفع عند الباب. The other groups show their name and number of settings.
  - "قواعد ثابتة مش بتتقفل" lists exactly the 4 rules above. If "بيانات العميل مخفية قبل التأكيد" is there, remove it: it is now a setting.
  - Frames: normal · search "كود" · no results · many selected ("غيّر لـ 12 شركة").

R10-08  PA-08 setting editor (drawn in round 9): add the value at each level, "اقفلها من المستوى ده" (lower levels only read it), «الأدمن والمنفّذ» as a third choice in "مين يقدر يغيّره", the allowed range ("المسموح من 1 لـ 5"), and the last 3 changes with "رجّع القيمة دي".
  Example: أقصى عدد محاولات توصيل. مصر 3 · توزيع الصفا 5 → "القيمة دلوقتي 5 · جاية من: الشركة".

R10-09  PA-10 «ملفات التعاقد». One line: "جهّز كل إعدادات التعاقد مرة واحدة، وحط عليه أي شركة".
    الملف | الشركات | الخدمات | رسوم الطلب | بيانات العملاء | المدة
    المتجر الأساسي (الافتراضي) | 1,345 | المتجر | شرايح السوق | مخفي | من غير مدة
    متجر + ERP | 31 | كل الخدمات | شرايح السوق | مخفي | سنة
    توزيع وجملة | 14 | من غير المتجر | حسب القناة | مخفي | سنة
    تعاقد خاص | 1 | اختيار بالخدمة | شرايح خاصة | مخفي | لحد 31 ديسمبر 2027
  The total is 1,391. Buttons: "ملف جديد" · "انسخ" · "قارن بين ملفين". Frames: list · compare (only the differences) · «قرّب يخلص» at 30 days.

R10-10  PA-11 one profile, tabs: الخدمات · الحدود · الأسعار · بيانات العملاء · التوصيل والدفع · المدة.
  - الخدمات: a switch for each service and, inside it, for its screens and steps.
  - الحدود: مستخدمين · فروع · مخازن · مناديب · طلبات, each with «من غير حد».
  - الأسعار: fee tiers and monthly service prices, with "الأرقام أمثلة". An amount can be 0.
  - المدة: من · لحد · لما يخلص («جدّد» · «انقل للملف الافتراضي» · «للقراية بس»).
  - Saving a used profile asks: "طبّق على: كل الشركات (31) · الشركات الجديدة بس · شركات أختارها".

R10-11  PA-12 company page, new tab «الإعدادات». Draw it for فولت:
  - Top: "ملف التعاقد: متجر + ERP" + "غيّر الملف" · "2 إعدادات خاصة بالشركة دي" · "اتفرّج كأنك الشركة".
  - Then the 12 groups with SettingRow. Filter: الكل · خاص بالشركة دي · مقفول.
  - "غيّر الملف" opens a summary of what will open, close and change. Anything closed that the company uses is in red with a tick to confirm.

R10-12  PA-12 card «بيانات العملاء قبل التأكيد», with 3 choices:
    مخفي · "الفريق يشوف المحافظة والمدينة بس لحد ما العميل يأكد" (الافتراضي)
    جزئي · "اختار اللي يظهر:" الاسم · الموبايل · المنطقة · الشارع
    ظاهر · "كل بيانات العميل تظهر أول ما الطلب ييجي"
  - Under it: "بيمشي على الطلبات الجديدة بس" and "في كل الأحوال: الطلب مش هيتشحن قبل التأكيد، والرسوم مرة واحدة".
  - Frames: لمسة مخفي · تك زون جزئي (الاسم والموبايل) · ستايل هاوس ظاهر · "مستني موافقة تانية" · "سيناريو: السعودية": جزئي and ظاهر disabled with "المراجعة القانونية للسوق لسه ما خلصتش".
  - Alert frame for ستايل هاوس: "41% من الطلبات بتتلغي قبل التأكيد · الشركات الشبه 18% · الفرق 23 نقطة".

R10-13  PA-13 closing a service, 3 frames, example فولت «المبيعات والمناديب»:
  1. "سيناريو: مينفعش يتقفل دلوقتي": "وليد صبري معاه 20,000 ج.م لسه ما سلّمهاش · سوّي العهدة الأول", with a link to the custody screen.
  2. "سيناريو: بعد تسوية العهدة": what stops: القايمة, التقارير, دخول 2 مناديب مبيعات للأبليكيشن. "الخصم الشهري هيبقى 900 ج.م بدل 1,140". Choices: "تختفي" or "تبان ومقفولة"; data "للقراية بس" or "مخفية"; date and reason.
  3. "سيناريو: خدمة تانية محتاجاها": closing «المخزون والمشتريات» names التوصيل ومناديبي and المبيعات والمناديب, with "اقفلهم كلهم" and "رجوع".

R10-14  PA-14 «سجل الإعدادات»: إمتى | الشركة أو المستوى | الإعداد | كان | بقى | السبب | مين | الموافقة. Filters: الشركة · المجموعة · التاريخ · مين. Actions: "رجّع القيمة دي" and "رجّع إعدادات الشركة ليوم…". Frames: list · restore dialog · scheduled change with "إلغاء الجدولة".
R10-15  PA-15 «طلبات التغيير»: 2 waiting rows. لمسة · بيانات العملاء قبل التأكيد · "عايزين نكلم العميل بسرعة". فولت · أقصى عدد محاولات توصيل · "محتاجين 5 للأقاليم". Actions: "وافق" (opens the editor) · "ارفض" with a note. Add 1 answered row for each result.
R10-16  PA-16 «أنواع النشاط»: the 6 templates of ER-12 with the number of open services, and "نوع جديد". Editor tabs: الخدمات · الحقول · الكلام · القوايم. In الكلام show "العميل" changed to "المريض" for a new type «عيادة», with a live preview of the menu.

C · FILE 3 · MERCHANT ORDERS
لمسة stays «مخفي», so every existing frame stays as it is. Add new scenario frames with other stores:

R10-17  "سيناريو: بيانات ظاهرة" · ستايل هاوس · طلب #20944 · مستني التأكيد · نورهان سامي · 010 2456 7788 · القاهرة، مدينة نصر، شارع مكرم عبيد، عمارة 12 · المنتجات 749 + الشحن 50 = 799 ج.م. Phone and desktop.
  - Chip "لسه متأكدش" beside the customer. Buttons: "اتصل" · "أكّد الطلب" · "إلغاء الطلب". There is no "كشف". "اعمل شحنة" stays disabled: "أكّد الطلب الأول".
R10-18  Dialog "تأكد الطلب بنفسك؟": "كلّمت العميل ووافق على الطلب؟" · رسوم الطلب 15 ج.م · الشريحة محسوبة على 749 ج.م · رصيدك 8,420 ← 8,405 ج.م · "أكّد الطلب" · "رجوع". Result frame: "مؤكد · من المتجر", timeline line "أكّده المتجر · منى علي · 1:20 م · اتخصم 15 ج.م", and the WhatsApp timer is gone.
  - Frames: balance not enough (like reveal: "اشحن عشان تأكد") · "العميل أكّد في نفس اللحظة · اتخصمت مرة واحدة".
R10-19  "سيناريو: بيانات جزئية" · تك زون · طلب #88320 · كريم عادل · 011 3344 5566 · المنطقة والشارع: "يظهر بعد التأكيد" · المنتجات 1,250 + الشحن 60 = 1,310 ج.م · رسوم 15 ج.م. Both "أكّد الطلب" and, after 6 hours without a reply, "كشف" are shown.
R10-20  Orders list for the 2 stores: the customer column follows the mode. Search by name or phone works only for visible fields. The order filter gets "مؤكد · من المتجر".

D · FILE 2 · CHECKOUT

R10-21  One privacy line above the order button, in 3 frames:
    مخفي: "الاسم والرقم مش بيظهروا للمتجر غير بعد تأكيد الطلب."
    جزئي: "المتجر بيشوف الاسم والرقم دلوقتي، والعنوان بعد التأكيد."
    ظاهر: "المتجر بيشوف الاسم والرقم والعنوان علشان يجهّز الطلب."
  Existing checkout frames of لمسة use the first line. Add the English version of the 3 lines.

E · FILES 6, 8, 9 AND 14 · WHAT THE COMPANY SEES

R10-22  SH-12 settings hub: use SettingRow. Show one setting the company can edit, one LockedSetting, and one the implementer can edit. "اطلب تغيير" opens a small form (الإعداد · القيمة دلوقتي · عايزها إيه · ليه) and then "الطلب وصل لمدير المنصة".
R10-23  SH-03 and SH-07: the sidebar and command palette of a company with المبيعات closed: the item is gone, and searching for it gives "الخدمة دي مش متاحة في حسابك". Add the old-link page.
R10-24  File 6, team permissions: add "تأكيد الطلب من المتجر" beside "كشف". File 6, store settings: read-only row "بيانات العملاء قبل التأكيد · مخفي", using LockedSetting.
R10-25  ER-01: a closed service in both styles, with «اطلبها». ER-11 setup wizard, step الخدمات: show the contract profile first ("ملف التعاقد: متجر + ERP"); services outside it are locked. ER-12: the title becomes «أنواع النشاط», and it uses the same list as PA-16.
R10-26  File 9: courier frame "الإعدادات اتحدّثت · هتمشي من المشوار الجاي". OP-20 uses SettingRow, and LockedSetting for the admin rows.

F · ALL FILES AND THE SPEC

R10-27  Settings check: open every settings screen in files 4, 6, 7, 9, 10, 11, 12, 13 and 14. Each setting shows its effect and who controls it. Settings that the catalogue marks «الأدمن بس» are read-only in company screens. Limits offer «من غير حد» where they are editable. List what you changed in the report.
R10-28  File 7 menu and command palette, and SH-15: add the 5 settings pages. PA-01: add the task "2 طلبات تغيير إعدادات مستنية ردك".
R10-29  Spec document: a new section "Everything is configured (22 December 2026)": the concept, the 6 levels, contract profiles, the 3 customer-data modes, closing and opening, the 4 fixed rules. Correct any older line that says customer data is always hidden before confirmation: it now says "hidden by default; the platform admin sets it for each company".

BEFORE YOU EXPORT
- Every frame of لمسة still hides customer data before confirmation.
- In every mode there is one fee, and no shipment before confirmation.
- Only 4 rules are shown as fixed, with the same words everywhere.
- Counts agree: 1,345 + 31 + 14 + 1 = 1,391 companies.
- Every new list has the 4 states (فاضية · بتحمّل · خطأ · من غير نت), and phone frames use 44 px buttons.
- Every new or changed frame shows its full content. No raw dropdowns. No task codes visible on screens.
- Push to a NEW branch with "Round 10 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R10-XX".
```
