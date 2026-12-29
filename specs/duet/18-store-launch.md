# Round 16 · the missing screens of the store launch · message for Claude Duet

One box, 30 items (R16-01 to R16-30). **Written on 28 December 2026, not sent yet.** The rules are in [014](../014-store-launch/spec.md), and the list of missing screens is at [its end](../014-store-launch/spec.md#screens-to-design).

**قبل ما تبعتها:**

- الترتيب: [14](14-completeness-fixes.md)، وبعدها [15](15-owner-decisions.md)، وبعدها [16](16-business-fixes.md)، وبعدها [17](17-unslop-fixes.md)، وبعدها الرسالة دي. كل واحدة تتبعت بعد ما اللي قبلها تتراجع وتتدمج في `main`.
- الرسالة دي ومواصفة 014 لازم يكونوا على `main` قبل ما تبعت، علشان Duet بيقراهم من هناك.
- رسالة 15 بترسم جزء من الشاشات دي: مسح البيانات، والرقم الاحتياطي، والاستبدال والترجيع، والرصيد الهدية، والشحن اللي البنك رجّعه. الرسالة دي بتضيف عليها الناقص بس (R16-21 وR16-22 وR16-26 وR16-27).
- «الشحن بإيدك» (الجزء B) بيترسم دلوقتي وبيفضل مقفول لحد ما تقرر F-24.
- انسخ اللي جوه الصندوق بس.

```text
ROUND 16 · THE MISSING SCREENS OF THE STORE LAUNCH
Start from main. It must already have rounds 12, 13, 14 and 15. If they are not there, stop and say so. Do not start from your own older copy, and do not repeat IDs you already delivered.
Read on GitHub, main:
- .specify/memory/constitution.md (version 2.2.0): Principles I to VIII and X
- specs/014-store-launch/spec.md: User Stories 1 to 5, 8 and 9, and FR-001 to FR-047, FR-071 to FR-073, FR-080 to FR-083, FR-092
- specs/014-store-launch/contracts/launch-flows.md: parts 1 to 7, 9, 10 and 12
- specs/010-configuration-engine/settings-catalog.md: ST-198 to ST-244
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Keep every existing sample number unless an item below changes it. New cases are extra frames titled "سيناريو: …". The numbers given here are not used in files 1 to 14 today. If an earlier round took one, use another free number and say so in the report.
For each merchant or shopper item, draw phone and desktop. For each platform admin item, draw desktop. Shopper pages and sign-up pages: Arabic and English.
Every new list has its empty, loading, error and offline states. Every admin action uses the dialog of "Admin action confirmations": السبب (مطلوب), what changes, the text for the merchant, and "العملية دي بتتسجّل باسمك".

A · OPENING A STORE

R16-01  Sign-up is closed (FR-001). File 6, "Sign up", "سيناريو: التسجيل مقفول في مصر":
  - "فتح المتاجر الجديدة لسه مش متاح في مصر." Under it: رقم الموبايل, a checkbox "موافق توصلني رسالة واحدة على واتساب لما التسجيل يفتح", and "بلّغوني". After it: "تمام، هنبعتلك رسالة واحدة أول ما نفتح."
  - No name, email or password fields. No account is made. "عندك حساب؟ ادخل" stays.
R16-02  Approval by the admin (FR-001). Files 4 and 6:
  - "سيناريو: مستني موافقة المنصة": after "انشر المتجر", the page says "مستني موافقة المنصة" and "متجرك جاهز. هنراجعه ونبلّغك على واتساب والإيميل." The home shows the same line at the top. The store stays "لسه بيجهّز", and the merchant can still edit everything.
  - "سيناريو: المنصة رفضت": "الطلب اترفض", the reason that the admin wrote, and "كلّم الدعم".
  - This is not a new company state. The five states stay as they are.
R16-03  One person and more than one company (FR-003, FR-005):
  - File 6, after the right code, "سيناريو: الرقم ده عنده حساب": "عندك حساب بالرقم ده. ادخل، ومن جوه تقدر تفتح شركة جديدة." Button "ادخل". Before the code, no page ever says that a number is known.
  - File 8, SH-01, the list of accounts: "افتح شركة جديدة". It opens a short page: البلد, then agreement to the terms, then step 1 of the setup. No password and no code.
  - "سيناريو: وصل للعدد المسموح": "تقدر تفتح شركة واحدة بنفسك. لو عايز متجر تاني لنفس الشركة، ضيفه من الإعدادات. لو محتاج شركة تانية، كلّم الدعم."
  - File 6, "WhatsApp code", "سيناريو: أكواد كتير": "طلبت أكواد كتير النهارده. جرّب تاني بعد 3 س 20 د." The resend button is disabled.
R16-04  A new version of the terms (FR-004). File 6, after sign-in, for the owner only:
  - "شروط الاستخدام اتحدّثت", the start date 15 ديسمبر 2026, a link "اقرا الشروط كاملة", the button "موافق", and a quiet "مش دلوقتي · هنسألك تاني المرة الجاية". A line: "متجرك شغال عادي."
  - A team member never sees this page. Do not write the text of the terms. Put "[نص الشروط]" in its place.
R16-05  Before publishing (FR-012). File 4, step 8:
  - "سيناريو: فاضل حاجات قبل النشر": after "انشر المتجر", a sheet "فاضل 2 قبل ما متجرك يفتح" with one line and one link for each: "شوف أسعار الشحن" · "ضيف مستند: البطاقة الضريبية". Nothing is published. The full list of possible lines, in a side note: اسم المتجر، الرابط، طريقة دفع، أسعار الشحن، الموافقة على الشروط، منتج واحد، المستندات المطلوبة.
  - New page "أسعار الشحن بتاعتك", opened from that line: "دي أسعار مبدئية لمصر. راجعها، لأن العميل هيدفعها." The 4 zones as in "Shipping settings": القاهرة والجيزة 50 · الإسكندرية والدلتا 60 · القناة وسيناء 70 · الصعيد 75 ج.م, each with "عدّل", and "الأسعار مناسبة، كمّل".
  - Step 3, "سيناريو: البلد مش بتتغيّر": after the first top-up or the first order, the country is locked: "البلد والعملة مش بيتغيّروا بعد أول شحن للمحفظة أو أول طلب."
R16-06  After publishing (FR-013). File 6, home of a new store, "سيناريو: متجر لسه مفتوح": a card "كمّل متجرك" with 4 lines: اشحن المحفظة · الشحن · ضيف باقي المنتجات · اربط دومين. A finished line disappears. "اخفي القايمة" closes the card. The home of لمسة does not change.
R16-07  Merchant documents (FR-007). File 6, الإعدادات, new page "مستندات الشركة", for the owner only. No document is asked by default, and then the page is not in the menu:
  - A row for each document, with 4 states: "مطلوب · ارفع الملف" · "بيتراجع" · "مقبول" · "مرفوض" with the reason and "ارفع ملف تاني". Samples: البطاقة الشخصية (مقبول), البطاقة الضريبية (مرفوض · "الصورة مش واضحة").
  - Text: "المستندات دي بيشوفها فريق المراجعة في المنصة بس."
  - File 3, "Top up", "سيناريو: مستند مطلوب قبل أول شحن": "قبل أول شحن محتاجين البطاقة الضريبية." with "ارفع المستند". The orders and the store go on.
  - File 6, home, "سيناريو: مستند ميعاده عدّى": a reminder only: "فاضل مستند مطلوب: البطاقة الضريبية." Nothing stops.
R16-08  File 7, new page PA-19 "فتح الحسابات", under الشركات:
  - Top part, the choice for each market: مفتوح · بموافقة الأدمن · مقفول. مصر is "مقفول" by default. Then: ملف التعاقد للي بيفتح بنفسه، طرق إرسال الكود وترتيبها (واتساب، SMS، إيميل), حد الأكواد في اليوم (5 للرقم، 20 للـ IP), عدد الشركات للشخص (1).
  - "سيناريو: الشروط لسه ما اتنشرتش": "مفتوح" and "بموافقة الأدمن" are disabled: "انشر شروط السوق ده الأول." with a link to PA-21.
  - Lower part, "سيناريو: بموافقة الأدمن": the list "مستنية موافقتك": الشركة، صاحبها، النوع، خلّصت التجهيز. Sample: ورد الشام · نهى فؤاد · أزياء وموضة · النهارده 11:05 ص. "راجع" opens the store preview and the answers of the 8 steps, with "وافق" and "ارفض". A refusal needs a reason, and the merchant reads it.
  - PA-02, "سيناريو: شركة مستنية موافقة": the state stays "لسه بيجهّز", with the chip "مستنية موافقتك". The company page has "عدد الشركات المسموح لصاحبها" with a reason to change it.
R16-09  File 7, new page PA-20 "مستندات التجار", under الشركات:
  - The list: الشركة، المستند، اترفع إمتى، الحالة, with a filter for "بيتراجع". "افتح" shows the file with "اقبل" and "ارفض" (reason required), and the line "فتح الملف بيتسجّل باسمك".
  - "إيه المطلوب", for each market: the document, and when: قبل النشر · قبل أول شحن للمحفظة · بعد عدد طلبات. For the last one, "لو اتأخر": تنبيه بس (الافتراضي) · شحن المحفظة يقف. Empty by default: "مش بنطلب أي مستند دلوقتي."
  - A role without the permission sees "مش متاح ليك".
R16-10  File 7, new page PA-21 "شروط الاستخدام", under الإعدادات:
  - For each market, the list of versions: النسخة، بداية العمل بيها، بنسأل التجار الحاليين من يوم، مين نشرها، السبب. An old version opens for reading only.
  - "نسخة جديدة": two editors side by side, عربي and English, the two dates, the reason, and a preview of R16-04. Both languages are required.
  - Empty: "لسه مفيش شروط لمصر. التسجيل هيفضل مقفول لحد ما تتنشر." Put "[نص الشروط]" where the text goes.
R16-11  File 7, new page PA-22 "الكلمات الممنوعة", under الإعدادات, with two tabs:
  - "في رابط المتجر": a list of words. In file 4, step 6, such a word says "الاسم ده مش متاح. اختار اسم تاني."
  - "بضاعة ممنوعة", for each market: the word and its kind. Text: "المنتج بيتحفظ عادي وبيدخل قايمة المراجعة. مفيش حاجة بتقف لوحدها."
  - Add, delete and "استورد قايمة", each with a reason. Put 3 neutral sample words, and no real brand names.
  - File 7, "مراقبة التلاعب", one frame: a case of the kind "بضاعة ممنوعة", with the product and the word.

B · SENDING BY HAND («الشحن بإيدك», closed by default)
When it is closed, nothing of this part shows on any normal frame. So every frame here is titled "سيناريو: الشحن بإيدك مفتوح · …".

R16-12  Send one order (FR-020). File 3, order page, a confirmed order, new number #10476: فستان كتان ميدي 749 + 50 شحن = 799 ج.م, fee 15 ج.م:
  - Under the carriers, one more choice: "ابعتها بإيدك". The sheet: شركة الشحن (a list, with "شركة تانية · اكتب الاسم"), رقم البوليصة (اختياري), لينك التتبع (اختياري), and "هيتحصّل 799 ج.م". Button "اتشحن".
  - A link from another site: "اللينك لازم يكون من موقع شركة الشحن اللي اخترتها." A company name that the merchant typed has no link field.
  - An order that still waits for confirmation has no way to send it, as today.
R16-13  Close it (FR-021 to FR-023). File 3, order page after "اتشحن":
  - Buttons: "اتسلّم" · "اتسلّم جزئيًا" · "ماتسلّمش" · "رجع". Each line of the history has the name of the person: "اتشحن · مصطفى عادل · النهارده 12:30 م".
  - Partly, #10455: 2 تيشيرت قطن بيزك, 498 + 50 = 548 ج.م. The shopper kept 1. The page asks for the quantity of each line. The total to collect becomes 299 ج.م. "رسوم الطلب 5 ج.م زي ما هي".
  - "ماتسلّمش", #10457: a reason is required (العميل ما ردش · أجّل الميعاد · العنوان غلط). The state is "التسليم فشل", with "هنحاول تاني" and "رجع".
  - "رجع", #10454, 799 ج.م: for each piece "سليمة · ترجع للمخزون" or "فيه عيب · مش هترجع", then تكلفة الرجوع, and "رسوم الطلب 15 ج.م مش بترجع".
  - "صلّح الخطوة", for a person with the permission: the right step and a reason. The wrong line stays in the history with "اتصلّحت". An order that was sent never goes back to مؤكد.
R16-14  Many orders together (FR-024). File 3, orders list:
  - 10 selected, "ابعتهم بإيدك": one company for all, and a waybill number for each one (اختياري). The result: "8 اتبعتوا، 2 لأ". The two are #10465 and #10468, each with "العنوان ناقص رقم الشارع" and "عدّل العنوان".
  - "اطبع ورق الطلبات": one slip for each order: the store, the order number, the name, phone and address, the pieces, and the amount to collect. Draw one slip, A6, black on white. It opens for confirmed orders only.
R16-15  What the shopper sees (FR-022). File 5, order tracking, #10476: "اتشحن مع" and the company name, the waybill number, "تتبّع الشحنة" if there is a link, then اتسلّم, اتسلّم جزئيًا (with the pieces and the new total), التسليم فشل, and رجع. The same page and the same words as a connected carrier. A step that nobody recorded is not shown.
R16-16  Its settings. File 6:
  - "Shipping settings": a card "الشحن بإيدك" with the names of the companies. The merchant adds a name. The tracking site has the note "بيضيفه مدير المنصة".
  - "WhatsApp messages": three switches, all on: اتشحن · اتسلّم · رجع. The confirmation message has no switch.

C · PROBLEMS

R16-17  File 7, new page PA-23 "البلاغات", under التشغيل (FR-030, FR-031):
  - The list: الشركة، الطلب، السبب، اتبعت، الرد قبل، مع مين، الحالة. Tabs: مفتوحة · مستنية موافقة تانية · خلصت.
  - Samples: لمسة #10450 · رسالة التأكيد اتبعتت مرتين · النهارده 11:20 ص · الأحد 20 ديسمبر · عمر حمدي · مستنية موافقة تانية. موبايلاتي #4398 · طلب وهمي · 13 ديسمبر · 15 ديسمبر · "متأخر يوم" in red with an icon. لمسة #10431 · اترجعت كتسوية +15. لمسة #10449 · اترفض.
  - The page of one report, #10450: the report on one side, and on the other the messages with their times, and the two fee lines. The customer data stays hidden, with the button of "Order lookup". Two ends only: "ارفض" with a reason that the merchant reads, or "اطلب تسوية", which opens the adjustment form with the order and the amount already filled.
R16-18  The merchant sees the adjustment too early. File 3, "Order detail: delivered, returned, partial", frame 3 (#10450): "بلّغتي النهارده 11:20 ص، والتسوية +15 ج.م مستنية موافقة" becomes "البلاغ تحت المراجعة · اتبعت النهارده 11:20 ص · الرد قبل الأحد 20 ديسمبر". The merchant reads about an adjustment only after it is approved. File 3, "Report a problem", frame 2: add the same date next to "بنرد خلال يومين شغل". When a report is open, "بلّغ عن مشكلة" is not on that order.
R16-19  Held orders and blocked numbers. File 3:
  - The order of a blocked number (#10492) and the order "محتاج مراجعة" of R14-01 get one line: "لو محدش عمل حاجة، الطلب هيتلغي لوحده" with the day and the time, 3 days after the order. For #10492: 19 ديسمبر 1:05 م. "من غير رسالة ومن غير رسوم."
  - SL-03 b, "سيناريو: طلب يدوي لرقم محظور": a warning before saving, with no name: "الرقم ده انت حاظره يوم 15 ديسمبر · رفض الشحنة على الباب." Buttons "احفظ الطلب برضه" and "رجوع". Saving is allowed, with the normal fee.

D · CUSTOMER DATA AND THE WHATSAPP NUMBER (these add to round 13)

R16-20  The shopper proves the number (FR-047). Only when WhatsApp does not send us the phone, and the shopper does not answer one of our messages. File 5:
  - WhatsApp: after "امسح بياناتي": "علشان نتأكد إن الطلب منك، افتح الصفحة دي:" with a link.
  - A page of the platform, with no store name: رقم الطلب, رقم الموبايل, "كمّل". The answer is always the same, right or wrong: "لو البيانات صح، هتوصلك رسالة على واتساب على الرقم ده. دوس على الزرار اللي فيها."
  - The message to that phone: "وصلنا طلب بمسح بياناتك. لو انت اللي طلبت، دوس على الزرار." with one button "امسح بياناتي". Then the reply of R13-10.
  - "اللينك ده خلص. ابعت «امسح بياناتي» تاني."
R16-21  PA-17 "طلبات مسح البيانات" (FR-045). File 7:
  - "التنفيذ": بإيدك (الافتراضي) · لوحده.
  - A tap on a request opens its steps, one for each company, with no phone and no name. Sample: 4 شركات · 3 اتمسحت · 1 مستنية طلب لسه في الطريق. "التلاتة خلصوا، والرابعة هتتمسح لوحدها لما الطلب يخلص."
  - File 3, an old order after deletion. The text of R13-10 changes to: "بيانات العميل اتمسحت بطلبه". The same words are in the orders list and in an export.
  - File 6, notifications, to the merchant, with the order number only: "عميل طلب مسح بياناته · طلب #10395. امسحه كمان من الملفات اللي نزّلتها قبل كده."
R16-22  The two numbers (FR-046, ST-240). File 7, IN-10 and the frames of R13-07:
  - Each number card says: "بيبعت دلوقتي" or "جاهز" or "واقف", and why it stopped: Meta وقّفته · 20 رسالة فشلوا ورا بعض بسببنا · وصل حد اليوم · وقّفه أدمن, with the name and the reason.
  - Next to the count of waiting messages: "أقدم رسالة مستنية من 20 دقيقة".
  - "سيناريو: الرقم وصل حد اليوم": when the limit opens again, the main number is "جاهز", and it does not send until someone presses "ارجع للرقم الأساسي".
  - The standby number has the line "في حساب Meta منفصل". If it is not ready, "حوّل دلوقتي" is disabled with the reason.

E · CARD PAYMENTS

R16-23  A payment that arrives after the order ended (FR-071). File 3, order page, one frame for each:
  - The pieces are there, #10487, 949 + 50 = 999 ج.م: ended 12:20 م, paid 12:27 م. The order is مؤكد, with "الدفع وصل متأخر · الطلب رجع واتأكد" and the fee 15 ج.م, taken once.
  - A piece is missing, #10483, كوتشي أبيض كلاسيك 649 + 50 = 699 ج.م: ended 10:50 ص, paid 11:05 ص. The order stays ملغي, with the label "اتدفع بعد ما الطلب اتلغى", "من غير رسوم", and a clear next step: "رجّع 699 ج.م للعميل من حسابك على Paymob. المنصة مش بتستلم الفلوس."
  - The same frame, with another reason: "كود الخصم خلص قبل ما الدفع يوصل."
  - The order was changed to cash and confirmed before the payment: "مدفوع بالكارت · المندوب هيحصّل 0 ج.م", and no second fee.
  - In all of them, لمسة sees the customer data only if the order is confirmed.
R16-24  The same, as the shopper sees it. File 5, order tracking, #10483: "الدفع وصل بعد ما الطلب اتلغى. المتجر هيرجّعلك 699 ج.م على الكارت." with "كلّم المتجر". After the money goes back, the frame "الفلوس رجعت لكارتك" is used as it is.
R16-25  Disputes, returned money and test orders (FR-072, FR-073). File 3:
  - Order page, menu "…": "سجّل اعتراض من البنك": المبلغ, التاريخ, ملف (اختياري). Then the label "اعتراض من البنك", "رسوم الطلب 15 ج.م مش بترجع", and "معاك إثبات؟ بلّغ عن مشكلة". Sample #10439, اتسلّم 13 ديسمبر, 999 ج.م.
  - Orders list, the filter "ترجيع الفلوس" has 5 choices: الكل · فلوس رجعت للعميل · جزء من الفلوس رجع للعميل · اتدفع بعد ما الطلب اتلغى · اعتراض من البنك.
  - "سيناريو: وضع التجربة", #10490: the label "طلب تجريبي" in the list and on the page, "من غير رسوم", and "مش محسوب في التقارير".

F · MORE FOR THE SCREENS OF ROUND 13

R16-26  Exchange and return (FR-080 to FR-083). Files 3 and 5:
  - Two more states after "وافقت", for the merchant and for the shopper: "القطعة في الطريق", then "وصلت". Then "خلص". The 4 tabs of R13-12 stay.
  - Each new request shows how much of the 14 days is left. Sample: #10447, اتسلّم 11 ديسمبر, "فاضل 9 أيام". A request with no answer for 2 days gets the chip "مستني ردك من يومين", and the merchant gets a notification.
  - "وصلت": for each piece "سليمة · ترجع للمخزون" or "فيه عيب · مش هترجع".
  - "سيناريو: المقاس البديل مش موجود", on "وافق": "المقاس L مش متاح دلوقتي." Two buttons: "اختار قطعة تانية" and "حوّلها لترجيع". The accepted new piece says "محجوزة للعميل".
  - The new piece: "من غير رسوم طلب جديدة".
  - File 6, "الاسترجاع والرفض": the list "أسباب الاستبدال والترجيع" (add, edit, order), with "العميل غيّر رأيه" in it, and "فكّرني بعد" يومين.
R16-27  Who can give a gift (FR-092). File 7. R13-02 used the approval of an adjustment for every gift. The rule is now a limit for each person in a day (100 ج.م):
  - The form has "لمين": شركة واحدة · مجموعة شركات. PA-02, the bar of selected companies: a new button "ادي رصيد هدية".
  - Under the limit: لمسة, 50 ج.م. "اديت النهارده 0 من 100 ج.م". Button "ادي الهدية". It is added at once.
  - Over the limit: 3 companies × 50 = 150 ج.م. "ده أكتر من حدك في اليوم (100 ج.م)، فهيحتاج موافقة تانية." Button "ابعت للموافقة". It shows in "Adjustment approvals" as "رصيد هدية · 3 شركات · 150 ج.م", and the person who asked cannot approve it.

G · A DRAWING THAT BREAKS A RULE

R16-28  File 7, "Abuse cases", frame 2: "احظر الرقم على المنصة" is an open button. Remove it from the normal frame. The feature is closed (ST-223) until a legal answer comes. Draw no frame for it.
R16-29  File 6, "CSV import", frame 1: "لحد 2,000 منتج" becomes "لحد 50,000 صف" (ST-172). In file 7, PA-07, the row of ST-172 has the same number.

SETTINGS

R16-30  Every setting ST-198 to ST-244 has its row in file 7, PA-07, in its group, with the name, default, levels and "مين يغيّره" from settings-catalog.md. ST-205, ST-210, ST-213 and ST-214 have "افتح الصفحة", to PA-19, PA-21, PA-20 and PA-22. The total "197 إعداد" becomes "244 إعداد في 12 مجموعة". PA-07 and PA-12 show the same counts:
  الخدمات والمميزات 10 · بيانات العملاء 10 · تأكيد الطلبات 33 · الرسوم والمحفظة 22 · المتجر 37 · التوصيل والدفع عند الباب 33 · المبيعات والمناديب 12 · المخزون والمشتريات 13 · الحسابات والفواتير 21 · الفريق والموافقات 11 · الرسايل والتقارير والربط 25 · السوق والنشاط والكلام 17.

NOT IN THIS ROUND
- Bookings (011) and marketing (012). Do not draw them, and do not mention them on any screen.
- The text of the terms and the real list of forbidden goods. They wait for the lawyer.
- Anything that rounds 13 and 14 already drew: the shopper's form for an exchange, the wallet lines of a gift, the top-up that the bank took back, and the limits of 3 orders in an hour and 30 messages.

BEFORE YOU EXPORT
- Search file 7 for "احظر الرقم على المنصة" and "197 إعداد", file 6 for "2,000 منتج", and file 3 for "العميل طلب مسح بياناته" and "التسوية +15 ج.م مستنية موافقة". None of them is left.
- Search every normal frame for "الشحن بإيدك", "ابعتها بإيدك", "ابعتهم بإيدك" and "مستندات الشركة". They are only in the frames titled "سيناريو", in the page of R16-07, and in the rows of PA-07.
- Open every changed board in a browser and measure its real height. Nothing is cut at the bottom.
- Every frame has its own radio names, so the selected choice shows.
- لمسة still hides customer data before confirmation, in the new frames too.
- 1,391 companies · 15,080 with couriers · 1,240 and 2,310 in the wallets: unchanged outside the scenario frames.
- The rules of round 15 hold in the new screens: one filled button on a screen, the dark layer covers the whole page, and no amount or document number is split on two lines.
- No raw dropdowns, no task codes on screens, no text under 13px, phone buttons 44 px or more. Light theme only.
- Update the count of screens and these rules in "E-commerce platform design spec" (.docx and .pdf).
- Push to a NEW branch with "Round 16 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R16-XX".
```
