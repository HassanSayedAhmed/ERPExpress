# Message 01b: delta to the master change request (send right after the master message)

> **Already sent. Kept as a record.** Later messages changed two of its rules: the debt floor is an admin setting that can also cover manual orders (DL-16 in [08-retest-fixes.md](08-retest-fixes.md)), and hiding customer data is a mode the admin sets for each company ([12-everything-configured.md](12-everything-configured.md)). Decisions 5, 7 and 9 and DL-04 below show the older wording.

Send this only after Claude Duet has replied to the master message ([duet-master-message.md](../001-design-baseline/duet-master-message.md)) with its full reply table. Copy only the text inside the box. If Duet stops part-way, send «كمّل من ID ...» with the next ID.

```text
ROUND 6 · MESSAGE 01b (2nd of 8): DELTA TO THE MASTER CHANGE REQUEST (new founder decisions, 21 ديسمبر 2026)

PREAMBLE
- This message changes a few rules of the master change request you just finished. Where they disagree, THIS message wins. Everything else in the master message stays exactly as it is.
- Work only in the 7 existing files and the spec. Do not start any new file: new files (8 to 14) come in the next messages.
- Keep the visual direction, tokens, sample data (SD-01 … SD-15) and what-if rule (B-22 e): every alternative outcome is a frame captioned "سيناريو: …" and never changes the global numbers (balance 1,240, "4 طلبات ≈ 50 ج.م", 1 reveal today).
- Arabic strings in quotes are final copy. Work through every ID. If your output gets long, stop at a clean ID and write "continue from ID X".

WHAT CHANGED (the 9 decisions behind this message)
1. Manual orders pay the SAME fee tiers as the storefront (5 / 15 / 30 on products after discount, without shipping) and are charged the moment the merchant saves the order.
2. A storefront order cancelled before confirmation and re-entered by hand within 7 days with the same phone number is flagged automatically.
3. Protection from fake orders is automatic limits only. The merchant pays nothing extra.
4. The merchant pays the Paymob payment fee on a wallet top-up. Minimum top-up: 200 ج.م.
5. Card-only debt floor: warning at −250 ج.م, card payment switched off in the store at −500 ج.م until a top-up.
6. A reveal is allowed only if the balance after the fee stays at −50 ج.م or above.
7. Blocking a number is possible only from a confirmed or revealed order. Later orders from that number are matched by the system without showing any digit.
8. Fee moments per sales channel (storefront, manual, sales agent, B2B portal, marketplace import). The words "اشتراك" / "منتهي الاشتراك" are retired: paid services are charged monthly from the same wallet, and a service that cannot be paid becomes "موقوف لعدم الرصيد" (read-only).
9. Customer-data hiding (B-06) applies to storefront shoppers and to ANY order waiting for WhatsApp confirmation. Wholesale customers and customers of sales agents are known parties: their data follows the user's role permissions.

TASKS
DL-01 Fee explainer (file 3 "Wallet · Arabic phone" and "Wallet · desktop, ledger and alert", plus the «?» next to "رسوم الطلب"): add a popover "الرسوم بتتخصم إمتى؟" with this table:
  | القناة | بتتخصم إمتى |
  | المتجر | لما العميل يأكد على واتساب، أو تكشف البيانات، أو يدفع بالكارت |
  | طلب يدوي | أول ما تسجّل الطلب · نفس الشرايح 5 / 15 / 30 |
  | مندوب مبيعات وبوابة الجملة | لما الطلب يتأكد بعد كل الموافقات · ليها جدول رسوم خاص |
  | ماركت بليس | لما تقبل الطلب المستورد |
  Footer line: "لو تأكيد واتساب اشتغل على أي طلب، بيمشي بقواعد المتجر." Show the channel column in the ledger ONLY when the account has more than one channel (لمسة has one, so its ledger does not change).
DL-02 Manual order re-entry flag (file 3 "Possible duplicate and edit order", new frame captioned "سيناريو: طلب يدوي بعد إلغاء"): manual order #10491 · تيشيرت قطن بيزك ×2 · سموحة، الإسكندرية · 498 + 60 = 558 · اتسجل يدوي النهارده 1:05 م بواسطة مصطفى عادل · "رسوم الطلب 5 ج.م · اتخصمت أول ما اتسجل (شريحة أقل من 500 · على 498)". Badge "ممكن يكون نفس طلب #10481 اللي اتلغى" with the line "نفس الرقم ونفس المنتجات خلال 7 أيام · الإدارة بتشوف العلامة دي". No phone digit in the comparison. In the orders list add the channel chip "يدوي" on that row (what-if frame only).
DL-03 Top-up fee (file 3 "Top up", "Wallet top-up through Paymob", "Top up · paid", English top-up): add a breakdown under the amount: "هيدخل محفظتك 1,000 ج.م · رسوم الدفع (Paymob) 20 ج.م · هتدفع 1,020 ج.م" for محفظة موبايل; كارت: "رسوم الدفع 25 ج.م · هتدفع 1,025 ج.م"; كود فوري: "رسوم الدفع 25 ج.م · هتدفع 1,025 ج.م" (sample values set by the admin). Minimum amount error: "أقل مبلغ تشحن بيه 200 ج.م". The paid receipt of TP-2026-118163 says "دفعت 1,020 ج.م · دخل محفظتك 1,000 ج.م". The wallet ledger row stays "+1,000" (the fee never comes out of the wallet).
DL-04 Card-only floor (file 3 "Wallet · balance card states"): add two what-if states after "التأكيد متوقف":
  a) "سيناريو: الرصيد −250": warning card "رصيدك −250 ج.م · لو وصل −500 ج.م، الدفع بالكارت هيتقفل في متجرك لحد ما تشحن" + "اشحن المحفظة".
  b) "سيناريو: الرصيد −500": danger card "الدفع بالكارت متوقف في متجرك · الرصيد وصل −500 ج.م" + line "العملاء يقدروا يطلبوا دفع عند الاستلام، ورسايل التأكيد واقفة لحد ما تشحن" + "اشحن المحفظة".
  This is NOT a new store status: the status stays "التأكيد متوقف". Add one footnote row under the B-10 table in file 1 and the spec: "تحت −500 ج.م: الدفع بالكارت بيتقفل في المتجر لحد ما التاجر يشحن (تنبيه عند −250)".
DL-05 Card-only floor on the storefront (file 2 checkout, what-if frame "سيناريو: متجر رصيده −500"): the card option is simply not offered; the payment block shows only "الدفع عند الاستلام". No message to the shopper about the merchant's balance.
DL-06 Reveal floor (file 3 "Cancel and reveal dialogs", new what-if frame "سيناريو: الرصيد −40"): reveal dialog for #10477 shows "رصيدك −40 ج.م · بعد الكشف هيبقى −55 ج.م · أقل من الحد (−50 ج.م)"; the button "اكشف البيانات" is disabled; primary button "اشحن المحفظة"; line "الكشف محتاج رصيدك يفضل −50 ج.م أو أكتر بعد الرسوم". Add the rule to the spec and to the reveal ConfirmDialog preview in file 1.
DL-07 Blocking (file 3 order detail of a confirmed order, file 6 "Customers", "Customers states", "Store settings"):
  - "احظر الرقم ده" exists ONLY in the "…" menu of a confirmed or revealed order and on a confirmed customer. Never on an unconfirmed order.
  - Block dialog: "الطلبات الجاية من الرقم ده مش هيتبعتلها رسالة تأكيد ومش هتتحسب عليها رسوم · تقدر تلغي الحظر في أي وقت" + reason list (رفض الشحنة على الباب · طلبات وهمية · غير كده).
  - "الأرقام المحظورة" list shows name + source order + who blocked + when + reason, e.g. "منى السيد · من طلب #10449 · حظرها مصطفى عادل 15 ديسمبر 5:10 م · رفض الشحنة على الباب" + "إلغاء الحظر".
  - New what-if order row "سيناريو: رقم محظور": #10492 · فستان كتان ميدي ×1 · أسيوط · 749 + 75 = 824 · badge "رقم انت حاظره" · line "طلب من رقم انت حاظره · مش هيتبعتله تأكيد ومفيش رسوم" · actions "إلغاء الطلب" / "إلغاء الحظر وابعت التأكيد". No name, no digit.
DL-08 Fake-order protection, shopper side (file 2 checkout errors, AR + EN): when the same number already has 3 orders waiting for confirmation in this store today: "الرقم ده عنده 3 طلبات لسه مستنية تأكيد النهارده · لازم يتأكدوا من واتساب الأول" / "This number already has 3 orders waiting for confirmation today. Please confirm them on WhatsApp first." (neutral voice; لمسة is محايد).
DL-09 Fake-order protection, admin side (file 7 "Dashboard", "Abuse monitoring", "Fee settings"):
  - Dashboard KPI tile "تكلفة واتساب لكل طلب مؤكد" with today's value and an alert list "متاجر التكلفة فيها أعلى من 25% من متوسط رسومها".
  - Abuse signals add "طلبات كتير من غير تأكيد" and "طلبات بتتحوّل لقناة أرخص" (orders moved to a cheaper channel), each with a case row.
  - A settings card "حدود الحماية" (sample values): "3 طلبات مستنية تأكيد لكل رقم في المتجر في اليوم" · "10 طلبات لكل جهاز أو IP في الساعة" · "ميزانية رسايل التأكيد اليومية لكل متجر: 3 أضعاف متوسط طلباته (أقل حاجة 50)" with the line "لما المتجر يعدّي الميزانية، الرسايل الزيادة بتستنى مراجعة الإدارة"; required reason on save.
  - Merchant banner (file 3 "Orders · Arabic phone", what-if "سيناريو: طلبات كتير مرة واحدة"): "جت طلبات كتير مرة واحدة · بنراجعها عشان نحميك من الطلبات الوهمية · الطلبات وصلتك والرسايل هتتبعت بعد المراجعة".
DL-10 Payment fee settings (file 7 "Fee settings"): card "رسوم شحن المحفظة" per method (كارت · محفظة موبايل · كود فوري), "مين بيدفعها: التاجر", minimum top-up 200 ج.م, effective date, required reason, history row.
DL-11 Card floor in admin (file 7 "Merchants"): chip "الكارت متوقف (−500)" filterable; merchant detail shows the same line. Not a status tab.
DL-12 Words: never "اشتراك", "منتهي الاشتراك", "باقتك انتهت" anywhere. Never "رسوم المنصة" (use "رسوم الطلب"). In file 7 the client accounts are "الشركات" when they mean the company account and "المتاجر" when they mean storefronts; never "العملاء" for merchants. Spelling "لسه بيجهّز" everywhere.
DL-13 Customer-data rule text (file 1 "MaskedCustomer preview", the spec): add "القاعدة دي على عملاء المتجر وأي طلب مستني تأكيد واتساب. عملاء الجملة وعملاء مناديب المبيعات بيظهروا حسب صلاحيات كل مستخدم." EN: "This rule covers storefront shoppers and any order waiting for WhatsApp confirmation. Wholesale and sales-agent customers follow each user's permissions."
DL-14 Navigation note: do NOT polish the merchant sidebar, phone bottom bar or Settings page structure beyond the master message's text fixes. The next message (02) replaces them with the new app shell.
DL-15 The spec: add a section "قرارات 21 ديسمبر 2026" listing decisions 1–9 above with the exact strings, the DL frames created, and the updated B-10 footnote.

ACCEPTANCE CHECKS
Q-01 The fee explainer table exists in wallet phone + desktop and names 5 channels.
Q-02 #10491 shows fee 5 "اتخصمت أول ما اتسجل" and the re-entry badge, with no phone digit.
Q-03 Every top-up frame shows "رسوم الدفع" and "هتدفع"; the ledger row stays +1,000; the minimum 200 error exists.
Q-04 The −250 and −500 states exist and no new status tab or badge was added for them.
Q-05 The storefront −500 frame has no card option and no mention of the merchant's balance.
Q-06 The −40 reveal frame disables "اكشف البيانات" and shows −55.
Q-07 "احظر الرقم ده" appears on no unconfirmed order; #10492 shows no name and no digit.
Q-08 The 3-orders limit message exists in AR + EN on the storefront.
Q-09 Admin shows the WhatsApp-cost tile, the 2 new abuse signals and the "حدود الحماية" card with a required reason.
Q-10 Zero occurrences of "اشتراك" and "رسوم المنصة" in all files and the spec.
Q-11 Every DL what-if frame carries "سيناريو:"; balance 1,240 and "≈ 50" unchanged elsewhere.

REQUIRED REPLY FORMAT
1. A table: ID (DL-01 … DL-15) | Done / Partly / Not done | file and exact frame captions changed or created.
2. Q-01 … Q-11 with Pass / Fail.
3. Screen count per file after this message.
4. Every Partly / Not done item with its reason, and every choice you made where something was unclear (one line each).
5. If you could not finish, end with "continue from ID X".
```
