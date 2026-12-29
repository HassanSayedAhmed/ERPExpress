# Round 15 · fixes from the unslop review · message for Claude Duet

One box, 13 items (R15-01 to R15-13). **Written on 28 December 2026, not sent yet.** The report is [review-unslop-design-2026-12-28.md](review-unslop-design-2026-12-28.md).

**قبل ما تبعتها:**

- دي بعد رسايل التصليحات، لأنها شكل بس. بعدها [18](18-store-launch.md)، وفيها شاشات جديدة بتمشي على قواعد الرسالة دي. ابعت 14 وبعدها 15 (قرارات 27 و28 ديسمبر) وبعدها [16](16-business-fixes.md) الأول، واستنى لحد ما التلاتة يتراجعوا ويتدمجوا في `main`. كلهم بيلمسوا شاشات مشتركة.
- [التقرير](review-unslop-design-2026-12-28.md) لازم يكون على `main` قبل ما تبعت، علشان Duet بيقراه من هناك.
- البند R15-12 بيغيّر شكل زرار «+ جديد» في كل الشاشات. لو عايزه يفضل أسود، امسح البند ده من الصندوق قبل ما تبعت.
- انسخ اللي جوه الصندوق بس.

```text
ROUND 15 · FIXES FROM THE UNSLOP REVIEW
Start from main. It has rounds 12, 13 and 14. Do not start from your own older copy, and do not repeat IDs you already delivered.
Read on GitHub, main: specs/duet/review-unslop-design-2026-12-28.md
These items are about looks. Do not change any text, number or row unless a line below says so. Colours, fonts and the order of the screens stay as they are.
When an item names a component, fix the component first, then every frame that uses it.

R15-01  THE ADMIN BAR SWALLOWS THE SCREEN. File 7: the navy bar «إدارة المنصة · كل عملية بتأثر على متجر بتتسجّل باسمك» stretches to fill free height, up to 606px. The cause is flex:1 1 100% (and a stretched grid row on the desktop pages). It is always one line, 32px high: flex:0 0 auto, and the grid row is auto, not 1fr. Free space goes under the content.
  21 bars: Dashboard | Merchants | Wallets and adjustments | Integrations | System health | Admin team | Audit log (new) | Order lookup (new) | Move to a dedicated database (3) | Adjustment approvals (2) | Abuse cases (3) | Fee save and simulation | Integration settings and customer data | Order lookup · revealed for 30 minutes (3)

R15-02  MINUS AND PLUS ON THE WRONG SIDE. In an Arabic sentence "−50 ج.م" shows the minus to the RIGHT of 50, while the big balance in the same card shows it on the left. 96 places in 34 screens.
  - Every signed number goes in <bdi dir="ltr">, sign included. The sign is always on the left of the digits.
  - Always the real minus "−", never the hyphen "-". 48 amounts use the hyphen.
  - Same cause in fields: an Arabic value in an LTR field reads "يناير 2027 31". A field with an Arabic value is dir="rtl". 12 fields: file 3 Top up (1) | file 7 SL-17 (2), PA-03 (1), PA-04 (1), PA-08 option editor (5) | file 9 AP-07 (2)
  - Wrong side: file 1 StatusBadge, ConfirmDialog, Voice | file 2 Checkout · card floor | file 3 Orders · confirmation paused, Wallet · balance card states, Wallet · below the grace limit, Order detail: delivered…, Order detail: cancelled…, Cancel and reveal dialogs, Report a problem, Wallet · fee moments, Orders · manual re-entry…, SL-03 b / SL-22 b, سيناريو: بيانات ظاهرة | file 6 Overview KPIs and alerts, Shipping settings, Empty and error states | file 7 Dashboard, Merchants, Merchant detail, Fee settings, Abuse monitoring, Admin action confirmations, Abuse cases, Protection limits…, Dashboard · new admin shell, PA-03, PA-08 | file 8 SH-15 | file 10 FN-10, IV-11 | file 13 PI-01, PI-11
  - Hyphen: file 3 Wallet · Arabic phone, Wallet · below the grace limit, Wallet · desktop, Wallet top-up through Paymob, English: orders…, سيناريو: الوضع الليلي · المحفظة, تقدير المحفظة | file 4 First top-up | file 7 Merchants, Merchant detail, Wallets and adjustments, Audit log, Adjustment approvals, Abuse cases

R15-03  THE BIG NUMBER BREAKS IN TWO. In ERPKpiTile "1,284,000 ج.م" is on two lines because the small line chart takes its width. The amount and its currency stay on one line (white-space:nowrap). When the card is too narrow, the line chart goes under the number.
  23 places: file 6 «ملخص المتجر» | file 8 SH-11 b), SH-06, SH-07 (both), SH-08, SH-10, SH-13, SH-19, سيناريو: الوضع الليلي | file 12 RP-06 (2), RP-07 | file 13 SL-14

R15-04  DOCUMENT NUMBERS BREAK AT THE HYPHEN. "PO-2026-" is on one line and "0119" on the next. A document number is one word: <bdi> with white-space:nowrap. 56 places.
  In ERPWhatNextCard, when the card is under 320px wide, the button goes under the text and does not squeeze it.
  Frames: file 1 ERPDataList, ERPMoneyMilestones | file 3 Wallet · desktop, Wallet top-up through Paymob | file 7 Wallets and adjustments | file 8 SH-05, SH-06, SH-07 (both), SH-08, SH-10, SH-11 b), SH-13, SH-19, سيناريو: الوضع الليلي | file 9 AP-07 | file 10 FN-01 | file 13 SL-13

R15-05  CHART AXIS NUMBERS ARE CUT. This continues R12-08. If round 12 already fixed a frame below, write "already done". The component is the cause: file 1 ERPChartCard shows only the first digit of 300,000 and 600,000. Give the axis the width of its longest number.
  Also: file 6 «ملخص المتجر» | file 8 SH-06, SH-07 (both), SH-08, SH-10, SH-11 b), SH-13, SH-19, سيناريو: الوضع الليلي | file 10 FN-01, FN-14 | file 12 RP-03, RP-06

R15-06  BADGES DISAPPEAR INTO THEIR BACKGROUND. The badge has the same colour as the row or card behind it, so only its text is left. 30 badges in 20 screens.
  - A badge on a coloured row, a selected row or --surface gets the --bg background. Its text and icon colours stay.
  - This also covers DS-17: the selected row (--accent-soft) and the yellow badge (--warning-soft) are nearly the same colour.
  Frames: file 1 ERPMappingTable (4) | file 3 Wallet · balance card states (2), Order detail: cancelled… (2), Order detail: message not delivered… (3) | file 4 First product | file 6 Products, phone · Product editor | file 7 Fee settings (2), Order lookup · revealed…, PA-02 (2), سيناريو: الوضع الليلي | file 9 OP-17 (2) | file 10 FN-02 | file 11 IN-03, IN-07, IN-16 | file 13 PI-08 | file 14 ER-03, ER-07, ER-09

R15-07  WRONG ITEM HIGHLIGHTED IN THE SIDE MENU. These pages were not in the R8-03 list and still highlight «الرئيسية». Highlight «الإعدادات»: file 11 IN-03, IN-04, IN-05, IN-12, IN-14, IN-15, IN-17 | file 14 ER-11, ER-13 (3 frames).

R15-08  PRICE MARKS WITHOUT SPACES. «خصم17%» becomes «خصم 17%», and «وفّر2,500ج.م» becomes «وفّر 2,500 ج.م». .off is inline-flex, so it drops the spaces: use inline-block, and write the space in «خصم 17%».
  File 5 Home, Category listing, Listing · filter sheet, Search · no results, Home · desktop, Category listing · desktop, Cart · empty, Product sold out, Home and listing · electronics and food, Listing · in stock only | file 2 the 5 product pages

R15-09  SQUEEZED COLUMNS AND CONTROLS.
  - File 7 Wallets and adjustments: the time takes 4 lines, «طريقة الدفع» 6 and «مين» 8. Put the «تسوية رصيد» form under the table, so the table has the full width. The time and amounts stay on one line.
  - Same screen: «إضافة» and «خصم» come out of their borders. The 3 choices have equal width and one line each, with the radio visible in all of them.
  - File 3 Orders · desktop: the «الرسوم» column is 104px and takes up to 6 lines. Make it at least 176px. «مسح الفلاتر» sits on the same line as the filters, or at the end of the tabs line.
  - Order number search in file 3 (Orders · Arabic phone, Orders · desktop, and the 2 later frames with the same field): the icon touches "10486". The field is LTR and the icon is placed for RTL. Leave 8px between them.

R15-10  STOREFRONT.
  - File 5 Home · desktop: the main banner is 970px wide and the products under it are 1152px. The wrapper needs width:100%, so all sections share the same two edges.
  - StoreHeader: the cart count covers 36% to 49% of the cart icon. Move it to the outer top corner, so the cart is clear. Every frame with a filled cart: files 1, 2, 5 and 6.
  - The two buttons in one pair have different corners in لمسة: 0px next to 12px. On the storefront every button uses --radius-brand. File 2 Product page · size first | file 5 Home · desktop, Card payment · failed, Card payment · checking…, English · cart…, English · privacy…, English · card payment didn’t go through

R15-11  BROWSER DEFAULTS LEFT IN THE DESIGN.
  - File 1 ERPDocumentPage: 36 pieces of link text are browser blue. Use the normal link style.
  - Browser blue on the selected radio or checkbox. Use accent-color:var(--ink): file 6 Products, phone (2) | file 11 IN-14 (8) | file 13 PI-04 (2), SL-12 (1). On a black choice the mark is white.
  - Weight 900 on 12 pieces of text comes from bold inside bold. Use 600: file 6 Connect a domain | file 7 Fee settings, Integrations | file 12 RP-05
  - English tables: 7 number columns start on the left. Align them to the end, so the units line up: file 1 ERPDataList, ERPLineItemsEditor | file 2 SL-20. Arabic columns are right as they are.

R15-12  TWO BLACK BUTTONS ON ONE SCREEN. Your rule is "One filled button per screen". In 216 frames «+ جديد» in the header and the main button of the page are both filled. Make «+ جديد» in the header a secondary button (white with a border) in the shell component. The button of the page stays filled. Nothing else changes.

R15-13  THE DARK LAYER BEHIND A DIALOG IS TOO SMALL. In the new admin pages it covers 1128px inside the content, with a light frame around it, and the header and side menu stay bright. It covers the whole page, as in files 9 to 14. 27 frames:
  File 7 SL-17 (2), PA-02 (2), PA-03, PA-04, PA-07, PA-08 option editor (6), PA-08 setting editor (4), PA-09 (2), PA-11, PA-12 company settings, PA-13 (3), PA-14, PA-15 | file 8 SH-12 (1)

BEFORE YOU EXPORT
- Open every changed board in a browser and measure its real height. Nothing is cut at the bottom.
- No amount, currency or document number is split on two lines, in Arabic and in English.
- Compare with main: only these 13 items may differ. List anything else.
- No text under 13px, phone buttons 44 px or more, no raw dropdowns.
- Push to a NEW branch with "Round 15 report.md": ID | Done / Partly / Already done | frames changed.
If you run long, stop at a clean ID and write "continue from ID R15-XX".
```
