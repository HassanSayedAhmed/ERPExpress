# Settings catalogue · كتالوج الإعدادات

The starting list of settings, collected from specs 001–010. It belongs to [spec.md](spec.md) FR-001.

- Every value here is a **default**. The platform admin can change it, and can add new settings and list items.
- **Levels** go from general to specific: platform → market → business type → profile (التعاقد) → company → branch. «market → company» means any level between the two.
- **Who** is the default. The platform admin can always change a setting, and can open it to the implementer or the company.
- A new feature adds its rows here before release (FR-090).
- IDs never change. New rows take the next number (now 244 is the last one) and sit in their group, so numbers inside a group can jump.

## الخدمات والمميزات · Modules and features

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-001 | كل خدمة: المتجر، الحسابات، المخزون، التوصيل، المبيعات، التقارير، الربط، الدعم | switch each | by profile | market → company | الأدمن بس | 002 FR-010 |
| ST-002 | شكل الخدمة المقفولة | choice | تختفي | platform → company | الأدمن بس | 010 FR-013 |
| ST-003 | بيانات الخدمة المقفولة | choice | للقراية بس | platform → company | الأدمن بس | 010 FR-012 |
| ST-004 | حدود الخدمة: مستخدمين، فروع، مخازن، متاجر، مناديب، طلبات | limit | من غير حد | profile → company | الأدمن بس | 002 FR-011, FR-005 |
| ST-005 | وضع «شركة شحن» | switch | off | profile → company | الأدمن بس | 009 FR-076, FR-077, FR-090 |
| ST-006 | فورم الطلب في صفحة المنتج | switch | off | company | الأدمن والحساب | 001 FR-002 |
| ST-007 | بيئة التجربة | switch | on | profile → company | الأدمن بس | 002 FR-033 |
| ST-008 | الحقول والنماذج وسير العمل | switch | on with any ERP module | profile → company | الأدمن والمنفّذ | 002 FR-020–FR-023 |
| ST-140 | مهلة حفظ الشغل المفتوح لما خدمة تتقفل | limit | 15 minutes | platform | الأدمن بس | 010 Edge Cases |
| ST-141 | إعلان قفل المتجر لو خرج من التعاقد | limit | 7 days before | platform → profile | الأدمن بس | 010 Edge Cases |

## بيانات العملاء · Customer data

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-009 | بيانات العميل قبل التأكيد: مخفي، جزئي، ظاهر | choice | مخفي | company (default from profile) | الأدمن بس | 010 FR-070 |
| ST-010 | الحقول الظاهرة في «جزئي»: الاسم، الموبايل، المنطقة، الشارع | list | none | company | الأدمن بس | 010 FR-070 |
| ST-011 | المراجعة القانونية للسوق خلصت | switch | off | market | الأدمن بس | 010 FR-078 |
| ST-012 | تنبيه الإلغاء قبل التأكيد | limit | 20 points above similar companies | platform → market | الأدمن بس | 010 FR-077 |
| ST-013 | مدة مشاهدة الأدمن لبيانات طلب | limit | 30 minutes | platform | الأدمن بس | 001 FR-052 |
| ST-014 | قفل بيانات العميل عند المندوب بعد الشحنة | limit | 7 days | market → company | الأدمن والحساب | 009 FR-067 |
| ST-015 | تكرار رقم الموبايل: مدة التنبيه | limit | off until set | company | الأدمن والحساب | 009 FR-025 |
| ST-183 | مهلة مسح بيانات العميل لما يطلب | limit | 30 days | platform → market | الأدمن بس | 001 FR-081 |
| ST-224 | مدة حفظ بيانات الطلب الملغي قبل التأكيد | limit | 90 days (L-04) | market | الأدمن بس | 014 FR-044 |
| ST-225 | تنفيذ طلب مسح البيانات: الأدمن، لوحده | choice | الأدمن | platform → market | الأدمن بس | 014 FR-045 |

