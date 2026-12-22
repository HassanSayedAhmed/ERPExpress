# Message 05: integrations hub, marketplaces, reports and dashboards

Send after Duet has finished message 04. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 05 (6th of 8): INTEGRATIONS, MARKETPLACES, REPORTS AND DASHBOARDS

CONTEXT
- Integrations: one catalog where an account connects payment (for its own customers), carriers, marketplaces, accounting export, e-invoicing, SMS/email, ad pixels, webhooks and API keys, and a no-code "custom connector" for any REST service. Every connection has a test, a sandbox/live switch, health, logs and a retry queue. All screens are generated from the connector definition, so a new connector needs no new screen.
- Marketplaces at launch (open source, documented APIs): WooCommerce, Magento Open Source, PrestaShop, Bagisto, Odoo Community. Amazon.eg, Noon and Jumia come later (they need a seller account).
- Reports: ready-made trusted reports per service, a no-code report builder, dashboards per role, a governed KPI library (one definition per number), schedules to WhatsApp/email, and an export centre.
- Where to draw: NEW file 11 "Integrations & marketplaces" and NEW file 12 "Reports & dashboards" (workspace shell from file 8). Platform-level integrations go in file 7. The existing file 6 "Reports" page becomes the "ملخص المتجر" dashboard (RP-06) for لمسة.
- Use file 1: MappingTable, DataList, ConditionBuilder, ChartCard (RTL rules + "اعرض كجدول"), KPI tile, HelpPopover, EmptyState, ConfirmDialog.

