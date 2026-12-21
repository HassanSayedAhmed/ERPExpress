# Round 4 business review: Prompts 5–8 vs the design export of 17 Dec

Sources: 7 clean design files in `v4/clean`, plus `v4/spec.txt`, the constitution, and the Round 3 prompts.
File numbers below: 1 Design system · 2 Storefront A · 3 Merchant orders/wallet · 4 Onboarding/design · 5 Storefront B · 6 Merchant rest · 7 Admin · sp Spec.

## 0. Headline: what actually changed

I diffed the visible text of round 3 against round 4:

| File | Changed lines (v3 → v4) |
|---|---|
| 1 Design system | **0** |
| 2 Storefront A | 2 (one label) |
| 3 Merchant orders/wallet | 89 |
| 4 Onboarding/design | 17 |
| 5 Storefront B | 14 |
| 6 Merchant rest | 14 |
| 7 Admin | 10 |
| Spec | 6 paragraphs |

The screen count is unchanged at 24 / 22 / 26 / 20 / 38 / 39 / 18 = 187. The raw HTML of every file did change, but mostly through one new CSS rule ("Phones: no control under 44px") added to every frame.

Most of what changed this round is glossary and wording. It does not match Prompts 5–8: the business-rule, status, admin and sample-data work is almost all still missing. The visible note «افتراض: «Prompt 1b» ما وصلناش» is still on the admin move screen, and the spec still says "163 screens" and "C1–C8". **Prompts 5–8 most likely did not reach Duet, or reached it only in part** (the glossary pass of Prompt 5 §4, part of Prompt 7, and one line of Prompt 8).

What did change:
- Wording:
  - «الزبونة/الزباين» → «العميل/العملاء».
  - Bare «اشحن» fixed.
  - «امسح الكل» → «امسح الفلاتر».
  - «جي آند تي» → «J&T».
- Merchant screens:
  - Old "Payment methods" screen rebuilt: COD is now a switch.
  - The `${ic('lock'…)}` code leak removed.
  - Order times on the orders list re-timed: #10489 12:19, #10486 11:46, #10477 6:11.
  - Frames that wrongly carried a "#10486" header renumbered.
  - Carrier picker: J&T greyed out.
  - Top-up references made unique.
  - The "customer voice" block added to Store design.
- Admin:
  - The Fawry pending amount changed to 500.
- Spec:
  - MaskedCustomer and ConfirmationTimeline definitions updated.
  - Font line updated (Plex or Inter for English).
  - Stepper order and COD switch described.

---

## 1. Item-by-item status for Prompts 5–8

Legend: **Done** · **Partial** · **Missing** (not changed) · **Wrong** (changed, but now contradicts the rule).

### Prompt 5: global rules, statuses, sample data, spec

