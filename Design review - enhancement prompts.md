# Design review: enhancement prompts for Claude Duet

Reviewed: all 7 design files (119 screens) and the design spec (PDF/DOCX), against the business decisions.

**How to use this file:**
1. Read "Section A" first. It lists business decisions that were NOT made yet. I filled each one with a default so the prompts work. Change any default you disagree with (in Section A and in the prompts) before pasting.
2. Paste the prompts in Section B into Claude Duet one at a time, in order (Prompt 1 → 4). Prompt 1 must go first because the others depend on it.

---

## Round 3: re-check after Claude Duet updated all files (16 Dec, 4:13 PM)

**Result:** big progress. The screen count went from 119 to 187 (design system 24, storefront 22 + 38, merchant 26 + 20 + 39, admin 18). Most of Prompts 2, 3 and 4 is done well. **Prompt 1b never reached Duet.** It says so itself, in the spec and in a visible note on the admin "Move to a dedicated database" screen: «افتراض: «Prompt 1b» ما وصلناش». So its leftovers are folded into Prompt 5 below. Not ready for the BRD yet: there are 3 business-rule gaps plus a lot of sample-data inconsistency. Engineers and the BRD will copy these numbers, so they have to match.

**Done well (keep):**
- Storefront: inline order form, add to cart, no preselected size, the full checkout state set (governorate first, searchable city, duplicate, offline, coupon, card, no gateway, 3 items), order-placed variants, card payment states, every tracking state, all 9 WhatsApp messages in AR + EN, review page, privacy/about/terms, Saudi checkout, store not found, skeletons and errors.
- Merchant: WhatsApp settings (platform number, 6h from delivery), Paymob top-up with Fawry code / pending / processing / expired / paid-from-paused, every order-detail state, cancel and reveal dialogs, report a problem, duplicates, edit order, carrier errors, domains, zone editor, team permissions + daily reveal limit, sign-in states, CSV import, mobile and English versions, empty/error states. Masking is now clean everywhere: «الرقم يظهر بعد التأكيد» + governorate · city. One sidebar in every file.
- Admin: Paymob integration card, Kashier, merchant detail with domains/rates/tabs, audit log, order lookup, approval queue (no self-approval), ledger columns and drawer, database move with all states, System health with Express limits (shared 6.4 of 10 GB, 1,409 shared + 7 dedicated = 1,416), abuse tabs, 2FA, fee-change preview.

**Still wrong (all covered by Prompts 5–8 below):**

