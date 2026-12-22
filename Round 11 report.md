# Round 11 report

Branch `duet/round-11`, made from `duet/round-10` at 85143a3, so R11-19 is included.
Status in this push: R11-01 to R11-09 are done. **Continue from ID R11-10.**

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
| R11-10 … R11-18 | Not yet | Continue from R11-10. |

## Differences from main

- Screen count: 457 → 466 (9 new boards: 8 dark-mode boards and the wallet estimate board). Other new cases are extra frames inside existing boards.
- New tokens `--inverse-tint`, `--inverse-line`, and the `.sr-only` utility in bundle.css.
- The المتجر settings group shows 12, because «الوضع الليلي» is a new setting.

## Checks before export

- Real heights: **not measured.** A browser can't be installed in this environment (the download host is blocked on purpose), so heights of new frames are estimates.
- Radio names unique per frame: checked across all boards, 0 repeats.
- لمسة still hides customer data before confirmation: not touched.
- No screen turns dark by itself: 0 `prefers-color-scheme` left.
- 1,391 · 15,080 · 1,240 · 2,310 unchanged; they appear more often only because dark and scenario frames copy existing screens.
- Board overlaps: none.