## تأكيد الطلبات · Order confirmation

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-016 | تأكيد واتساب لطلبات الدفع عند الاستلام | switch | on | market → company | الأدمن بس | 001 FR-010 |
| ST-017 | وقت التذكير | limit | 2 hours | market → company | الأدمن بس | 001 FR-011 |
| ST-018 | وقت «من غير رد» | limit | 6 hours | market → company | الأدمن بس | 001 FR-011 |
| ST-019 | الإلغاء التلقائي | limit | 3 days | market → company | الأدمن بس | 001 FR-011، FR-066 |
| ST-020 | استرجاع الطلب الملغي | limit | 30 minutes | market → company | الأدمن بس | 001 FR-015 |
| ST-021 | كشف البيانات | switch | on | market → company | الأدمن بس | 001 FR-014 |
| ST-022 | تأكيد الطلب اليدوي لما الرقم ظاهر | switch | on | company | الأدمن بس | 010 FR-072 |
| ST-023 | حد طلبات الرقم الواحد | limit | 3 in an hour | market | الأدمن بس | 001 FR-066 |
| ST-024 | حد طلبات الـ IP الواحد | limit | 10 in an hour | market | الأدمن بس | 001 FR-066 |
| ST-025 | ميزانية رسايل واتساب اليومية | limit | max(30, 3 × average) | market → company | الأدمن بس | 001 FR-067 |
| ST-026 | حد الكشف اليومي للموظف | limit | من غير حد | company | الأدمن والحساب | 001 FR-041 |
| ST-027 | تنبيه الإلغاء وإعادة الإدخال | limit | 7 days | platform → market | الأدمن بس | 001 FR-064 |
| ST-028 | نصوص رسايل واتساب | text | platform templates | platform → market | الأدمن بس | 001 FR-010 |
| ST-029 | اكتشاف الطلب المكرر | switch | on | market → company | الأدمن بس | 001 FR-005 |
| ST-030 | حظر رقم عميل | switch | on | market → company | الأدمن بس | 001 FR-073 |
| ST-031 | بلاغ عن مشكلة في طلب وأسبابه | switch + list | on | market → company | الأدمن بس | 001 FR-032 |
| ST-032 | قيد المراجعة: بيوقف إيه: رسايل التأكيد، الكشف والتأكيد اليدوي | list | الاتنين | platform → market | الأدمن بس | 001 FR-053 |
| ST-142 | مهلة دفع طلب الكارت | limit | 30 minutes | market → company | الأدمن بس | 001 A2 |
| ST-180 | طلب كارت اتحوّل لدفع عند الاستلام: يحتاج تأكيد، يتحسب متأكد | choice | يحتاج تأكيد | market → company | الأدمن بس | 001 A2 |
| ST-181 | التحويل لرقم الواتساب الاحتياطي بعد | limit | 30 minutes | platform | الأدمن بس | 001 FR-080 |
| ST-182 | التأكيد اليدوي المؤقت لما رقم الواتساب يقف | switch + limit | off, 24 hours | platform → company | الأدمن بس | 001 FR-080 |
| ST-200 | إعادة إرسال رسالة التأكيد: كام مرة، والانتظار بين كل مرة | limit | 3 مرات، 45 ثانية | market → company | الأدمن بس | 001 FR-016, 013 FR-017 |
| ST-201 | الرسالة تتحسب «ما وصلتش» بعد | limit | 30 minutes | market → company | الأدمن بس | 001 FR-016 |
| ST-203 | مدة حفظ بصمة الـ IP والجهاز ومسار رسايل واتساب | limit | 30 days | platform → market | الأدمن بس | 001 FR-066, 013 |
| ST-192 | تنبيه كذا حساب لنفس الشخص | switch | on | platform → market | الأدمن بس | 001 FR-086 |
| ST-193 | تنبيه الكشف وبعده إلغاء | switch + limit | on, 30% in 30 days | market → company | الأدمن بس | 001 FR-086 |
| ST-196 | تنبيه بوليصة شحن من غير طلب | switch | on | market → company | الأدمن بس | 001 FR-086 |
| ST-221 | مدة البلاغ عن مشكلة، ومدة الرد | limit | 30 days، يومين شغل | market | الأدمن بس | 014 FR-030 |
| ST-222 | أسباب حظر الرقم | list | رفض الشحنة على الباب، طلبات وهمية، غير كده | market → company | الأدمن والحساب | 014 FR-032 |
| ST-223 | حظر رقم على المنصة كلها | switch | off (L-05) | platform | الأدمن بس | 014 FR-033 |
| ST-234 | أنواع حالات المراقبة وحدودها | switch each + limit | كلها شغالة | platform → market | الأدمن بس | 014 FR-090 |
| ST-240 | رقم واتساب يقف لوحده: بعد كام رسالة فشلت ورا بعض بسببنا، ولما يوصل حد اليوم | limit + switch | 20، on | platform | الأدمن بس | 014 FR-046 |
| ST-241 | أقصى انتظار لحفظ أي حاجة وقت نقل الشركة | limit | 30 seconds | platform | الأدمن بس | 014 FR-094 |