RULES
R1 Two Paymob roles must never look alike: "شحن المحفظة" (platform, admin only) vs "استلام فلوس عملائك بالكارت" (the account's own Paymob/Kashier). Different names, icons and places.
R2 Nothing is written to the other side before the user confirms a dry run. Stock is always owned "هنا".
R3 Imported orders: the order fee is charged when the merchant accepts the imported order (marketplace schedule: 5 / 15 / 30 on products after discount). If WhatsApp confirmation is switched on for an imported order, the storefront rules apply.
R4 A marketplace connection cannot point at the account's own storefront domain on our platform.
R5 Logs and payload viewers mask personal data. Secrets are shown once.
R6 Reports respect the user's role scope and the customer-data rule (no name or phone of an unconfirmed order in any report or export). Exports are watermarked with user and time.
R7 One definition per number (KPI library). Example: "نسبة التأكيد = الطلبات اللي اتأكدت ÷ (الطلبات اللي رسالتها وصلت + المدفوعة بالكارت)".
R8 Heavy reports run in the background and notify when ready; dashboards isolate a failing widget.

SAMPLE DATA (today الأربع 16 ديسمبر 2026, now 1:20 م)
- فولت connections: Paymob "استلام فلوس عملائك بالكارت" (شغال · حقيقي) · بوسطة (شغال · حالته "فيه مشكلة": 3 webhooks فشلت) · WooCommerce "shop.voltdeals.com · WooCommerce 9.4" (مربوط من 10 ديسمبر) · منظومة الفاتورة الإلكترونية (شغال) · Odoo, Magento, PrestaShop, Bagisto: مش مربوطة · SMS: مش مربوط · WhatsApp: "رقم المنصة · بيتظبط من الإدارة".
- WooCommerce test result: "اتوصلنا بـ shop.voltdeals.com · WooCommerce 9.4 · 218 منتج · 1,940 طلب".
- Dry run: "212 اتربطوا بالـ SKU · 6 مش موجودين هنا · 4 مش موجودين هناك · 3 SKU مكرر".
- Health WooCommerce: نسبة النجاح 99.2% آخر 24 ساعة · زمن الرد 420 مللي ثانية · آخر مزامنة 1:12 م. Conflicts 2: "سعر موبايل نوفا 12 · هنا 14,499 / هناك 14,299 · المرجع: هنا". Retry queue: 3.
- Imported order #3181 · ماركت بليس · WooCommerce · رقمه هناك WC-88213 · سماعة نوفا بودز ×1 · 1,198 + شحن 50 = 1,248 · قبلته نهى الشربيني 11:05 ص · رسوم الطلب 15 ج.م (جدول ماركت بليس · الشريحة محسوبة على 1,198) · "اتحدّث هناك ✓".
- Custom connector draft: "سريع إكسبريس · شركة شحن محلية". Webhook: "طلب اتأكد → https://erp.example.com/hooks". API key: "مفتاح التقارير · قراءة بس · بيخلص 16 مارس 2027".
- Reports, لمسة (last 30 days, same as the master sheet): 412 طلب → 322 اتأكد → 318 اتشحن → 293 اتسلم / 25 مرتجع (7.9%). Returns by governorate: القاهرة 6 · الإسكندرية 5 · الجيزة 4 · الغربية 4 · أسيوط 3 · الشرقية 3 (= 25).
- Reports, فولت (ديسمبر لحد النهارده): المبيعات 1,284,000 = المتجر 642,000 + مناديب المبيعات 498,000 + ماركت بليس 144,000 · أعلى من نفس الفترة الشهر اللي فات 12% · نسبة التسليم من أول مرة 87% · فلوس مع المناديب 15,080.
- Schedule: "ملخص المبيعات اليومي · كل يوم 9:00 ص · واتساب · شريف منير · PDF". Export: "كل الشحنات · ديسمبر · Excel · جاهز · بيتمسح بعد 7 أيام".

INTEGRATIONS (file 11 unless noted)
IN-01 Catalog: category tabs (الدفع لعملائك · شركات الشحن · متاجر وماركت بليس · الفاتورة الإلكترونية · رسايل SMS وإيميل · إعلانات · محاسبة خارجية · مطوّرين), search, connector cards (logo, "بيعمل إيه لمتجرك" line, status, countries); empty state "لسه ما ربطتش حاجة · ابدأ بشركة شحن"; a card locked because its service is off.
IN-02 Connector setup (generated form, e.g. بوسطة): fields with "تلاقيه فين" help + small screenshot hint, تجربة / حقيقي switch, "اختبر الاتصال"; states testing, connected, failed (cause + how to fix), needs update.
IN-03 Status and field mapping (carrier): MappingTable carrier statuses ↔ our 19 statuses, unmapped warning blocks live, sample payload preview.
IN-04 Connector health: success rate, response time, last errors, alert threshold, "يعني إيه" per metric; states healthy / فيه مشكلة / واقف (بوسطة shows فيه مشكلة).
IN-05 Logs: filter by reference / status / date, request-response viewer with masked data; empty and retention note.
IN-06 Retry queue: 3 rows with attempts and next retry, "جرّب دلوقتي", "تجاهل" with reason, bulk; empty "مفيش حاجة واقفة"; explanation of automatic retries.
IN-07 Custom connector builder ("سريع إكسبريس"): steps (الدخول · العناوين · شكل الطلب · قراءة الرد · الصفحات · تجربة), test-call panel, versions; states draft / active / retired / test failed; sample templates (شركة شحن · SMS).
IN-08 Webhooks: list, add sheet (URL + events), secret shown once, test send, delivery history; failing endpoint state; event catalog with sample payloads.
IN-09 API keys: list, create sheet (الصلاحيات بكلام بسيط, expiry), shown-once dialog, usage; expired / revoked.
IN-10 Platform admin › Integrations (file 7, update the existing frame): platform WhatsApp number, Paymob for wallet top-ups, email/SMS, e-invoice; NEW table "صحة الربط عند الشركات" (account · connector · status · last error).
IN-11 Live-switch confirmation: ConfirmDialog "هتحوّل Paymob للتشغيل الحقيقي · الطلبات الجاية بالكارت هتتحصّل فلوس حقيقية في حسابك".
IN-12 Catalog › "متاجر وماركت بليس": 5 platform cards with "بيزامن إيه" chips (منتجات · مخزون · أسعار كميات · طلبات · عملاء · فواتير — Odoo only), WooCommerce shows "مربوط · shop.voltdeals.com"; 3 "قريبًا" cards (Amazon.eg · Noon · Jumia) with "محتاج حساب بائع".
IN-13 Marketplace connect wizard: 1 بيانات الاتصال → 2 اختبار (the WooCommerce result) → 3 مين المرجع → 4 مراجعة قبل الربط → 5 ابدأ الربط; Odoo adds a step "مين ماسك الحسابات: إحنا ولا Odoo"; states read-only key, version not supported, test failed (cause + fix), R4 error "ده دومين متجرك عندنا · مينفعش تربطه كماركت بليس".
IN-14 Field ownership "مين المرجع": rows per field group with a two-option switch (هنا / هناك) and an effect line; stock row locked "المخزون دايمًا من هنا".
IN-15 Product linking & dry run: the 4 groups with counts, per-row and bulk actions, "ابدأ الربط"; large catalog progress with pause/resume; note "مفيش حاجة هتتكتب قبل ما توافق".
IN-16 Mapping set: tabs (الأقسام · الخصائص · الدفع · الشحن · الضرايب · الحالات · الأماكن) with "افتكر ده"; tier note "لو المنصة مش بتدعم أسعار الكميات، بنبعت السعر الأساسي"; unmapped blocks live.
IN-17 Sync dashboard & conflicts: last sync per entity, delay, queue, failed write-backs, the 2 conflicts (هنا vs هناك, المرجع, "خلّي اللي هنا" / "خلّي اللي هناك"), broken links; all-in-sync state "كله متزامن".
IN-18 Imported order panel on the order page (فولت order #3181): channel chip "ماركت بليس · WooCommerce", source number WC-88213 with link, write-back status, fee line (R3); state write-back failed + "جرّب تاني".

REPORTS AND DASHBOARDS (file 12)
RP-01 Reports library: groups per service, search, favourites, tabs "جاهزة · بتاعتي · متشاركة"; one-line description per report; empty "بتاعتي" teaches the builder.
RP-02 Report viewer "المرتجع حسب المحافظة" (لمسة): filter bar, scope chip, chart + table toggle, drill-down ("اضغط على أي عمود علشان تشوف التفاصيل" → the 6 orders of القاهرة, confirmed data only), export, schedule, "آخر تحديث 1:15 م", definitions panel; states loading, no data for these filters, too big "هنجهّزه ونبعتلك إشعار", no permission.
RP-03 Report builder: source picker (الطلبات · الشحنات · الفواتير · المخزون · القيود …), grouped searchable fields, drop zones (صفوف · أعمدة · قيم · فلاتر), calculated field, chart picker, live preview; build "المبيعات حسب القناة والشهر" for فولت; steps 1–4; "ابدأ من تقرير جاهز"; states invalid formula, too many rows, unsaved.
RP-04 Calculated field editor: functions with Arabic examples, field picker, test value; "متوسط قيمة الطلب = المبيعات ÷ عدد الطلبات"; error with a fix hint.
RP-05 Pivot view: rows / columns / values, totals, expand/collapse (channel × month).
RP-06 Dashboard viewer: (a) لمسة "ملخص المتجر" (the existing file 6 Reports content moved into widgets: 412 → 322 → 318 → 293, fees 4,645); (b) فولت owner dashboard with the channel split and 87%; global filters, TV mode for the dispatch room; one widget in error state while the others work.
RP-07 Dashboard builder: widget gallery, drag grid, widget settings, assign to roles, suggested dashboards per role.
RP-08 KPI library: metric cards (definition in words, "إزاي بنحسبها", owner, where used) for نسبة التأكيد (R7), نسبة المرتجع, فلوس مع المناديب, نسبة التسليم من أول مرة, تكلفة التوصيل للطلب, متوسط قيمة الطلب.
RP-09 Schedules: list, schedule sheet (frequency, time, channel, recipients, format) with message preview, run history, failed run with cause.
RP-10 Export centre: jobs with status (شغال · جاهز · فشل), download, expiry, watermark note.

ACCEPTANCE CHECKS
Q-01 "شحن المحفظة" and "استلام فلوس عملائك بالكارت" never share a screen, label or icon.
Q-02 Every connector frame has test, sandbox/live, health and logs reachable in ≤ 2 clicks.
Q-03 The dry run happens before "ابدأ الربط"; stock ownership is locked to "هنا".
Q-04 #3181 shows fee 15 on 1,198 with the marketplace schedule name.
Q-05 Amazon.eg, Noon, Jumia appear only as "قريبًا".
Q-06 Returns by governorate sum to 25; فولت channels sum to 1,284,000.
Q-07 No report, export or log shows a name or phone of an unconfirmed order.
Q-08 Every chart follows the RTL rules and has "اعرض كجدول".
Q-09 Every list has empty, loading, error and no-permission states.

REQUIRED REPLY FORMAT
1. Table: ID (IN-01 … IN-18, RP-01 … RP-10) | Done / Partly / Not done | file and frame captions created.
2. Q-01 … Q-09 Pass / Fail.
3. Screen count per file (6, 7, 11, 12) and total.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. If not finished, end with "continue from ID X".
```
