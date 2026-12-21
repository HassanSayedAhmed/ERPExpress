# Retest round 6: master change request (round 5), AC-01 to AC-48, plus the T222 glossary and masking sweep

> The send-ready, reconciled fix text is in [../08-retest-fixes.md](../08-retest-fixes.md); where it differs from the fix prompt below, it wins.

Sources: specs/001-design-baseline/duet-master-message.md (section 8 has AC-01…AC-48; there is no AC-49), Round 5 report.md (says "Pass: all 48"), r6clean files 1–14, raw HTML for the CSS checks, and the spec (docx, 434 screens). Message 01b overrides some rules, and those are not flagged here: manual-order fees, the −250/−500 card floor, the −50 reveal floor and the retired "اشتراك".

Duet reports all 48 ACs as Pass. This retest finds 10 that do not fully pass.

## 1. Acceptance checks (the master message has no separate Q-checks, so this table covers both)

| ID | Verdict | Evidence (file · frame · quote) | Gap |
|---|---|---|---|
| AC-01 | Pass | 3 "Orders · Arabic phone": #10489 "الرقم يظهر بعد التأكيد · القاهرة · مدينة نصر"; 7 "Integration settings…" fr.3 "العميل \| مخفي"; 7 "Abuse cases" "مخفي · الجيزة · الهرم"; 8 "SH-07 Command palette" "الاسم والرقم مخفيين" | Swept the unconfirmed orders #10489/88/77/74/31–33/27–29/81/45/40/43 across files 1–14. No name, initial, digit, district or street found |
| AC-02 | Pass | 7 "Order lookup (new)": name, phone and address all "مخفي"; revealed frame "بتتخفي تاني الساعة 1:00 م"; #10489 button has `disabled` in the raw HTML plus "الطلب لسه ما اتأكدش…" | — |
| AC-03 | Pass | 0 hits for "المتجر هيكلمك". D16 appears in: 2 "Order placed · fix number…" fr.4 + "English · order placed variants"; 5 "Tracking · … not delivered" + "English · tracking states"; 3 "Orders · message not delivered", "Order detail: message not delivered…", "Cancel and reveal dialogs" fr.5 "الرسالة ما وصلتش، فمش لازم تستنى 6 ساعات"; 1 ConfirmationTimeline; 7 lookup and Integrations ("رسايل ما وصلتش النهارده 37"); spec D16 | — |
| AC-04 | Pass | 1 "StatusBadge preview" has "لسه بيجهّز / Setting up" and "قيد المراجعة / Under review"; 5 "Store still setting up" in AR and EN; banner on 3 "Orders · سيناريو: المتجر قيد المراجعة" (phone and desktop) and 6 "Overview · سيناريو…" (phone and desktop); 7 "المتجر مقفول: التاجر بس اللي يقفل ويفتح" | — |
| AC-05 | Pass | #10488 "5 ج.م · شريحة أقل من 500 · على 498 ج.م"; #10484 total 999 in the list data, "المنتجات 949 · الشحن 50", ledger "على 949"; #10466 "على 863" (AR) and "on EGP 863" (EN) | No 860 or 1,120 left |
| AC-06 | Pass | 7 lists show "رسالة تأكيد اتبعتت مرتين (غلط من المنصة)"; 0 hits for "رجوع رسوم" or "مرتجع أو ملغي" | — |
| AC-07 | Pass | 3 "Possible duplicate and edit order": "الرسوم مش بتتغير بعد التأكيد … ومفيش خصم تاني ولا سطر جديد"; "الطلب اتشحن، مينفعش يتعدّل" | — |
| AC-08 | Pass | 3 "Order detail: cancelled, card-paid, paused" has a `disabled` button + "اشحن المحفظة عشان رسالة التأكيد تتبعت · الكشف بيتاح بعد 6 ساعات من وصولها"; the under-review detail is `disabled` + "الكشف بيتاح بعد ما المراجعة تخلص…" | — |
| AC-09 | Pass | 0 hits for "Prompt 1b" or "افتراض: «Prompt 1b»" in files 1–7 and the spec | — |
| AC-10 | Pass | Scripted check of every "a + b = c" and every "fee … على X" in files 1–7: no arithmetic error and no wrong tier. List data: 799/558/799/999/1,148/709/923/2,447/299/1,658/1,024 | (Outside files 1–7: 8 "SH-07 Command palette · desktop" shows #10489 at "1,148 ج.م", which should be 799) |
| AC-11 | Pass | "مستني تأكيد: 4 طلبات ≈ 50 ج.م" on 3 Wallet phone and desktop, 6 Overview phone/desktop/KPIs, and EN "≈ EGP 50"; tabs "مستني التأكيد 2" / "No reply 2" | — |
| AC-12 | Pass | Ledger "رسوم كشف #10466 … مصطفى عادل"; Team "النهارده 1"; balance 1,240. The −52/−40/−250/−500 frames are captioned "سيناريو" | — |
| AC-13 | Pass | 0 "كريم" or "Karim" in files 2–6; "أهلًا هالة" / "Hi Hala"; 7 still "كريم الشاذلي · مالك المنصة" | — |
| AC-14 | Pass | One roster (مصطفى عادل 012 3456 7890, يوسف طارق 011 7654 3210); 011 2345 6789 appears only in the fix-number frames | (Separate defect: the shopper number on 2 "Order placed · desktop", see O-04) |
| AC-15 | Pass | No 1,099, 15,999, 450, «حذاء كاجوال» or «عسل سدر جبلي»; 6 "Products, phone/desktop" "الكل 24" | "749 ← 674" in 6 "Products list states" is the bulk-discount preview, which is valid |
| AC-16 | Pass | Size chips are S–XXL everywhere; "XXL خلص" (2 "Product page · size first…") | — |
| AC-17 | Pass | 5 "Home" "الشحن مجاني فوق 3,000 ج.م"; raw `aria-valuemax="3000"`; 0 hits for "1,500" in files 1–6 | — |
| AC-18 | Partial | Most trust lines read "شحن لـ 25 محافظة · 2 لـ 6 أيام" | 2 "Product page · fashion · English": «Every governorate» and «2 to 4 days»; 2 "Product page · fashion · Arabic": «شحن 2 لـ 4 أيام \| لـ 25 محافظة»; 5 "Home" trust strip: «شحن لـ 25 محافظة \| 2 لـ 4 أيام»; 5 "Home · English": «Ships to 25 governorates \| 2 to 4 days»; 4 "Design: regenerate, undo, unsaved, contrast, language": «Cash on delivery across Egypt» |
| AC-19 | Pass | "بوسطة \| مربوطة · 55 ج.م للقاهرة · 1–2 يوم · الاستلام من 10 ص لـ 4 م"; J&T, مايلرز and أرامكس show "مش مربوطة · اربط" (files 3 and 6) | — |
| AC-20 | Pass | 5 card frames use #10484 "هتدفع بالكارت 999 ج.م", "اتدفع بالكارت \| 999 ج.م"; A2 note "الطلب بيفضل محفوظ 30 دقيقة…" | — |
| AC-21 | Pass | Regex sweep of files 1–7: every Arabic time has ص/م. The only bare "5:56:00" is in the Voice "مش بنكتب" column | — |
| AC-22 | Partial | No "النهارده" time after 1:20 م; "الجمعة 18 ديسمبر" / "Friday, 18 Dec" | 2 "Checkout · Saudi Arabia · phone, unserved city, order placed, WhatsApp, English": the WhatsApp bubble is stamped «4:05 م», which is after "now" |
| AC-23 | Pass | The banned words appear only in 1 "Voice preview" "مش بنكتب" | ("جديد" in 6 "Notifications" is an unread chip, not a status) |
| AC-24 | Pass | "5h 56m", "6h 12m", "3h 12m", "بعد 5 س 56 د" | — |
| AC-25 | Pass | 6 "Discounts" "8 مارس 2027"; 7 "Fee settings" "1 يناير 2027" | ISO only in the Voice "مش بنكتب" column |
| AC-26 | Partial | The setting sentence "رفض الشحنة عند الباب: من غير أي مصاريف." appears on Shipping, FAQ, tracking, WhatsApp and EN; the Returns block exists in 6 "Shipping settings" | 5 "Store pages · about, privacy, terms", terms section "الرفض عند الاستلام", still has the old unbound sentence «لو رفضتها، مش بيتحصّل منك أي مبلغ.» next to the new one. If the setting is "بيدفع الشحن بس", the two contradict each other |
| AC-27 | Partial | The CTA is "الطلب الآن · {الإجمالي}"; Voice card neutral column "مسح الفلاتر" | لمسة is not neutral: 2 "Order placed · Arabic" «هنبعت على 010 1234 5687 · عدّله» (S-24 requires "تعديل"), plus «أكّد طلبك… بعد ما تأكد… لو مأكدتش»; 5 "Category listing", "Listing · filter sheet" (×2) and "Category listing · desktop" have «امسح الفلاتر»; 4 "Design: store type and address fields" lists «امسح الفلاتر» as the محايد example; 1 intro note line 297 'offers "امسح الفلاتر"' |
| AC-28 | Pass | 4 "Design: store type and address fields" "طريقة مخاطبة العملاء … من الرئيسية لحد رسالة واتساب"; 6 "Settings and team" "طريقة مخاطبة العملاء: محايد \| غيّرها من تصميم المتجر"; 6 "WhatsApp messages" "(محايد)" | — |
| AC-29 | Pass | Raw CSS: 0 font sizes below 13 px in files 1–7; `--fs-min:13px` | Bottom nav is 13/20, not 13/18. Accepted, because 18 would break the line-height ≥ 1.45 rule |
| AC-30 | Pass | `.btn-sm{min-height:var(--tap-min)}`; 36 px only in `@media (min-width:1024px) and (pointer:fine)`; no `[style*=` hack; 0 `all:unset` | The review page no longer has a "شيل الصورة" control |
| AC-31 | Pass | `:focus-visible{outline:2px solid var(--focus);outline-offset:2px;box-shadow:0 0 0 4px var(--bg)}`; inverse surfaces use `--focus-inverse`; `.is-error .input:focus{…danger…}` | — |
| AC-32 | Pass | Brand style attributes use single quotes (`--font-display:'Noto Kufi Arabic',…`); radius-brand is 0, 8 and 16 | — |
| AC-33 | Pass | Inter appears only in the "not used" sentence; no `@import` except where the text says it is not used; Arabic pages have `--font-en:'IBM Plex Sans Arabic',…`, and `[lang=en]` overrides it | DS-12 tnum check is still unmeasured (Duet says so) |
| AC-34 | Pass | `--ink-3:#6e675c`; `--rating`, `--wa-bubble`, `--wa-link #026d9c`, `--focus-inverse`, `--*-on-inverse`, `--chrome-admin #102a43` are defined and used; `var(--line-strong)` is used about 230–420 times per file | — |
| AC-35 | Pass | 7: `var(--chrome-admin)` used 129 times, 0 `#16181d`; "إدارة المنصة" band on every admin frame | — |
| AC-36 | Partial | One `.switch`, one `.tbl`; no `.tg`, `.ot` or `.wt`; radii are on scale (the one 6 px is in presentation chrome) | 15 px is still used outside t-ui in shared CSS with other line heights: `.tl b 15/28`, `.toast 15/22`, `.cust dl 15px/24`, `.state p 15/25` (later overridden to 16), plus 2 inline `font-size:15px` in file 2 |
| AC-37 | Fail | — | Emoji 🔊 (U+1F50A, `aria-label="صوت"`) in 1 "ERPScanStation preview" (×12), 8 "SH-05 Phone shell", 9 "OP-07 Scan station", "OP-13 Stocktake", "AP-09 Returns", "AP-10 Branch transfer", 13 "PI-07 Goods receipt (phone)", "PI-11 Stock count". "✕" text glyphs in 1 chips ("المعادي ✕") are borderline |
| AC-38 | Partial | AR chain is complete: "اتسلّمت (أو ما وصلتش) … اتأكد / اتلغى (← اترجّع خلال 30 دقيقة) / ما ردش … اتكشف (لو حصل)"; Tabs preview has "مؤكد · بالكشف" | The EN ConfirmationTimeline skips "Read" and "Confirmed / Cancelled (→ Restored within 30 min) / No reply". It goes from "Message delivered" straight to "No reply yet" |
| AC-39 | Partial | The 6-link footer is on all other storefront frames; EN/عربي links point to matching pages (no HomeEn dead-ends) | 5 "Home · desktop" footer has only «المساعدة \| تتبّع الطلب \| الشحن والاسترجاع \| تواصل معانا». "من إحنا", "الخصوصية" and "الشروط" are missing |
| AC-40 | Pass | EID10 −75 → 724, EID01, RAMADAN "انتهى يوم 10 ديسمبر", LAMSA100 "فاضلك 251 ج.م" in 5 Cart, 2 checkout and 6 Discounts/Mobile B | — |
| AC-41 | Pass | lamsa.com/t/… and lamsa.com/r/…; onboarding shows "lamsa-eg.[platform].com" | (The review page itself uses the wrong order, see O-01) |
| AC-42 | Pass | No "410 من"; "قاعدة البيانات" column + filter "مشتركة · 1,409 / مخصّصة · 7"; 7 dedicated rows "x من 10 جيجا" + "آخر نسخة احتياطية"; move dialog has the Express warning, "المتجر بيستقبل طلبات عادي…", "بلّغ التاجر" | — |
| AC-43 | Pass | Fee save "السبب (مطلوب)"; history "15 ديسمبر · 6:02 م \| كريم الشاذلي \| تنبيه الرصيد 100 ← 150"; simulation "= 13.8 ج.م"; close-case dialog with reason; "صاحب أكتر من متجر / نفس الجهاز 2"; 4 under-review rows; "1,284 + 58 + 37 + 12 + 21 + 4 = 1,416" | (The 100 → 150 author differs between frames, see O-06) |
| AC-44 | Pass | "9,330 طلب = 9.3 ألف"; "18 من 18 \| 9 رسايل · عربي + إنجليزي"; TP-2026-118187 "مهلة الرد خلصت · 3 من 5" in System health and the ledger detail; "آخر فشل 12:47 م · محفظة موبايل · الحد اليومي للعميل" in both frames; Fawry "24 ساعة"; ستايل هاوس has one date; ستايل كورنر "اتنقلت 2 نوفمبر 2026" | — |
| AC-45 | Pass | 203.0.113.10 and "14 مارس 2027" in files 6 and 7 (185.199.1.1 appears only as the old-record error) | — |
| AC-46 | Pass | Spec totals 434 = 52+30+34+20+49+43+32+30+38+30+17+10+36+13, matching the frame count in every file; 6-row status table; Databases; 18 templates; D16, D17, A1–A3; Appendix A and B; no "163", "C1–C8", "connections" or "Inter" | "nine" appears only in "The nine founder decisions" (01b), which is acceptable |
| AC-47 | Partial | Merchant: "Orders · new lists: loading, error, offline", "Orders and wallet: empty, loading, error", "Products · reviews", 6 "Empty and error states" | File 7 round-5 screens have no empty, loading, error or offline variants: "Merchants" (database filter), "Order lookup" (not found, loading), "Integrations" ("رسايل ما وصلتش" list), "Audit log (new)", "Adjustment approvals", "Abuse cases". There are 0 loading or offline strings in file 7 outside the PA-* screens |
| AC-48 | Partial | What-if frames are captioned "سيناريو: …" (files 3, 6, 7) | #10491 is used for two different orders at the same time "النهارده 1:05 م": card pending in 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending" («طلب #10491 \| مستني الدفع بالكارت») and the 01b manual order in 3 "Orders · manual re-entry…" and "SL-03 b / SL-22 b". 3 "Top up · paid" shows «رصيدك دلوقتي 1,740 ج.م» with no "سيناريو" caption |

## 2. T222 glossary and masking sweep (files 1–14, analysis-cross-feature §4)

| Term | Hits | Verdict |
|---|---|---|
| عمولة | 1 ERPMoneyMilestones; 8 SH-12; 9 OP-01, OP-03, OP-09, OP-14, OP-16, OP-18, OP-19, AP-02, AP-11; 10 FN-03, FN-04; 13 SL-07, SL-09, SL-14. All are courier or sales-agent commissions. File 1 intro and Voice only in the "don't write" column | Allowed (0 uses for the platform fee) |
| اشتراك / منتهي الاشتراك / باقتك | 0 | Pass (English "No subscription." in 4 "English onboarding 1–4" and 6 "English" is a negation, so it is OK) |
| رسوم المنصة | Only in 1 "Voice preview" "مش بنكتب" | Pass |
| الكابتن، السائق، مانيفست، الزبون/الزباين، المشتري، بقشيش، الاستشاري | 0 in UI (only the glossary "don't write" rows in file 1) | Pass |
| "المتجر هيكلمك" | 0 | Pass ("المندوب هيكلمك" in 2 "Checkout · governorate and city" and 9 "OP-21" is a courier call, which is allowed) |
| شريحة / شرايح for quantity prices | 2 "SL-20 Quantity prices on the storefront" «الشريحة 6–15»; 6 "SL-18 Quantity prices in the product editor" «3 شرايح», «+ أضف شريحة» ×3, «خلّي الشريحة التانية تبدأ من 6», «الشريحة 6–15 مش أرخص من 1–5», «الشرايح بتبدأ من 1»; 13 "SL-19 Price list line › tiers" «+ أضف شريحة» ×2; 13 "SL-21 Agent app and portal…" «سعر الشريحة 165» | Defect P2 (13 "SL-09 Targets and commission plans" «+ أضف شريحة» is for commission, which is borderline) |
| الموقع for storefront | 13 "SL-02 Orders (all channels)" «المتجر: من موقعك» | Defect P3 (the "الموقع" hits in file 9 mean GPS location, which is fine) |
| Bare «اشحن» | 6 "Shipments" «اشحن طلبات مؤكدة» | Defect P3 (B-13: create shipment = "اعمل شحنة") |
| اعتماد (accountant only) | 1 "ERPScanStation preview" button «اعتمد» ×10 | Defect P3 |
| Masking (unconfirmed data) | 0 leaks in 1–14. Masked carrier payloads in 11 IN-03, IN-05, IN-07 are for shipped (confirmed) orders | Pass |

## 3. Defects (by severity)

P1
- D1 · AC-26 / S-17 · file 5 "Store pages · about, privacy, terms" (terms, "الرفض عند الاستلام"): the old sentence «لو رفضتها، مش بيتحصّل منك أي مبلغ.» is not bound to the Returns setting and contradicts the "بيدفع الشحن بس" option.

P2
- D2 · AC-27 / S-18, S-24, DS-23 · لمسة is not neutral. 2 "Order placed · Arabic" has «عدّله» and «أكّد طلبك / بعد ما تأكد / لو مأكدتش». 5 "Category listing", "Listing · filter sheet" and "Category listing · desktop" have «امسح الفلاتر». 4 "Design: store type and address fields" uses «امسح الفلاتر» as the neutral example. 1 intro line 297 has the same.
- D3 · O-01 / SW-10, S-10 · file 5 "Review page" frames 1–2: «طلب #10489 · اتسلّم 16 ديسمبر». #10489 is never delivered, so this contradicts SD-10.
- D4 · AC-37 · emoji 🔊 in 1 "ERPScanStation preview", 8 "SH-05", 9 "OP-07", "OP-13", "AP-09", "AP-10", 13 "PI-07", "PI-11".
- D5 · T222 · "شريحة/شرايح" used for quantity prices in 2 "SL-20", 6 "SL-18", 13 "SL-19" and "SL-21".
- D6 · AC-48 · #10491 is used both for the card-pending example (3 "Order detail: message not delivered … card pending") and for the 01b manual order. Both are at 1:05 م.
- D7 · O-02 / DS-24 · 1 "WhatsAppTemplates preview":
  - Every type uses #10486. That order is never shipped, delivered or returned, and the returned example must be #10449.
  - The EN cancelled bubble shows the literal text «undefinedValid 30 min».
  - The header "9 رسايل × عربي + إنجليزي = 18 قالب متوافق عليه" is missing.
  - The محايد/مؤنث/مذكر voice switch is missing.
- D8 · O-03 / S-11 · 5 "WhatsApp · every message · Arabic" and "· English": the reminder uses #10486 at «8:12 ص» (#10486 was delivered 11:46 ص), so it should be #10477. The cancelled bubble uses #10486 at «11:40 ص», so it should be #10445.
- D9 · AC-38 / DS-20 · 1 "ConfirmationTimeline preview" EN is missing "Read" and "Confirmed / Cancelled (→ Restored within 30 min) / No reply".
- D10 · AC-39 / S-04 · 5 "Home · desktop" footer is missing "من إحنا · الخصوصية · الشروط".
- D11 · AC-47 / B-12 · file 7 "Merchants", "Order lookup (new)", "Integrations" (undelivered list), "Audit log (new)", "Adjustment approvals" and "Abuse cases" have no empty, loading, error or offline states.
- D12 · AC-18 / SD-08 · 2 "Product page · fashion · English" has «Every governorate» and «2 to 4 days». 2 "Product page · fashion · Arabic" has «شحن 2 لـ 4 أيام». 5 "Home" and "Home · English" trust strips have «2 لـ 4 أيام» / «2 to 4 days». 4 "Design: regenerate…" has «Cash on delivery across Egypt».

P3
- D13 · AC-36 · 15 px is still used outside t-ui in shared CSS (`.tl b`, `.toast`, `.cust dl`) and in 2 inline places in file 2.
- D14 · AC-22 · 2 "Checkout · Saudi Arabia · phone, unserved city…" WhatsApp time «4:05 م» is later than "now".
- D15 · AC-48 · 3 "Top up · paid" balance 1,740 has no "سيناريو:" caption.
- D16 · O-04 / SD-04 · 2 "Order placed · desktop" (فولت) phone «011 2233 4489». It should be 012 9876 5432 (طارق نبيل), the same as "Checkout · desktop".
- D17 · O-05 / SD-03 · no caption names the voice of فولت or بيت العسل.
- D18 · O-06 · the fee-history row "تنبيه الرصيد 100 ← 150" says كريم الشاذلي in 7 "Fee settings" and "Audit log", but منى زكي in 7 "Protection limits, WhatsApp cost, top-up fee settings".
- D19 · O-07 · the #10452 review is published as «نهى · القاهرة» (6 "Products · reviews"), but #10452's customer in 3 "Orders · Arabic phone" is أحمد فتحي · الجيزة · المهندسين.
- D20 · O-08 · 8 "SH-07 Command palette · desktop" shows #10489 at «1,148 ج.م». It should be 799.
- D21 · T222 · 13 "SL-02" «من موقعك»; 6 "Shipments" «اشحن طلبات مؤكدة»; 1 "ERPScanStation preview" «اعتمد».

## 4. Fix prompt (send to Duet)

```text
RETEST FIXES · MASTER MESSAGE (keep everything else as is; what-if frames keep the "سيناريو:" caption)
AC-26  File 5 "Store pages · about, privacy, terms", terms section "الرفض عند الاستلام": delete «لو رفضتها، مش بيتحصّل منك أي مبلغ.» and show only the setting-bound sentence "رفض الشحنة عند الباب: من غير أي مصاريف." (after "من حقك تعاين الشحنة قبل ما تدفع.").
AC-27  File 2 "Order placed · Arabic": «عدّله» → "تعديل"; «خطوة أخيرة: أكّد طلبك على واتساب» → "خطوة أخيرة: تأكيد الطلب على واتساب"; «بنشحن بعد ما تأكد» → "بنشحن بعد التأكيد"; «لو مأكدتش» → "لو الطلب ما اتأكدش"; «اتأكد إن واتساب شغال» → "لازم واتساب يكون شغال على الرقم ده".
AC-27  File 5 "Category listing", "Listing · filter sheet" (both buttons), "Category listing · desktop": «امسح الفلاتر» → "مسح الفلاتر". File 4 "Design: store type and address fields", محايد row example: «امسح الفلاتر» → "مسح الفلاتر". File 1 intro text: 'offers "امسح الفلاتر"' → 'offers "مسح الفلاتر"'.
SW-10/S-10  File 5 "Review page" (all 3 frames): «طلب #10489 · اتسلّم 16 ديسمبر» → "طلب #10452 · اتسلّم 15 ديسمبر" and product "تيشيرت قطن بيزك".
AC-37  Replace the 🔊 emoji with the speaker SVG icon (aria-label "صوت") in file 1 "ERPScanStation preview", file 8 "SH-05 Phone shell", file 9 "OP-07 Scan station", "OP-13 Stocktake", "AP-09 Returns", "AP-10 Branch transfer", file 13 "PI-07 Goods receipt (phone)", "PI-11 Stock count". Replace the "✕" text in chips with the close icon.
T222  Quantity prices never use "شريحة/شرايح": file 2 "SL-20" «الشريحة 6–15» → "من 6 لـ 15 قطعة"; file 6 "SL-18" «3 شرايح» → "3 مستويات كمية", «+ أضف شريحة» → "+ أضف كمية", «خلّي الشريحة التانية تبدأ من 6» → "خلّي المستوى التاني يبدأ من 6", «الشريحة 6–15 مش أرخص من 1–5» → "سعر 6–15 مش أرخص من 1–5", «الشرايح بتبدأ من 1» → "الكميات بتبدأ من 1"; file 13 "SL-19" «+ أضف شريحة» → "+ أضف كمية"; "SL-21" «سعر الشريحة 165» → "سعر الكمية 165".
AC-48  File 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending": renumber the card-pending example from #10491 to "#10493" (#10491 is the 01b manual order). File 3 "Top up · paid": add caption "سيناريو: شحنت 500 ج.م" above «رصيدك دلوقتي 1,740 ج.م».
DS-24  File 1 "WhatsAppTemplates preview":
  - Use the SD-10 order for each type, AR and EN: confirm #10486, reminder #10477, confirmed #10486, cancelled #10445, auto-cancel #10440, shipped #10461, delivered #10452, returned #10449.
  - Remove the literal "undefined" before "Valid 30 min".
  - Add the header "9 رسايل × عربي + إنجليزي = 18 قالب متوافق عليه".
  - Add the small voice switch that shows one message in محايد / مؤنث / مذكر.
S-11   File 5 "WhatsApp · every message · Arabic" and "· English": reminder → #10477 at "8:12 ص" / "8:12 AM"; cancelled → #10445 at "11:40 ص" / "11:40 AM".
AC-38  File 1 "ConfirmationTimeline preview", EN column: insert "Read 11:50 AM" and "Confirmed / Cancelled (→ Restored within 30 min) / No reply 11:58 AM · EGP 15 charged · tier 500–2,000 · on EGP 749" between "Message delivered" and "Revealed (if it happens)"; keep the countdown example as a note.
AC-39  File 5 "Home · desktop" footer: show all six links "من إحنا · الخصوصية · الشروط · الشحن والاسترجاع · تواصل معانا · تتبّع الطلب".
AC-47  File 7: add empty, loading, error and offline states for "Merchants" (filter with no results), "Order lookup (new)" ("مفيش طلب بالرقم ده في المتجر ده"), "Integrations" undelivered list ("كل الرسايل وصلت النهارده"), "Audit log (new)", "Adjustment approvals" ("مفيش تسويات مستنية موافقة"), "Abuse cases".
AC-18  File 2 "Product page · fashion · Arabic" «شحن 2 لـ 4 أيام \| لـ 25 محافظة» → "شحن لـ 25 محافظة · 2 لـ 6 أيام"; "Product page · fashion · English" «Every governorate» / «2 to 4 days» → "Ships to 25 governorates · 2 to 6 days"; file 5 "Home" and "Home · English" trust strip «2 لـ 4 أيام» / «2 to 4 days» → "2 لـ 6 أيام" / "2 to 6 days"; file 4 "Design: regenerate, undo, unsaved, contrast, language" «Cash on delivery across Egypt» → "Cash on delivery · Ships to 25 governorates".
AC-36  Move `.tl b`, `.toast`, `.cust dl` and the 2 inline font-size:15px in file 2 to the t-ui class (15/24) or to 16 px.
AC-22  File 2 "Checkout · Saudi Arabia · phone, unserved city…": WhatsApp time «4:05 م» → "12:05 م".
SD-04  File 2 "Order placed · desktop" (فولت): «011 2233 4489» → "012 9876 5432".
SD-03  Add one caption naming the voice of فولت and of بيت العسل (e.g. "فولت: مذكر · بيت العسل: محايد") on their first frame in files 2 and 5.
A-04   File 7 "Protection limits, WhatsApp cost, top-up fee settings": the history row "15 ديسمبر · 6:02 م · تنبيه الرصيد 100 ← 150 ج.م" is by "كريم الشاذلي" (same as "Fee settings" and "Audit log").
M-25   File 6 "Products · reviews (التقييمات)": the #10452 review name must match its customer; publish as "أحمد · الجيزة" (or change #10452's customer to نهى in file 3).
SD-10  File 8 "SH-07 Command palette · desktop": #10489 «1,148 ج.م» → "799 ج.م".
B-13   File 6 "Shipments" «اشحن طلبات مؤكدة» → "اعمل شحنة للطلبات المؤكدة"; file 13 "SL-02" «من موقعك» → "من متجرك الإلكتروني"; file 1 "ERPScanStation preview" «اعتمد» → "وافق".
```

## 5. Counts

Pass 38 · Partial 9 · Fail 1 · Wrong 0