## الرسوم والمحفظة · Fees and wallet

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-033 | شرايح رسوم الطلب: عددها وحدودها ومبالغها | schedule | 5 / 15 / 30 (sample) | market → profile | الأدمن بس | 008 FR-040 |
| ST-199 | تقريب المبلغ قبل اختيار الشريحة: من غير تقريب، أقرب جنيه، لتحت | choice | من غير تقريب (الشريحة بتبدأ بعد نهاية اللي قبلها على طول) | market → profile | الأدمن بس | 013 FR-020 |
| ST-034 | رسوم كل قناة ووقت خصمها | schedule | sample values | market → profile | الأدمن بس | 008 FR-040–FR-042 |
| ST-035 | أقل رسوم للقناة | switch + limit | off | market | الأدمن بس | 008 FR-047 |
| ST-036 | إعلان تغيير السعر قبلها بـ | limit | 7 days | market | الأدمن بس | 008 FR-043 |
| ST-037 | أسعار الخدمات والباقات | schedule | sample values | market → profile | الأدمن بس | 002 FR-011 |
| ST-038 | يوم خصم الخدمات | number | 1st of the month | market → profile | الأدمن بس | 002 FR-011a |
| ST-039 | طرق شحن المحفظة | list | كارت، محفظة موبايل، كود فوري | market | الأدمن بس | 001 FR-020 |
| ST-040 | مين يدفع رسوم الشحن | choice | التاجر | market → profile | الأدمن بس | 001 FR-071 |
| ST-041 | أقل مبلغ شحن | limit | 200 ج.م | market → profile | الأدمن بس | 001 FR-071 |
| ST-202 | مدة صلاحية طلب شحن المحفظة وكود فوري | limit | 24 hours | market | الأدمن بس | 001 FR-020 |
| ST-042 | تنبيه الرصيد القليل | limit | 150 ج.م | market → company | الأدمن والحساب | 001 US4 |
| ST-043 | حد السماح | limit | −50 ج.م | market → company | الأدمن بس | 001 FR-021 |
| ST-044 | حد المديونية: شغال، تنبيه، قفل، بيقفل إيه | switch + limit | on, −250 / −500, كل القنوات | market → company | الأدمن بس | 001 FR-069 |
| ST-045 | موافقة تانية على تعديل الرصيد | switch | on | platform | الأدمن بس | 001 FR-051 |
| ST-046 | تنبيه تكلفة واتساب | limit | 25% for 7 days | market | الأدمن بس | 001 FR-068 |
| ST-143 | تذكير إن الرصيد مش هيكفي رسوم الخدمات | limit | 7 days and 1 day before | market | الأدمن بس | 002 FR-011b |
| ST-176 | أيام «موقوف لعدم الرصيد» في رسوم الخدمة: متتحسبش، تتحسب | choice | متتحسبش | market → company | الأدمن بس | 002 FR-011b |
| ST-179 | شحن محفظة رجّعه البنك: بعد كام مرة الشركة تروح للمراجعة | limit | 2 | market | الأدمن بس | 001 FR-079 |
| ST-184 | يتصرف الأول: الهدية، المدفوع | choice | الهدية | market | الأدمن بس | 001 FR-082 |
| ST-185 | مدة الرصيد الهدية | limit | من غير انتهاء | market → company | الأدمن بس | 001 FR-082 |
| ST-235 | أقصى هدية يديها شخص واحد من غير موافقة تانية | limit | 100 ج.م (sample) | market | الأدمن بس | 014 FR-092 |

## المتجر · Store