| # | Severity | Problem | Where |
|---|---|---|---|
| 1 | High | No rule for a message that **can't be delivered** (number not on WhatsApp). The shopper is told "المتجر هيكلمك", but the merchant can't see the number, and the 6h timer never starts because it starts on delivery. | file 2, file 3 |
| 2 | High | Admin shows **digits and initials for an unconfirmed order** (#10489 «010 ●●●● 1234», «م●●●● ع●●●») | file 7 |
| 3 | High | Old "Payment methods" screen still says COD «شغال دايمًا … ما ينفعش يتقفل», next to the new toggle screen | file 6 |
| 4 | High | **"قيد المراجعة" and "لسه بيجهّز" still undefined.** No merchant-side banner in the merchant files, no status row in the spec, no «لسه بيجهّز» anywhere, and file 1 says "المتجر مقفول (closed by the merchant or platform)" | files 1, 3/4/6, spec |
| 5 | High | **Sample data contradicts itself across files.** Examples: #10488's fee is 15 but its products are 498 (→ 5); "4 طلبات ≈ 45 ج.م" doesn't add up; #10466 is revealed 9 minutes after it was placed; مصطفى عادل is both the staff member and the customer; owner is هالة in one place and كريم in another; J&T is shown "connected" in the carrier picker; one product has 3 prices; free shipping from 1,500 while #10461 (2,397) pays shipping; TP-2026-118204 is used for 3 different top-ups. | all files |
| 6 | Medium | Refusal at the door: shipping page says "مش هتدفع غير الشحن", terms say "مش بيتحصّل منك أي مبلغ" | file 5 |
| 7 | Medium | Leftovers from older screens that now contradict new ones: old team matrix and roster, desktop products list (8 products vs 24), desktop product editor, desktop overview tiles, desktop checkout (city plain input, second phone after address) | files 2, 6 |
| 8 | Medium | Admin database: «410 من 1,000» connections still shown; no database filter/column in merchants list; no "dedicated also 10 GB" warning; no backup per database; during the move the store is "للقراية بس" | file 7 |
| 9 | Medium | Spec is stale: MaskedCustomer "010•••••87", "nine admin screens / C1–C8", old page counts, status table, "connections" | spec |
| 10 | Low | Wording: «الزبونة» ×3, bare «اشحن» ×3, «الزباين» in admin, «استبدال 14 يوم», mixed «بلا رد/من غير رد» and «بانتظار/مستني», masculine forms on a store set to neutral, a leaked code string «${ic('lock'…)}» on WhatsApp settings, an emoji 🔗, wrong weekdays (18 Dec 2026 is a Friday; 16 Dec is a Wednesday) | several |

**New decisions this round (added to Section A as D16 and D17):** undeliverable WhatsApp messages and refusal at the door. Change my defaults in Prompt 5 before pasting if you disagree.

**What to send now, in order:** Prompt 5 → Prompt 6 → Prompt 7 → Prompt 8. Send each one in its own message and wait for Duet to finish before sending the next. Last time Prompt 1b got lost. Then export again for a final check.

### Prompt 5 of 8: Global rules, statuses, one sample-data sheet, spec (paste first)

```text
Great update: almost all of the storefront, merchant and admin requests are in. Note: a message I called "Prompt 1b" never reached you, so its items are included here. Please also remove the visible note «افتراض: «Prompt 1b» ما وصلناش» from the admin "Move to a dedicated database" screen.

## 1. Two new business rules
1. Undeliverable WhatsApp message (number not on WhatsApp, or delivery fails for 30 minutes): no timer starts. The order shows "الرسالة ما وصلتش · الرقم مش على واتساب". The merchant can reveal immediately (same fee and dialog as "no reply"); the dialog says "الرسالة ما وصلتش، فمستناش 6 ساعات". The shopper sees: "الرقم ده مش عليه واتساب. صلّح الرقم، أو المتجر ممكن يكلمك على الرقم ده" + "عدّل الرقم". Add this state to: order placed, tracking, merchant orders list (badge "ما وصلتش"), order detail, ConfirmationTimeline, admin order lookup, spec.
2. Refusal at the door: one rule, bound to the merchant's Returns settings ("لو العميل رفض الشحنة: مش بيدفع حاجة / بيدفع الشحن بس", default "مش بيدفع حاجة"). Shipping page, terms, FAQ, tracking "returned" and the WhatsApp "returned" message must all use the same sentence.

## 2. Statuses (store level), define them in file 1, the spec and admin
| Status | Who sets it | Storefront | WhatsApp confirmation | Card orders | Ends when |
| لسه بيجهّز | system (onboarding not finished) | hidden ("المتجر ده لسه بيتجهّز") | none | none | merchant publishes |
| شغال | system | open | sent | accepted | – |
| في فترة السماح | system (balance 0 to −50) | open | sent | accepted | top-up |
| التأكيد متوقف | system (balance below −50) | open | NOT sent, orders wait | accepted | top-up |
| المتجر مقفول | ONLY the merchant ("اقفل المتجر مؤقتًا") | closed page | none | none | merchant reopens |
| قيد المراجعة | admin, required reason | open | NOT sent | accepted | admin lifts it ("شيل قيد المراجعة") |
- Fix file 1: "المتجر مقفول (closed by the merchant or platform)" → closed by the merchant only. Add the "لسه بيجهّز" and "قيد المراجعة" badges.
- Merchant files: draw the "قيد المراجعة" banner on the overview and orders list (reason, "رسايل التأكيد واقفة، المتجر مفتوح والطلبات بتوصلك", "كلّم الدعم").
- Use one wording for pause everywhere: "الرصيد نزل تحت −50 ج.م".

## 3. ONE sample-data sheet. Use these exact values in every file (storefront, merchant, admin, spec). Today = الأربع 16 ديسمبر 2026.
- Store لمسة, owner هالة منصور (المالكة), 010 1234 5678, hala@lamsa.com. Remove "كريم" as the owner (greetings, English sign-up "Karim Fathy", karim@lamsa.com). Staff: مصطفى عادل (مسؤول الطلبات, 012 3456 7890), يوسف (الشحن). Customers are NEVER staff names or staff numbers. Same roster in every team screen.
- Products (one price each, everywhere): فستان كتان ميدي 749 · تيشيرت قطن بيزك 249 · عباية كريب سادة 799 · كوتشي أبيض 649 · فستان زيتي طويل بأكمام 999. Sizes S–XXL, "XXL خلص".
- Shipping zones (keep the ones you already drew): القاهرة والجيزة 50 (2–3 أيام) · الإسكندرية والدلتا 60 (3–4) · القناة وسيناء 70 (4–5) · الصعيد 75 (4–6) · الوادي الجديد ومطروح: مش بنشحن. Free shipping threshold changes from 1,500 to 3,000 ج.م (products after discount) everywhere it appears. Bosta is the ONLY connected carrier: one cost (55 ج.م for Cairo) and one pickup window ("من 10 ص لـ 4 م") everywhere. J&T, Mylerz and Aramex show "مش مربوطة · اربط". One spelling: "J&T".
- Orders (total = products + zone shipping; fee tier is on products only):
  - #10489 فستان كتان ميدي · مدينة نصر · 749 + 50 = 799 · waiting · fee if confirmed 15. COD.
  - #10488 تيشيرت قطن بيزك ×2 · الإسكندرية · 498 + 60 = 558 · waiting · fee if confirmed 5 (not 15).
  - #10486 فستان كتان ميدي ×1 · سارة عبد الرحمن · المعادي، القاهرة · 010 4455 6677 (one number, one address everywhere) · 749 + 50 = 799 · message delivered 11:46 ص · confirmed 11:58 ص · fee 15 · status مؤكد, not shipped yet (so not in Shipments and not "مستني المندوب").
  - #10484 فستان صيفي مشجر · ريم حسن · الدقي · paid by card · 949 + 50 = 999 (same amount in list, detail and ledger) · fee 15 on 949. Card examples use #10484 or #10490, never #10489.
  - #10477 · فيصل · 1,098 + 50 = 1,148 · no reply · fee if confirmed 15. One revealed name if it's revealed in any frame.
  - #10474 كوتشي أبيض كلاسيك · المنصورة · 649 + 60 = 709 · no reply · fee 15.
  - #10466 كوتشي أبيض + 1 · طنطا · 863 + 60 = 923 · placed إمبارح 11:20 م, message delivered 11:21 م, no reply, revealed النهارده 9:40 ص by مصطفى عادل (fee 15 on 863) · customer أحمد سمير (not a staff name or staff number).
  - #10461 عباية كريب سادة ×3 · مدينة نصر · 2,397 + 50 = 2,447 (below the 3,000 free-shipping threshold) · same product name and area in tracking.
  - Paused scenario: #10531–#10533 only. Never put "#10486" as the header of a frame about another order.
  - "مستني تأكيد" = the 4 waiting / no-reply orders above: 15 + 5 + 15 + 15 = "4 طلبات ≈ 50 ج.م" (wallet card and overview).
  - Products list (phone and desktop): the same 24 products, one price each, the same categories.
- Wallet: balance 1,240 after #10486 (−15 at 11:58 ص). Top-ups each have their own reference: +1,000 إمبارح 2:12 م "Paymob · محفظة موبايل" TP-2026-118163; Fawry code pending TP-2026-118204; expired code TP-2026-118171. Today: 1 reveal (#10466). Toasts and dialogs use these numbers.
- Dates and times: correct weekdays (18 ديسمبر 2026 = الجمعة), Arabic ص/م on every time including WhatsApp frames, no event after "now", every time window labelled honestly and different windows show different numbers.
- Product data identical between product page, listing, home, inline form (warranty, specs, ratings, prices).

## 4. Glossary leftovers
"الزبونة/الزباين" → "العميل/العملاء" (product editor, shipping settings, payment methods, admin abuse screens). Bare "اشحن" → "اعمل شحنة" / "اشحن المحفظة". "استبدال 14 يوم" → "استبدال واسترجاع 14 يوم" (counted from delivery, not confirmation). One status vocabulary: "مستني التأكيد", "من غير رد", "اتشحن", "اتسلّم". Store لمسة is set to محايد: use noun/neutral forms on its whole storefront (no "اختار/عايز/انت" and no "عايزاه/العميلات"), and add the neutral form of the main button to file 1. Remove the 🔗 emoji. Fix the leaked code «${ic('lock'…)}» on WhatsApp settings. Dates in inputs: "8 مارس 2027", not 2027-03-08.

## 5. ConfirmationTimeline in file 1
Show the full chain in AR and EN: اتعمل الطلب → اتبعتت الرسالة → اتسلّمت (or ما وصلتش) → اتقرت → اتأكد / اتلغى / ما ردش → اتكشف (لو حصل) → اتشحن → اتسلّم / رجع. In English use "Message delivered" vs "Order delivered" (not "Delivered" twice). Add "مؤكد · بالكشف" to the Tabs preview.

## 6. Spec
- Describe only what is drawn. Update the page table counts (now 24 / 22 / 26 / 20 / 38 / 39 / 18), the admin section (18 screens, 10 menu items, not "nine / C1–C8"), MaskedCustomer ("الرقم يظهر بعد التأكيد", governorate and city only, no digits, no district).
- Add the status table above, the two new rules, and the database section from Prompt 8.
- WhatsApp templates: 9 messages × AR + EN = 18 approved templates.
```

### Prompt 6 of 8: Storefront fixes

```text
Storefront follow-ups (files 2 and 5), using the rules and sample data from my previous message.
1. Desktop checkout: city as the same searchable list filtered by governorate; second phone right after phone (as on mobile).
2. Coupon states in the CART too (applied + remove, invalid, expired, minimum not met), carried to checkout.
3. Card payment pending frame and card-paid tracking frame: replace "تدفع عند الاستلام | 799" with "اتدفع بالكارت | 799 ج.م".
4. Undeliverable WhatsApp state (rule 1) in order placed and tracking.
5. Trust lines: header and product page must not say "لكل المحافظات" when the zone table excludes الوادي الجديد ومطروح. Use the merchant's zones: "شحن لـ 25 محافظة · 2 لـ 6 أيام" (or hide the line).
6. Footer on every storefront frame, desktop included: about, privacy, terms, shipping and returns, contact, track order.
7. Category home/listing frames: Volt home follows the electronics mode (compare strip, specs on cards), بيت العسل follows the food mode (bundles "3 بـ…", reorder strip, weight + pack offer on cards).
8. Old "Product sold out" and "Track · find your order" screens: replace the placeholder "01xxxxxxxxx" with the +20 Field and add the consent line to the back-in-stock form.
9. English LTR frames still missing: about, terms, shipping and returns, contact/FAQ, tracking (confirmed, cancelled, out for delivery, delivered, returned, card), checkout errors (price changed, quantity reduced, coupon). The EN switch on listing, filter sheet, shipping/returns and contact keeps the same page (not HomeEn).
10. Saudi checkout: show that "05X XXX XXXX" is accepted and normalized to +966 5X.
11. Review link uses the store's primary domain consistently (same as tracking link).
12. WhatsApp "cancelled" frame: Arabic shows only "رجّع الطلب", English shows only "Restore order". Late-tap reply comes after the tap in time.
13. Privacy page: "المتجر بيشوف اسمك ورقمك وعنوانك بعد ما تأكد الطلب، أو لو ما ردّتش خلال 6 ساعات والمتجر طلب يشوفها" (covers paid reveal).
14. Minimum text size 13px (consent line and helper text are 12px). English polish: "Your review helps other shoppers.", "We'll send the tracking link to this number."
15. Same product = same data on every frame:
   - فستان زيتي طويل بأكمام: 999 (Home says 1,099).
   - Sizes S–XXL with "XXL خلص" (the size-first sheet shows XS–XL with "XL خلص").
   - Volt Nova 12 128 GB: 14,499 (the listing says 15,999).
   - Volt warranty "ضمان الوكيل سنتين" (the inline form and Volt home say "سنة").
   - Field preview in file 1: Cairo shipping 50, not 60.
   - TrustStrip: "يوصلك القاهرة يوم الجمعة 18 ديسمبر" (18 Dec 2026 is a Friday).
   - Contact number in the format "010 0555 0182".
```

### Prompt 7 of 8: Merchant fixes

```text
Merchant follow-ups (files 3, 4, 6), using the rules and sample data from my first message.
1. Remove or rebuild the old screens that contradict the new ones: "Payment methods" (COD "شغال دايمًا · ما ينفعش يتقفل" → the toggle from "Payments states"), the old team permission matrix (keep only the new 7-row matrix and one roster), the desktop products list (24 products, Draft tab, bulk), the desktop product editor (new fields), the desktop overview (new KPI tiles: مستني / من غير رد / اتسلّم / نسبة المرتجع).
2. Day-1 overview: show the KPI tiles empty ("—") above the setup checklist.
3. Shopper-address setting (محايد / مؤنث / مذكر): show it in Store design (where the brand voice lives) and link to it from Settings, not only in Settings.
4. Carrier picker: only Bosta connected (55 ج.م for Cairo, same price in both pickers); J&T (currently shown as connected at 48 ج.م), Mylerz and Aramex greyed with "اربط". One Bosta pickup window everywhere. "جي آند تي" → "J&T".
5. Shipments list must match orders: only shipped orders appear; #10486 is not shipped yet.
6. Undeliverable WhatsApp state (rule 1): badge "ما وصلتش" in orders list, order detail with "اكشف دلوقتي" (no waiting) and the reveal dialog text.
7. "قيد المراجعة" banner on overview and orders (from my first message), and "لسه بيجهّز" on the save-and-resume screen ("متجرك لسه بيتجهّز · مش ظاهر للعملاء").
8. Sign up: add the email field (alerts go by WhatsApp and email).
9. Every waiting-order detail shows the countdown as "بعد 5 س 56 د", not "5:56:00".
10. Onboarding step 5: show "lamsa-eg.[platform].com" (custom domain only after it's connected).
11. Daily reveal counter in Team matches the ledger (1 today).
12. Overview chart: weekdays correct (last day = الأربع 16 ديسمبر).
13. English: "Placed today 6:12 AM", "Automatic · −15 EGP", "Top-up · Paymob · Mobile wallet", one duration format "5h 56m", "Based on products after discount, excluding shipping", US spelling "colors", and the 4th style option in English onboarding.
```

### Prompt 8 of 8: Admin fixes

```text
Admin follow-ups (file 7), using the rules and sample data from my first message.
1. Databases (decision): ONE shared database + dedicated databases for the biggest stores, all on SQL Server Express at launch, 10 GB per database, warning at 7 GB.
   - System health: remove "410 من 1,000" connections. Dedicated databases table shows "1.9 من 10 جيجا" and the last backup per database.
   - Merchants list: database column and filter (مشتركة / مخصّصة).
   - Move dialog: add the warning "القاعدة المخصصة على Express حدها برضه 10 جيجا"; during the move the storefront keeps accepting orders (queued is fine, say so: "المتجر بيستقبل طلبات عادي، بتتسجّل بعد النقل"), only the dashboard is read-only; add the merchant-notification line and text.
2. Unconfirmed orders in Order lookup: show "مخفي" only. No digits, no initials ("010 ●●●● 1234" and "م●●●● ع●●●" must go).
3. Reasons: the fee-settings save needs a required reason (it's in the audit log); closing an abuse case opens a dialog with a required reason.
4. Abuse: add the signal "صاحب أكتر من متجر / نفس الجهاز" (farming the grace balance). The merchants-list count "قيد المراجعة 4" must match the stores under review in the cases (or show 4 cases).
5. Undeliverable WhatsApp messages (rule 1): add "رسايل ما وصلتش" to Integrations › WhatsApp and the order-lookup message log.
6. Make numbers agree:
   - Fee simulation uses the dashboard's real order volume and average fee (13.8).
   - Today's chart bar = today's KPI up to 1:20 م.
   - WhatsApp messages: one period label, and confirm messages = cash orders that were sent (excluding card and held orders).
   - Stores on WhatsApp include grace-period stores.
   - Style House adjustment: same date and status in audit log, ledger and approval queue.
   - Style Corner moved on one date everywhere.
   - TP-2026-118187 webhook failed in both the queue and the row detail; Paymob "last failure" agrees between Integrations and settings.
   - Fee history includes the alert change 100 → 150.
   - Order #10486 matches the sample sheet; no event after "now"; no customer-data view before the reason is possible.
   - "طلبها فريق الدعم" → list who requested.
   - "الشهر ده" vs "آخر 30 يوم" show different numbers.
7. Integrations: "قوالب متوافق عليها 18 من 18 · عربي + إنجليزي".
8. "مفتوح للزباين" → "مفتوح للعملاء" (3 places).
```

---

## Round 2: re-check after Claude Duet's first update (16 Dec) — superseded by Round 3

**What changed:** only "7 Platform admin" and the spec (docx/pdf). Files 1–6 are byte-for-byte the same as before. The spec itself says "Three more change prompts are planned", so only Prompt 1 was applied, and only partly.

**Applied correctly (keep):**
- Spec now states every business rule from Prompt 1: shared WhatsApp number starting with the store name, governorate + city only before confirmation, Paymob-only top-up, timer starts on delivery, paused = no message and no timer, fee base excludes shipping, fee kept on returns and reveal-then-cancel, card orders skip WhatsApp, token tracking links, conditional installments.
- Admin: Paymob replaces Fawry and Vodafone Cash, Kashier added, shared WhatsApp number shown, statuses renamed (شغال / في فترة السماح / التأكيد متوقف / المتجر مقفول / قيد المراجعة), category names, `[platform].com` domains, phone format, sample ledger (#10486, Paymob top-up), new adjustment type for returned/cancelled fee refunds, fee-rule note on the fee settings screen.

**Problems found:**
1. **Regression (High): the dedicated databases were deleted.** Admin and spec now show "One shared database · 360 of 500 GB · 1,000 connections" and the "move to dedicated database" dialog is gone. That contradicts the decision: one shared database + dedicated databases for big stores, on SQL Server Express at launch (10 GB per database, warn at 7 GB). 500 GB is impossible on Express. (My Prompt 1 wording "one shared database (not four)" was too short and caused this; Prompt 1b fixes it.)
2. **High: the spec describes screens that don't exist yet.** It says "All nine WhatsApp templates … each with its English version", "مدفوع بالكارت", "اتسلم جزئيًا", the "طريقة مخاطبة العملاء" setting, and the fee base on order detail. None of these are in files 1–6, which weren't touched.
3. **High: the design-system changes from Prompt 1 were not applied to file 1** (new badges, canonical WhatsApp template, timeline, ready strings, glossary, 44px targets), and the sample-data/sidebar fixes were not applied to files 2–6.
4. **Medium: "قيد المراجعة" has no full definition.** Duet chose a different model from my default D12: the platform never closes a store (only the merchant can), and admins put a store "قيد المراجعة" for abuse. The abuse screen says this pauses confirmation messages and keeps the store open. That is a good model, so I accepted it, but the spec's status table doesn't list it, and there is no merchant-side banner or "lift review" action. Prompt 4 is updated to match.
5. **Medium: "still setting up" status disappeared** from the merchants list (its 33 stores became "المتجر مقفول"). New stores in onboarding need their own status.

**Not done yet (expected, prompts not sent):** everything in Prompts 2, 3 and 4. For example, the admin still lets support see customer data without conditions and still has no audit log, order lookup or approval queue; cash on delivery is still "always on".

**What to send now, in order:** Prompt 1b → Prompt 2 → Prompt 3 → Prompt 4 (updated). Then send me the new exports for a final check.

### Prompt 1b: finish Prompt 1 and fix the database regression (paste now)

```text
Thanks, the spec and the admin page now follow the business rules. Four corrections before the next prompts:

1. Databases (regression, restore it): the decision is ONE shared database for all stores PLUS dedicated databases for the largest stores. We start on SQL Server Express: each database (shared or dedicated) is limited to 10 GB, warning at 7 GB. Remove "360 من 500 جيجا" and "410 من 1,000 اتصال".
   - System health: shared database "6.9 من 10 جيجا · التنبيه عند 7 جيجا", a table of dedicated databases (store, size of 10 GB), last backup per database.
   - Merchant detail: "قاعدة البيانات: المشتركة / مخصصة" and bring back the "انقل لقاعدة مخصصة" dialog (scheduled at night by default, store keeps receiving orders, dashboard read-only ~10 minutes, automatic rollback if counts differ). Add a warning: "القاعدة المخصصة على Express حدها برضه 10 جيجا".
   - Merchants list: database filter (مشتركة / مخصصة) and column.
   - Spec: replace the "One shared database" section with this.
2. Apply Prompt 1 to the design files, not only the spec. In file 1 (design system): the new StatusBadge values (مؤكد · بالكشف، مدفوع بالكارت، اتسلم جزئيًا), merchant status badges, the canonical WhatsApp template set with English versions, the single ConfirmationTimeline, ready string "اطلب الآن · {الإجمالي}", the glossary, the shopper-address setting, the market-voice token, the font decision, 44px targets and one QuantityStepper order. In files 2–6: the glossary, masking ("الرقم يظهر بعد التأكيد", no phone digits, no district), the sample data set and the single merchant sidebar.
3. The spec must only describe what is drawn. Until the next prompts add them, mark these as "coming": the nine WhatsApp templates in English, مدفوع بالكارت and اتسلم جزئيًا screens, the "طريقة مخاطبة العملاء" setting, the fee base line on order detail.
4. Statuses: keep your model (only the merchant closes a store; admins use "قيد المراجعة" for abuse). Add "قيد المراجعة" to the spec's status table: who sets it (admin, with a required reason), storefront (open), WhatsApp (confirmation messages paused), card orders (still accepted), ends when (an admin lifts it). Add a status "لسه بيجهّز" for stores that haven't finished onboarding (not visible to shoppers).
```

---

## A. Decisions the designs exposed (NOT for the AI: for you)

| # | Question | Default I used in the prompts |
|---|---|---|
| D1 | Who sends the WhatsApp confirmation: one shared platform number, or each merchant's own number? | **Shared platform number only at launch.** If merchants own the number, they can read every customer's reply and phone before paying the fee, which breaks the hidden-data rule. |
| D2 | How much customer data is visible before confirmation? | **Governorate + city only. No phone digits, no district, no name.** (The designs show "010•••••87" + district, which helps a merchant identify the customer and skip the fee.) |
| D3 | Wallet top-up gateway | **Paymob only**, carrying card, mobile wallets and Fawry reference code. Gateway fee paid by the merchant. |
| D4 | When does the 6-hour "no reply" timer start? | **When the WhatsApp message is delivered** (not when the order is placed). |
| D5 | Is the fee refunded on bad outcomes? | **Kept** for: returned/refused delivery, reveal then cancel. **Refunded** (as an admin adjustment) for: platform errors such as a duplicate message. Merchant can "Report a problem" on an order; admin reviews it. |
| D6 | Card-paid orders (merchant's own Paymob/Kashier) | **Skip WhatsApp confirmation; fee charged at payment**, even if the wallet is paused (the balance can go below the grace limit). Card refund does not refund the fee. |
| D7 | Grace limit check | **Checked when the WhatsApp message is sent.** Messages already sent can still be confirmed and push the balance a little below the limit. |
| D8 | WhatsApp reminder after 2h and auto-cancel after 3 days (the design AI added these) | **Keep both.** |
| D9 | Fee tier base | **Products after discount, excluding shipping.** |
| D10 | Merchant cancels an unconfirmed order | **Free**, but the cancel rate is tracked in admin abuse monitoring. |
| D11 | Databases | **One shared database + dedicated databases for big stores** (as decided). The admin design shows four shared databases; fixed in Prompt 4. |
| D12 | Suspension | **Updated in round 2 to Claude Duet's model:** only the merchant can close their store; admins put a store "قيد المراجعة" for abuse, which pauses confirmation messages while the store stays open. |
| D13 | Manually created orders (Instagram DMs) and their fee | **Still open.** No screen added. |
| D14 | Order numbers | **Per-store sequence** (#10482). Admin identifies orders by store + number. Tracking links use a random token, never the order number. |
| D16 | WhatsApp message can't be delivered (number not on WhatsApp) | **New in round 3.** No timer. The merchant can reveal right away for the normal fee. The shopper is asked to fix the number. |
| D17 | Shopper refuses the parcel at the door | **New in round 3.** A merchant setting in Returns: "pays nothing" (default) or "pays shipping only". Every page uses the same sentence. |
| D15 | Wallet balance when a merchant leaves; VAT on fees; merchant ID verification; data retention for cancelled orders | **Still open.** Ask a lawyer/accountant before launch. Not in the prompts. |

---

## B. Prompts to paste into Claude Duet

### Prompt 1 of 4: Global rules, design system and consistency (paste first)

```text
I reviewed all 7 design files (design system, 2 storefront files, 3 merchant files, platform admin) and the spec. The work is strong: keep the visual direction, the category-adaptive product pages, the one-step checkout, the masking concept, the reveal dialog and the wallet states. Now update everything with the changes below. This prompt covers global rules and the design system; three more prompts follow for the storefront, the merchant dashboard and the platform admin.

## 1. Business rules to apply everywhere (some differ from the current designs)
1. WhatsApp sender: ONE shared platform WhatsApp Business number for all stores at launch. The message starts with the store name ("طلبك من لمسة"). Remove every "حساب أعمال موثّق" badge and every "your own WhatsApp Business number" option.
2. Masking before confirmation: show ONLY products, total, governorate and city. No phone digits at all, no district, no name. Replace "010•••••87" with "الرقم يظهر بعد التأكيد" and update MaskedCustomer, the orders list, mobile cards, order detail and the spec.
3. Wallet top-up: ONE gateway (Paymob) that carries: bank card, mobile wallet, Fawry reference code. Never show Fawry or Vodafone Cash as separate providers. In ledgers write the method as "Paymob · محفظة موبايل".
4. The 6-hour no-reply timer starts when the WhatsApp message is DELIVERED. While confirmations are paused, no message is sent and no timer runs.
5. "التأكيد متوقف" means the order is received but the WhatsApp message is NOT sent until the merchant tops up. After top-up, messages go out and the shopper still has to confirm. Fix the spec text that says the order "confirms once topped up".
6. Fee base: products after discount, EXCLUDING shipping. Wherever a tier appears, show the base: "الشريحة محسوبة على 749 ج.م (المنتجات بعد الخصم، من غير الشحن)".
7. Fee outcomes: fee is kept on returned/refused orders and on reveal-then-cancel; refunded only through an admin adjustment (e.g. duplicate message). Merchant cancelling before confirmation is free.
8. Card-paid orders (merchant's own Paymob/Kashier): skip WhatsApp confirmation, fee charged at payment, even when confirmations are paused (balance may go below the grace limit). Show a "مدفوع بالكارت" badge.
9. Tracking links never contain the order number. Use a random token (lamsa-eg.[platform].com/t/k7Qx9…). Without the token, tracking needs order number + phone.
10. Installments are not part of the platform. Show an installment line only if the merchant's own gateway offers it (conditional block).

## 2. Design system additions
- StatusBadge + Tabs + admin filters: add "مؤكد · بالكشف" (success + eye icon), "مدفوع بالكارت", "اتسلم جزئيًا".
- Merchant status badges: شغال / في فترة السماح / التأكيد متوقف / المتجر مقفول. ("قيد المراجعة" only for abuse cases, never as a merchant status.)
- ONE canonical WhatsApp confirmation template, gender-neutral, reused everywhere (order placed preview, WhatsApp frames, merchant WhatsApp settings):
  "طلبك من {المتجر} رقم {رقم الطلب}: {المنتجات} · الإجمالي {المبلغ} شامل الشحن، الدفع عند الاستلام. نأكد الطلب ونشحنه؟"
  Buttons: "تأكيد الطلب" / "إلغاء الطلب". Also define: reminder (after 2h), confirmed reply, cancelled reply with "رجّع الطلب" quick reply valid 30 min, auto-cancel notice (after 3 days), shipped (with token link), delivered (with review link), returned notice, late-tap reply ("الطلب ده اتلغى قبل كده، تقدر تطلب تاني من {رابط}"). English versions of all of them, sent in the language the shopper used at checkout.
- ConfirmationTimeline: one definition used everywhere: اتعمل الطلب → اتبعتت الرسالة → اتسلّمت → اتقرت → اتأكد / اتلغى / ما ردش → اتكشف (لو حصل) → اتشحن → اتسلّم / رجع.
- Ready strings: Place order = "اطلب الآن · {الإجمالي}" / "Place order · {total}". Reserve "تأكيد" for the WhatsApp step only.
- Glossary (apply in every file):
  - Fee: "رسوم الطلب" (not "رسوم المنصة").
  - Wallet: "اشحن المحفظة". Shipping: "اعمل شحنة". Never use bare "اشحن".
  - Dashboard customer: "العميل" (never "الزبونة/الزباين" in merchant or admin UI).
  - "شركة الشحن" for the company; "المندوب" allowed for the delivery person.
  - Phone format: "010 1234 5678". Time: "12:24 م". Date: "16 ديسمبر · 11:58 ص" (no Latin AM/PM inside Arabic).
  - Category names from onboarding everywhere: "أزياء وموضة" / "إلكترونيات" / "أكل وتجميل" (+ new "متجر عام").
  - Return policy wording: "استبدال واسترجاع 14 يوم".
- Shopper address form (storefront voice): add a store setting "طريقة مخاطبة العملاء": محايد (default) / مؤنث / مذكر. Neutral uses noun forms: "إتمام الطلب", "امسح الفلاتر", "الطلب الآن". One form across a store's whole funnel. Fix Lamsa, which mixes "اطلبي" and "اختار".
- Market voice token: Egyptian Arabic for Egypt, neutral Gulf Arabic for Saudi/UAE. Show 3 strings side by side.
- Fonts: either add IBM Plex and Inter to the design system's display/English options or remove them from Store design. Keep them consistent.
- Tap targets: 44px minimum on phones everywhere (fix listing filter chips at 36px and cart stepper at 40px). QuantityStepper: pick one RTL order (minus at the start) and use it everywhere.

## 3. One set of sample data everywhere
- Store: لمسة. Free link lamsa-eg.[platform].com; custom domain lamsa.com. Bosta is the ONLY connected carrier (Mylerz/J&T shown as "اربط").
- Balance 1,240 ج.م after order #10486 confirmed at 11:58 ص (−15).
- Top-up +1,000 ج.م yesterday 2:12 م via "Paymob · محفظة موبايل", reference TP-2026-118163.
- #10466 revealed by مصطفى عادل. #10461 = عباية كريب سادة ×3, مدينة نصر, 2,447 ج.م.
- The paused scenario uses its own order numbers (not #10486).
- Label time windows honestly ("آخر 30 يوم" vs "من أول ديسمبر") and make the numbers add up across wallet, overview, reports and admin (e.g. customers count ≠ orders count).
- One sidebar in every merchant file: الرئيسية، الطلبات، الشحنات، المنتجات، العملاء، الخصومات، المحفظة، التقارير، تصميم المتجر، الإعدادات.

## 4. Spec updates
Update the spec to match: the rules above, the new statuses, timer start, fee base, one shared database (not four), "Pause confirmations" vs "Close store", and the list of screens added by the next three prompts.
```

### Prompt 2 of 4: Storefront

```text
Apply these changes to the storefront files ("2 Storefront - product page, checkout, order placed" and "5 Storefront - home, listing, cart, tracking, system pages"), following the rules and design-system updates from my previous message.

## Fixes (High first)
1. Product page: add the optional INLINE ORDER FORM variant (merchant toggle in Store design). Under the buy box: the same one-step COD fields as checkout, live total, button "اطلب الآن · {الإجمالي}". The sticky bar scrolls to the form. Show phone Arabic fashion + electronics, plus its error state.
2. Product page: add a secondary "أضف للسلة" (outline, 44px) next to the sticky CTA. ProductCards on home/listing get the 44×44 quick-add. Toast "اتضاف للسلة · اعرض السلة". Note: "اطلب الآن" checks out only this product and leaves the cart untouched.
3. Fashion product page: NO preselected size. The sticky bar says "اختار المقاس الأول" and opens the size sheet. Show that frame.
4. Electronics sticky CTA: full label "اطلب الآن · الدفع عند الاستلام". Installment line only as a conditional block.
5. Checkout:
   - Before a governorate is chosen, the CTA has no amount ("اطلب الآن") and the summary says "الشحن: بعد اختيار المحافظة". State for an unserved governorate: "للأسف مش بنشحن للمحافظة دي دلوقتي" + contact link.
   - City/area becomes a searchable list filtered by governorate, with "مش لاقيها؟ اكتبها" fallback.
   - Phone field follows the design-system Field: market prefix (+20), inputmode tel, "01X XXXX XXXX". Second phone right after phone on all sizes.
   - Submit errors frame: item sold out at submit (choose another size / remove), price changed, quantity reduced to stock. Keep typed data.
   - Duplicate detection: "عندك طلب بنفس المنتجات لسه مستني تأكيدك على واتساب (#10482)" with "افتح واتساب وأكّده" (primary) / "لأ، ده طلب جديد".
   - Submitting state (loading, double tap blocked) and offline state ("هنبعت الطلب أول ما النت يرجع").
   - Coupon states in cart and checkout: applied ("خصم (EID10) −75 ج.م" + remove), invalid, expired, minimum not met. A code applied in cart carries to checkout.
   - Card option: remove the explanatory sentences from the shopper UI (move them to design notes). Add a mobile checkout with card selected: summary "الإجمالي", CTA "ادفع 799 ج.م بالكارت", line "الدفع بيروح للمتجر مباشرة", only the merchant's gateway methods. No card row at all when the merchant has no gateway.
   - Consent line: "بالضغط على اطلب الآن انت موافق على سياسة الاسترجاع وسياسة الخصوصية".
   - Checkout with 3 cart items and a collapsible summary.
6. Order placed:
   - Show the shopper's FULL number to them ("هنبعت على 010 1234 5687"). "عدّله" opens an inline edit of the SAME order (bottom sheet) and resends; max 3 resends with a limit message.
   - Add a "تابع طلبك" link (token).
   - Shrink the WhatsApp preview, label it "كده هتبان الرسالة", draw its buttons as plain text.
   - Variant "confirmations paused": "استلمنا طلبك. رسالة التأكيد هتوصلك على واتساب قريب" (never say "بعتنالك", no resend timer, never mention the merchant's balance).
   - Variant "number not on WhatsApp / delivery failed": "الرقم ده مش عليه واتساب. المتجر هيكلمك يأكد الطلب" + "عدّل الرقم".
7. Card payment: add "بنتأكد من الدفع…" pending state, "رجعت من صفحة الدفع من غير ما تدفع" with "كمّل الدفع" / "خليها دفع عند الاستلام", and confirm "Card payment · paid" says "اتدفع، وطلبك اتأكد" (card orders skip WhatsApp).
8. Tracking (all via token link or order number + phone lookup): states waiting for WhatsApp (with "افتح واتساب", "ابعت الرسالة تاني", auto-cancel note), confirmed/preparing, cancelled (who cancelled + "اطلب تاني"), out for delivery, delivered ("قيّم"), returned/refused, card-paid, and lookup error "ملقيناش طلب بالرقم ده والموبايل ده".
9. WhatsApp frames: implement every message from the canonical template set (reminder, confirmed, cancelled + undo, auto-cancel, shipped, delivered, returned, late tap), sender = platform name, Arabic + English.
10. Review page opened from the WhatsApp "قيّم" link: no account, stars + optional text + photo, thank-you state.
11. Pages: add About, Privacy policy (what is collected, why, who sees it: the store only after confirmation + the shipping company, how to request deletion) and Terms, with "آخر تحديث". Add them to every footer.
12. Trust lines (open box before paying, money-back promise, delivery times, zone prices) are bound to the merchant's Shipping and Returns settings. One zone table across checkout, policy page and FAQ. Hide a trust line when the merchant has not enabled it.
13. Category adaptation beyond the product page: Home + Category listing phone frames for an electronics store (Volt) and a food store (بيت العسل) with their section orders and card meta lines.
14. Global states on storefront frames: skeletons (home, listing, product), slow-network product page, listing load error with retry, remove-from-cart with undo toast.
15. Platform-level "store not found" page for an unknown subdomain/domain.
16. Back-in-stock WhatsApp form: consent line + confirmation state. Quick reorder note: stored on the device, with "مش انت؟" dismiss.
17. English LTR phone frames for every storefront screen that is Arabic only today (priority: checkout errors, cart, tracking, card payment, WhatsApp, pages, 404, closed, sold out). The EN/ع switch keeps the shopper on the same page (currently every EN link goes to Home).
18. One Saudi checkout frame (phone): SAR, +966 with 9 digits starting with 5 (accept leading 0), Region → City → District + optional national short address, shipping by city, Gulf-neutral copy.
19. Accessibility: translate Arabic aria-labels on English screens, descriptive English image labels, declare the WhatsApp text color token.
```

### Prompt 3 of 4: Merchant dashboard

```text
Apply these changes to the merchant files ("3 Merchant - orders, order detail, wallet", "4 Merchant - onboarding and store design", "6 Merchant - sign in, overview, products, shipping, settings"), following the rules and design-system updates from my first message.

## Fixes (High first)
1. WhatsApp settings: remove the "your own WhatsApp Business number" option. Note: "الرسايل بتتبعت من رقم المنصة وباسم متجرك". Timeout stays fixed (6h) and says "بتبدأ من وقت وصول الرسالة". Add the English message preview.
2. Payments: cash on delivery becomes a toggle; if it is off and no card gateway is connected, block saving: "متجرك محتاج طريقة دفع واحدة على الأقل". Design "Connect Paymob" and "Connect Kashier" sheets (API key, integration ID, HMAC/secret, iframe ID, Test/Live switch, "اختبر الاتصال") with states testing / connected (last check time) / failed (reason) / test mode badge.
3. Customers and customer detail: count and list ONLY confirmed or revealed orders. Never link an unconfirmed order to an existing customer, no "returning customer" badge on waiting or no-reply orders. Design the customer detail screen and "حظر الرقم ده".
4. Wallet top-up: Paymob methods (card, mobile wallet, Fawry code). Add "Fawry code issued" (reference with copy button, amount, expiry, where to pay), a pending row in the ledger ("مستني الدفع · لسه ما اتضافش"), "processing" for the mobile-wallet redirect/OTP, expired code. Add "Top up · paid from paused": "−52 ← 948 ج.م · بعتنا رسالة التأكيد لـ 3 طلبات كانت مستنية", timers restart.
5. Wallet balance card: add "مستني تأكيد: N طلب ≈ X ج.م" so "حوالي N طلب فاضل" accounts for fees on the way. Ledger: add a "بواسطة" column (staff name, or "تلقائي" for WhatsApp confirmations) and the base amount for each fee.
6. Order detail, missing states: Delivered; Returned (fee kept, restock yes/no, carrier return cost); Partially delivered (delivered items, returned items, amount collected); Cancelled before confirmation (data still masked); Cancelled after confirmation; Card-paid; Confirmations paused (no message sent, no countdown, Reveal disabled with "اشحن المحفظة عشان تكشف", top-up as the main button).
7. Cancel order dialog: reason + fee line ("من غير رسوم" before confirmation / "رسوم الـ 15 ج.م مش بترجع" after confirmation or reveal).
8. Reveal dialog: when the balance after reveal would fall below the grace limit, block it and offer a top-up. Conflict toast if the customer confirms or cancels while the dialog is open ("العميل لسه أكد، ما اتخصمش حاجة زيادة").
9. "Report a problem with this order" in order detail (fake, duplicate, refused at the door) with request status (under review / refunded as adjustment / rejected), linked to the ledger adjustment.
10. Possible duplicate badge on waiting orders ("ممكن يكون مكرر من #10481", without revealing anything) + "إلغاء المكرر (من غير رسوم)".
11. Edit confirmed order (address, items, quantity, shipping) with a note on whether the fee tier changes.
12. Carrier picker in order detail shows only connected carriers; others greyed with "اربط". Carrier failures: bulk result summary ("8 اتعملوا، 2 فشلوا: السبب · إعادة المحاولة / عدّل العنوان"), shipment error in order detail, failed-delivery row actions (كلّم العميل / حدد ميعاد تاني / رجّعها لي), returned-item receipt with "رجّعها للمخزون".
13. Overview: add KPI tiles waiting / no reply / delivered / return rate. Four alert variants: low balance, confirmations paused (red + top-up), no carrier connected, domain SSL pending. A "Day 1" overview with empty KPIs and a setup checklist (product, top-up, carrier, domain, pixel) with progress. Fix "اشحن" wording (wallet vs shipment).
14. Product editor: Arabic/English tabs for name and description, weight per product/variant, SEO (slug, meta title, description, preview), status Active/Draft/Hidden + "احفظ كمسودة", electronics and food & beauty versions of the category card, image upload progress/error, delete and duplicate.
15. Products list: Draft tab, row checkboxes, bulk bar (show/hide, change category, price by %/amount, delete), CSV/Excel import flow (template, upload, column matching, per-row errors, result), empty state.
16. Domains: domains list (free + custom, Primary badge, "خليه الأساسي"), step 1 (enter domain, already used, invalid), step 3 SSL pending and active, verification failed with likely cause, remove domain.
17. Shipping settings: zone editor (governorates per zone, price and delivery time, per-governorate override, "مش بنشحن هنا"), carrier connect sheet (API key, test connection, pickup days), multiple pickup addresses. Free shipping configured in one place only (link from the other).
18. Settings and team: permission matrix rows: see orders; see customer data after confirmation; reveal (spends wallet); cancel orders; export orders/customers; see wallet and fees; top up. Optional daily reveal limit per staff. Add store profile, account and security (password, sessions), notification preferences, invite/edit role sheet, page editor, and "اقفل المتجر مؤقتًا" switch.
19. Sign in: forgot password step 1, wrong/expired code, wrong password, locked account, country code picker (+20 default; +966/+971 "قريبًا"), email field (alerts are sent by WhatsApp and email).
20. Ad pixels: note "بيانات العميل (مشفرة) بتتبعت مع Purchase بس، بعد التأكيد".
21. Discounts: state the fee base under the example. Reports: add top products, cancellation rate, no-reply rate, reveal breakdown, and split fees into confirmation vs reveal.
22. Onboarding: step 1 and step 7 fee copy: "…على كل طلب العميل يأكده أو تكشف بياناته بس". Add category "متجر عام". Step 8 adapts to the chosen category. Save-and-resume ("كمّل تجهيز متجرك").
23. Store design: confirm + undo toast for "اعمل ألوان وخطوط جديدة من الوصف" (it wipes custom colors), unsaved-changes bar, contrast warning on color pickers, AR/EN preview switch, the shopper-address setting (محايد / مؤنث / مذكر), and one category text: type changes the product page AND the home order.
24. Orders list: tooltip on disabled checkboxes ("الطلبات المؤكدة بس اللي تتشحن"), "بالكشف" marker, payment-method filter, mobile filter bottom sheet and mobile bulk select. Countdown format "بعد 5 س 56 د".
25. Mobile (390px) versions: product editor (first), shipments, customers + detail, shipping settings, payments, domains, WhatsApp settings, reports, settings and team, discounts, categories, top-up and threshold editor.
26. English LTR versions: sign up/OTP, overview, orders list, order detail, reveal dialog, wallet, top-up, onboarding 1–8.
27. Apply EmptyState / ErrorState / Skeleton / NetworkBanner: orders (no orders yet + copy store link), products, customers ("لسه مفيش عملاء مؤكدين"), reports (not enough data), notifications, ledger, orders skeleton, wallet load failure. Add low-balance items to the notifications feed.
```

### Prompt 4 of 4: Platform admin

```text
Apply these changes to "7 Platform admin", following the rules and design-system updates from my first message.

## Fixes (High first)
1. Integrations: replace the Fawry and Vodafone Cash rows with one card "بوابة شحن المحافظ: Paymob", listing its methods (card, mobile wallet, Fawry code) with success rate, webhook delay and last failed callback. Add Kashier under merchants' card gateways. Each integration gets "إعدادات" (masked credentials, webhook status, available in مصر/السعودية/الإمارات) and "اختبر الاتصال". WhatsApp section: cost per message type (confirm, reminder, shipped, delivered, OTP) and the stores with the highest WhatsApp cost per confirmed order.
2. Merchant detail: country/currency, domains card (free + custom, SSL status and renewal date), confirmation / cancel / reveal rate vs category average, tabs الطلبات / المحفظة / السجل / ملاحظات داخلية. Keep your status model ("حوّل لقيد المراجعة"; only the merchant closes the store) and add "شيل قيد المراجعة". Design the merchant-side banner for قيد المراجعة (reason, what is paused, how to contact support).
3. Every admin action affecting a merchant (قيد المراجعة on/off, move database, adjustment, fee change) opens a ConfirmDialog: required reason (list + text), what changes for the merchant and shoppers, whether the merchant is notified and the text, "العملية دي بتتسجّل باسمك".
4. Move to dedicated database (restored in Prompt 1b): add progress / success / failed-rolled-back states, "رجّعه للقاعدة المشتركة", and a warning on "دلوقتي" during peak hours.
5. New screen "سجل العمليات": time, admin, action, merchant, before → after, reason, IP; filters by admin, action and merchant; export. Logs fee changes, adjustments (requested/approved), suspend/close, database moves, customer-data views and role changes.
6. New screen "بحث عن طلب": search by store + order number or top-up reference. Shows status history, WhatsApp message log, fee and tier, shipment. Customer data masked by default; "اعرض بيانات العميل" needs a reason, is logged, and is never available for unconfirmed orders.
7. Admin team permissions: change "يشوف بيانات العملاء" to "يشوف بيانات العملاء (بسبب مسجّل، لطلب واحد، لمدة محددة)", never for unconfirmed orders. Add admin sign-in with 2FA and the add/edit admin flow.
8. Adjustments: approval queue (details, balance before → after, linked order or top-up, approve/reject with reason; approver must be different from requester). New type "استرداد رصيد للتاجر" (method + reference). Show "الرصيد الحالي ← بعد التسوية" in the form.
9. Wallets ledger: columns "الطلب/المرجع" (#10486 or TP-2026-118204) and "طريقة الدفع"; filters "شحن فشل" and "كود فوري مستني الدفع"; row detail drawer.
10. Dashboard: add "شحن المحافظ النهارده (المبلغ · العدد · فشل)" and "تكلفة واتساب النهارده مقابل إيراد الرسوم". Show waiting orders per paused store in the merchants list.
11. System health (on top of Prompt 1b): CPU/RAM vs SQL Server Express limits, SSL certificates failed or expiring within 14 days, failed-webhook queue (Paymob, carriers, Meta) with retry.
12. Abuse monitoring: two tabs "تهرّب من الرسوم" (high reveal rate, high free cancellations before confirmation, owner with many stores / same device to farm the grace balance) and "حماية التاجر (طلبات وهمية)" (e.g. 43 orders from one number in an hour). Case detail with timeline, evidence, related orders, previous actions. Warn / قيد المراجعة / close case each need a reason. Change "التعليق بيوقف رسايل التأكيد" to "قيد المراجعة بيوقف رسايل التأكيد". Fix "مفتوحة 6" vs 5 rows.
13. Fee settings: tiers written "أقل من 500" / "من 500 لحد 2,000" / "أكتر من 2,000", add/remove tier, save confirmation showing old vs new tiers, effective date and the merchant notification text, simulation recomputed from dashboard numbers, per market and currency.
14. Wording and formats from the design-system glossary: "التأكيد متوقف", "16 ديسمبر · 11:58 ص", "010 1234 5678", one spelling for J&T, category "أكل وتجميل", fix "داخل باسمكريم". Make store counts add up (stores in the shared database + dedicated = total merchants).
```

---

## C. What's already good (don't let the AI change it)

- No generic-AI look: no emoji, gradients or glass; warm light palette; 44px buttons; one filled button per screen.
- Product pages are really different per category (specs and compare for electronics; swatches and size guide for fashion; weight, bundles and expiry for food).
- One-step checkout without an account, live shipping by governorate, Arabic-digit support, error banner.
- Masking is applied consistently in lists, details, exports, notifications and shipments (only the amount shown changes, per D2).
- Reveal dialog is complete (fee, tier, balance before and after, cannot be undone).
- Wallet has all four balance states and a ledger whose numbers add up; fee numbers (5 / 15 / 30, −50 grace, 150 alert, 6h) match across all files.
- Store design follows the one-smart-theme rule: no drag-and-drop builder, no theme marketplace.
