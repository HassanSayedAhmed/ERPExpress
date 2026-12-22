# Round 11 report

Branch `duet/round-11`, made from `duet/round-10` at 85143a3, so R11-19 is included.
Status: R11-01 to R11-18 are in this branch. R11-12 is Partly (see its row). R11-19 came from duet/round-10.

| ID | Status | Frames added or changed |
|---|---|---|
| R11-01 | Done | `--ink-3` light is now #6a6358 in bundle.css, tokens.json and src/tokens.mjs. File 1 token table: usage line says 4.81:1 on surface-2. Dark #9b9488 unchanged. |
| R11-02 | Done | Stars use `--rating`: file 2 fashion AR and EN, electronics phone and desktop product pages; file 5 Review page (5 star radios). |
| R11-03 | Done | File 1 README: radius-md (12px). Added 15px (secondary UI text, `t-ui`) and 24px (page and sheet titles, same size as `t-price-lg`) to the guidance and token usage lines. |
| R11-04 | Done | The automatic `prefers-color-scheme` dark block is removed from bundle.css and from the build template. Dark comes only from `data-theme="dark"`. 0 matches left in all 14 files. |
| R11-05 | Done | New boards "سيناريو: الوضع الليلي" with the 10 screens in dark: file 3 orders list, order detail waiting for confirmation, wallet (3 boards); file 6 merchant home phone; file 7 PA-02 companies; file 8 SH-03 sidebar and SH-07 command palette; file 9 OP-08 dispatch board and AP-07 deliver; file 10 invoice MAD-2026-00042. Fix found: white overlays on the merchant sidebar and other ink surfaces disappeared in dark (ink turns light). Two new tokens, `--inverse-tint` and `--inverse-line`, replace them in 170 boards (429 + 277 places). Admin chrome stays dark in both modes, so its overlays were left. Token contrast checked: text 4.52:1 or more on every dark surface, `--line-strong` 4.7:1. PA-07: new frame "مصر · المتجر · الوضع الليلي" with the row «الوضع الليلي»: فاتح بس (الافتراضي) · المستخدم يختار · زي الجهاز, الأدمن بس. The المتجر group count moves from 11 to 12. Storefront screens stay light. |
| R11-06 | Done | Countdowns: `role="timer"` with `aria-live="off"` plus one hidden polite region with the end message, in file 2 order placed (phone, desktop), file 3 reveal countdowns (orders list, order waiting, orders desktop, undelivered, partial data), file 5 too many tries, file 6 English OTP resend, file 7 admin sign-in lock, file 9 OP-24 ticket timer. SH-07: polite results line ("8 نتايج", "نتيجة واحدة", …) in every palette frame, hidden when nothing is typed or there are no results. AP-14: the "كله اتبعت" state is `role="status"`; its offline banner already was. Other "مفيش نت / من غير نت" banners already had `role="status"`. File 1: Toast and NetworkBanner previews now `role="status"`; `.sr-only` added to bundle.css. Files 2 and 5: breadcrumbs end with `aria-current="page"` (electronics desktop and phone, listing desktop); the electronics desktop category menu marks موبايلات with `aria-current="true"`. |
| R11-07 | Done | PA-02: columns "حالة الحساب" and "حالة المتجر", column "سبب المراجعة" (جملة المعادي, بيت العطور, others "—"). جملة المعادي's status chip was green and is now the review colour. Checkbox column, new frame "اختيار أكتر من شركة · شريط الأوامر" (ابعت رسالة · غيّر ملف التعاقد · حط قيد المراجعة · صدّر), new frame with the 4 dialogs (count of companies + "سبب (مطلوب)"), with a line that there are no money actions. Fifth status «مقفولة بطلب الشركة» (grey chip with lock) in the legend and as a sixth list row (مكتبة الشروق), plus "سيناريو: شركة قفلت حسابها" (read-only banner, "صدّر بيانات الشركة"). Board note corrected from "الحالات 4 بس". Total stays 1,391. The "قيد المراجعة" dialog reason for بيت العطور now matches the column. |
| R11-08 | Done | File 3 new board "تقدير المحفظة · «؟» مفتوح"; file 8 SH-01 new frame "فولت · تقدير المحفظة · «؟» مفتوح". Text: "بنحسبها إزاي؟ رصيدك ÷ متوسط رسوم طلباتك الأخيرة. الرقم تقريبي." |
| R11-09 | Done | File 3 order states: "سيناريو: الفلوس رجعت للعميل · 999 ج.م" and "سيناريو: جزء من الفلوس رجع للعميل · 949 من 999 ج.م" on #10484, with date, gateway reference, "رسوم الطلب 15 ج.م مش بترجع", "الترجيع بيتعمل من بوابة الدفع بتاعتك" and "افتح Paymob". No refund button. Orders filter sheet: "ترجيع الفلوس: الكل · فلوس رجعت للعميل". File 5 tracking AR and EN refund frames with the exact wording. |
| R11-10 | Done | AP-07: "سيناريو: استبدال · العميل هيدفع فرق 150 ج.م" (2 parcels, "سلّم" disabled until the old one is scanned, same payment methods) and "سيناريو: استبدال · المتجر هيرجّع للعميل 100 ج.م" ("متدفعش كاش للعميل"). New waybill VLT-5530201, not used anywhere else. |
| R11-11 | Done | OP-20: rows "صرف فكة قبل المشوار" and "نقل شحنات بعد الخروج", both مقفول افتراضيًا, with effect and who changes them. OP-15: dialog frame (سيد رجب · 200 ج.م · الخزنة). AP-02: "استلمت فكة 200 ج.م" + "تمام". OP-14: scenario "تحصيل 3,210 + فكة 200 = المتوقع 3,410 ج.م"; the normal frame keeps 3,210. OP-09: 3 frames: select حسن جمال's open shipments with "انقلهم لمندوب تاني", dialog with courier and "السبب (مطلوب)", and the state after ("الشحنات هتفضل مع حسن لحد ما المندوب التاني يمسحها"). |
| R11-12 | Partly | Effect and who controls it added to: IV-03 (order, rounding, when the invoice is issued; rounding is «الأدمن بس» and now read-only, and its raw dropdown is gone; values kept), IV-05 template toggles, SL-15 branch toggles, and the store design toggles in file 4 (3 boards). Not reviewed row by row: the setup screens in file 11 (IN-02 and others), file 12 schedules, and inventory settings in file 13. |
| R11-13 | Done | File 5 new board "English · card payment didn’t go through", matching the Arabic "الدفع ما تمش". |
| R11-14 | Done | FN-12: 3 frames: locked ("اقفل ديسمبر الأول"), preview (revenue and expenses go to zero, net profit 1,156,000 ج.م to «أرباح مرحّلة», closing entry, "شوف القيد" · "اقفل 2026"), and closed ("الأرصدة الافتتاحية لـ 2027 جاهزة"). FN-13: new frame with the «الأرباح والخسائر» tab for 2026, net profit 1,156,000 ج.م, the same amount. The 2026 yearly figures are new sample numbers. |
| R11-15 | Done | File 4 onboarding wallet step, AR and EN, line added after the −50 line. |
| R11-16 | Done | File 3 new board "سيناريو: رسايل النهارده عدّت الحد": info banner with the exact text and "كلّمنا". No red. |
| R11-17 | Done | File 12: scope chip "انت شايف فرع المعادي بس" in scenario frames for the dashboard viewer (RP-06) and the report view (RP-05). RP-08: cards for تكلفة البضاعة المباعة and هامش الربح with formula in words and owner (المحاسبة). |
| R11-18 | Done | OP-08: states frame (فاضية · بتحمّل · خطأ · من غير نت; offline shows the copy saved at 1:12 م and "وزّع" disabled). IN-09: columns "الحد: 60 نداء في الدقيقة" and "النسخة: v1"; scenario "المفتاح عدّى الحد · استنى 20 ثانية". ER-13: "صدّر الإعدادات كملف" and "استورد ملف إعدادات"; import scenario shows the same differences list, with nothing changed yet. |

## Differences from main

- Screen count: 457 → 468 (11 new boards: 8 dark-mode boards, the wallet estimate, the English payment failed page, and the daily message limit scenario). Other new cases are extra frames inside existing boards.
- New tokens `--inverse-tint`, `--inverse-line`, and the `.sr-only` utility in bundle.css.
- The المتجر settings group shows 12, because «الوضع الليلي» is a new setting.
- PA-02 list has a sixth row (مكتبة الشروق) for the new status.
- The spec doc was not changed in this round.

## Checks before export

- Real heights: **not measured.** A browser can't be installed in this environment (the download host is blocked on purpose), so heights of new frames are estimates.
- Radio names unique per frame: checked across all boards, 0 repeats.
- لمسة still hides customer data before confirmation: not touched.
- No screen turns dark by itself: 0 `prefers-color-scheme` left.
- 1,391 · 15,080 · 1,240 · 2,310 unchanged; they appear more often only because dark and scenario frames copy existing screens.
- Board overlaps: none.