A company with more than one storefront can give each one its own value in this group.

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-047 | طرق الدفع في المتجر | list | الدفع عند الاستلام، كارت | market → company | الأدمن والحساب | 001 FR-040 |
| ST-048 | حقول الفورم: موجودة، إجبارية، ترتيبها | list | at most 6 required fields. Optional ones are not counted | market → company | الأدمن والحساب | 001 FR-001 |
| ST-049 | طريقة مخاطبة العميل | choice | محايد | company | الأدمن والحساب | 001 FR-008 |
| ST-050 | لغات المتجر | list | عربي، إنجليزي | market → company | الأدمن والحساب | 001 FR-007 |
| ST-051 | الشحن المجاني | switch + limit | off | company | الأدمن والحساب | 001 FR-043 |
| ST-052 | الكوبونات | switch | on | profile → company | الأدمن والحساب | 001 FR-004 |
| ST-053 | التقييمات | switch | on | profile → company | الأدمن والحساب | 001 FR-078 |
| ST-054 | مين يدفع لو العميل رفض الاستلام | choice | مش بيدفع حاجة | company | الأدمن والحساب | 001 C2 (D17) |
| ST-055 | دومين خاص | switch | on | profile → company | الأدمن بس | 001 FR-044 |
| ST-056 | المتجر يتقفل مؤقتًا من التاجر | switch | on | profile → company | الأدمن بس | 001 FR-042 |
| ST-057 | شكل المتجر حسب النشاط | choice | from business type | business type → company | الأدمن والحساب | 001 FR-003 |
| ST-178 | متابعة كمية المنتجات (لما خدمة «المخزون والمشتريات» مقفولة) | switch | on | market → company | الأدمن بس | 007 FR-003 |
| ST-198 | «ممكن يتطلب لما يخلص» متاح للمنتجات (وكل منتج مقفول لحد ما التاجر يفتحه) | switch | on | market → company | الأدمن بس | 013 FR-004 |
| ST-204 | محاولات البحث عن طلب بالرقم والموبايل | limit | 5 in 15 minutes | platform → market | الأدمن بس | 013 FR-016 |
| ST-186 | طلب الاستبدال والترجيع من صفحة الأوردر | switch | on | market → company | الأدمن والحساب | 001 FR-084 |
| ST-187 | مدة طلب الاستبدال والترجيع | limit | 14 days after delivery | market → company | الأدمن والحساب | 001 FR-084 |
| ST-188 | طرق ترجيع الفلوس للعميل | list | تحويل بنكي، محفظة موبايل | market → company | الأدمن والحساب | 001 FR-084 |
| ST-189 | مين يدفع شحن الاستبدال، ومين يدفع شحن الترجيع | choice لكل نوع | العميل في الاتنين | company | الأدمن والحساب | 001 FR-084 |
| ST-195 | منع أرقام التليفون واللينكات في كلام المنتجات والصفحات | switch | on | market → company | الأدمن بس | 001 FR-086 |
| ST-144 | الوضع الليلي: فاتح بس، المستخدم يختار، زي الجهاز | choice | فاتح بس | platform → company | الأدمن بس | 001 FR-077 |
| ST-211 | كلمات ممنوعة في رابط المتجر | list | قايمة مبدئية | platform → market | الأدمن بس | 014 FR-006 |
| ST-212 | الرابط القديم بيحوّل على الجديد لمدة | limit | 90 days | platform | الأدمن بس | 014 FR-006 |
| ST-215 | المطلوب قبل النشر | list | منتج واحد على الأقل | market → profile | الأدمن بس | 014 FR-012 |
| ST-216 | أسعار الشحن المبدئية للمتجر الجديد | template | قالب السوق | market | الأدمن بس | 014 FR-012 |
| ST-217 | تذكير المتجر اللي ما كملش، وإمتى رابطه يتفك | limit | مرة بعد يوم، 90 + 14 days | market | الأدمن بس | 014 FR-014 |
| ST-226 | تصميم المتجر: الأجزاء اللي التاجر يقدر يغيّرها | switch each | كلها | profile → company | الأدمن بس | 014 FR-050 |
| ST-227 | عدد التصميمات المحفوظة | limit | 10 | platform | الأدمن بس | 014 FR-051 |
| ST-228 | مواقع مسموح التاجر يحط لينك ليها | list | مفيش | market → company | الأدمن بس | 014 FR-053 |
| ST-229 | عدد الدومينات لكل متجر | limit | 3 | profile → company | الأدمن بس | 014 FR-054 |
| ST-230 | أكتر من خصم على نفس الطلب | switch | off | market → company | الأدمن بس | 014 FR-062 |
| ST-231 | تقريب خصم النسبة | choice | أقرب جنيه | market → company | الأدمن والحساب | 014 FR-061 |
| ST-232 | أسباب الاستبدال والترجيع | list | قايمة مبدئية، فيها «العميل غيّر رأيه» | market → company | الأدمن والحساب | 014 FR-081 |
| ST-233 | تذكير بطلب استبدال ما اتردش عليه | limit | 2 days | market → company | الأدمن والحساب | 014 FR-081 |
| ST-236 | «نبّهني لما يرجع»، ومدة حفظ الرقم، وحد الرسايل في اليوم | switch + limit | on, 90 days, 100 | market → company | الأدمن بس | 014 FR-101 |
| ST-237 | بيانات آخر طلب على نفس الجهاز | switch | on | market → company | الأدمن بس | 014 FR-102 |
| ST-239 | فحص الدومين: ندوّر على السجلات قد إيه، والدومين يقف بعد ما تختفي بقد إيه | limit | 7 days، 3 days | platform | الأدمن بس | 014 FR-054 |
| ST-244 | كارت اتدفع متأخر وكود الخصم خلص: الطلب يفضل ملغي، يتأكد بالخصم | choice | الطلب يفضل ملغي | market → company | الأدمن بس | 014 FR-071 |

