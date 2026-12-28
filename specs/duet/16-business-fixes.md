# Round 14 · fixes from the business review · message for Claude Duet

One box, 32 items (R14-01 to R14-32). **Written on 28 December 2026, not sent yet.** The report is [scenarios-retest-2026-12-28.md](../001-design-baseline/scenarios-retest-2026-12-28.md).

**قبل ما تبعتها:**

- الترتيب: [رسالة 14](14-completeness-fixes.md)، وبعدها رسالة 15 (قرارات 27 و28 ديسمبر، موجودة على `main`)، وبعدها الرسالة دي، وفي الآخر [رسالة 17](17-unslop-fixes.md) لأنها شكل بس. كل واحدة تتبعت بعد ما اللي قبلها تتراجع وتتدمج في `main`.
- 7 نقط محتاجة قرارك ومش موجودة في الصندوق. مكتوبة في [open-items](../open-items.md) من F-15 لـ F-21، ومفيش حاجة هنا بتستناها.
- انسخ اللي جوه الصندوق بس.

```text
ROUND 14 · FIXES FROM THE BUSINESS REVIEW
Start from main. It must already have rounds 12 and 13. If they are not there, stop and say so. Do not start from your own older copy, and do not repeat IDs you already delivered.
Read on GitHub, main: .specify/memory/constitution.md, specs/001-design-baseline/spec.md (FR-066), specs/010-configuration-engine/settings-catalog.md
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Keep every existing sample number unless an item below changes it. When an item changes a number, change every total calculated from it in the same frame.
New cases are drawn as extra frames titled "سيناريو: …".

A. THE DRAWING BREAKS A RULE (do these first)

R14-01  THE SHOPPER IS BLOCKED AT 3 WAITING ORDERS. File 2, "Checkout · card floor, 3 waiting orders limit", frames 2 and 3 (Arabic and English). The rule: the order over the limit is saved, and the shopper is never stopped.
  - Remove the message "الرقم ده عنده 3 طلبات لسه مستنية تأكيد النهارده…" and its English copy. The button works as usual.
  - Redraw both frames as the normal "order received" page. It does not say that the order is under review, and it does not promise a WhatsApp message now: "استلمنا طلبك. المتجر هيراجعه ويتواصل معاك." / "We got your order. The store will review it and contact you."
  - File 3, order list and order detail, phone and desktop, "سيناريو: طلب محتاج مراجعة", with a new لمسة order number that is not used anywhere: status «محتاج مراجعة», the reason "رابع طلب من نفس الرقم في ساعة", name and number hidden, no fee, no message sent. Two actions: "ابعت رسالة التأكيد" and "الغي الطلب".

R14-02  A PIXEL EVENT LEAVES BEFORE CONFIRMATION. File 6, "Ad pixels". Ad platforms receive nothing about an order that is not confirmed.
  - Delete the row "طلب · Lead · سجّل طلب كاش ولسه ما أكدش".
  - The note becomes: "بيانات العميل (مشفرة) بتتبعت مع Purchase بس، بعد التأكيد. قبل التأكيد مفيش أي حاجة عن الطلب بتطلع لمنصات الإعلانات."

R14-03  ONE COMPANY SEES ANOTHER COMPANY'S ORDERS. File 8, SH-07 "Command palette · desktop" and "shortcuts and states". The account is فولت, but the search finds لمسة's orders.
  - "#10489 · 799 ج.م" becomes "#3179 · 2,200 ج.م", still «مستني التأكيد» with the name and number hidden.
  - "حسن عبد الله · طلب #10462" becomes "حسن عبد الله · طلب #3172".
  - The hint "#10489 يفتح الطلب على طول" becomes "#3179 يفتح الطلب على طول" in every frame.

R14-04  THE NOTIFICATION MATRIX IS FILLED BY A PATTERN. File 9, OP-21, first frame. Now the shopper gets «موافقة مطلوبة» on WhatsApp and «مخزون قليل» by email.
  - العميل has only WhatsApp, SMS and email. Show "—" in his in-app and push cells.
  - العميل never receives: كشف اتعتمد, تسليم فلوس اتقفل, موافقة مطلوبة, مخزون قليل, اتسلمت من التاجر, في المخزن. Show those cells locked.
  - العميل by default, WhatsApp only: خرجت للتوصيل, اتسلمت, متسلمتش, هنحاول تاني. "طلب اتأكد" shows a lock, because it belongs to the platform.
  - المندوب by default, in-app and push: شحنة اتطلبت, كشف اتعتمد, تسليم فلوس اتقفل. فريقك, in-app: every delivery event and مخزون قليل. المدير, in-app and email: موافقة مطلوبة, تسليم فلوس اتقفل, مخزون قليل.
  - The banner says SMS is not connected, so every SMS cell is empty and disabled.

R14-05  PROTECTION LIMITS DO NOT MATCH THE CATALOG. File 7, "Protection limits, WhatsApp cost, top-up fee settings":
  - "طلبات مستنية تأكيد لكل رقم في المتجر في اليوم" becomes "… في الساعة" (3).
  - "أقل حاجة 50 رسالة" becomes "أقل حاجة 30 رسالة".

B. ADMIN (file 7)

R14-06  Price notice is 7 days (ST-036). "Fee settings": "بنبلّغ التجار قبلها بـ 14 يوم على الأقل" becomes "… بـ 7 أيام على الأقل". Top-up fee settings: the change was made on 16 December, so the three "22 ديسمبر 2026" become "23 ديسمبر 2026".
R14-07  "Fee settings" says «جدول الشرايح بقى في رسوم الطلب حسب القناة» and still draws the tier editor. Remove the editor. Keep protection, alerts, the log and the link.
R14-08  Every admin change is in the logs. "Audit log (new)": add 16 ديسمبر · 12:55 م, كريم الشاذلي, رسوم شحن المحفظة على التاجر · أقل شحن 200 ج.م. PA-14 «سجل الإعدادات»: add three rows with old and new value: 16 ديسمبر · 12:55 م the top-up fee | 15 ديسمبر · 6:02 م تنبيه الرصيد 100 ← 150 | 15 ديسمبر, تك زون, بيانات العميل قبل التأكيد, مخفي ← جزئي.
R14-09  تك زون has two balances. Use 12,900 ج.م everywhere: file 3 "Orders · customer column by data mode" shows 3,960 twice.
R14-10  "Abuse cases", frame 5. Confirmation stops BELOW −50, not at −50. The stores marked «التأكيد متوقف» show −55 ج.م. The one at −50 stays «في فترة السماح».
R14-11  "Integrations": 98.6% delivered of 30,104 is about 420 not delivered, but the card says 37. Write the period next to each number (30,104 and 98.6% are "ديسمبر", 37 is "النهارده").

C. STOREFRONT (files 2 and 5)

R14-12  "Checkout · card, no gateway, several items", frames 3 and 4: تيشيرت قطن is 249 after the discount, not 299. Products 1,368, total 1,418, also on the button.
R14-13  "Cart · coupon states", 4 frames. The governorate is not picked in the cart, so "الشحن (القاهرة) 50" becomes "الشحن · من 50 ج.م", with "بيتحسب على حسب المحافظة في الخطوة الجاية". The total has no shipping: EID10 frame 674, also on the button; the others 749. The caption says that checkout adds 50 for القاهرة and shows 724. The cart badge says 1, not 2.
R14-14  One wording for one thing, in every frame:
  - Coupon button «تطبيق», and the same invalid-code sentence in the cart and at checkout: "الكود ده مش صحيح. اتأكد منه وجرّب تاني."
  - Short phone number: "الرقم ناقص · لازم يكون 11 رقم يبدأ بـ 01." / "The number is short · It must be 11 digits starting with 01." File 2 "Checkout · errors · Arabic" has a 10-digit number with the wrong-prefix error: show the short-number error there.
  - English order button: "Order now". Change "Place order" everywhere in file 2.
R14-15  فولت delivery time. "2 لـ 6 أيام" in file 5 "Home and listing · electronics and food" and "1 لـ 3 أيام" on the product page do not agree. Use "من يوم لـ 3 أيام · القاهرة والجيزة في يوم واحد" on every فولت page.
R14-16  Product facts agree everywhere:
  - نوفا 12 برو: رام 12 جيجا (file 2 product pages say 8).
  - فستان كتان ميدي: length 120 سم, كتان مخلوط بقطن, "لو بين مقاسين، الأنسب المقاس الأكبر". File 6 "Product editor" says 118 and the smaller size. The size guide gets an XXL row: 110 | 94 | 83–90 كجم.
  - بلوزة قطن سادة: أوف وايت / "Plain cotton blouse · Off-white" (file 5 "Loading, slow network, errors, undo" says أبيض, "English · cart" says "Plain cotton top · White").
R14-17  File 5 "English · privacy, not found, closed, sold out": the sold-out frame has only a button. Draw it as in "English · sold out alert": size, mobile, consent, then the button.
R14-18  File 5 "Store pages": "شحن لـ 25 محافظة اللي بنشحن لها." becomes "شحن لـ 25 محافظة." File 5 "Review page · link used, English": order #10452 belongs to أحمد from Giza, so "Mona, Cairo" becomes "Ahmed, Giza".

D. MERCHANT (files 3, 4 and 6)

R14-19  When is the fee charged? "على الطلب المؤكد بس" is not the whole truth. Files 3, 6 and 8, every place: "بتدفع لما العميل يأكد، أو تكشف بياناته، أو يدفع بالكارت". File 6 "English", sign up: "You pay a small fee only on orders that are confirmed, revealed or paid by card." Add the consent checkbox that the Arabic sign-up has: "I read and agree to the terms of use and privacy policy".
R14-20  "Store design · category mode", preview: the dress costs 749 and no governorate is picked, so the button says "الطلب الآن · 749 ج.م" (neutral voice, not "اطلب الآن · 799").
R14-21  Order #10486 has one address: "9 شارع 233، الدور 2، شقة 4، جنب محطة المترو، المعادي، القاهرة". File 3 "Order detail · confirmed, choose carrier" says شارع 9، عمارة 21.
R14-22  "Customers states": منى السيد's phone is 012 6655 4433 in frame 4. Her order was refused, so "اتسلّم 0 من 1". سارة عبد الرحمن: the list says 2,397 and the detail 1,598; use 1,598 in both, because it counts delivered orders only. "Customers and store settings · blocking a number" says she has 1 order: it is 3.
R14-23  فستان صيفي مشجر has 7 pieces: "Overview, desktop" says 17. Best sellers on the phone report ("Mobile B") match the desktop report: ميدي 64, بلوزة 51, مشجر 33.
R14-24  "Pages and menus": add الخصوصية and الشروط to the pages list, and make the footer menu the same six links the storefront shows.
R14-25  "Shipping settings": the quoted sentence is the one the shopper really sees: "للأسف مش بنشحن للمحافظة دي دلوقتي. كلّم المتجر لو محتاج حل تاني." لمسة's address is القاهرة، مصر الجديدة in "Store settings" too, as on the contact page.

E. ERP AND DELIVERY (files 8, 9, 10, 13 and 14)

R14-26  Approvals. The owner sees every open approval, the others see only their own.
  - Open approvals: PO-2026-0119 waits for نهى, QT-2026-0231 for هشام, PV-2026-0412 for شريف. The owner's three are these three on every screen: file 13 SL-01 shows "فرق سعر VB-2026-0233" as the third; replace it with "دفع PV-2026-0412 · فوق 100,000 · شريف منير يوافق". The price difference stays in PI-03 and PI-08.
  - File 10 FN-01, for نهى: "موافقات 2" becomes "موافقة 1 · PO-2026-0119".
  - File 8 SH-09 note: add "المالك بيشوف كل الموافقات".
R14-27  PO-2026-0119 is one order: 300 كابل + 150 شاحن from الشروق, 63,000. File 8 SH-09, reject frame, shows 5 phones: use the same two lines. SH-07: under مؤسسة النيل للموبايلات remove "آخر أمر شراء PO-2026-0119".
R14-28  One number per fact in فولت: فرع المعادي December sales 869,000 (file 8 SH-08 says 842,000). Bank "بنك مصر – جاري" (file 8 SH-11 First day says CIB).
R14-29  Couriers. فولت pays for 6 delivery and 2 sales. A person with both roles counts in both. File 8 SH-16 shows تامر عيد with both roles, but the file 9 list (OP-16) shows him as sales and ياسر نبيل as both. In the list, تامر عيد is «الاتنين», ياسر نبيل is «توصيل», add one more delivery courier (so 7 people: 5 delivery, 1 sales, 1 both), and write "صفحة 1 من 1". Sign-in in SH-16 is the one in file 9 AP-01: company code, phone and password; remove «ابعتلي كود الدخول».
R14-30  Small facts: file 8 SH-18 "120 ج.م في الشهر" becomes "120 ج.م للمستخدم في الشهر". File 9 AP-02 "من الخزنة · منى زكي" becomes "من الخزنة · نهى الشربيني" (منى works for the platform). File 9 OP-20 «المندوب لازم يوافق على الكشف»: "جاية من: الشركة", because the platform default is off.
R14-31  File 10. FN-08: VLT-5530098 was collected by سيد رجب, not the dispatcher إسلام ممدوح. FN-09: BOS-77812341 is still out for delivery, so the collected row of 1,120 uses BOS-77812338.
R14-32  File 14 ER-11: one order of steps in every frame. Step 2 is الفروع والمخازن, step 3 is الخدمات. The frame titles "خطوة 2 · الخدمات" become "خطوة 3 · الخدمات".

BEFORE YOU EXPORT
- Search all 14 files for the old value of every item. None is left.
- No لمسة order number (#10xxx) in a فولت screen, and no فولت number (#31xx) in a لمسة screen.
- Open every changed board in a browser. Nothing is cut at the bottom, and no amount is split on two lines.
- Compare with main: only these 32 items may differ. List anything else.
- Push to a NEW branch with "Round 14 report.md": ID | Done / Partly / Already done | frames changed.
If you run long, stop at a clean ID and write "continue from ID R14-XX".
```
