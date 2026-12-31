# Round 12 · fixes from the completeness review · message for Claude Duet

One box, 16 items (R12-01 to R12-16). **Written on 23 December 2026, updated on 28 December (the numbers of R12-07, and ST-178). Delivered on 28 December, fixed twice, accepted, and merged into `main` on 30 December: [retest-round12.md](retest-round12.md).**

Where each item comes from: [analysis-cross-feature.md](../analysis-cross-feature.md) §17, findings Z-01 to Z-12 and Z-25.

**قبل ما تبعتها:**

- كل اللي الرسالة بتشاور عليه بقى في `main` من يوم 23 ديسمبر. مفيش حاجة تتدمج الأول.
- انسخ اللي جوه الصندوق بس.

الرسالة مفيهاش حاجة مستنية قرارك. الحاجات اللي مستنية قرار في [open-items.md](../open-items.md)، وهتترسم بعد ما ترد عليها.

```text
ROUND 12 · FIXES FROM THE COMPLETENESS REVIEW
Start from main. It has round 11 and its fixes. Do not start from your own older copy, and do not repeat IDs you already delivered.
Read on GitHub, main:
- .specify/memory/constitution.md
- specs/analysis-cross-feature.md: section 17
- specs/002-erp-foundation/spec.md: FR-005, FR-007, FR-010, FR-011, FR-011a, FR-011b
- specs/004-reporting-analytics/spec.md: FR-030, FR-037
- specs/007-purchasing-inventory-vendors/spec.md and specs/009-delivery-agents-branches/spec.md: Edge Cases
- specs/008-sales-channels-agents/spec.md: FR-040, FR-042
- specs/010-configuration-engine/spec.md: Edge Cases, and settings-catalog.md
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Keep every existing sample number unless an item below changes it. New cases are drawn as extra frames titled "سيناريو: …".

A · THE MONTHLY SERVICE CHARGE (do this first)

The rule: on the 1st of each month the wallet pays for the month that ENDED, by the days each service was on. Turning a service on takes nothing from the wallet.

R12-01  File 14, ER-01, sheet "تشغّل الدعم والشكاوى؟":
  - Keep السعر 200 ج.م في الشهر and 200 × 16 ÷ 31 = 103.23 ج.م.
  - "للأيام الباقية من ديسمبر · بتتخصم دلوقتي من المحفظة" becomes "المتوقع عن ديسمبر · مفيش حاجة بتتخصم دلوقتي".
  - Remove the row "بعد التشغيل 2,206.77". رصيدك stays 2,310 ج.م.
  - "الخصم الجاي" becomes "1 يناير 2027 · 1,243.23 ج.م" with the line "عن ديسمبر: 1,140 + 103.23".
  - Add "من يناير: 1,340 ج.م في الشهر · بتتخصم يوم 1 فبراير".
  - Under the total on the main frame, add "الخصم يوم 1 بيبقى عن الشهر اللي خلص".
R12-02  File 7, IV-10, line about the December invoice: "(1,140 اتخصمت من المحفظة 1 ديسمبر)" becomes "(1,140 هتتخصم من المحفظة 1 يناير)". The November invoices do not change: فولت started its services on 1 December.
  File 7, PA-06, card "إيراد الخدمات الشهرية · ديسمبر · 41,860": add the small line "هتتخصم من المحافظ 1 يناير". The number stays.
R12-03  File 10, IV-11, December row: "(1 ديسمبر · −1,140 من المحفظة)" becomes "(هتتخصم 1 يناير · 1,140 من المحفظة)".

B · TEXT AND CONTROLS THAT CONTRADICT THE RULES

R12-04  File 6, "WhatsApp messages": "المدة دي ثابتة لكل المتاجر ومش بتتغيّر." becomes "المدة دي بتحددها إدارة المنصة." File 6, "Mobile A": "ثابتة لكل المتاجر." becomes "بتحددها إدارة المنصة." The value stays 6 ساعات and stays read-only for the merchant.
R12-05  File 7, SL-16, card "المتجر":
  - Remove the choice "شرايح ثابتة / نسبة بحد أدنى وأقصى / مجاني". Show "شرايح ثابتة" as plain text with "النوع ده ثابت للمتجر". Adding, removing and editing tiers stays.
  - The charge text gets the fourth moment: "بتتخصم مرة واحدة: لما العميل يأكد على واتساب، أو تكشف البيانات، أو يدفع بالكارت، أو تأكد الطلب بنفسك والرقم ظاهر".
  - Do not change the card "يدوي". It is right: the admin may give manual orders their own fees.
R12-06  File 12, RP-08:
  - تكلفة البضاعة المباعة: "إزاي بنحسبها: مجموع اللي اتسجّل في حساب تكلفة البضاعة المباعة في الفترة".
  - هامش الربح: "إزاي بنحسبها: (صافي المبيعات − تكلفة البضاعة المباعة) ÷ صافي المبيعات × 100".
  - نسبة التأكيد: "من الطلبات اللي كان ممكن تتأكد، كام اتأكد". "إزاي بنحسبها: الطلبات اللي اتأكدت ÷ الطلبات اللي رسالتها وصلت، أو اتدفعت بالكارت، أو اتكشفت أو اتأكدت بإيدك من غير رسالة". Add "الطلبات اليدوي والمناديب والجملة والماركت بليس اللي من غير تأكيد واتساب مش محسوبة".
  - Check the same three texts in every «؟» in files 6, 7, 8, 10 and 12, and correct them if they show the old formula.
R12-07  File 7, PA-07: the number next to each group equals its rows in settings-catalog.md on main. On 28 December: الخدمات والمميزات 10 · بيانات العملاء 8 · تأكيد الطلبات 24 · الرسوم والمحفظة 19 · المتجر 18 · التوصيل والدفع عند الباب 30 · المبيعات والمناديب 12 · المخزون والمشتريات 13 · الحسابات والفواتير 21 · الفريق والموافقات 11 · الرسايل والتقارير والربط 25 · السوق والنشاط والكلام 6. Total 197. PA-12 shows the same group numbers.
  Add the new row to the group المتجر (ST-178): "متابعة كمية المنتجات", a switch, on by default, with the effect in one line: "لو مقفولة، المنتج بيفضل متاح لحد ما التاجر يخفيه، ومفيش كمية بتتحجز". Levels: السوق → الشركة. الأدمن بس. When the company has «المخزون والمشتريات» on, the switch is on and disabled, with the reason "خدمة المخزون شغالة، والكمية لازم تتابع".
R12-08  The numbers on the vertical axis are cut in FN-01 and FN-14 (file 10) and RP-03 (file 12). Give the axis enough width, as in the corrected RP-02. Then look at every other chart in files 8, 10 and 12 for the same fault.

C · STATES THAT ARE NOT DRAWN

R12-09  Order confirmed after its stock ran out. File 3, phone and desktop, scenario "سيناريو: اتأكد والمخزون خلص", a new لمسة order number that is not used anywhere:
  - Status مؤكد, with a warning chip "مفيش مخزون كفاية".
  - Text: "العميل أكد الطلب بعد ما الكمية خلصت. مفيش حاجة محجوزة للطلب ده." The order fee line stays as in any confirmed order.
  - Two buttons: "استنى توريد" and "إلغاء وإبلاغ العميل". The second opens the normal cancel dialog.
  - After "استنى توريد": chip "مستني توريد" and "أول ما الكمية تيجي، الأقدم بياخد الأول". "اعمل الشحنة" is disabled with the reason.
  - Orders list: the same chip on the row, and a filter "مفيش مخزون كفاية".
R12-10  "حصل تعارض". File 9, OP-03 and OP-02, scenario "سيناريو: اتسلمت من غير نت بعد ما الطلب اتلغى", with a new shipment number:
  - Status اتسلمت, with a warning chip "حصل تعارض". Show both times: "اتلغى 11:20 ص" and "اتسلّم 11:05 ص · وصل للسيستم 12:10 م".
  - Text: "التسليم والفلوس متسجّلين زي ما حصلوا. الكاش محسوب مع المندوب."
  - Dispatcher action "اقفل التعارض" with "سبب (مطلوب)". After closing: "اتقفل · إسلام ممدوح · السبب", and it is in the log.
  - File 3 order detail shows the same chip, read-only.
R12-11  Blocked save. File 7, PA-12, scenario "سيناريو: قفل تأكيد واتساب والبيانات مخفية". The admin turns off "تأكيد واتساب لطلبات الدفع عند الاستلام" for a company whose data mode is مخفي:
  - The save does not happen. Message: "مينفعش تقفل تأكيد واتساب وبيانات العميل مخفية. الطلب الكاش مش هيقدر يتأكد ولا رسومه تتخصم."
  - Two steps: "افتح رقم التليفون الأول (جزئي أو ظاهر)" and "سيب التأكيد اليدوي شغال". Each is a link to its setting.
  - Draw the other direction once: the admin sets مخفي while WhatsApp confirmation is off.
R12-12  A company with more than one storefront (002 FR-005). Scenario "سيناريو: شركة عندها متجرين" on فولت, with a second storefront "فولت أوتلت · outlet.volt.store". The normal frames keep one storefront.
  - File 14, settings, new screen "المتاجر": a list with name, link, status, selling branch and stock source. "ضيف متجر" opens a sheet: الاسم، الرابط، الفرع اللي بيبيع، البضاعة من أنهي مخزن، اللغات. At the limit (ST-004), the button is disabled: "وصلت لأقصى عدد متاجر · اطلب زيادة".
  - File 8, SH-01 or SH-08: a storefront picker, shown only when there are 2 or more. It is not the branch picker.
  - File 3, orders list: a filter "المتجر" and the storefront name on each row. The wallet is one for both.
  - File 7, PA-02 company page, tab "المتاجر": the same list, for the admin.
R12-13  ST-176 in file 7, PA-07, group الرسوم والمحفظة: "أيام «موقوف لعدم الرصيد» في رسوم الخدمة" with متتحسبش (الافتراضي) · تتحسب, and the effect in one line: "لو الخدمة وقفت 10 أيام من 31، الشركة بتدفع 21 يوم بس". Levels: السوق → الشركة. الأدمن بس.
R12-14  The owner exports all the company's data (002 FR-007). File 14, settings, "صدّر كل بيانات الشركة", owner only:
  - Before: "ملف Excel لكل نوع، في تنزيل واحد. الأنواع الكبيرة بتبقى CSV." and "بيانات العملاء المخفية بتفضل مخفية".
  - States: بيتجهّز · جاهز "نزّله · هيتمسح يوم 23 ديسمبر 2026" · فشل "جرّب تاني" · اتمسح.
  - It also works while a service is موقوف لعدم الرصيد and when the account is مقفولة بطلب الشركة. Draw one frame of each.
  - The export and each download appear in ER-08.
R12-15  File 8, SH-07, frame "خدمة مش شغالة": by default a closed service does not appear in the results. Draw that as the normal frame (no result, and no hint that a service exists). Keep today's frame as "سيناريو: خدمة «تبان ومقفولة»".

D · DESIGN SPEC

R12-16  "E-commerce platform design spec" (.docx and .pdf): it says 457 screens. Update the count, the screens of rounds 11 and 12, and the monthly charge rule of section A.

BEFORE YOU EXPORT
- Search all files for "بتتخصم دلوقتي", "2,206.77", "1 ديسمبر · −1,140" and "ثابتة لكل المتاجر". None of them is left.
- Open every changed board in a browser and measure its real height. Nothing is cut at the bottom.
- Every frame has its own radio names, so the selected choice shows.
- لمسة still hides customer data before confirmation, in the new frames too.
- 1,391 companies · 15,080 with couriers · 1,240 and 2,310 in the wallets: unchanged outside the scenario frames.
- No raw dropdowns, no task codes on screens, no text under 13px, phone buttons 44 px or more. Light theme only.
- Push to a NEW branch with "Round 12 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R12-XX".
```