## التوصيل والدفع عند الباب · Delivery and payment at the door

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-058 | كود الاستلام: كل الطلبات، من مبلغ، مقفول | choice + limit | من 2,000 ج.م | market → company | الأدمن بس | 009 FR-065 |
| ST-059 | طرق إرسال الكود وترتيبها | list | واتساب ثم SMS | market → company | الأدمن بس | 009 FR-065 |
| ST-060 | محاولات الكود الغلط | limit | 3 | market → company | الأدمن بس | 009 FR-065a |
| ST-061 | إثبات التسليم: إمضاء، صورة، مكان | list | صورة عند البواب | market → company | الأدمن بس | 009 FR-065 |
| ST-062 | طرق الدفع عند الباب | list | كاش، كارت على الماكينة، فوري، محفظة موبايل، إنستاباي | market → company | الأدمن بس | 009 FR-069 |
| ST-063 | أقصى عدد محاولات توصيل | limit | 3 | market → company | الأدمن والحساب | 009 FR-044 |
| ST-064 | أسباب عدم التسليم | list | seed list | market → company | الأدمن والحساب | 009 FR-043 |
| ST-065 | أسباب رفض الاستلام | list | seed list | market → company | الأدمن والحساب | 009 FR-043 |
| ST-066 | الحالات الفرعية | list | none | company | الأدمن والحساب | 009 FR-042 |
| ST-067 | أنواع الخدمة: عادي، سريع | list | عادي، سريع | company | الأدمن والحساب | 009 FR-004 |
| ST-068 | المناطق وخطوط السير وأسعار التوصيل | list | market template | company → branch | الأدمن والحساب | 009 FR-002, FR-003, FR-010 |
| ST-069 | عمولة المندوب | schedule | 10 / 5 ج.م (sample) | company → branch | الأدمن والحساب | 009 FR-073 |
| ST-070 | قبول المندوب للاستلام | switch | off | company | الأدمن والحساب | 009 FR-020 |
| ST-071 | توزيع تلقائي على مندوب أو شركة شحن | switch + rule | off | company | الأدمن والمنفّذ | 009 FR-081 |
| ST-072 | تتبع مكان المندوب أثناء المشوار | switch | on | company | الأدمن بس | 009 FR-066 |
| ST-073 | تقييم المندوب | switch | off | company | الأدمن والحساب | 009 FR-092 |
| ST-074 | مين يدفع رسوم المرتجع | choice | per price list | company | الأدمن والحساب | 009 FR-015 |
| ST-075 | الوزن الحجمي | number | 5,000 سم³ لكل كيلو | company | الأدمن والحساب | 009 FR-012 |
| ST-076 | أنواع الشحنة: كاملة، جزئية، تبديل، استرجاع | list | all on | profile → company | الأدمن والحساب | 009 FR-022 |
| ST-077 | إخفاء بيانات المندوب أو الراسل | switch | off | company | الأدمن والحساب | 009 FR-068 |
| ST-078 | الحالات الأساسية للشحنة: الاسم والخطوة الجاية | text | 19 statuses | platform → company | الأدمن بس | 009 FR-040 |
| ST-079 | تسجيل بتاريخ قديم | switch | off | company | الأدمن والمنفّذ | 009 FR-099 |
| ST-145 | تنبيه فلوس متأخرة مع المناديب | limit | 24 hours for the company, 3 days for the platform admin | market → company | الأدمن والحساب | 009 US2, 002 US6 |
| ST-146 | مدة حفظ خط سير المندوب | limit | 30 days (legal review open) | market → company | الأدمن بس | 009 FR-066 |
| ST-153 | صرف فكة للمندوب قبل المشوار | switch + limit | off (when on: up to 500 ج.م) | market → company | الأدمن والحساب | 009 FR-078 |
| ST-154 | فرق التبديل لو من حق العميل | choice | المتجر بيرجّعه بعد استلام القديم | company | الأدمن والحساب | 009 FR-022 |
| ST-155 | نقل شحنات بعد ما المندوب يخرج | switch | on, with a reason | company | الأدمن والحساب | 009 FR-079 |
| ST-168 | موافقة المندوب على التوصيل | switch | off | company | الأدمن والحساب | 009 US1 |
| ST-169 | فصل الفروع | switch | off | company | الأدمن والمنفّذ | 009 FR-001 |
| ST-170 | تحديث إجباري وإيقاف أبليكيشن المندوب | switch | off | platform → company | الأدمن بس | 009 FR-050 |
| ST-218 | الشحن بإيدك | switch | off (F-24) | market → company | الأدمن بس | 014 FR-020 |
| ST-219 | شركات الشحن في الشحن بإيدك: الاسم، وموقع التتبع بتاعها | list | قايمة السوق | market → company | الأسماء: الأدمن والحساب. موقع التتبع: الأدمن بس | 014 FR-020 |
| ST-220 | رسايل العميل: اتشحن، اتسلّم، رجع | switch each | on | market → company | الأدمن والحساب | 014 FR-022 |

## المبيعات والمناديب · Sales and agents

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-080 | قنوات البيع المفتوحة | list | المتجر، يدوي | profile → company | الأدمن بس | 008 FR-001 |
| ST-081 | مستويات أسعار الكميات | list | none | company | الأدمن والحساب | 008 FR-013 |
| ST-082 | احسب الكمية على كل المقاسات | switch | off | company → product | الأدمن والحساب | 008 FR-015 |
| ST-083 | استرجع فرق شريحة الكمية | switch | off | company | الأدمن والحساب | 008 FR-018 |
| ST-084 | حد الائتمان وأيام التأخير | limit | 0 ج.م و0 يوم، لحد ما تتحدد للعميل | company → customer | الأدمن والحساب | 008 FR-012 |
| ST-085 | أهداف وعمولات مناديب المبيعات | schedule | none | company | الأدمن والحساب | 008 FR-020, FR-021 |
| ST-086 | حد خصم المندوب | limit | by commission plan | company | الأدمن والحساب | 008 FR-020 |
| ST-087 | شروط عميل الجملة | list | رقم ضريبي أو سجل تجاري، وشروط دفع | market | الأدمن بس | 008 FR-046 |
| ST-088 | عروض الأسعار ومدتها | switch + limit | on with sales، 7 days | profile → company | الأدمن والحساب | 008 FR-003 |
| ST-089 | منع ربط المتجر بنفسه كقناة | switch | on | platform → market | الأدمن بس | 008 FR-048 |
| ST-090 | تنبيه التحول لقناة أرخص | limit | 20 points in 30 days | platform → market | الأدمن بس | 008 FR-049 |
| ST-091 | مين يشوف رسوم الطلب | list | صلاحية المحفظة | platform → company | الأدمن بس | 008 FR-044 |

