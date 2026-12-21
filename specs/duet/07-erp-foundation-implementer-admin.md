# Message 07: ERP setup, implementer console and platform admin (ERP)

Send after Duet has finished message 06. This is the last message of round 6. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 07 (8th of 8, last): ERP SETUP, IMPLEMENTER CONSOLE AND PLATFORM ADMIN

CONTEXT
- The product must let implementers and functional consultants configure each client account WITHOUT code: which services are on, company/branch/warehouse structure, roles and permissions down to fields and records, custom fields and form layouts, document numbering, approval workflows, notifications, imports, and a sandbox where they prepare changes and promote them to production after the owner approves.
- Paid services are billed monthly from the SAME prepaid wallet (no subscription, no card on file) and appear on the one platform invoice. A service the wallet cannot pay becomes "موقوف لعدم الرصيد": read-only (view and export), back on automatically after a top-up. Order fees are always paid before service charges.
- The platform admin gets the ERP view across all accounts: companies, services and prices, partners and implementers, and one operations overview of stores, branches, vendors, sales and agents.
- Where to draw: NEW file 14 "ERP setup & implementer console" (workspace shell for account settings; implementer shell SH-14 with the yellow sandbox badge). Platform admin pages go in file 7 inside the admin shell SH-15 (#102a43, "إدارة المنصة").
- Use file 1: TreeView, PermissionMatrix, FormBuilder field types, ConditionBuilder, DataList, DocumentPage, ApprovalBar, SandboxBadge, SupportMode banner, ModuleState banner, SetupChecklist, KPI tile.

RULES
R1 Configuration before code: every client need is a setting, a field, a workflow or a template. No screen says "اطلب من المبرمج".
R2 Implementers see only the accounts assigned to them, for a set period; the owner can revoke access any time; every implementer action is in the audit log.
R3 Sandbox data is configuration plus masked sample data; real shopper data never appears there.
R4 Before turning a service on, the owner sees: monthly price, the charge for the rest of this month (pro-rated by day), the wallet balance and the next charge date (the 1st).
R5 Account statuses: لسه بيجهّز · شغال · متوقف مؤقتًا (by the account) · قيد المراجعة (by the platform, with a reason). Service state: شغالة · مش شغالة · موقوف لعدم الرصيد. Never "اشتراك" or "منتهي الاشتراك".
R6 Every admin action affecting an account needs a reason and goes to the audit log; entering an account as support shows the SupportMode banner with the reason and an end time.
R7 Audit "before → after" never shows shopper personal data; it shows a reference instead.

SAMPLE DATA (today الأربع 16 ديسمبر 2026, now 1:20 م)
- فولت services ("الخدمات اللي شغالة عندك"), sample prices: المتجر الإلكتروني "رسوم على كل طلب" · الحسابات "شغالة · 2 مستخدم × 150 = 300 ج.م في الشهر" · المخزون والمشتريات "3 × 120 = 360" · التوصيل ومناديبي "6 مناديب × 40 = 240" · المبيعات والمناديب "2 مندوب × 120 = 240" · التقارير "مجانًا مع أي خدمة" · الربط "مجانًا" · الدعم والشكاوى "مش شغالة · 200 ج.م في الشهر". Total "1,140 ج.م في الشهر · الخصم الجاي 1 يناير 2027 · رصيدك 2,310 ج.م يكفي". Turning on الدعم والشكاوى today: "200 × 16 ÷ 31 = 103.23 ج.م للأيام الباقية من ديسمبر".
- What-ifs: "سيناريو: الرصيد مش هيكفي" → "رصيدك مش هيكفي رسوم الخدمات يوم 1 يناير · محتاج 1,140 ج.م · رصيدك 600 ج.م · اشحن المحفظة"; "سيناريو: موقوف لعدم الرصيد" on الحسابات.
- Structure: فولت → شركة فولت للإلكترونيات (one legal entity, so hidden in the UI) → فرع المعادي (مخزن المعادي · مخزن التجمع) · فرع الإسكندرية (مخزن سموحة).
- Roles: المالك · المحاسب · أمين المخزن · الموزّع · مسؤول الطلبات · مدير المبيعات · مندوب مبيعات · مندوب توصيل. People as in message 02.
- Custom fields: on "عميل جملة": "يوم الزيارة المفضل" (قايمة: السبت … الخميس · ظاهر لمناديب المبيعات); on product: "الضمان بالشهور" (رقم).
- Numbering: فاتورة · فرع المعادي "MAD-{السنة}-{#####}" → الجاي MAD-2026-00043 · gap log "MAD-2026-00039 اتلغى قبل الحفظ · اتسجل".
- Workflow: "أي أمر شراء فوق 50,000 بيروح لنهى الشربيني (المالية) · لو ما ردتش في 24 ساعة بيروح لشريف منير" · نسخة 2 شغالة · نسخة 1 متقفلة.
- Audit samples: "نهى الشربيني وافقت على PO-2026-0117 · 14 ديسمبر 3:12 م" · "داليا مراد (منفّذة) ضافت حقل «يوم الزيارة المفضل» في بيئة التجربة · 15 ديسمبر 11:40 ص".
- Import: "استيراد المنتجات · 212 صف · 209 سليمين · 3 فيهم أخطاء".
- Implementer داليا مراد (شركة النخبة للتنفيذ). Her accounts: فولت (شغال · 100% · اشتغل 1 ديسمبر · صلاحيتك لحد 31 ديسمبر) · مخبز الريف (بيئة تجربة · 60% · التشغيل 10 يناير 2027 · template أغذية وتجميل) · توزيع الصفا (بيئة تجربة · 70% · التشغيل 20 يناير 2027 · template توزيع وجملة). توزيع الصفا sandbox changes waiting: 7 (2 حقول · 1 سير عمل · 4 صلاحيات).
- Platform: 1,391 شركة · 1,416 متجر · 46 شركة شغالة بخدمات ERP. Partner شركة النخبة للتنفيذ: 3 منفّذين · 11 شركة. Operations overview today: مناديب توصيل شغالين 318 · فلوس مع المناديب في كل الشركات 1.92 مليون ج.م · مناديب مبيعات 74 · طلبات مناديب المبيعات 214 · موردين 2,140 · فروع 163 · متاجر 1,416. Platform books: أرصدة محافظ التجار (التزام) 2.84 مليون ج.م · إيراد رسوم الطلبات ديسمبر لحد النهارده 2.04 مليون ج.م. Keep the existing file 7 numbers (9,330 اتأكدت النهارده · متوسط 13.8 ج.م) unchanged.

ACCOUNT SETUP (file 14, workspace shell, owner/implementer)
ER-01 Services catalog "الخدمات اللي شغالة عندك": ModuleCards (بيعمل إيه · محتاجة إيه قبلها · الحالة · السعر), total and next charge; turn-on sheet with R4 numbers; turn-off note "البيانات بتفضل موجودة للقراية"; the two what-ifs; pending request state.
ER-02 Company, branches and warehouses: TreeView + form, map pin, manager; diagram "شركة ← فرع ← مخزن"; empty state that teaches; duplicate-code error.
ER-03 Users and roles: role list, PermissionMatrix (service × action), field rules, record scope, invite sheet, "اتفرّج كأنك رامي عزت" preview; states role in use (can't delete), self-lockout "مينفعش تشيل الصلاحية دي من نفسك · انت آخر مالك".
ER-04 Custom fields: entity picker, field list, field editor (type, rules, help AR/EN, visibility per role), live form preview; archived field, used-field warning.
ER-05 Form layout editor: drag sections and fields, lock icon on required system fields, unsaved bar, hint "اسحب لترتيب الحقول".
ER-06 Numbering series: pattern builder with tokens, next-number preview, yearly reset, gap log; state series exhausted.
ER-07 Workflow and approval builder: ConditionBuilder, steps, approvers (شخص · دور · مدير اللي طالب), escalation, delegation, versions; plain summary sentence; states draft / active / retired.
ER-08 Audit trail: filters (المستخدم · الخدمة · العملية · السجل · التاريخ), before → after with masked personal data (R7), export; note "السجل ده محدش يقدر يعدّله".
ER-09 Import centre: steps 1–5 (نزّل القالب · ارفع · ربط الأعمدة · تجربة من غير حفظ · النتيجة), row errors, partial success.

IMPLEMENTER CONSOLE (file 14, implementer shell)
ER-10 Implementer home "عملائك وصلوا لفين؟": account cards (setup %, go-live date, بيئة تجربة / حقيقي badge, next recommended step), tasks (packages waiting approval, access expiring); access-expired state.
ER-11 Setup wizard (مخبز الريف): 10 steps (بيانات الشركة · الفروع والمخازن · الخدمات · دليل الحسابات · الضرايب والرسوم · الترقيم · الأدوار والمستخدمين · الأرصدة الافتتاحية · الربط · قايمة التشغيل), each with "ليه مهمة" and the default chosen; saved and resumable; step 5 open.
ER-12 Industry templates: 6 cards (تجارة ملابس أونلاين · إلكترونيات · أغذية وتجميل · متجر عام · توزيع وجملة · شركة توصيل داخلي) with "هيتضاف إيه" list before applying; applied and conflict states.
ER-13 Sandbox diff and promote (توزيع الصفا): change list with diff, colour + icon per change type, comment, "اطلب موافقة صاحب الحساب"; the owner's approval view; results promoted / failed and rolled back / conflict.

PLATFORM ADMIN (file 7, admin shell)
PA-01 Admin home "المنصة سليمة؟": task cards (حالات إساءة · تعديلات رصيد مستنية · متاجر متوقفة · شحنات محفظة فشلت · تنبيهات النظام) and KPIs (متاجر شغالة · تأكيدات النهارده 9,330 · إيراد الرسوم · تكلفة واتساب لكل طلب مؤكد); reuse the redrawn Dashboard from SH-15.
PA-02 "الشركات" (tenants): list (الحالة · المتاجر · الخدمات · المنفّذ · تاريخ التشغيل), status legend (R5), create wizard, company detail tabs (نظرة عامة · المتاجر · الخدمات · المحفظة · الفريق · المنفّذين · السجل); "قيد المراجعة" requires a reason; support entry with SupportMode.
PA-03 "الخدمات والأسعار": services with dependencies graph, monthly price per service and/or per active user or agent, optional bundles ("باقة" = set of services with one monthly price, no contract), limits, effective dates, required reason, history; links to "رسوم الطلب حسب القناة" (drawn in message 06).
PA-04 "الشركاء والمنفّذين": partner list, people, assigned accounts with access windows, performance; access-expiring alert.
PA-05 "التشغيل" operations overview: KPI tiles (the sample numbers) + table per account (stores, branches, vendors, sales, agents, cash with agents), each metric with «?» definition, drill to an account only through support mode with a reason; no-data state.
PA-06 "فلوس المنصة": the platform's own books as one account on the same accounting service: wallet balances liability, order-fee revenue, monthly services revenue, platform invoices (link to message 04's billing), top-ups and adjustments.

ACCEPTANCE CHECKS
Q-01 The words "اشتراك" and "منتهي الاشتراك" appear nowhere; "موقوف لعدم الرصيد" appears as a service state with read-only behaviour.
Q-02 Turning on a service always shows price, pro-rated amount (103.23), balance and next charge date.
Q-03 Implementer frames always show the yellow badge in sandbox and the account scope; access expiry is visible.
Q-04 No sandbox or audit frame shows a real shopper's name or phone.
Q-05 Every admin action frame has a required reason and an audit note; support entry shows the banner with an end time.
Q-06 Services total 1,140 = 300 + 360 + 240 + 240 everywhere.
Q-07 Account statuses use exactly the 4 values of R5; spelling "لسه بيجهّز".
Q-08 Every list has empty, loading, error and no-permission states; every new page has PageHeader with purpose, one primary action and «?».
Q-09 Final sweep of round 6: every new frame in files 8–14 uses the file 8 shell for its role, and all 11 rows of the 3-click table (message 02) still hold.

REQUIRED REPLY FORMAT
1. Table: ID (ER-01 … ER-13, PA-01 … PA-06) | Done / Partly / Not done | file and frame captions created.
2. Q-01 … Q-09 Pass / Fail.
3. Screen count per file (1 to 14) and the grand total after round 6.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. Update the design spec document: one section per new file (8–14) listing its screens, the components used and the rules applied.
6. If not finished, end with "continue from ID X".
```
