# Round 11 · fixes from the full review · message for Claude Duet

One box, 19 items (R11-01 to R11-19). **All 19 are accepted and merged into `main` (22 December 2026).** Seven of them were completed by us after the retest: see [retest-round11.md](retest-round11.md). Do not send this message again.

Where each item comes from: [review-glm-2026-12-22.md](../review-glm-2026-12-22.md). R11-19 comes from [retest-round10-fixes.md](retest-round10-fixes.md).

```text
ROUND 11 · FIXES FROM THE FULL REVIEW
Start from main. It has round 10, its fixes and R11-19. Do not repeat IDs you already delivered.
Read on GitHub, main:
- .specify/memory/constitution.md
- specs/001-design-baseline/spec.md: FR-076 (card refunds) and FR-077 (light theme)
- specs/009-delivery-agents-branches/spec.md: FR-022, FR-078, FR-079
- specs/003-integrations-hub/spec.md: FR-017 (API version and limit)
- specs/010-configuration-engine/settings-catalog.md: ST-140 to ST-156 are new
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م. Keep every existing sample number. New cases are drawn as extra frames titled "سيناريو: …".

A · ALL FILES · COLOUR AND THEME

R11-01  Token --ink-3, light theme only: #6e675c becomes #6a6358. Contrast on surface-2 goes from 4.53 to 4.81. The dark value #9b9488 stays. Update the token table in file 1.
R11-02  Stars use --rating, not --accent. Places: file 2 product pages (fashion AR and EN, electronics phone and desktop) and file 5 "Review page". Accent on a white background is 2.19:1. The rule in file 1 stays: accent is a fill colour, or an icon on a dark background.
R11-03  File 1, written guidance only:
  - "radius-md (10px)" becomes "radius-md (12px)", which is the real token value.
  - Add the 2 sizes that are used everywhere but not listed: 15px (secondary UI text) and 24px (page and sheet titles).
R11-04  Every screen opens in the light theme. Today the CSS turns a screen dark when the phone is dark (prefers-color-scheme), and those dark screens were never checked. Remove that automatic rule from all files. Dark appears only with data-theme="dark".
R11-05  Draw these 10 screens in dark and fix what breaks: merchant home (phone) · orders list · order detail waiting for confirmation · wallet · SH-03 sidebar · SH-07 command palette · invoice MAD-2026-00042 · OP-08 dispatch board · AP-07 deliver · PA-02 companies. The storefront stays light. Check text 4.5:1, icons and borders 3:1.
  Add the setting row "الوضع الليلي" to PA-07, group المتجر: فاتح بس (الافتراضي) · المستخدم يختار · زي الجهاز.

B · ALL FILES · SCREEN READERS

R11-06  Text that changes by itself must be announced, without noise:
  - Countdowns (كشف بعد 6 ساعات · ابعتها تاني بعد 45 ثانية · كود جديد): role="timer" with aria-live="off", and one polite message when the time ends. Never announce every second.
  - SH-07 command palette: a polite line with the number of results ("5 نتايج").
  - AP-14 and every "مستني نت" banner: role="status" when it appears and when the sync ends.
  - Toast preview in file 1: role="status", as the other files already do.
  - Menus and breadcrumbs in files 2 and 5: aria-current on the page the shopper is on.

C · FILE 7 · PLATFORM ADMIN

R11-07  PA-02 «الشركات»:
  - Column "سبب المراجعة" for rows in «قيد المراجعة»: جملة المعادي "نشاط مش مفهوم في الطلبات" · بيت العطور "بيانات الشركة ناقصة". Other rows show "—".
  - Select rows, then a bar: "ابعت رسالة" · "غيّر ملف التعاقد" · "حط قيد المراجعة" · "صدّر". Each opens a dialog with the number of companies and "سبب (مطلوب)". Money actions are never in the bar.
  - Fifth status «مقفولة بطلب الشركة»: grey chip, data read-only, "صدّر بيانات الشركة". Correct the caption "الحالات 4 بس". Add 1 row: "سيناريو: شركة قفلت حسابها". The total stays 1,391.
  - The account status and the store status are two different things. Label them "حالة الحساب" and "حالة المتجر".

D · FILES 3, 5, 8 AND 10 · MONEY

R11-08  Wallet estimate ("يكفي ~150 طلب", "يكفي حوالي 80 طلب"): add a small «؟». It opens "بنحسبها إزاي؟ رصيدك ÷ متوسط رسوم طلباتك الأخيرة. الرقم تقريبي." Draw it once in file 3 and once in the file 8 top bar. The numbers stay.
R11-09  Card refunds (001 FR-076). The refund happens in the merchant's own payment gateway, and our screens follow it:
  - File 3 order detail, 2 scenario frames on #10484: "الفلوس رجعت للعميل · 999 ج.م" and "جزء من الفلوس رجع للعميل · 949 من 999 ج.م". Show the date, the gateway reference, and "رسوم الطلب 15 ج.م مش بترجع". There is no refund button on our side: "الترجيع بيتعمل من بوابة الدفع بتاعتك", with a link to the gateway.
  - Orders list: status filter "فلوس رجعت للعميل".
  - File 5 tracking, AR and EN: "الفلوس رجعت لكارتك · 999 ج.م · بتظهر في حسابك حسب البنك" / "Refunded to your card · EGP 999 · your bank decides when it shows".

E · FILE 9 · DELIVERY

R11-10  AP-07, exchange with a price difference, 2 scenario frames. Use a new waybill number that is not used anywhere else.
  - "خد القديم الأول، وبعدين سلّم الجديد" with 2 parcels to scan. "سلّم" is disabled until the old one is scanned.
  - Frame 1: "العميل هيدفع فرق 150 ج.م", with the same payment methods as a normal delivery.
  - Frame 2: "المتجر هيرجّع للعميل 100 ج.م · متدفعش كاش للعميل".
R11-11  Two scenarios that are settings in OP-20:
  - "صرف فكة قبل المشوار" (مقفول افتراضيًا). Dialog in OP-15: المندوب سيد رجب · 200 ج.م · الخزنة. In his app: "استلمت فكة 200 ج.م" + "تمام". Then the OP-14 scenario: "تحصيل 3,210 + فكة 200 = المتوقع 3,410 ج.م". The normal OP-14 frame keeps 3,210.
  - "نقل شحنات بعد الخروج" in OP-09: select shipments of حسن جمال that are still open, "انقلهم لمندوب تاني", choose the courier, reason (مطلوب). Then: "الشحنات هتفضل مع حسن لحد ما المندوب التاني يمسحها".

F · FILES 4, 5, 10, 11, 12 AND 13

R11-12  Finish R10-27, which was "Partly": open every settings screen in files 4, 10, 11, 12 and 13. Each setting shows its effect and who controls it. Settings marked «الأدمن بس» in the catalogue are read-only in company screens. In file 10, IV-03 "الفاتورة بتطلع إمتى" already matches 006 FR-011: keep its values.
R11-13  File 5, English frame "Payment didn't go through": the same content as the Arabic "الدفع ما تمش" frame. It is the only card state with no English version.

G · SMALL GAPS

R11-14  File 10, FN-12: add "إقفال السنة" for 2026. It is locked until ديسمبر is closed: "اقفل ديسمبر الأول". Then a preview: "الإيرادات والمصروفات هتتصفّر، وصافي الربح هيتنقل لحساب «أرباح مرحّلة»", with the amount. It must equal the net profit in the «الأرباح والخسائر» tab of FN-13; today only the tab name is there, so draw that tab too. Buttons: "شوف القيد" · "اقفل 2026". After closing: "الأرصدة الافتتاحية لـ 2027 جاهزة".
R11-15  File 4, onboarding step 7, AR and EN: after the line about −50, add one line: "هننبهك لما رصيدك يوصل 150 ج.م. ولو وصل −500 ج.م، الدفع بالكارت والطلبات اليدوية بيقفوا لحد ما تشحن." The merchant must not meet these limits as a surprise.
R11-16  File 3 orders list, scenario "رسايل النهارده عدّت الحد" (001 FR-067): "رسايل التأكيد النهارده أكتر من المعتاد في متجرك. الطلبات الجديدة محفوظة، ورسايلها هتتبعت بعد مراجعة سريعة من الإدارة." Button "كلّمنا". It is information, not an error: no red.
R11-17  Reports, file 12:
  - Every report and dashboard shows the scope line "انت شايف فرع المعادي بس" when the user is limited to a branch.
  - RP-08: add cards for the metrics that ready reports use and the library does not define: تكلفة البضاعة المباعة and هامش الربح, each with its formula in words and its owner.
R11-18  Three screens:
  - File 9, OP-08 dispatch board: the 4 states (فاضية · بتحمّل · خطأ · من غير نت). Without a connection it shows the last saved copy with its time, and "وزّع" is disabled.
  - File 11, IN-09: for each key "الحد 60 نداء في الدقيقة" and the version "v1". Scenario: "المفتاح عدّى الحد · استنى 20 ثانية".
  - File 14, ER-13: "صدّر الإعدادات كملف" and "استورد ملف إعدادات". Import opens the same differences list before anything changes.

H · LEFT FROM ROUND 10

R11-19  DONE AND MERGED, do not repeat. Leftovers from round 10:
  - File 3, R10OrdersModes and R10VisibleData: replace min-height:100vh inside the frames with a fixed height (1000px and 1300px). The frames grow with the board, so making the board taller does not help.
  - File 9, OP-20, rows كود الاستلام, طرق الدفع عند الباب and الموقع: a closing </span> is missing after the value text, so «اطلب تغيير» falls inside the text column. Close it before the lock hint. The button then sits at the side, as in the other 2 rows.
  - File 8, SH-15, first search result: "الإعدادات · كانت «طرق الدفع عند الباب»" becomes "الإعدادات · فيها طرق الدفع عند الباب".
  - File 7, PA-12: numbers from 11 up take "إعداد", not "إعدادات" (17 إعداد, 22 إعداد).
  - File 3, R10VisibleData, desktop frame: the picture of «فستان سهرة ستان» is a dress, as in the phone frames.

BEFORE YOU EXPORT
- Open every changed board in a browser and measure its real height. Do not estimate it. Nothing is cut at the bottom.
- Every frame has its own radio names, so the selected choice shows.
- Every frame of لمسة still hides customer data before confirmation.
- No screen turns dark by itself. The 10 dark frames are complete.
- 1,391 companies · 15,080 with couriers · 1,240 and 2,310 in the wallets: unchanged outside the scenario frames.
- No raw dropdowns, no task codes on screens, phone buttons 44 px or more.
- Push to a NEW branch with "Round 11 report.md": ID | Done / Partly | frames added or changed, and any difference from main outside this message.
If you run long, stop at a clean ID and write "continue from ID R11-XX".
```