## المخزون والمشتريات · Stock and purchasing

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-092 | تتبع الصنف: من غير، دفعات، سيريال | choice | من غير | business type → product | الأدمن والحساب | 007 FR-001 |
| ST-093 | موافقات طلب الشراء وأمر الشراء | workflow | none | company → branch | الأدمن والحساب | 007 FR-011 |
| ST-094 | السماحية في مطابقة الفاتورة | limit | 0 | company | الأدمن والحساب | 007 FR-012 |
| ST-095 | خطوات الشراء: طلب، أمر، استلام، فاتورة | switch each | all on | company | الأدمن والمنفّذ | 007 FR-010 |
| ST-096 | أسباب تسوية المخزون | list | seed list | company | الأدمن والحساب | 007 FR-021 |
| ST-097 | العدد المتوقع مخفي في الجرد | switch | on | company | الأدمن والحساب | 007 FR-022 |
| ST-098 | تنبيه قرب انتهاء الصلاحية | limit | 30 days | company | الأدمن والحساب | 007 FR-024 |
| ST-099 | نقطة إعادة الطلب | limit | off until set | company → product, warehouse | الأدمن والحساب | 007 FR-001, FR-023 |
| ST-100 | توزيع التكاليف الإضافية: قيمة، كمية، وزن | choice | قيمة | company | الأدمن والمنفّذ | 007 FR-013 |
| ST-164 | المخزون بالسالب | switch | off | company → warehouse | الأدمن والحساب | 007 Edge Cases |
| ST-165 | طريقة التكلفة: المتوسط، الأقدم أولًا | choice | المتوسط (بتتقفل بعد أول حركة) | company | الأدمن والمنفّذ | 007 Edge Cases |
| ST-166 | الطلب يتجهز من أنهي مخزن | choice | أقرب فرع للمحافظة | company → channel | الأدمن والحساب | 007 US1 |
| ST-167 | تكلفة إضافية على بضاعة اتباعت | choice | الفرق يروح لتكلفة البضاعة المباعة | company | الأدمن والمنفّذ | 007 US3 |

## الحسابات والفواتير · Accounting and invoices

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-101 | دليل الحسابات | list | market template | company, legal entity | الأدمن والمنفّذ | 005 FR-001, FR-002 |
| ST-102 | قواعد القيود | rule | default rules | company | الأدمن والمنفّذ | 005 FR-010 |
| ST-103 | حد الموافقة على المدفوعات | limit | 50,000 ج.م (sample) | company | الأدمن والحساب | 005 FR-042 |
| ST-104 | السنة المالية والفترات | schedule | calendar year | legal entity | الأدمن والمنفّذ | 005 FR-040 |
| ST-105 | خطوات إقفال الشهر | list | default checklist | company | الأدمن والمنفّذ | 005 FR-041 |
| ST-106 | أيام وصول كل طريقة دفع للبنك | limit | 3 days for each method (sample) | market → company | الأدمن بس | 005 FR-032 |
| ST-107 | الضرايب ورسوم الخدمة | list | market rules | market → legal entity | الأدمن والحساب | 006 FR-001, FR-002 |
| ST-108 | تعديل ضريبة السوق | switch | locked by market | market | الأدمن بس | 010 FR-021 |
| ST-109 | وقت إصدار الفاتورة لكل قناة | choice | كاش: عند التسليم، كارت: عند الدفع، جملة ومناديب: عند التأكيد، يدوي: زي المتجر، ماركت بليس: عند التسليم، نقطة البيع: عند الدفع | company | الأدمن والحساب | 006 FR-011 |
| ST-110 | شكل الفاتورة واللوجو والحقول | template | default template | company → branch | الأدمن والحساب | 006 FR-020, FR-021 |
| ST-111 | ترقيم المستندات | rule | default series | legal entity → branch | الأدمن والمنفّذ | 002 FR-022 |
| ST-112 | ترتيب الخصم والضريبة والتقريب | choice | الخصم ثم رسوم الخدمة ثم الضريبة | company | الأدمن والمنفّذ | 006 FR-007, Edge Cases |
| ST-113 | الفاتورة الإلكترونية | switch | off | market → legal entity | الأدمن والمنفّذ | 006 FR-030 |
| ST-114 | مراكز التكلفة والمشروعات | switch | off | company | الأدمن والمنفّذ | 005 FR-050 |
| ST-115 | الميزانيات وحد التنبيه | switch + limit | off | company | الأدمن والحساب | 005 FR-052 |
| ST-116 | طريقة تسليم الفاتورة: طباعة، PDF، واتساب، إيميل | list | all on | profile → company | الأدمن والحساب | 006 FR-022 |
| ST-147 | شرايح أعمار الديون | list | 0–30, 31–60, 61–90, 90+ days | company | الأدمن والحساب | 005 FR-020 |
| ST-148 | فرق الأيام المسموح في مطابقة البنك | limit | 3 days | company | الأدمن والمنفّذ | 005 US2 |
| ST-161 | مستند بتاريخ في فترة مقفولة | choice | يتسجل في أول فترة مفتوحة، مع ملاحظة | company | الأدمن والمنفّذ | 005 Edge Cases |
| ST-162 | فاتورة المنصة: كل شهر، أو مع كل شحن | choice | كل شهر | market | الأدمن بس | 006 US3 |
| ST-163 | تصحيح بيانات غير مالية في فاتورة طلعت | switch | off | company | الأدمن والمنفّذ | 006 US5 |

