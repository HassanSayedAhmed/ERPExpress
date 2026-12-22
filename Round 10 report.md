# Round 10 report · everything is configured

Source: `specs/duet/12-everything-configured.md` (R10-01 to R10-29), with the constitution (Principles XVI and III), `specs/010-configuration-engine/spec.md` and `settings-catalog.md`. Done on top of main `bb3b913`, after rounds 8 and 9 (see their reports), in the same branch.

| ID | Done / Partly | Frames added or changed |
|---|---|---|
| R10-01 | Done | Page 1 new card SettingRow: 6 states (عادي · خاص بالشركة دي · مقفول · مجدول من 1 يناير · مستني موافقة تانية · قيمة غلط), Arabic and English |
| R10-02 | Done | Page 1 new card SourceChip «جاية من»: the 6 levels, and the panel with the value at each level, «اللي شغال» and "ارجع للموروث" |
| R10-03 | Done | Page 1 new card LockedSetting: value, lock, "بيتحكم فيها مدير المنصة", "اطلب تغيير" |
| R10-04 | Done | Page 1 new card EffectBox: what changes, companies and users, what stops, "من يوم", "سبب التغيير (مطلوب)"; save disabled until the reason is written |
| R10-05 | Done | Page 1 new card ClosedFeature: page style and locked card with "اطلبها" |
| R10-06 | Done | Page 1 new card DataMode: مخفي · جزئي · ظاهر, each with its own icon and word |
| R10-07 | Done | Page 7 PA-07 board redrawn: 12 catalogue groups with counts, level switch, «جاية من» column; frames «بيانات العملاء», «تأكيد الطلبات», «التوصيل والدفع عند الباب» drawn in full; search "كود"; no results; company level "غيّر لـ 12 شركة"; states. Fixed rules box lists exactly the 4 rules |
| R10-08 | Done | Page 7 new board PA-08 setting editor: value at each level (مصر 3 · توزيع الصفا 5 → "القيمة دلوقتي 5 · جاية من: الشركة"), "اقفلها من المستوى ده", third choice «الأدمن والمنفّذ», "المسموح من 1 لـ 5", last 3 changes with "رجّع القيمة دي"; frames reason empty, invalid value, scheduled from 1 January, restore dialog. The round 9 editor board stays, with the 12 groups behind it |
| R10-09 | Done | Page 7 new board PA-10 «ملفات التعاقد»: table 1,345 / 31 / 14 / 1 = 1,391, buttons ملف جديد · انسخ · قارن بين ملفين; frames list, compare (7 differences only), «قرّب يخلص» 30 days before; states |
| R10-10 | Done | Page 7 new board PA-11 «متجر + ERP»: tabs الخدمات (switch per service and per screen or step), الحدود (each with «من غير حد»), الأسعار ("الأرقام أمثلة", 0 allowed), المدة (جدّد · انقل للملف الافتراضي · للقراية بس), and the save dialog "طبّق على: كل الشركات (31) · الشركات الجديدة بس · شركات أختارها" |
| R10-11 | Done | Page 7 new board PA-12 فولت tab «الإعدادات»: profile line, "2 إعدادات خاصة بالشركة دي", "اتفرّج كأنك الشركة", 12 groups with SettingRow, filters الكل · خاص بالشركة دي · مقفول; "غيّر الملف" summary with what is closed and used in red and a tick to confirm; states |
| R10-12 | Done | Page 7 new board PA-12 card «بيانات العملاء قبل التأكيد»: لمسة مخفي · تك زون جزئي (الاسم والموبايل) · ستايل هاوس ظاهر · مستني موافقة تانية · سيناريو: السعودية (جزئي and ظاهر disabled) · ستايل هاوس alert 41% vs 18%, 23 points |
| R10-13 | Done | Page 7 new board PA-13: 3 scenario frames (وليد صبري 20,000 ج.م blocks it; after custody settlement with 900 ج.م instead of 1,140 and the choices; closing «المخزون والمشتريات» names the 2 dependent services with "اقفلهم كلهم") |
| R10-14 | Done | Page 7 new board PA-14 «سجل الإعدادات»: list with filters and "رجّع القيمة دي", restore company to a date, scheduled change with "إلغاء الجدولة"; states |
| R10-15 | Done | Page 7 new board PA-15 «طلبات التغيير»: لمسة and فولت waiting, one approved and one rejected answer, reject dialog with a note; states |
| R10-16 | Done | Page 7 new board PA-16 «أنواع النشاط»: the 6 templates of ER-12 with services open and companies (total 1,391), "نوع جديد"; editor «عيادة» tab الكلام with العميل → المريض and a live menu preview; states |
| R10-17 | Done | Page 3 new board "سيناريو: بيانات ظاهرة" ستايل هاوس #20944: phone and desktop, نورهان سامي · 010 2456 7788 · مكرم عبيد, 749 + 50 = 799, chip "لسه متأكدش", اتصل · أكّد الطلب · إلغاء الطلب, no «كشف», "اعمل شحنة" disabled with "أكّد الطلب الأول" |
| R10-18 | Done | Same board: dialog "تأكد الطلب بنفسك؟" (15 ج.م, شريحة على 749, 8,420 ← 8,405), result "مؤكد · من المتجر" with "أكّده المتجر · منى علي · 1:20 م · اتخصم 15 ج.م" and no WhatsApp timer, balance not enough ("اشحن عشان تأكد"), "العميل أكّد في نفس اللحظة · اتخصمت مرة واحدة" |
| R10-19 | Done | Page 3 new board "سيناريو: بيانات جزئية" تك زون #88320: كريم عادل · 011 3344 5566, المنطقة والشارع "يظهر بعد التأكيد", 1,250 + 60 = 1,310, 15 ج.م; frames before 6 hours (أكّد الطلب, كشف waiting) and after 6 hours without a reply (أكّد الطلب and كشف) |
| R10-20 | Done | Page 3 new board: orders lists for ستايل هاوس (ظاهر) and تك زون (جزئي), filter «مؤكد · من المتجر», search on a hidden field with its message, 4 states |
| R10-21 | Done | Page 2: the first privacy line added above the order button in the لمسة checkout frames (Checkout, errors, coupons, states, submit errors, city, card payment, product form) and the English one in the English checkout; new board with the 3 lines in Arabic and English |
| R10-22 | Done | Page 8 SH-12: 3 new frames with SettingRow (company-editable), LockedSetting (كود الاستلام) and an implementer-only row; «اطلب تغيير» form (الإعداد · القيمة دلوقتي · عايزها إيه · ليه) and "الطلب وصل لمدير المنصة" |
| R10-23 | Done | Page 8 SH-03: frame with المبيعات closed (item gone, locked-card scenario). SH-07: palette search «عروض» with "الخدمة دي مش متاحة في حسابك", and the old-link page |
| R10-24 | Done | Page 6 team permissions: "يكشف البيانات · تأكيد الطلب من المتجر" as one permission, and the role line. Store settings: read-only row "بيانات العملاء قبل التأكيد · مخفي" in the LockedSetting style |
| R10-25 | Done | Page 14 ER-01: frame with closed services in both styles. ER-11: new step "الخدمات" with "ملف التعاقد: متجر + ERP" first and services outside it locked. ER-12: title and menu item now «أنواع النشاط», same 6 names as PA-16 |
| R10-26 | Done | Page 9 AP-02: courier frame "الإعدادات اتحدّثت · هتمشي من المشوار الجاي". OP-20: every row now shows «جاية من» and "آخر تعديل"; admin-only rows (الوضع, كود الاستلام, طرق الدفع عند الباب, صورة مع البواب, الموقع) are LockedSetting rows with "اطلب تغيير" |
| R10-27 | Partly | Changed: OP-20 (5 admin-only rows made read-only, as above); page 6 WhatsApp messages (التذكير and الإلغاء التلقائي are «الأدمن بس», now read-only); page 6 team (daily reveal limit offers «من غير حد»); page 6 store settings (customer-data row); page 14 ER-11 (services outside the profile locked). Not reviewed screen by screen: the settings screens of pages 4, 10, 11, 12 and 13 |
| R10-28 | Done | Page 7: the settings footer menu now has the 5 pages on every settings board (الاختيارات والحدود · ملفات التعاقد · أنواع النشاط · طلبات التغيير · سجل الإعدادات; «طرق الدفع عند الباب» opens from الاختيارات والحدود). Page 8 SH-15: same 5 pages, palette search «إعداد» lists them. PA-01: task "2 طلبات تغيير إعدادات مستنية ردك" |
| R10-29 | Done | Spec: new section "Everything is configured (22 December 2026)" (concept, 6 levels, contract profiles, 3 customer-data modes, closing and opening, 4 fixed rules). The 4 older "always hidden" lines now say hidden by default, set by the platform admin for each company. Screen count 457. The design system README says the same |

## Before export
- Every لمسة frame still hides customer data before confirmation. No existing لمسة frame was changed except the privacy line.
- Every mode shows one fee and no shipment before confirmation.
- Only the 4 fixed rules are shown as fixed, with the same words in page 7, page 1 and the spec.
- Counts agree: 1,345 + 31 + 14 + 1 = 1,391 (PA-10 and PA-16).
- Every new list has the 4 states (فاضية · بتحمّل · خطأ · من غير نت). FN-08 «مدفوعات عند الباب» from round 9 also got them.
- No raw dropdowns and no task codes inside the new frames.

## Differences from main outside this message
- The «طرق الدفع عند الباب» item left the settings inner menu (round 9 had 6 items), because round 10 lists 5 pages. The page still exists and opens from الاختيارات والحدود.
- PA-16 uses the ER-12 template names (تجارة ملابس أونلاين · إلكترونيات · أغذية وتجميل · متجر عام · توزيع وجملة · شركة توصيل داخلي).
- Heights of new and changed frames are estimated, not measured: no browser could be installed here.