| # | Item | Status | Evidence (file · caption · quote) | Still missing |
|---|---|---|---|---|
| 5.0 | Remove the «Prompt 1b» note | Missing | 7 · Move to a dedicated database · «افتراض: «Prompt 1b» ما وصلناش…». Spec L78 says the same. | Delete it from the screen and from the spec. |
| 5.1.1 | Undeliverable WhatsApp rule (no timer, «ما وصلتش» badge, immediate reveal, shopper fixes number) | Missing | 2 · Order placed · fix number… · «الرقم ده مش عليه واتساب. المتجر هيكلمك يأكد الطلب.» Nothing in files 3, 7, 1 or the spec. | The whole rule: order placed, tracking, list badge, detail with «اكشف دلوقتي», reveal-dialog text, timeline step, admin lookup, spec. The current text promises a call that is impossible, because the merchant can't see the number. |
| 5.1.2 | Refusal-at-door rule bound to Returns settings | Missing | 5 · Shipping and returns · «ترفضها ومش هتدفع غير الشحن». 5 · Store pages · «لو رفضتها، مش بيتحصّل منك أي مبلغ». 5 · Tracking returned · «مش هيتحصّل منك أي مبلغ». | The setting in Returns, and one sentence on the shipping page, terms, FAQ, tracking and the WhatsApp "returned" message. |
| 5.2a | Six-status table in file 1, spec and admin | Missing | 1 · intro · «المتجر مقفول (closed by the merchant or platform)». Spec L67 lists 4 statuses. Admin tabs have 5 (no «لسه بيجهّز»). | «لسه بيجهّز» exists nowhere. The table is in neither file 1 nor the spec. |
| 5.2b | File 1: closed only by the merchant | **Wrong / Missing** | 1 · intro L305 · «"قيد المراجعة" is only an abuse-case label in admin, never a merchant status» | This contradicts constitution VI (CRITICAL). |
| 5.2c | «لسه بيجهّز» and «قيد المراجعة» badges in file 1 | Missing | 1 · StatusBadge preview, merchant status = شغال / في فترة السماح / التأكيد متوقف / المتجر مقفول | Add both badges, AR and EN. |
| 5.2d | Merchant «قيد المراجعة» banner on overview and orders list | Missing | Not in files 3 or 6. Only admin shows a preview: 7 · Admin action confirmations · «متجرك قيد المراجعة من 12:52 م.» | Draw it in files 3 and 6. |
| 5.2e | One pause wording «الرصيد نزل تحت −50 ج.م» | Missing | 1 and 3 · «التأكيد متوقف · الرصيد منخفض». 3 · «عدّى حد السماح (-50 ج.م)». 1 · «(at the grace limit)». | Use one sentence everywhere. |
| 5.3.1 | Owner هالة منصور; remove كريم | Partial | Hala appears in Sign up, Overview, Settings. Karim is still in: 3 · Wallet · «بواسطة كريم فتحي»; 3 · English · «by Karim Fathy»; 4 · Save and resume · «أهلًا كريم»; 6 · Overview KPIs · «أهلًا كريم»; 6 · English · «Hi Karim»; 6 · Sign in states · «karim@lamsa.com»; 6 · Team and permissions · «كريم فتحي». | Replace every one. |
| 5.3.2 | Staff مصطفى عادل (012 3456 7890) and يوسف (الشحن); one roster; customers never staff | Missing | 6 · Settings and team · «مصطفى عادل \| 011 2904 3316». Same screen: «يوسف طارق … مسؤول الطلبات». 6 · Team and permissions roster: هالة, كريم فتحي, مصطفى, سارة حسن. 3 · Orders desktop · «#10466 … مصطفى عادل \| بالكشف». 6 · Customers states · «مصطفى عادل \| بالكشف \| 012 1100 2299». 6 · Team invite · «[value:012 1100 2299]». | There are two different rosters. The staff member is the customer of #10466. Staff number 012 1100 2299 is also a customer number. |
| 5.3.3 | One price per product | Missing | Basic T-shirt (تيشيرت قطن بيزك): 249 (6 · Products), 299 (2 · Checkout several items), 349 (3 · Order detail #10477). Long olive dress (فستان زيتي): 1,099 (6 · Products; 5 · Home), 999 (5 · Listing). White sneaker (كوتشي أبيض): 649 / 674 (3 · Order detail cancelled) / 299 (3 · Delivered, returned). | Use the sheet's prices everywhere. |
| 5.3.4 | Sizes S–XXL, «XXL خلص» | Partial | The product page is correct. 2 · Product page · size first · «XL خلص.» with an XS chip. | Fix the size-first sheet. |
| 5.3.5 | Shipping zones 50 / 60 / 70 / 75, no New Valley or Matrouh | Done | 5 · Shipping and returns and Trust lines match. | Minor: #10532 in Beheira totals 822 = 747 + 75 (should be +60 → 807). |
| 5.3.6 | Free shipping from 3,000 | Missing | 5 · Home · «الشحن مجاني فوق 1,500 ج.م». 6 · Shipping settings · «[value:1,500]». Spec L482. | #10461 (2,397) still pays shipping below a 1,500 threshold. |
| 5.3.7 | Bosta the only carrier, 55 ج.م, one pickup window; others «اربط»; spelling J&T | Partial | Done: J&T spelling, greyed in 3 · Carriers. Not done: 3 · Order detail confirmed · «بوسطة \| متربطة … \| 65 ج.م» vs 3 · Carriers · «55 ج.م للقاهرة». Pickup «من 10 ص لـ 2 م» (3) vs «يوميًا 2–4 م» (6 · Shipping settings). | One price and one window. |
| 5.3.8 | #10489 | Partial | Merchant: 799, 15, Nasr City, COD. But 5 · Tracking · card · «طلب #10489 · لمسة \| اتدفع بالكارت», and 5 · Tracking delivered · «وصلك يوم 16 ديسمبر». | Card examples must use #10484 or #10490. Don't show #10489 delivered. |
| 5.3.9 | #10488 fee 5 | Missing | 3 · Orders desktop · «558 ج.م / 15 ج.م \| لو اتأكد» | 498 → tier 5. |
| 5.3.10 | #10486 (delivered 11:46, confirmed 11:58, not shipped) | Partial | Merchant OK: name, phone 010 4455 6677, المعادي, 11:58. 7 · Order lookup · «الطلب اتسجّل \| 16 ديسمبر · 11:52 ص», «اتشحن مع بوسطة \| 1:05 م», «منطقة 1 · الجيزة», initials «م●●●● ع●●●». 6 · Shipments · «#10486 \| سارة عبد الرحمن … مستني المندوب». | Admin lookup and Shipments contradict the sheet. |
| 5.3.11 | #10484: 999 everywhere, fee on 949 | Partial | 3 · Order detail card · «اتدفع \| 999 ج.م» (correct). 3 · Orders desktop · «949 ج.م» as total. 3 · Wallet ledger · «مدفوع بالكارت · على 1,120 ج.م». | Fix the list total and the ledger base. |
| 5.3.12 | #10477: one revealed name | Missing | 3 · no reply, Reveal · «محمود سعيد». 3 · Cancel and reveal dialogs and 6 · Mobile A · «عمرو شوقي». 3 · Cancel and reveal · «#10477 \| مؤكد \| النهارده 11:52 ص» (before the 12:24 reveal). 3 · Carriers · «#10477 \| الشحنة فشلت». | One name, and no "confirmed/shipped" frames for a no-reply order. |
| 5.3.13 | #10474 = 709 | Missing | 3 · Orders desktop · «674 ج.م» | 649 + 60 = 709. |
| 5.3.14 | #10466 placed yesterday 11:20 م; customer أحمد سمير; fee base 863 | Missing | 3 · Orders desktop · «#10466 \| النهارده 9:31 ص» (revealed 9:40). Ledger · «على 860 ج.م». Customer: مصطفى عادل. | Reveal still comes 9 minutes after placing. Base 860 + 60 ≠ 923. |
| 5.3.15 | #10461: 2,447, below the threshold, same product | Partial | 3 · Shipped · «يتحصّل عند الاستلام \| 2,447 ج.م» (correct). 3 · Carriers · «#10461 \| التسليم فشل … 1:30 م» vs 3 · Shipped · «خارجة للتوصيل 1:40 م». 6 · Mobile A · «#10461 · هبة محمود \| التسليم فشل». | Threshold still 1,500. Failed delivery and out-for-delivery overlap, both after "now" (12:24). |
| 5.3.16 | Paused frames use only #10531–#10533; no #10486 header on other orders | Done | 3 · Order detail paused · «طلب #10531». The headers were renumbered. | New slip: #10477 header shows «مؤكد · 11:52 ص». |
| 5.3.17 | «4 طلبات ≈ 50 ج.م» | Missing | 3 · Wallet · «مستني تأكيد: 4 طلبات ≈ 45 ج.م». 6 · Overview KPIs · «≈ 45 ج.م». 6 · English · «≈ EGP 45». | Also, 45 matches neither 15+5+15+15 nor the fees as drawn (15 × 4 = 60). |
| 5.3.18 | Products list: the same 24 products on phone and desktop | Missing | 6 · Products, desktop · «8 منتجات في 3 أقسام» | — |
| 5.3.19 | Wallet: 1,240; distinct references; 1 reveal today | Partial | Balance 1,240 correct. References are unique now: 118163 / 118204 / 118205 / 118206 / 118151, but expired is 118151, not 118171. Team · «كشف لحد 10 في اليوم · النهارده 3» vs ledger, which shows 1 reveal. | Fix the reveal counter. Expired reference should be 118171. |
| 5.3.20 | Correct weekdays, ص/م everywhere, no event after "now", honest time windows | Missing | 1 · TrustStrip · «يوم الخميس 18 ديسمبر» (it's a Friday). 5 · WhatsApp every message · «10:21» and «18:02» (no ص/م; the late-tap reply comes before the tap). After-now events: 3 · Wallet below grace · «#10529 \| 12:40 م»; 6 · Store settings · «مقفول من 2:10 م». 6 · Overview desktop · «اتسلّم آخر 7 أيام 58» vs KPIs · «اتسلّم الشهر ده 58». | — |
| 5.3.21 | Same product data on every frame | Missing | Warranty «سنة» (2 · inline form, 5 · Volt home, 4 · Step 8) vs «سنتين» (2 · product page). Nova 12 128 GB at 15,999. | — |
| 5.4.1 | «الزبونة/الزباين» → «العميل/العملاء» | Done | Diffs in 6 and 7. Only file 1's "don't write" column still shows them (that's intended). | — |
| 5.4.2 | Bare «اشحن» | Done | Only the Voice "don't write" column remains. | — |
| 5.4.3 | «استبدال واسترجاع 14 يوم» | Missing | 4 · Store design (×6) · «استبدال 14 يوم \| من غير أسئلة». 5 · Home desktop · «استبدال 14 يوم». | — |
| 5.4.4 | One status vocabulary | Missing | «بانتظار التأكيد» (6 occurrences, e.g. 1 · StatusBadge) vs «مستني التأكيد». «بلا رد» (12) vs «من غير رد» (16). «تم الشحن» vs «اتشحن». | — |
| 5.4.5 | Neutral voice across لمسة's storefront, plus the neutral main button in file 1 | Partial | Added: 1 · Voice preview neutral column, and 4 · Store design voice block. But the storefront is unchanged: 2 · Product page · «اختار المقاس الأول»; 2 · Checkout · «بالضغط على اطلب الآن انت موافق»; 5 · Home desktop · «آراء العميلات». File 1 lists «امسح الفلاتر» as both the neutral and the masculine form, while 4 · Store design says «مسح الفلاتر \| محايد». | Apply the voice to files 2 and 5. Fix the neutral column (مسح / اختيار / الطلب الآن). Button preview still shows «اطلب الآن». |
| 5.4.6 | Remove 🔗 | Missing | 6 · Store settings · «🔗» | — |
| 5.4.7 | Fix the `${ic('lock'…)}` leak | Done | 6 · WhatsApp messages | Leaves «بعد6 ساعات» with no space. |
| 5.4.8 | Dates in inputs as «8 مارس 2027» | Missing | 6 · Discounts · «[value:2027-03-08]». 7 · Fee settings · «[value:2027-01-01]». | — |
| 5.5a | ConfirmationTimeline full chain in AR and EN in file 1 | Missing | 1 · ConfirmationTimeline AR: placed / sent / delivered / read / confirmed / shipped / delivered-or-returned. No «ما وصلتش», «اتلغى/ما ردش», «اتكشف». | Only the spec text was updated (spec L440). |
| 5.5b | EN «Message delivered» vs «Order delivered» | Missing | 1 · «Delivered12:16 pm» … «Delivered / returned». Also «reveal the details in 3:12:05». | — |
| 5.5c | «مؤكد · بالكشف» in the Tabs preview | Missing | 1 · Tabs preview has no such tab. | — |
| 5.6a | Spec page counts 24 / 22 / 26 / 20 / 38 / 39 / 18 | Missing | sp L4 · «All 163 screens…». Table: 12 / 16 / 14 / 23 / 23 / 9. | — |
| 5.6b | Spec admin section: 18 screens, 10 menu items | Missing | sp L593 · «side menu of eight sections. All nine screens». sp L28 / L592 · «C1–C8». | — |
| 5.6c | Spec MaskedCustomer | Done | sp L437 · «only products, total, governorate and city show» | — |
| 5.6d | Spec: status table, two new rules, database section | Missing | sp L44–L69: 2-column pause/close table only. "connections" still at L69 and L611. | — |
| 5.6e | Spec: 18 templates (9 × AR + EN) | Missing | sp L497 · «All nine WhatsApp templates» | — |

**Prompt 5 totals (45 rows): Done 6 · Partial 9 · Missing 29 · Wrong 1.**

### Prompt 6: storefront

| # | Item | Status | Evidence | Still missing |
|---|---|---|---|---|
| 6.1 | Desktop checkout: searchable city; second phone right after the phone | Missing | 2 · Checkout · desktop · «المدينة أو المنطقة [value:الشيخ زايد]», and «رقم تاني» after the address | — |
| 6.2 | Coupon states in the cart, carried to checkout | Missing | 5 · Cart has only «عندك كود خصم؟ [placeholder:اكتب الكود]» | Applied / remove / invalid / expired / minimum not met. |
| 6.3 | Card frames show «اتدفع بالكارت \| 799 ج.م» | Missing | 5 · Tracking card frame and 5 · Card payment · checking both end with «تدفع عند الاستلام \| 799 ج.م» | — |
| 6.4 | Undeliverable state on order placed and tracking | Missing | See 5.1.1 | — |
| 6.5 | No «لكل المحافظات»; use «شحن لـ 25 محافظة · 2 لـ 6 أيام» | Missing | 5 · Home · «شحن لكل المحافظات». 2 · Product page · «لكل المحافظات». 1 · StoreHeader and TrustStrip. 4 · previews. | — |
| 6.6 | Full footer on every frame, desktop included | Missing | 5 · Home · desktop footer: «المساعدة \| تتبّع الطلب \| الشحن والاسترجاع \| تواصل معانا». No about, privacy or terms. | — |
| 6.7 | Volt in electronics mode (compare strip, specs on cards); بيت العسل in food mode (bundles, reorder) | Missing | 5 · Home and listing · Volt home has no compare strip. Honey home shows plain cards «عسل سدر جبلي 500 جم … 420 ج.م». | — |
| 6.8 | Replace «01xxxxxxxxx» with the +20 field; consent line on back-in-stock | Missing | 5 · Track · find your order and 5 · Product sold out · «[placeholder:01xxxxxxxxx]» | — |
| 6.9 | English LTR frames: about, terms, shipping, contact/FAQ, every tracking state, checkout errors; EN switch keeps the page | Missing | No new screens (count still 38). | — |
| 6.10 | Saudi checkout accepts «05X» and normalizes to +966 | Missing | 2 · Checkout · Saudi Arabia · «[placeholder:5X XXX XXXX]» | — |
| 6.11 | Review link on the same domain as the tracking link | Missing | 1 and 5 · tracking «lamsa-eg.[platform].com/t/k7Qx9…» vs review «lamsa.com/r/k7Qx9…» | — |
| 6.12 | WhatsApp cancelled: AR shows only «رجّع الطلب», EN only «Restore order»; late-tap reply comes after the tap | Missing | 5 · WhatsApp every message · Arabic · «رجّع الطلب \| Restore order». English frame also shows «رجّع…». The tap is at 18:02, the reply at 10:21. | — |
| 6.13 | Privacy page covers the paid reveal | Missing | 5 · Store pages · «المتجر بيشوف اسمك ورقمك وعنوانك بعد ما تأكد الطلب بس.» | The word «بس» now makes the page factually wrong. |
| 6.14 | Minimum 13 px; English polish | Missing | 12 px is still used for counts, table headers and WhatsApp mock text (CSS «font:400 11px», «font:600 12px»). 5 · English WhatsApp · «Your opinion helps, you can review…». | — |
| 6.15a | Long olive dress = 999 | Missing | 5 · Home · «فستان زيتي طويل بأكمام 1,099 ج.م» | — |
| 6.15b | Size sheet S–XXL | Missing | See 5.3.4 | — |
| 6.15c | Volt Nova 12 128 GB = 14,499 | Missing | 5 · Home and listing · «موبايل نوفا 12، 128 جيجا … 15,999 ج.م» | — |
| 6.15d | Volt warranty «سنتين» everywhere | Missing | 5 · Volt home · «ضمان الوكيل سنة على كل الأجهزة». 2 · inline form · «ضمان الوكيل سنة». | — |
| 6.15e | Field preview Cairo shipping 50 | Missing | 1 · Field preview, raw HTML data-money="60" | — |
| 6.15f | TrustStrip «الجمعة 18 ديسمبر» | Missing | 1 · TrustStrip · «يوم الخميس 18 ديسمبر», EN «Thursday, 18 Dec» | — |
| 6.15g | Contact number «010 0555 0182» | Done | 5 · Contact and FAQ · «اتصل 010 0555 0182» | — |

**Prompt 6 totals (21 rows): Done 1 · Partial 0 · Missing 20.**

### Prompt 7: merchant

| # | Item | Status | Evidence | Still missing |
|---|---|---|---|---|
| 7.1a | Old "Payment methods": COD as a switch | Done | 6 · Payment methods · «تقدر تقفله لو عندك بوابة كارت متوصلة» | — |
| 7.1b | Old team matrix and roster removed (keep the new 7-row matrix and one roster) | Missing | 6 · Settings and team still has the old 3-role matrix and a different roster | — |
| 7.1c | Desktop products list (24 products, Draft tab, bulk) | Missing | 6 · Products, desktop · «8 منتجات في 3 أقسام» | — |
| 7.1d | Desktop product editor with the new fields | Missing (not changed) | 6 · Product editor unchanged apart from one word | — |
| 7.1e | Desktop overview with the new KPI tiles | Missing | 6 · Overview, desktop · «طلبات النهارده7 … رسوم الطلب45 ج.م» (old tiles) | — |
| 7.2 | Day-1 KPI tiles shown as «—» above the checklist | Missing | 6 · Overview KPIs · day 1 shows only the checklist and «لسه مفيش طلبات» | — |
| 7.3 | Shopper-address setting in Store design, linked from Settings | Partial | Added: 4 · Design: store type… · «طريقة مخاطبة العملاء». Settings keeps a full copy rather than a link. | Two editable copies. Make Settings a link. |
| 7.4 | Carrier picker: only Bosta at 55 in both pickers; one window; J&T spelling | Partial | J&T done. Bosta 65 vs 55; two pickup windows. | — |
| 7.5 | Shipments list matches orders | Missing | 6 · Shipments · «#10486 \| سارة عبد الرحمن … مستني المندوب» | — |
| 7.6 | Undeliverable state: badge, «اكشف دلوقتي», dialog text | Missing | — | — |
| 7.7 | «قيد المراجعة» banner; «لسه بيجهّز» on save-and-resume | Partial | 4 · Save and resume · «المتجر لسه مش منشور. محدش يقدر يفتحه» (the meaning, not the status name). No banner. | — |
| 7.8 | Email field on sign up | Missing | 6 · Sign up: name, phone, password only | — |
| 7.9 | Countdown «بعد 5 س 56 د» everywhere | Partial | List and CTA OK. 3 · Order detail waiting · «تقدر تكشف البيانات بعد 5:56:00». 1 · «3:12:05». | — |
| 7.10 | Onboarding step 5 shows the free subdomain | Missing | 4 · 5 · Generated store preview · desktop · «lamsa.com» | — |
| 7.11 | Daily reveal counter = ledger (1) | Missing | 6 · Team and permissions · «النهارده 3» | — |
| 7.12 | Overview chart ends on الأربع 16 | Missing | 6 · Overview, desktop: bars سبت … خميس, جمعة (ends on Friday) | — |
| 7.13 | English polish | Partial | «Automatic» done. Still: «Placed Today 6:11 AM»; durations «6h 12m» / «6 h 12 min» / «5 h 56 min»; «Top-up · Mobile wallet» (no Paymob); UK «colours»; English onboarding has 3 style options (AR has 4: «شبابي»). | — |

**Prompt 7 totals (17 rows): Done 1 · Partial 5 · Missing 11.**

### Prompt 8: admin

| # | Item | Status | Evidence | Still missing |
|---|---|---|---|---|
| 8.1a | Remove «410 من 1,000» connections | Missing | 7 · System health · «410 من 1,000 \| كل صف عليه رقم المتجر» | — |
| 8.1b | Dedicated databases as «1.9 من 10 جيجا» plus last backup per database | Missing | 7 · System health · «ستايل كورنر \| 1.9 جيجا \| 2 نوفمبر 2026» | — |
| 8.1c | Merchants list: database column and filter | Missing | 7 · Merchants columns: «المتجر \| النوع \| مؤكد آخر 30 يوم \| الرصيد \| الحالة» | — |
| 8.1d | Move dialog: Express 10 GB warning; storefront keeps taking orders; only the dashboard read-only; merchant notification | Missing | 7 · Move · «المتجر هيبقى للقراية بس أثناء النقل» | — |
| 8.2 | Unconfirmed order shows «مخفي» only | Missing | 7 · Integration settings and customer data · «طلب #10489 · لمسة \| مستني تأكيد», then «م●●●● ع●●●», «010 ●●●● 1234» | **CRITICAL** (constitution III). |
| 8.3a | Fee-settings save needs a required reason | Missing | 7 · Fee save and simulation: no reason field | — |
| 8.3b | Closing an abuse case opens a reason dialog | Partial | 7 · Abuse cases · «كل إجراء هنا محتاج سبب» with a warn dialog. No dialog drawn for «اقفل الحالة من غير إجراء». | — |
| 8.4a | Abuse signal «صاحب أكتر من متجر / نفس الجهاز» | Missing | — | — |
| 8.4b | «قيد المراجعة 4» matches the cases | Missing | 7 · Merchants · «قيد المراجعة 4». Abuse list shows 1 store under review. | — |
| 8.5 | «رسايل ما وصلتش» in WhatsApp integration and the lookup log | Missing | 7 · Integrations · «وصلت98.6% \| الباقي رقم مالوش واتساب» (no list or state) | — |
| 8.6a | Fee simulation uses avg 13.8 | Missing | 7 · Fee save · «متوسط الرسوم للطلب \| 14.70 ج.م» vs Dashboard «متوسط 13.8» | — |
| 8.6b | Today's chart bar = today's KPI | Missing | Dashboard bar for the 16th = 18.4 (thousand) vs «اتأكدت9,330» | — |
| 8.6c | WhatsApp: one period label; confirm messages = sent cash orders | Not verified / likely Missing | Integrations «آخر ساعة 14,820» vs Dashboard cost «النهارده» | — |
| 8.6d | Stores on WhatsApp include grace-period stores | Missing | 7 · Integrations · «رقم واحد لكل المتاجر · 1,284 متجر» (active only; grace = 58) | — |
| 8.6e | Style House adjustment: same date and status everywhere | Missing | Ledger · «15 ديسمبر · 4:15 م … وافقت منى». Audit · requested «16 ديسمبر · 9:41 ص», approved «1:14 م». Approval queue still pending. | — |
| 8.6f | Style Corner moved on one date | Missing | Health · «2 نوفمبر 2026» vs Audit · «16 ديسمبر · 11:05 ص» | — |
| 8.6g | TP-2026-118187 agrees; Paymob last failure agrees | Missing | Ledger · «شحن فشل … البنك رفض» vs Health · «مهلة الرد خلصت» | — |
| 8.6h | Fee history includes 100 → 150 | Missing | 7 · Fee settings history: 3 rows (1 Sep, 1 Jun, 4 May). Only the audit log has 100 → 150. | — |
| 8.6i | #10486 matches the sheet; no event after now; no data view before a reason is possible | Missing | Lookup: placed 11:52, shipped 1:05 م, الجيزة. Audit · «12:30 م \| عرض بيانات عميل … الشحنة ما وصلتش», before it shipped at 1:05. | — |
| 8.6j | «طلبها فريق الدعم» → list who requested | Missing | 7 · Dashboard · «3 تسويات مستنية موافقة \| طلبها فريق الدعم» | — |
| 8.6k | «الشهر ده» vs «آخر 30 يوم» show different numbers | Missing | Dashboard · «لمسة … 322» (this month) = Merchants · «مؤكد آخر 30 يوم … 322» | — |
| 8.7 | «قوالب متوافق عليها 18 من 18 · عربي + إنجليزي» | Missing | 7 · Integrations · «قوالب متوافق عليها9 من 9 \| عربي» | — |
| 8.8 | «مفتوح للزباين» → «للعملاء» | Done | 7 · Abuse monitoring, Admin action confirmations | — |

**Prompt 8 totals (23 rows): Done 1 · Partial 1 · Missing 21** (8.6c counted as Missing).

**Overall: 106 rows. Done 9 · Partial 15 · Missing 81 · Wrong 1.**

---

## 2. Constitution violations (Principles I–X)

| Sev | Principle | Violation | Where |
|---|---|---|---|
| CRITICAL | III | The admin sees initials and phone digits of an **unconfirmed** order (#10489: «م●●●● ع●●●», «010 ●●●● 1234»). | 7 · Integration settings and customer data |
| CRITICAL | III | The abuse case shows masked digits «011 ●●●● 0042» for orders that were never confirmed («العميل ما ردش على أي رسالة تأكيد»). | 7 · Abuse cases |
| CRITICAL | IV (C1) | There is no undeliverable-message rule, so an order with a non-WhatsApp number never starts its timer and gets stuck. The constitution says it MUST NOT be stuck forever. The shopper is told «المتجر هيكلمك», which is impossible under III. | 2 · Order placed; 3; 7; spec |
| CRITICAL | VI | File 1 says the platform can close a store and that «قيد المراجعة» is "never a merchant status". It also defines paused as "at the grace limit". «لسه بيجهّز» is undefined everywhere. | 1 · intro L300–306; spec L67 |
| HIGH | III | A confirmed order in the admin lookup shows partial name and digits («م●●●● ع●●●», «010 ●●●● 5678») before any reason is logged. It should show «مخفي» until the reason dialog. | 7 · Order lookup |
| HIGH | III | Staff number 012 1100 2299 (invite for مصطفى عادل) is also a customer number, and the staff member is the customer of #10466. That breaks customer/staff separation and the sample data. | 6 · Team and permissions; 6 · Customers states; 3 · Orders |
| HIGH | I | #10488 is charged tier 15 on 498 of products (should be 5). #10484's fee base reads 1,120 vs 949. | 3 · Orders desktop; 3 · Wallet ledger |
| HIGH | I / D5 | Admin refunds fees on a **returned** order («رجوع رسوم طلب #20931 مرتجع») and on a **reveal-then-refused** order (#10466). Principle I keeps the fee on these; refunds are for platform errors such as a duplicate message. | 7 · Audit log; 7 · Adjustment approvals; 7 · Admin action confirmations |
| HIGH | VIII | Saving fee settings has no required reason. | 7 · Fee save and simulation |
| HIGH | VIII | The old team matrix has no separate "cancel" or "see wallet" permissions and contradicts the new 7-toggle matrix. | 6 · Settings and team vs Team and permissions |
| HIGH | X (no dark patterns) | Refusal at the door: the shopper is told both "you pay shipping" and "you pay nothing". Card-paid frames still say «تدفع عند الاستلام». | 5 · Shipping and returns, Store pages, Tracking |
| MEDIUM | VII | The neutral voice is not applied on لمسة's storefront: «اختار المقاس الأول», «انت موافق», «آراء العميلات». File 1's neutral column lists «امسح الفلاتر» (an imperative). | 2, 5, 1 |
| MEDIUM | IV | Templates are not fully gender-neutral: «لو محتاج مساعدة» in "returned". The first template starts with «طلبك من لمسة» instead of the store name. | 1 · WhatsAppTemplates; 5 · WhatsApp |
| MEDIUM | IX | Glossary and status words are split: بانتظار/مستني, بلا رد/من غير رد, تم الشحن/اتشحن; «استبدال 14 يوم». Time formats lack ص/م or use a 24 h clock («18:02»). Dates use ISO «2027-03-08». | many |
| MEDIUM | IX | Not one sample dataset. Section 4 lists the contradictions. | all |
| MEDIUM | Platform constraints | Admin still shows «410 من 1,000» connections. There is no "dedicated also 10 GB" warning. During a move the store becomes «للقراية بس» (the storefront should keep taking orders). | 7 |
| LOW | X | 11–12 px text in shared CSS (counts, table headers, WhatsApp timestamps). Check the consent and helper lines in the storefront. | all src |
| LOW | Workflow | Spec doesn't "describe only what is drawn": 163 screens, C1–C8, nine admin screens, 4 statuses. | spec |

---

## 3. End-to-end flows: broken or missing steps

1. **COD order → WhatsApp confirm → ship → delivered → review.**
   - The main path is drawn.
   - Broken:
     - Admin lookup for #10486 shows it shipped at 1:05 م, but merchant Shipments shows it «مستني المندوب». The sheet says confirmed, not shipped.
     - The review link domain (`lamsa.com/r`) differs from the tracking link (`lamsa-eg.[platform].com/t`).
     - WhatsApp times lack ص/م.
     - The free-shipping threshold (1,500) contradicts the 2,447 order paying shipping.
2. **No reply → reminder at 2h → 6h → reveal.**
   - Drawn for #10477: delivered 6:12, reminder 8:12, reveal at 12:24.
   - Broken:
     - The revealed name differs (محمود سعيد vs عمرو شوقي).
     - The countdown format is mixed (5:56:00 vs 5 س 56 د).
     - The «4 طلبات ≈ 45» total is wrong.
     - #10466 is revealed 9 minutes after placing, which is impossible under the 6h rule.
3. **Cancel → restore within 30 min.**
   - The shopper side is drawn.
   - Missing: the merchant view during the 30-minute window (does the order go from «ملغي» back to waiting?), and whether the 6h timer resumes or restarts after a restore.
   - Broken: AR and EN buttons are mixed, and the late-tap reply comes before the tap. #10445 is cancelled at 9:20 ص in WhatsApp vs 11:40 ص in merchant.
4. **Auto-cancel after 3 days.**
   - Only the WhatsApp message exists (for #10474, which is still "no reply" in merchant).
   - Missing: a merchant order state «اتلغى لوحده · 3 أيام من غير رد», and the admin view.
5. **Undeliverable WhatsApp.**
   - **Entirely missing.** No timer start, no badge, no reveal path, no admin list.
   - The shopper frame promises a merchant call that can't happen (CRITICAL).
6. **Card order.**
   - Storefront card states, merchant #10484 and the ledger fee are drawn.
   - Broken:
     - Card tracking and "checking" frames say «تدفع عند الاستلام».
     - Card tracking uses #10489.
     - #10484 reads 949 (list) / 999 (detail) / 1,120 (ledger base).
7. **Wallet low → grace → paused → top-up (card / mobile wallet / Fawry) → messages resume.**
   - Drawn end to end with good copy.
   - Broken:
     - The pause wording is not unified.
     - #10529 is dated 12:40 م, after "now".
     - Admin says Fawry codes expire «بعد 48 ساعة»; merchant says «صالح لحد بكرة 9:47 ص (24 ساعة)».
     - A paused order shows «اكشف البيانات \| اشحن المحفظة عشان تكشف», which implies a top-up lets the merchant reveal right away, skipping the message and the 6h wait. Clarify that after a top-up the message goes out first.
8. **Onboarding → publish.**
   - Steps 1–8, "Store is live" and save & resume are drawn.
   - Missing: the «لسه بيجهّز» status, badge and storefront page («المتجر ده لسه بيتجهّز»).
   - Broken: the desktop step 5 preview shows `lamsa.com` before the domain is connected. Resume greets «أهلًا كريم». "Store is live" lists «ضيف أول منتج» even though step 8 already added it.
9. **Shipment → failed delivery → return → restock.**
   - Drawn, including restock and return cost.
   - Broken: #10461 fails at 1:30 م while also «خارجة للتوصيل 1:40 م», both after "now". The refusal rule is not tied to a setting.
10. **Admin «قيد المراجعة» → merchant banner → lift.**
    - The admin side (confirm, reason, lift, message text, preview) is drawn.
    - Missing: the merchant-side banner in files 3 and 6. File 1 and the spec deny it is a status.
11. **Adjustment → approval by another admin.**
    - Queue, self-approval blocked and audit are drawn.
    - Broken: Style House shows three different dates and statuses (15 Dec applied, 16 Dec requested then approved, queue still pending). Refund reasons conflict with Principle I.
12. **Admin customer-data view.**
    - The reason dialog, 30 minutes and single-order scope are drawn.
    - Broken: the unconfirmed #10489 shows initials and digits. The confirmed lookup shows partial data before any reason. The audit log has a view at 12:30 for "shipment didn't arrive" before the 1:05 shipment.
13. **Move to a dedicated database.**
    - Confirm, progress, success, failure and roll-back are drawn.
    - Broken: storefront «للقراية بس» with orders queued (should keep accepting orders). No 10 GB warning for dedicated databases. No merchant notification. No backup per database. Style Corner has two move dates. The «Prompt 1b» note is still there.
14. **Merchant closes the store.**
    - Settings toggle, closed page and reopen time are drawn.
    - Missing: what happens to open unconfirmed orders (do messages and timers stop? per constitution VI, WhatsApp = none).
    - Broken: «مقفول من 2:10 م» is after "now", and «راجعين بعد العيد، يوم 20 ديسمبر» doesn't match any Eid date.
15. **Saudi checkout.**
    - The form is drawn: national short address, +966, SAR.
    - Missing: «05X» normalization.
    - Broken: masculine «أنت توافق». SAR fee tiers are shown as «مش شغال» in admin, which is acceptable for the launch order.

---

## 4. Remaining cross-file data contradictions

| Data | Values found |
|---|---|
| Owner | هالة منصور (6, 7) vs كريم فتحي (3 wallet and ledger, 4 resume, 6 team, sign-in, English) |
| Staff roster | Settings: هالة, مصطفى 011 2904 3316, ندى رأفت, يوسف طارق (orders, invited). Team: هالة, كريم فتحي, مصطفى, سارة حسن (invited). Invite phone 012 1100 2299 = customer phone. «أحمد» writes notes (3 · Shipped) but is on no roster. |
| #10466 | Placed today 9:31 ص vs yesterday 11:20 م (sheet). Customer مصطفى عادل (a staff name). Base 860 vs 863. |
| #10477 | Revealed as محمود سعيد vs عمرو شوقي. «مؤكد 11:52 ص» and «الشحنة فشلت» while the order is still no-reply. |
| #10484 | 949 (list), 999 (detail), 1,120 (ledger base) |
| #10486 | Merchant: 11:46 / 11:58, المعادي, not shipped. Admin: 11:52, الجيزة, shipped 1:05 م, initials «م ع». Shipments: «مستني المندوب». |
| #10488 / #10474 | Fee 15 on 498. Total 674 vs 709. |
| #10461 | Out for delivery 1:40 م vs failed 1:30 م. Mobile A shows it failed / returned. |
| Waiting fees | «≈ 45 ج.م» in wallet, overview and EN vs 50 (sheet) vs 60 (as drawn) |
| Products | T-shirt 249/299/349. Olive dress 999/1,099. Sneaker 649/674/299. Desktop list 8 products vs 24. |
| Free shipping | 1,500 (5, 6, spec) vs 3,000 (sheet). Honey store 800 (2 · food product page). |
| Bosta | 65 vs 55 ج.م. Pickup 10 ص–2 م vs 2–4 م. |
| Volt | Warranty سنة vs سنتين. Nova 12 128 GB at 15,999 vs 14,499. |
| Reveal counter | Team «النهارده 3» vs ledger 1 |
| Delivered KPIs | «اتسلّم آخر 7 أيام 58» = «اتسلّم الشهر ده 58» |
| Weekdays | TrustStrip «الخميس 18 ديسمبر» (it's a Friday). Overview chart ends on جمعة. |
| Fawry code validity | 24 h (merchant) vs 48 h (admin) |
| Top-up references | Expired code 118151 (drawn) vs 118171 (sheet) |
| Admin | Fee avg 13.8 vs 14.70. Today's bar 18.4K vs 9,330. Style House ×3 dates. Style Corner 2 Nov vs 16 Dec. TP-2026-118187 "bank declined" vs "timeout". WhatsApp stores 1,284 (no grace stores). Templates 9 vs 18. «قيد المراجعة 4» vs 1 case. |
| Domains | Review `lamsa.com/r/…` vs tracking `lamsa-eg.[platform].com/t/…`. Onboarding step 5 shows `lamsa.com` before connection. |
| Statuses | File 1: 4 merchant statuses, platform can close. Admin: 5 tabs. Constitution: 6. |
| Refusal | "pays shipping" (shipping page) vs "pays nothing" (terms, tracking, WhatsApp) |

---

## 5. Recommendation

Re-send **Prompts 5 → 8 unchanged, one per message**, and ask Duet to start each reply by listing the item numbers it applied. That gives a verifiable checklist. Prompt 5 §1 (the two rules) and §2 (statuses), plus Prompt 8 item 2 (#10489 masking), are the blockers: they hold the four CRITICAL findings. The glossary items that are now Done can be removed from Prompt 5 §4: «الزبونة», bare «اشحن», the `${ic}` leak, «جي آند تي», and «مفتوح للزباين».