## الفريق والموافقات · Team and approvals

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-117 | الأدوار والصلاحيات | list | role templates | company | الأدمن والحساب | 002 FR-024 |
| ST-118 | شاشة البداية لكل دور | layout | role home | business type → company | الأدمن والمنفّذ | 002 FR-040 |
| ST-119 | موافقة تانية على تغييرات الأدمن | list | الرسوم، بيانات العملاء | platform | الأدمن بس | 010 FR-054 |
| ST-120 | مدة دخول المنفّذ والدعم | limit | 8 hours for support, 90 days for an implementer (sample) | platform | الأدمن بس | 002 FR-030, FR-061 |
| ST-121 | مدة حفظ سجل العمليات | limit | longest legal period | market | الأدمن بس | 010 FR-080 |
| ST-171 | مدة صلاحية الدعوة | limit | 7 days | platform → market | الأدمن بس | 002 US1 |
| ST-172 | أقصى عدد صفوف في ملف الاستيراد | limit | 50,000 | platform → company | الأدمن بس | 002 FR-034 |
| ST-173 | أنواع الملفات المسموحة في المرفقات | list | صور، PDF | platform → company | الأدمن بس | 002 FR-026 |
| ST-174 | تنبيه قرب نهاية دخول المنفّذ | limit | 7 days before | platform | الأدمن بس | 002 screen 20 |
| ST-175 | نقل سجل العمليات القديم للأرشيف | limit | after 3 months (still readable) | platform | الأدمن بس | 002 FR-027 |
| ST-177 | مدة بقاء ملف تصدير بيانات الشركة | limit | 7 days | platform → company | الأدمن بس | 002 FR-007 |

## الرسايل والتقارير والربط · Messages, reports and connections

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-122 | الإشعارات: الحدث، الطريقة، مين يوصله | list | default matrix | company | الأدمن والحساب | 002 FR-025 |
| ST-123 | نصوص الإشعارات | text | default text | market → company | الأدمن والحساب | 002 FR-025 |
| ST-124 | التقارير واللوحات الجاهزة | list | library by module | business type → company | الأدمن والحساب | 004 FR-030–FR-037 |
| ST-125 | التصدير | switch | on | profile → company | الأدمن بس | 004 FR-014 |
| ST-126 | إرسال التقارير في ميعاد | switch | on | profile → company | الأدمن والحساب | 004 FR-015 |
| ST-127 | حجم المرفقات | limit | 10 MB | platform → company | الأدمن بس | 002 FR-026 |
| ST-128 | تحديث اللوحة | limit | 5 minutes | platform → company | الأدمن والحساب | 004 FR-020 |
| ST-129 | شركات الشحن والمتاجر المتاحة للربط | list | all available connectors | market → company | الأدمن بس | 003 FR-001 |
| ST-130 | محاولات إعادة الإرسال | limit | 5 | platform | الأدمن بس | 003 FR-006 |
| ST-131 | مدة سجل الربط | limit | 90 days | platform | الأدمن بس | 003 FR-005 |
| ST-132 | رصيد الأمان لكل متجر مربوط | number | 0 | company → connection | الأدمن والحساب | 003 FR-022 |
| ST-133 | مفاتيح API و webhooks | switch | off | profile → company | الأدمن بس | 003 FR-011, FR-012 |
| ST-190 | مزودين الـ SMS: القايمة، الترتيب، وكل واحد بيخدم مين | list | مزود واحد لكل الشركات | platform → market → company → storefront, connection | الأدمن بس | 003 FR-018 |
| ST-149 | تنبيه أخطاء الربط | limit | 5% in 15 minutes | platform → company | الأدمن والمنفّذ | 003 FR-007 |
| ST-150 | مدة حفظ الرسايل اللي فشلت كل محاولاتها | limit | 14 days | platform | الأدمن بس | 003 Edge Cases |
| ST-151 | متجر من غير شحن: بعد كام يوم يتحسب واقف | limit | 30 days | platform → market | الأدمن بس | 004 FR-038 |
| ST-156 | حد نداءات مفتاح الـ API | limit | 60 في الدقيقة | platform → company | الأدمن بس | 003 FR-017 |
| ST-157 | سرعة النداءات على متجر مربوط | limit | 2 in a second | platform → connection | الأدمن والمنفّذ | 003 FR-027 |
| ST-158 | تأكيد واتساب لطلبات الكاش المستوردة | switch | off | company → connection | الأدمن بس | 003 FR-024 |
| ST-159 | صفوف المعاينة في عمل التقارير | limit | 1,000 | platform | الأدمن بس | 004 US2 |
| ST-160 | التقرير يكمل في الخلفية بعد | limit | 1M rows or 30 seconds | platform | الأدمن بس | 004 FR-041 |
| ST-191 | ميعاد نسخة بيانات التقارير | schedule | كل ليلة 3:00 ص | platform | الأدمن بس | 004 FR-041 |
| ST-194 | حماية التصدير: أقصى صفوف، اسم اللي صدّر على الملف، ملخص يومي | switch + limit | on, 50,000 rows | market → company | الأدمن بس | 001 FR-086 |
| ST-197 | الشيت المشترك | switch | off | profile → company | الأدمن بس | 004 FR-019 |
| ST-152 | تنبيه حجم قاعدة البيانات | limit | 7 GB (the 10 GB limit comes from the database edition) | platform | الأدمن بس | 001 FR-054 |

