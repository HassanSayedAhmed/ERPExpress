# Round 13 · the owner's decisions of 27 and 28 December · message for Claude Duet

One box, 24 items (R13-01 to R13-24). **Written on 28 December 2026. Not sent yet.**

Where each item comes from: the decisions in the specs, settings ST-179 to ST-197 and ST-044 in the [catalogue](../010-configuration-engine/settings-catalog.md).

**قبل ما تبعتها:**

- ابعت [رسالة 14](14-completeness-fixes.md) الأول، واستنى شغلها يتراجع ويتدمج في `main`. الرسالتين بيغيّروا في نفس الملفات.
- الرسالة دي نفسها والـ specs بتاعتها لازم يكونوا على `main`.
- انسخ اللي جوه الصندوق بس.

الحجوزات (011) والتسويق (012) مش في الرسالة دي. هيترسموا بعد خطتهم.

```text
ROUND 13 · THE OWNER'S DECISIONS OF 27 AND 28 DECEMBER
Start from main. It must already have round 12. If R12-01 to R12-16 are not there, stop and say so. Do not start from your own older copy, and do not repeat IDs you already delivered.
Read on GitHub, main:
- .specify/memory/constitution.md (version 2.1.0): Principles I, II and III
- specs/001-design-baseline/spec.md: FR-012, FR-069, FR-079 to FR-086
- specs/003-integrations-hub/spec.md: FR-018
- specs/004-reporting-analytics/spec.md: FR-016 to FR-019, FR-041, FR-044
- specs/005-accounting/spec.md: FR-024
- specs/007-purchasing-inventory-vendors/spec.md: FR-002
- specs/008-sales-channels-agents/spec.md: FR-042
- specs/010-configuration-engine/settings-catalog.md: ST-044 and ST-179 to ST-197
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Keep every existing sample number unless an item below changes it. New cases are extra frames titled "سيناريو: …". For a new order, shipment or top-up, use a number that is not used in any file.
For each merchant or shopper item, draw phone and desktop. For each platform admin item, draw desktop.

A · WALLET AND FEES

R13-01  Debt limit for every channel (ST-044). File 7, in two places: the company page, card "حد المديونية", and the market settings, "حد المديونية":
  - "بيقفل إيه" is one choice of three today. It becomes a multi-select with five items: الدفع بالكارت · الطلبات اليدوية · مناديب المبيعات · الجملة · الماركت بليس. All five are selected by default, and "الافتراضي" is next to "كل القنوات".
  - "(مصر: تنبيه −250 · يقفل −500 · الكارت واليدوي)" becomes "(مصر: تنبيه −250 · يقفل −500 · كل القنوات)".
  - File 3, wallet card states at −250 and −500: the text "الدفع بالكارت والطلبات اليدوية" stays for لمسة, because it sells only from its store and by manual orders. Add one frame for فولت, which has every channel: "كل القنوات هتقف لحد ما تشحن المحفظة، ما عدا الدفع عند الاستلام في المتجر".
  - File 1, the store states table: "تحت −500 ج.م: الدفع بالكارت والطلبات اليدوية بيتقفلوا في المتجر" becomes "تحت −500 ج.م: كل القنوات اللي الإدارة مختاراها بتقف، ما عدا الدفع عند الاستلام". The rest of the text stays. File 4 (first top-up) stays as it is.
  - File 13, SL-02, scenario "سيناريو: طلب مندوب مستني شحن المحفظة": the order is saved, it does not reach مؤكد, and the approver sees "رصيد المحفظة وصل الحد · الطلب هيتأكد لما المحفظة تتشحن".
  - File 11, IN-17, scenario "سيناريو: طلبات ماركت بليس مستنية": the orders are received and held, with the same reason. None is lost.
  - The shopper never sees anything about the company's balance. At the limit the card option is simply not offered.
R13-02  Gift balance (001 FR-082). File 3, wallet, scenario "سيناريو: رصيد هدية":
  - رصيدك 1,240 ج.م stays the big number. Under it, two lines: "مدفوع 1,140 ج.م" and "رصيد هدية 100 ج.م · مش بيترجع كاش".
  - Log: "رصيد هدية من المنصة · +100". A fee of 15 then takes from the gift first: the row says "من الرصيد الهدية". After it: هدية 85 · مدفوع 1,140 · الرصيد 1,225.
  - One more row type: a fee bigger than the gift. One row of −30 with "10 من الهدية و20 من المدفوع".
  - File 7, "تسوية رصيد": a new type "رصيد هدية", with المبلغ، بينتهي يوم (اختياري)، السبب (مطلوب). It uses the same approval as an adjustment.
  - File 7, PA-07: ST-184 "يتصرف الأول" (الهدية / المدفوع) and ST-185 "مدة الرصيد الهدية" (من غير انتهاء by default).
R13-03  The bank takes a top-up back (001 FR-079). File 3, wallet, scenario "سيناريو: البنك رجّع شحن المحفظة":
  - The balance was 320. A top-up of 500 is taken back, so it is −180 ج.م. The store state is التأكيد متوقف, as for any balance under −50.
  - Log row: "البنك رجّع شحن المحفظة · −500", linked to the first top-up row. The first row stays and has "اترجّع".
  - Text: "البنك رجّع مبلغ شحنة قبل كده، فاتخصم من محفظتك. اشحن المحفظة علشان رسايل التأكيد ترجع تشتغل."
  - File 7, "المحافظ والحركات": a filter "البنك رجّعها". A company with 2 (ST-179) has the chip "محتاجة مراجعة" and the button "راجع". The admin decides. The company does not change its state by itself.
R13-04  One wallet for each currency (001 FR-083). File 3, wallet, scenario "سيناريو: شركة بتبيع بعملتين":
  - Two cards: "محفظة الجنيه 1,240 ج.م" and "محفظة الريال 640 ر.س". Each has its own اشحن المحفظة and its own log.
  - Text: "رسوم كل طلب بتتخصم من محفظة عملته. الخدمات الشهرية بتتخصم من محفظة الجنيه. الفلوس مش بتتنقل بين المحفظتين."
  - The header chip shows the wallet of the company's base currency, and a tap opens both.
  - The normal frames keep one wallet.
R13-05  An unpaid card order becomes cash (ST-180). The default stays as drawn: the shopper still confirms on WhatsApp.
  - Files 5 and 3, scenario "سيناريو: الشركة بتحسب التحويل للكاش تأكيد": after "خليها دفع عند الاستلام" the shopper sees "طلبك اتأكد، وهتدفع كاش للمندوب". The merchant's order is مؤكد, the fee is taken once, and the customer's data opens as in any confirmed order. The shopper sees nothing about fees.
  - File 7, PA-07: ST-180 with its two values: يحتاج تأكيد (الافتراضي) · يتحسب متأكد.
R13-06  A shopper disputes a card payment at the bank (001 FR-085):
  - File 7, "تسوية رصيد": a new reason "اعتراض على دفع بالكارت", with a required file as proof.
  - The help text about fees, in every place it appears, gets one line: "لو العميل اعترض على الدفع بالكارت، الرسوم مش بترجع. لو معاك إثبات، زي كارت مسروق، ابعته ونراجعه."

B · WHATSAPP AND CUSTOMER DATA

R13-07  The shared WhatsApp number stops (001 FR-080). File 7, new frames in system health and in IN-10:
  - "سيناريو: الرقم وقف 12:45 م", seen at 1:05 م: a red alert, "رقم الواتساب المشترك واقف من 20 دقيقة", the count of waiting messages, and "هيتحوّل للرقم الاحتياطي لوحده 1:15 م". Button "حوّل دلوقتي" with السبب (مطلوب).
  - "سيناريو: شغالين على الرقم الاحتياطي", seen at 1:20 م: "اتحوّل 1:15 م", the waiting messages go out in order with a progress number, and the button "ارجع للرقم الأساسي" with a reason.
  - Both numbers are cards in IN-10: الأساسي and الاحتياطي, each with its state. If there is no standby number: "مفيش رقم احتياطي · ضيف رقم".
  - PA-07: ST-181 "التحويل لرقم الواتساب الاحتياطي بعد" 30 دقيقة.
R13-08  The same stop, as the merchant sees it. File 3, orders list and order page, scenario "سيناريو: رسايل الواتساب واقفة":
  - Banner: "رسايل التأكيد واقفة دلوقتي عند كل المتاجر. طلباتك بتوصل عادي، والرسايل هتتبعت لوحدها لما الخدمة ترجع." No button to top up. It is not the merchant's fault.
  - Each waiting order: "الرسالة في الانتظار". No timer is shown, because the 6 hours start when the message is delivered.
R13-09  Confirmation by hand for a time (ST-182, off by default). Same scenario, only for a company whose data mode is جزئي or ظاهر and that can see the phone:
  - The button "أكّد الطلب" appears, with "متاح لحد بكرة 1:05 م". After that time it goes.
  - For a company in مخفي, like لمسة, nothing changes and no data opens. Draw one frame that shows this.
  - File 7: the switch next to the alert of R13-07, "افتح التأكيد اليدوي", with the hours and the reason, and the line "بيشتغل بس للشركات اللي بتشوف رقم العميل".
R13-10  A shopper asks to delete their data (001 FR-081):
  - File 5, WhatsApp: the shopper sends "امسح بياناتي". The reply: "وصلنا طلبك. هنمسح اسمك ورقمك وعنوانك خلال 30 يوم. الفواتير بتفضل من غير بياناتك." The reply names no store.
  - File 7, new screen PA-17 "طلبات مسح البيانات", under التشغيل: رقم الطلب، وصل يوم، آخر ميعاد، الحالة. The 30 days come from ST-183. Samples: وصل 16 ديسمبر · آخر ميعاد 15 يناير 2027 · جديد. وصل 20 نوفمبر · آخر ميعاد 20 ديسمبر · "فاضل 4 أيام" in amber. A third is "مستني طلب لسه في الطريق". A fourth is "اتمسحت 9 ديسمبر".
  - The screen shows no digits of the phone and no name. States: فاضية، بتحمّل، خطأ، مش متاح ليك.
  - "امسح دلوقتي" opens a dialog: "الاسم والرقم والعنوان هيتمسحوا من كل المتاجر. الخطوة دي مش بترجع." with السبب (اختياري).
  - File 3, an old order after deletion: the customer card says "العميل طلب مسح بياناته". Items, amounts and the invoice stay.

C · EXCHANGES AND RETURNS (001 FR-084, 009 FR-022)

R13-11  The shopper asks. File 5, order tracking after اتسلّم, button "اطلب استبدال أو ترجيع":
  - The sheet: choose the items, استبدال or ترجيع, the reason, the size or color wanted for an exchange, a photo (اختياري). For a return: how to get the money back, تحويل بنكي or محفظة موبايل.
  - Before sending, show who pays the shipping. For لمسة: "شحن الاستبدال على المتجر" and "شحن الترجيع عليك". It comes from ST-189, one choice for each type.
  - States: اتبعت، المتجر وافق "المندوب هييجي ياخد القطعة"، المتجر رفض مع السبب، عدّى 14 يوم "مدة الاستبدال والترجيع خلصت", and "سيناريو: المتجر قافل الطلب من الصفحة" where the button is "كلّم المتجر على واتساب".
  - The page "الشحن والاسترجاع", in Arabic and English: the way to ask becomes this button. "الفلوس بترجع كاش مع المندوب أو على محفظة موبايل" becomes "الفلوس بترجع بتحويل بنكي أو على محفظة موبايل".
R13-12  The merchant answers. File 3, new list "طلبات الاستبدال والترجيع" inside الطلبات, with جديد · وافقت · مرفوض · خلص:
  - The page: the items, the reason, the photo, and the order it came from. Buttons "وافق" and "ارفض". A refusal needs a reason, and the shopper sees it.
  - After "وافق": "اعمل الشحنة" opens file 9, OP-04, with "نوع الطلب" already chosen: استبدال or استرجاع. The names in OP-04 stay as they are.
  - A return, sample: the item 749, شحن الترجيع 35 على العميل, so the shopper gets 714 ج.م. "رجّعت الفلوس" records the way and the date. The text says "الفلوس بترجع منك للعميل مباشرة. المنصة مش بتستلمها."
  - A card payment goes back through the merchant's own gateway: show the button "رجّع على الكارت" for that case.
  - "رسوم الطلب 15 ج.م · مش بترجع".
  - "سجّل طلب بإيدك": the merchant records a request that came by phone or WhatsApp. The result is the same record.
R13-13  Its settings. File 6, "الاسترجاع والرفض": ST-186 طلب الاستبدال والترجيع من صفحة الأوردر (switch, on) · ST-187 المدة 14 يوم بعد التسليم · ST-188 طرق ترجيع الفلوس (list) · ST-189 مين يدفع الشحن, one row for الاستبدال and one for الترجيع. If the admin locks one of them, use LockedSetting.

D · PROTECTION FROM MISUSE (001 FR-086)

R13-14  File 7, "مراقبة التلاعب": four new signal types, each drawn once as a case page with its evidence, titled "سيناريو: …". Do not change the counts of the normal frame.
  - "كذا حساب لنفس الشخص" (ST-192): same owner phone, card, device or domain as a company قيد المراجعة or one that took a gift balance.
  - "كشف وبعده إلغاء" (ST-193): 34% من الطلبات المكشوفة اتلغت في 30 يوم · الحد 30%.
  - "بوليصة شحن من غير طلب" (ST-196): the waybill number and the carrier, "مفيش طلب عندنا للشحنة دي".
  - "البنك رجّع شحن المحفظة مرتين" (ST-179), the same case as R13-03.
  - No alert stops a company by itself, and none shows customer data. The buttons stay as today.
R13-15  Export (ST-194). Every "صدّر" dialog in files 3, 6, 7, 9, 10, 12 and 13 uses one shared component from file 1:
  - "الملف هيبقى عليه اسمك والوقت."
  - Over the limit: "أقصى تصدير 50,000 صف. قلّل المدة أو الفلاتر." The button is disabled.
  - The owner's daily summary, as a notification: who exported what, and how many rows.
R13-16  Phone numbers and links in product and page text (ST-195). File 6, product editor and page editor: the wrong words are marked in the field, with "مينفعش تكتب رقم تليفون أو لينك في كلام المنتج. شيل المكتوب ده وبعدين احفظ." The save does not happen. The store's customer service number in the settings is not affected.

E · STOCK, ACCOUNTS AND SMS

R13-17  Goods with a courier (007 FR-002). File 13, PI-02 and PI-03. The row "مع المناديب" is already there with 2, and it stays:
  - A tap on the row opens who has them: the courier's name, the shipment, the quantity. The two rows add up to 2.
  - Text: "البضاعة دي لسه بتاعتك لحد ما تتسلّم."
  - PI-03, the two paths as movements: من المخزن ← مع المندوب ← اتسلّمت, and من المخزن ← مع المندوب ← مكان المرتجعات ← المخزن.
R13-18  Advance payments (005 FR-024). File 10, FN-11 and FN-10:
  - FN-11, a receipt from a customer with no invoice yet: the type "عربون". The text: "المبلغ ده للعميل لحد ما تطلع الفاتورة."
  - FN-10, scenario "سيناريو: عربون من سنتر الهدى": a line "عربون لسه ما اتخصمش 5,000 ج.م" next to the balance 65,257, so what is left is 60,257 ج.م.
  - "اخصمه من فاتورة": one invoice or more, in full or in part. Sample: 3,000 on one invoice, and 2,000 stays. "رجّع الباقي" is the other action.
  - The same for a payment to a vendor before the bill: "دفعة مقدمة للمورد".
R13-19  SMS providers (ST-190). File 7, IN-10: the card "الإيميل والـ SMS" becomes two cards, الإيميل and "مزودين الـ SMS". The second opens new screen IN-19:
  - A list in order: "مزود أ" and "مزود ب", with the state, "بيخدم مين", and the messages of today. The order can be changed by drag and by buttons.
  - "ضيف مزود": the name, its connection form, "جرّب رسالة", then "بيخدم مين": كل الشركات · سوق · شركة · متجر واحد · شركة شحن · مناديب شركة. More than one can be chosen.
  - A small panel "مين هيبعت؟": choose a company or a store and see which provider serves it, and why: "الأقرب بيكسب".
  - If the first fails, the next one is tried. Draw one row in the log with "مزود أ فشل، اتبعتت من مزود ب".

F · REPORTS

R13-20  Freshness (004 FR-041, FR-044). Files 6 and 12: "آخر تحديث 1:15 م" on a report becomes "البيانات لحد امبارح 11:59 م". The numbers do not change. The home page, the delivery home, the wallet and the financial statements read live data, so where they show a time it stays "آخر تحديث". PA-07: ST-191 "ميعاد نسخة بيانات التقارير" كل ليلة 3:00 ص.
R13-21  The report engine (004 FR-016). File 12, RP-03 and RP-02:
  - Sort by more than one column, in a chosen order.
  - "اسأل اللي بيفتح التقرير": a value asked for when the report opens, for example الفرع or الفترة. Draw the question as the viewer sees it.
  - "أول 10 والباقي في سطر واحد".
  - "لوّن حسب قاعدة": for example red under the target. Use an icon or text with the color, never the color alone.
  - "احفظ نسخة" on any report the user can open.
  - File 7, new screen PA-18 "التقارير الجاهزة", under النظام: the admin adds, edits, orders and hides ready reports and metrics, for one service or more.
R13-22  Templates (004 FR-017). File 12, new screen RP-11 "قوالب التقارير": upload a Word file or build a PDF, connect each empty place to a column or a fixed value, and mark the table row that repeats. Before printing: "3 أماكن لسه فاضية" with their names. Sample: a monthly letter to each vendor with its balance. Invoices keep IV-05.
R13-23  A report for another program (004 FR-018). RP-02, menu "المزيد": "استخدمه في برنامج تاني". It shows the report's link and which API key can read it, with a button to IN-09. IN-09, new key: "يقرا تقارير محددة" with a list of saved reports.
R13-24  Shared sheet (004 FR-019, ST-197, off by default). It is built last, so draw two frames only, titled "(P3)": new screen RP-12, a sheet that started from a report, with two people in it and their names on their cells, and "النسخ" with the older versions. Text: "التعديل هنا مش بيغيّر بيانات الشركة."

SETTINGS
Every setting ST-179 to ST-197 has its row in file 7, PA-07, in its group, with the name, default, levels and "مين يغيّره" from settings-catalog.md. The same groups and numbers as R12-07. The total is 197.

NOT IN THIS ROUND
Bookings (011) and marketing (012). Do not draw them, and do not mention them on any screen.

BEFORE YOU EXPORT
- Search file 7 for "الكارت واليدوي", "الدفع بالكارت بس" and "الطلبات اليدوية بس". None of them is left.
- Open every changed board in a browser and measure its real height. Nothing is cut at the bottom.
- Every frame has its own radio names, so the selected choice shows.
- لمسة still hides customer data before confirmation, in the new frames too.
- 1,391 companies · 15,080 with couriers · 1,240 and 2,310 in the wallets: unchanged outside the scenario frames.
- No raw dropdowns, no task codes on screens, no text under 13px, phone buttons 44 px or more. Light theme only.
- Update the count of screens and these rules in "E-commerce platform design spec" (.docx and .pdf).
- Push to a NEW branch with "Round 13 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R13-XX".
```
