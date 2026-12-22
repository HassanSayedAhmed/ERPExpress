# Message 03: delivery operations (web) and the courier app

Send after Duet has finished message 02. Copy only the text inside the box. If Duet stops, send «كمّل من ID ...».

```text
ROUND 6 · MESSAGE 03 (4th of 8): DELIVERY OPERATIONS AND THE COURIER APP

CONTEXT
- Many Egyptian sellers deliver cash-on-delivery orders with their OWN couriers, and also use carriers (بوسطة) for far areas. This service ("التوصيل ومناديبي") runs the whole chain: dispatch, delivery with proof, cash collection, end-of-day hand-over, returns and branch transfers.
- We studied a market-leading courier system. Keep its strong ideas (one movement document, one end-of-day hand-over, money milestones per parcel), and make it far simpler: job names instead of internal codes, one scan screen, plain Arabic statuses with "what happens next".
- Where to draw: NEW file 9 "Delivery ops & courier app". Web pages use the workspace shell from file 8 (sidebar group التوصيل). The courier app is the agent app shell from file 8 (SH-16), Android phone frames 360 × 800, light theme, big targets, high-contrast variant.
- Use the components from file 1: DataList, DocumentPage, ScanStation, MoneyMilestones, StatusChip + hint, CalcBreakdown, Timeline, ApprovalBar, EmptyState.

RULES (from the business rules; do not invent others)
R1 Couriers only ever receive CONFIRMED, revealed or card-paid orders. An unconfirmed order cannot be added to any run: "الطلب لسه متأكدش – مينفعش يتشحن".
R2 The courier sees the recipient's name, phone and address only on shipments assigned to him, until 7 days after the shipment closes; then "البيانات اتقفلت".
R3 The app NEVER reads the call log or SMS. Calls are made from the app's call button and logged as an attempt. GPS is recorded only at delivery events and while a run is active, with a visible notification "التتبع شغال طول ما اليوم شغال". The live map shows couriers during runs only.
R4 Proof of delivery: the customer's 4-digit code (sent on WhatsApp from the platform number) is required for cash orders of 2,000 ج.م or more; photo when left with the doorman. Configurable in settings.
R5 Maximum 3 delivery attempts; after the 3rd failure the next step is forced to "هترجع للتاجر".
R6 Refusal at the door follows the store's D17 setting. فولت uses "بيدفع الشحن بس": "العميل هيدفع الشحن بس: 50 ج.م".
R7 Every physical movement is ONE document type ("كشف") with plain job names; one scan screen serves all jobs.
R8 Cash collected raises the courier's "فلوس مع المندوب". The end-of-day hand-over ("تسليم الفلوس" / accountant word "تسوية") closes only when cash, returned parcels and commission all match, or differences are approved.
R9 The shopper's shipping price stays the store's zone price (50 / 60 / 70 / 75). The delivery price list is the account's internal cost and the courier commission base. Never mix them: "الشحن اللي العميل بيدفعه" vs "تكلفة التوصيل عليك".
R10 Words: "المندوب" (never الكابتن/السائق), "الشحنة", "البوليصة", "كشف توزيع / كشف استلام…" (never مانيفست), "فلوس مع المندوب" (owner) / "عهدة" (accountant view), "تسليم الفلوس".

THE 19 STATUSES (one dictionary; merchant lists show only the 6 stages; "الخطوة الجاية" line shown everywhere)
| Status | Stage | الخطوة الجاية |
| اتطلب شحنها | عند التاجر | هيتحدد مندوب يستلمها |
| مستنية استلام تاني | عند التاجر | المندوب هيرجع يستلمها في الميعاد الجديد |
| المندوب رايح يستلمها | عند التاجر | هتتسلم النهارده |
| اتسلمت من التاجر | في الطريق للفرع | هتوصل الفرع وتتسجل في المخزن |
| اترفضت عند الاستلام | عند التاجر | يتصلّح السبب ويتطلب استلام تاني |
| بتتجهّز | في المخزن | هتتغلف وتبقى جاهزة للتوزيع |
| اتجهزت | في المخزن | هتتوزع على مندوب |
| في المخزن | في المخزن | هتخرج مع أول مندوب على خطها |
| رايحة للمندوب | مع المندوب | المندوب هيستلمها ويبدأ يومه |
| خرجت للتوصيل | مع المندوب | المندوب هيكلم العميل قبل ما يوصل |
| اتسلمت | اتسلمت | الفلوس مع المندوب لحد ما يسلّمها للخزنة |
| متسلمتش | مع المندوب | هتتحدد: نحاول تاني ولا ترجع |
| هنحاول تاني | في المخزن | هتخرج تاني في الميعاد المحدد |
| رجعت المخزن | في المخزن | هنقرر: محاولة تانية ولا ترجع للتاجر |
| هترجع للتاجر | مرتجع | هتتجمع مع مرتجعات نفس التاجر |
| في الطريق للتاجر | مرتجع | المندوب هيسلّمها للتاجر ويمضّيه |
| رجعت للتاجر | مرتجع | خلصت · رسوم الإرجاع (لو فيه) في كشف الحساب |
| خارجة لفرع تاني | في الطريق للفرع | هتتسجل لما الفرع التاني يمسحها |
| وصلت الفرع | في المخزن | هتدخل مخزن الفرع الجديد |
Stages (6): عند التاجر · في الطريق للفرع · في المخزن · مع المندوب · اتسلمت · مرتجع.
Not-delivered reasons (each shows its next step): العميل مش موجود · العميل طلب ميعاد تاني · العميل طلب عنوان تاني · العميل ما ردش · العميل طلب تأجيل · العميل رفض الاستلام · الرقم مش بتاع العميل · الرقم ناقص · الموبايل مقفول · الخط مشغول · العميل عايز يستلم بالليل · الشحنة اتلغت · التاجر طلب إلغاء. Pickup-rejection reasons: شحنة مكررة · ما اتسلمتش من التاجر · صعب تتنقل · سبب تاني.

SAMPLE DATA (today الأربع 16 ديسمبر 2026, now 1:20 م; account فولت, mode "بوصّل طلباتي")
- Hub: فرع المعادي. Dispatcher إسلام ممدوح · branch manager إيهاب سالم · cashier/accountant نهى الشربيني.
- Couriers: حسن جمال (خط المعادي – دجلة) · سيد رجب (خط حلوان) · عادل كمال (عربية ربع نقل · استلامات وتحويلات). Company code in the app: VOLT-24.
- Run KD-MAD-2026-01842 · حسن جمال · 18 شحنة · تحصيل متوقع 21,450 ج.م · بدأ 10:05 ص · لحد 1:20 م: اتسلمت 9 (اتحصّل 11,870 ج.م) · متسلمتش 1 · فاضل 8 · عمولته النهارده 9 × 10 = 90 ج.م.
- Run KD-MAD-2026-01843 · سيد رجب · 12 شحنة · 8,940 ج.م · بدأ 10:30 ص · اتسلمت 5 (3,210 ج.م) · فاضل 7.
- فلوس مع المناديب now: 15,080 ج.م (حسن 11,870 + سيد 3,210); nobody over 24 h.
- Waiting dispatch: 9 شحنات (المعادي – دجلة 5 · حلوان 3 · 1 برا الخطوط → suggestion "ابعتها مع بوسطة").
- VLT-5530127 · مروة حسني · 010 2233 4455 · المعادي، شارع 9، عمارة 14 · موبايل نوفا 12، 128 جيجا ×1 · 14,499 + 50 = 14,549 ج.م كاش · code required · اتسلمت 12:48 م (الكود صح · الموقع اتسجل).
- VLT-5530124 · كابل نوفا USB-C ×2 · 398 + 50 = 448 · متسلمتش 11:52 ص "العميل ما ردش" · "المحاولة 1 من 3 · هنحاول تاني بكرة".
- VLT-5530129 · كابل نوفا USB-C ×3 · 597 + 50 = 647 · العميل خد 2 → يتحصّل 398 + 50 = 448 · قطعة واحدة مرتجع جزئي.
- VLT-5530131 · refused at the door · "العميل هيدفع الشحن بس: 50 ج.م".
- Pickup PK-2026-0388 · من مخزن التجمع لفرع المعادي · 40 شحنة · من 10 ص لـ 1 م · عادل كمال · "اتعدّ 38 من 40" · explanation "2 لسه بيتغلفوا · هيطلعوا بكرة".
- Branch transfer BT-2026-0071 · فرع المعادي → فرع الإسكندرية · إمبارح · "وصل 58 من 60 · 2 ناقصين" · incident INC-2026-0019 open.
- Yesterday's hand-over TS-MAD-2026-0611 · حسن جمال · إمبارح 7:40 م · متوقع 14,300 من 13 تسليم · اتعدّ 14,100 · عجز 200 وافق عليه إيهاب سالم (السبب: "فكة ناقصة") · 4 شحنات رجعت · عمولة 13 × 10 = 130 · قيد JV-2026-004812. In حسن's app: "عليك 200 ج.م عجز".
- Commission list "القاهرة الكبرى": 10 ج.م لكل شحنة اتسلمت · 5 ج.م لكل استلام (sample values).
- Internal price list "الافتراضية": القاهرة · عادي → الجيزة: لحد 5 كجم 60 · كل كيلو زيادة 10 · رسوم إرجاع 30 · تحصيل 1% فوق 3,000. Example 7 كجم بتحصيل 4,000 = 60 + 20 + 10 = 90 ج.م.
- Unconfirmed example: فولت order #3190 "الطلب لسه متأكدش – مينفعش يتشحن".
- Stocktake: مخزن المعادي · رف A · متوقع 47 · لقينا 46 · 1 مش متوقعة.
- P3 sample ("شركة شحن" mode, another account): سريع للتوصيل · shipper متجر هدى · weekly payout InstaPay every Thursday.

WEB PAGES (file 9, workspace shell, group التوصيل)
OP-01 Delivery home: 5 stage tiles (عند التاجر · في المخزن · مع المندوب · اتسلمت النهارده · متسلمتش), card "فلوس مع المناديب 15,080 ج.م" with aging, "مستنياك", alerts, quick actions "امسح · وزّع · سلّم فلوس". States: first day (SetupChecklist: المناطق · الخطوط · المناديب · قايمة الأسعار · العمولة), loading per tile.
OP-02 Shipments list (DataList): 6 stage tabs, 4 filters (الحالة · التاريخ · المندوب · المنطقة), search by shipment code or phone, saved views, column chooser, bulk actions, export. Empty: "الطلبات المأكدة بتظهر هنا لوحدها". Status chip with hint on hover.
OP-03 Shipment page VLT-5530127 (DocumentPage): header with status + الخطوة الجاية, MoneyMilestones (اتطلبت 16 ديسمبر 9:12 ص → اتحصّلت من المندوب 12:48 م → دخلت الخزنة — → عمولة المندوب اتصرفت —), stage progress, tabs: السجل الزمني · المحاولات والمكالمات · إثبات التسليم · الفلوس · سجل التعديلات · الربط. Variants: a بوسطة shipment (carrier logo, same timeline), closed shipment with "البيانات اتقفلت".
OP-04 Create shipment (phone or manual orders): simple form by default + "إعدادات متقدمة" (weight, dimensions, pieces, request type: توصيل · توصيل جزئي · استبدال · استرجاع), live fee breakdown (CalcBreakdown), duplicate-phone warning "ممكن تكون مكررة · فيه شحنة لنفس الرقم من ساعتين".
OP-05 Import shipments: template download, upload, row validation report "182 صف سليم · 3 فيهم أخطاء", fix and retry, partial success.
OP-06 Pickup requests: list by time window, PK-2026-0388 assigned to عادل كمال, acceptance status; state courier rejected with reason.
OP-07 Scan station (ScanStation full screen): job picker استلام · توزيع · مرتجعات · تحويل · جرد; run KD-MAD-2026-01842 "اتعدّ 12 من 18"; states: wrong route "الشحنة دي تبع خط حلوان – تحطها هنا برضه؟", duplicate, unexpected, offline scanner, "اعتمد وسلّم".
OP-08 Dispatch board "وزّع على المناديب": routes with counts and cash "المعادي – دجلة · 5 شحنات · 6,210 ج.م", suggested courier, drag parcels, capacity hint, "اعتمد وابعت للمندوب"; blocked state for #3190 (R1); the outside-route parcel suggests بوسطة.
OP-09 Run sheet KD-MAD-2026-01842 (DocumentPage): header, 18 parcels with live progress, print; state "المندوب لسه ما وافقش".
OP-10 Live map: حسن and سيد during runs only, last event, delay flag; empty "مفيش مناديب في الطريق دلوقتي · الخريطة بتظهر المندوب وهو شغال بس" (R3).
OP-11 Undelivered & returns: grouped by reason, bulk "حاول تاني بكرة" / "رجّعها للتاجر", attempts "1 من 3"; state max attempts reached (R5).
OP-12 Branch transfer BT-2026-0071: scan out, in transit, scan in "وصل 58 من 60 · 2 ناقصين", incident INC-2026-0019.
OP-13 Stocktake: section picker, scan, result "متوقع 47 · لقينا 46 · 1 مش متوقعة".
OP-14 Courier hand-over "تسليم الفلوس" (accountant: تسوية المندوب) for سيد رجب today, and TS-MAD-2026-0611 for حسن yesterday: three blocks (الفلوس · الشحنات اللي راجعة · العمولة) each with "اتعدّ 0 من 4" counters, difference flow with approval (شورتج 200 approved by إيهاب سالم), "اقفل التسليم" posts the entry (link "شوف القيد JV-2026-004812"), print. States: shortage, overage, parcel missing (needs "مع المندوب لبكرة" or "مفقودة"), carried over.
OP-15 Cash with couriers: couriers × amount × since when × last hand-over, colour by age, "اطلب تسليم" (WhatsApp); celebrate state "كل المناديب سلّموا فلوسهم".
OP-16 Couriers list + courier page (one agent list with role chip توصيل / مبيعات / الاتنين): profile, route, commission list, cash with him, devices, rating, complaints; deactivation blocked "حسن معاه 11,870 ج.م و 8 شحنات – اقفل تسليمه الأول".
OP-17 Routes & zones: governorate → area tree (Egypt seed), route editor with map, overlap warning.
OP-18 Delivery price lists: grid (destination rows × columns: وزن أساسي · سعر أساسي · كل كيلو زيادة · رسوم إرجاع · رسوم تحصيل) with a «?» on each column, "جرّب سعر" calculator (the 90 ج.م example), assignment; R9 note on top.
OP-19 Commission lists: per zone, fixed / % of delivery fee, pickup commission, preview "لو اتطبقت على الشهر اللي فات: 4,870 ج.م".
OP-20 Delivery settings: mode (بوصّل طلباتي · شركة شحن), proof rules (R4), max attempts 3, reasons with next step, extra sub-statuses, refusal setting link (D17), courier must accept runs (on/off), data lock 7 days, GPS rule text (R3); the implementer-only part marked "إعدادات متقدمة".
OP-21 Notification matrix (the ONE matrix for the whole account; draw it here, later messages reuse it): rows = events (طلب اتأكد · شحنة اتطلبت · اتسلمت من التاجر · في المخزن · خرجت للتوصيل · اتسلمت · متسلمتش · هنحاول تاني · راجعة · رجعت · كشف اتعتمد · تسليم فلوس اتقفل · فاتورة اتعملت · موافقة مطلوبة · مخزون قليل), columns = recipients (العميل · المندوب · فريقك · المدير) × channels (جوه البرنامج · إشعار موبايل · واتساب · SMS · إيميل), template editor AR + EN with preview. WhatsApp confirmation templates show locked ("قواعد المنصة · مش بتتعدل"). State: channel not connected → link to الربط.
OP-22 (P3 · وضع شركة شحن) Shipper statements & payouts: متجر هدى weekly InstaPay, statement = تحصيل − رسوم توصيل − رسوم تحصيل − رسوم إرجاع = صافي ليها, payout voucher for approval.
OP-23 (P3 · وضع شركة شحن) Shipper portal: create/track shipments, pickups, statement, requests "اطلب تسوية · اطلب مرتجعاتي · اطلب مواد تغليف"; registration pending state.
OP-24 (P3) Support desk "الدعم والشكاوى": inbox, ticket page linked to shipment and courier ("المندوب طلب فلوس زيادة"), department, SLA timer.

COURIER APP (file 9, Android, AR first + EN; every status shows its next-step line)
AP-01 Login: company code VOLT-24 ("الكود من الشركة اللي شغال معاها"), phone, password, 4-digit PIN setup; states wrong code, courier disabled.
AP-02 النهارده (حسن at 1:20 م): counters (فاضل 8 · اتسلمت 9 · متسلمتش 1), card "معاك دلوقتي 11,870 ج.م", "عمولتك النهارده 90 ج.م", big button; states no run yet "مفيش كشف النهارده لسه", offline banner, "3 حاجات مستنية نت".
AP-03 Accept run / pickup: summary "18 شحنة · 21,450 ج.م تحصيل", قبول / رفض with reason.
AP-04 Pickups (عادل): list + PK-2026-0388 detail, scan per parcel, "38 من 40" needs explanation before confirming.
AP-05 Deliveries list: ordered cards, drag to reorder, "رتّب بالمسافة", filters (فاضل · اتسلمت · متسلمتش); all-done state "خلصت · روح سلّم الفلوس".
AP-06 Shipment card VLT-5530127: name, call + WhatsApp buttons, map, cash amount 14,549, "مسموح يفتح الشحنة" flag, pieces, notes, actions at the bottom; locked state after 7 days.
AP-07 Deliver: full or partial (VLT-5530129 ticks 2 of 3 → "هتحصّل 448 ج.م"), payment method (كاش · كارت على الماكينة · تحويل محفظة), proof steps: code "اطلب من العميل الكود اللي جاله واتساب" (wrong-code state), signature, photo; offline queued "مستني نت – هيتبعت لوحده".
AP-08 Not delivered: reason list with next step, retry date or return; refused (R6 sentence + 50 ج.م); max attempts state.
AP-09 Returns: bulk scan back to the hub, piece counts.
AP-10 Branch transfer: scan out / scan in, mismatch.
AP-11 فلوسي (plain words, no accounting terms): استلمت النهارده 11,870 · سلّمت للخزنة 0 · معاك دلوقتي 11,870 · عمولتك 90 · عليك 200 (عجز إمبارح) · history by day.
AP-12 Notifications: new run, address changed, order cancelled "الطلب اتلغى – متسلموش", cash amount changed (must tap "فهمت" before delivering), hand-over closed.
AP-13 حسابي: language, high-contrast mode, device, help, delete account.
AP-14 Sync status: queued actions with original time, last sync, "ابعت دلوقتي"; all sent "كل حاجة اتبعتت".

ACCEPTANCE CHECKS
Q-01 No frame lets an unconfirmed order into a run; #3190 blocked state exists.
Q-02 No app frame mentions call log, SMS or tracking outside a run; the live-map empty state explains the rule.
Q-03 Every status shown uses the 19-status dictionary and has a next-step line; merchant-facing lists use the 6 stages only.
Q-04 Code proof appears for VLT-5530127 (14,549 ≥ 2,000) and not for small cash orders.
Q-05 Numbers agree: 15,080 = 11,870 + 3,210 on OP-01, OP-15, AP-02, AP-11; run 18 / 9 / 1 / 8 everywhere; TS-MAD-2026-0611 shows 14,300 / 14,100 / 200 / 130.
Q-06 The words مانيفست, الكابتن, السائق appear nowhere.
Q-07 The shopper shipping price (50) and the internal cost (price list) are never shown as the same thing.
Q-08 Every list has empty, loading, error and offline states; the app has offline + high-contrast variants.
Q-09 P3 frames carry the caption "(P3 · وضع شركة شحن)" and do not appear in فولت's sidebar.
Q-10 OP-21 is the only notification matrix; WhatsApp confirmation rows are locked.

REQUIRED REPLY FORMAT
1. Table: ID (OP-01 … OP-24, AP-01 … AP-14) | Done / Partly / Not done | frame captions created.
2. Q-01 … Q-10 Pass / Fail.
3. Screen count in file 9 and total.
4. Partly / Not done items with reasons; choices you made where unclear (one line each).
5. If not finished, end with "continue from ID X".
```