## السوق والنشاط والكلام · Market, business type and words

| ID | Setting | Kind | Default | Levels | Who may change it | Source |
|---|---|---|---|---|---|---|
| ST-134 | الأسواق: العملة، الموبايل، العنوان، الضريبة | list | مصر | platform | الأدمن بس | 002 FR-002 |
| ST-135 | أنواع النشاط | list | 6 templates at launch; the seventh, «شركة شحن», comes with 009 | platform | الأدمن بس | 002 FR-032, 010 US8 |
| ST-136 | أسماء الكلمات: العميل، الطلب، المندوب | text | glossary | business type → company | الأدمن والمنفّذ | 010 FR-064 |
| ST-137 | اللغات | list | عربي، إنجليزي | market → company | الأدمن والحساب | 002 FR-050 |
| ST-138 | ملف التعاقد الافتراضي | choice | المتجر الأساسي | market | الأدمن بس | 010 FR-032 |
| ST-139 | تنبيه نهاية التعاقد | limit | 30 days | platform | الأدمن بس | 010 US2 |
| ST-205 | فتح حساب جديد: مفتوح، بموافقة الأدمن، مقفول | choice | مقفول | market | الأدمن بس | 014 FR-001 |
| ST-206 | ملف التعاقد للي بيفتح حسابه بنفسه | choice | الافتراضي بتاع السوق (ST-138) | market | الأدمن بس | 014 FR-002 |
| ST-207 | طرق إرسال كود التسجيل وترتيبها | ordered list | واتساب، ثم SMS، ثم إيميل. الطريقة اللي مش جاهزة بتتخطى | platform → market | الأدمن بس | 014 FR-003 |
| ST-208 | حد أكواد التسجيل في اليوم: للرقم، للـ IP | limit | 5، 20 | platform → market | الأدمن بس | 014 FR-003 |
| ST-209 | كام شركة الشخص يفتحها بنفسه | limit | 1 | market | الأدمن بس | 014 FR-005 |
| ST-210 | نص الشروط، ونسخته، وتاريخ بدايته | text | فاضي لحد L-10 | market | الأدمن بس | 014 FR-004 |
| ST-213 | المستندات المطلوبة من التاجر، وإمتى | list | مفيش (L-03) | market → profile | الأدمن بس | 014 FR-007 |
| ST-214 | البضاعة الممنوعة | list | قايمة مبدئية (L-10) | market | الأدمن بس | 014 FR-008 |
| ST-238 | مهلة إكمال التسجيل قبل ما يتمسح | limit | 24 hours | platform → market | الأدمن بس | 014 FR-003 |
| ST-242 | أقل عدد شركات علشان نقارن بيها | limit | 5 | platform → market | الأدمن بس | 014 FR-040 |
| ST-243 | المستندات اللي ميعادها بعد عدد طلبات واتأخرت: تنبيه بس، شحن المحفظة يقف | choice | تنبيه بس | market → profile | الأدمن بس | 014 FR-007 |

## Fixed rules · قواعد ثابتة

These have no switch. The values inside them are settings above.

| Rule | What the admin still controls |
|---|---|
| رسوم الطلب مرة واحدة للطلب المؤكد | عدد الشرايح، الحدود، المبالغ (ومنها صفر)، التواريخ، لكل سوق وتعاقد |
| القيود متوازنة ومش بتتمسح | دليل الحسابات، قواعد القيود، الفترات، الموافقات |
| سجل العمليات شغال دايمًا | مدة الحفظ، ومين يشوفه |
| أي تخصيص لعميل بالإعدادات، مش بكود خاص بيه | كل اللي في الكتالوج، وإضافة إعدادات جديدة لكل الشركات |
