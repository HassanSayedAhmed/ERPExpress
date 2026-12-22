# Round 9 · the admin controls the options · message for Claude Duet

One box. Send it after [10-visual-polish.md](10-visual-polish.md) is finished. Copy only the text inside the box.

It carries the founder's decisions of 22 December 2026: the delivery code works with no network and goes by WhatsApp, SMS or email; payment at the door is a list the admin configures and is matched to the bank; and the platform admin controls every option and limit.

```text
ROUND 9 · THE ADMIN CONTROLS THE OPTIONS
Start from main. Finish the visual polish message (R8-01 to R8-04) first if you have not done it yet.
Source rules on GitHub, main: .specify/memory/constitution.md Principle XVI · specs/002 FR-062 to FR-065 · specs/009 FR-065, FR-065a, FR-069 · specs/005 FR-013, FR-032.
Use the existing components, the 4 list states, and the file 1 dropdown and chip. Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Admin user: كريم الشاذلي. All numbers are samples.

THE CONCEPT: every option, limit and method is data the platform admin adds, edits, turns on or turns off, per market. A limit can be removed completely. Nothing new is fixed in a screen.

A · FILE 7 · NEW ADMIN SCREENS (platform admin shell, menu item «الاختيارات والحدود» under «الإعدادات»)

R9-01  PA-07 «الاختيارات والحدود». One line: "كل اختيار أو حد في المنصة · ضيف، عدّل، أو اقفل من هنا".
  - Market switch: مصر · السعودية · الإمارات. Search: "دوّر على اختيار أو حد…".
  - Groups on the side: التوصيل والدفع عند الباب · تأكيد الطلبات · المحفظة والحدود · الرسوم · الرسايل · الأسباب.
  - Table: الاختيار | القيمة دلوقتي | شغال | مين يقدر يغيّره | آخر تعديل. Rows for مصر:
    كود الاستلام | من 2,000 ج.م · واتساب ثم SMS | شغال | الأدمن بس
    طرق الدفع عند الباب | 5 طرق · 5 شغالين | شغال | الأدمن بس
    أقصى عدد محاولات توصيل | 3 | شغال | الأدمن والحساب
    حد المديونية | تنبيه −250 · يقفل −500 | شغال | الأدمن بس
    طرق شحن المحفظة | كارت · محفظة موبايل · كود فوري | شغال | الأدمن بس
    أسباب «متسلمتش» | 13 سبب | شغال | الأدمن والحساب
  - Button "+ اختيار جديد". Row menu: عدّل · اقفل · انقل للأرشيف · السجل.
  - Locked rows at the bottom, group title "قواعد ثابتة مش بتتقفل", with a lock icon: "رسوم الطلب مرة واحدة للطلب المؤكد", "القيود متوازنة ومش بتتمسح", "سجل العمليات شغال دايمًا", "أي تخصيص لعميل بالإعدادات، مش بكود خاص بيه". Tap shows one line saying why.

R9-02  PA-08 option editor (side panel), two frames: edit an option, and add a new one.
  Fields: الاسم (عربي وإنجليزي) · السوق · شغال · الحد («من غير حد» · «من قيمة») · مين يقدر يغيّره («الأدمن بس» · «الأدمن والحساب») · من يوم · سبب التغيير (مطلوب).
  Before saving, show the effect: "هيأثر على 38 شركة · الطلبات اللي خرجت قبل كده مش هتتغيّر". "احفظ" is disabled until the reason is written.
  Add these states: turning off the last active option ("لازم طريقة واحدة على الأقل تفضل شغالة"), and archiving a used option ("مستخدم في 1,204 شحنة · هيتنقل للأرشيف ومش هيتمسح").
  Company override: "إعداد خاص لشركة" with the company, the value and a required reason.

R9-03  PA-09 «طرق الدفع عند الباب» · مصر. Drag to reorder. Columns: الطريقة | النوع | المندوب يكتب إيه | من غير نت | الحساب | شغال.
    كاش | كاش مع المندوب | — | شغال | 1310 عهد المناديب | شغال
    كارت على الماكينة | مش كاش | رقم العملية | شغال (الماكينة ليها نت لوحدها) | 1340 مدفوعات لسه ما وصلتش البنك | شغال
    فوري | مش كاش | رقم العملية | مقفول | 1340 | شغال
    محفظة موبايل | مش كاش | رقم العملية أو صورة | مقفول | 1340 | شغال
    إنستاباي | مش كاش | رقم العملية أو صورة | مقفول | 1340 | شغال
  "+ طريقة جديدة" opens an add form: الاسم · الأيقونة · النوع · المندوب يكتب إيه · أقل وأكبر مبلغ · من غير نت · الحساب · بتوصل البنك خلال كام يوم · رسوم مقدم الخدمة.
  State: saving without an account is blocked with "اختار الحساب اللي الفلوس هتتسجل عليه".
  Note under the table: "الفلوس بتوصل حساب الشركة عند مقدم الخدمة، مش حساب المنصة."

R9-04  "Protection limits, WhatsApp cost, top-up fee settings", card «كود الاستلام الافتراضي»: rename it «كود الاستلام». Columns: السوق | الحد | بيتبعت على | مين يغيّره.
    مصر | من مبلغ 2,000 ج.م | 1 واتساب · 2 SMS · إيميل مقفول | الأدمن بس
    السعودية | مقفول | — | الأدمن بس
  The limit has 3 choices: "كل الطلبات" · "من مبلغ" · "مقفول". The channels are واتساب, SMS and إيميل: each has a switch and can be dragged to set the order. Hint: "لو الرسالة ما وصلتش، بنجرّب الطريقة اللي بعدها. الإيميل بيتبعت لو الطلب عليه إيميل بس."
  Remove "الحسابات تقدر تغيّره" and "ويقدر يغيّرها أو يقفلها من إعدادات التوصيل". Add a link to PA-07.

B · FILE 9 · DELIVERY

R9-05  OP-20: the code row becomes read-only with a lock: "كود الاستلام · للطلبات من 2,000 ج.م · واتساب ثم SMS", hint "بيتحكم فيها مدير المنصة". Remove its field and switch. Add a second read-only row: "طرق الدفع عند الباب · كاش، كارت على الماكينة، فوري، محفظة موبايل، إنستاباي", same hint.
R9-06  AP-07 payment methods come from the admin list, in this order: كاش · كارت على الماكينة · فوري · محفظة موبايل · إنستاباي (replaces "تحويل محفظة"). Add frames:
  - "سيناريو: دفع فوري": VLT-5530133, 1,290 ج.م, field "رقم العملية", then "أكّد التسليم".
  - "سيناريو: جزء كاش وجزء كارت": VLT-5530133, كاش 500 + كارت 790 = 1,290.
  - "سيناريو: مفيش نت": فوري, محفظة موبايل and إنستاباي are disabled with "محتاجة نت"; كاش and كارت على الماكينة work.
R9-07  AP-07 code step: "اطلب من العميل الكود اللي وصله" and under it "اتبعت على واتساب 10:05 ص" (the code goes out when the run starts). Add frames:
  - "سيناريو: الكود من غير نت": the right code is accepted offline: "الكود صح · اتراجع على الموبايل من غير نت", with the badge «مستني نت – هيتبعت لوحده».
  - "سيناريو: 3 محاولات غلط": "الكود غلط 3 مرات · خد إمضاء وصورة، والشحنة هتتراجع في الفرع".
  - "سيناريو: واتساب ما وصلش": "ما وصلش على واتساب · اتبعت SMS 10:07 ص".
  - "سيناريو: ما وصلش خالص": "الكود ما وصلش للعميل · خد إمضاء وصورة".
R9-08  AP-03 (accept the run): add the line "بيانات مراجعة الأكواد نزلت مع الكشف · تقدر تسلّم من غير نت".
R9-09  OP-03 timeline of VLT-5530127: add "كود الاستلام اتبعت على واتساب · 10:05 ص" and "الكود اتراجع · 12:48 م", and "رقم العملية 004512" next to the card payment. OP-11: add the chip and filter «محتاج مراجعة» with one سيناريو row and the actions "وافق" and "كلّم العميل".

C · FILE 10 · ACCOUNTING

R9-10  FN-08 gets two tabs: «كشف البنك» (as it is now) and «مدفوعات عند الباب». In the new tab:
  - Filter by method: الكل · كارت على الماكينة · فوري · محفظة موبايل · إنستاباي.
  - Now: "VLT-5530127 · كارت على الماكينة · رقم العملية 004512 · حسن جمال · 14,549 ج.م · مستني البنك · متوقع بكرة".
  - "سيناريو: الدفعة وصلت البنك": bank line 14,330.76 matched with 14,549.00 − رسوم الماكينة 218.24 (1.5%), difference 0, button "طابق".
  - "سيناريو: اتأخرت": a payment past its expected day, chip «اتأخرت», action "اسأل المندوب".
  Keep «اتطابق 84 من 90» on the first tab.
R9-11  FN-13 trial balance: add "1340 مدفوعات لسه ما وصلتش البنك | 14,549 مدين". 3100 becomes 1,702,409. Totals 3,251,599 = 3,251,599. Add 1340 to FN-02.
R9-12  FN-01 (both frames): add a tile «لسه ما وصلتش البنك» 14,549 ج.م, "كارت على الماكينة · شحنة واحدة".
R9-13  FN-05: add the rule "دفع مش كاش عند الباب": مدين 1340 · دائن العملاء; and "الدفعة وصلت البنك": مدين البنك + مدين رسوم مقدم الخدمة · دائن 1340.

D · FILE 8 AND THE SPEC

R9-14  File 8 admin menu and command palette: add «الاختيارات والحدود» and «طرق الدفع عند الباب».
R9-15  Spec document: add a section "The admin controls the options (22 December 2026)" with the concept, who may change what, the fixed rules, the delivery-code channels and offline check, and the payment methods. In the older "Delivery code threshold (OP-20b)" text, replace "Each account can change it" with "Only the platform admin changes it", and replace the old hint and the old label with the ones above.

BEFORE YOU EXPORT
- Search all files: no screen lets an account change the delivery code, and "تحويل محفظة" is gone from AP-07.
- No code digits appear outside the AP-07 entry boxes. No customer data on unconfirmed orders.
- Every new or changed frame shows its full content.
- Push to a NEW branch with "Round 9 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R9-0X".
```
