# Claude Duet change requests: round 5

**Why a new set:** the round-4 export (17 Dec) applied only 9 of the 106 items in Prompts 5–8 fully, and 15 partly. Its changes were mostly wording. The likely cause is that those prompts were too long or didn't arrive whole. This set is split into **7 short prompts**. Each one has numbered IDs and ends with a request for Duet to report back what it did.

**How to send:**
1. One prompt per message, in order: **R5-1 → R5-7**.
2. Wait for Duet to finish each one and check that its reply lists every ID. If an ID is missing, paste only that ID again.
3. Export all 7 files + the spec after R5-7, then run the check again (the target is the 100 scenarios in `scenarios.md` all ✅).

**Founder decisions used here:** D16 (undeliverable message) and D17 (refusal at the door) use the defaults proposed in Section A of `Design review - enhancement prompts.md`. Change the text in R5-1 before sending if you decide otherwise.

---

## R5-1: Business rules that are still broken (send first)

```text
Round 5, prompt 1 of 7. Earlier change requests did not reach you in full, so I'm sending them in small parts. Please apply EVERY numbered item, then reply with a table: ID → done / not done → which files and frames changed.

R1-1 (CRITICAL) Customer data before confirmation: admin "بحث عن طلب" → unconfirmed order #10489 shows "م●●●● ع●●●" and "010 ●●●● 1234", and admin "Abuse cases" shows "011 ●●●● 0042" for unconfirmed orders. Before confirmation NOBODY sees any digit or initial. Show only "مخفي" + governorate · city. Same check on every admin, merchant, export and notification frame.

R1-2 (CRITICAL) Undeliverable WhatsApp message (number not on WhatsApp, or not delivered within 30 minutes):
- no 6-hour timer starts;
- merchant orders list badge "الرسالة ما وصلتش";
- order detail state with "اكشف دلوقتي" (same fee and reveal dialog; dialog line: "الرسالة ما وصلتش، فمش لازم تستنى 6 ساعات");
- shopper order-placed and tracking: "الرقم ده مش عليه واتساب. صلّح الرقم، أو المتجر ممكن يكلمك عليه" + "عدّل الرقم". Remove "المتجر هيكلمك يأكد الطلب" and "المتجر هيكلمك على الرقم ده" (the merchant cannot see the number);
- ConfirmationTimeline branch "ما وصلتش";
- admin order-lookup message log and Integrations › WhatsApp count "رسايل ما وصلتش".

R1-3 (CRITICAL) Store statuses. Use exactly this model in file 1, merchant files, admin and the spec:
| Status | Set by | Storefront | WhatsApp confirmation | Card orders | Ends when |
| لسه بيجهّز | system, onboarding not finished | hidden: platform page "المتجر ده لسه بيتجهّز" (AR + EN) | none | none | merchant publishes |
| شغال | system | open | sent | accepted | – |
| في فترة السماح | balance 0 to −50 | open | sent | accepted | top-up |
| التأكيد متوقف | balance below −50 | open | not sent, orders wait | accepted | top-up |
| المتجر مقفول | ONLY the merchant | closed page | none | none | merchant reopens |
| قيد المراجعة | admin, required reason | open | not sent | accepted | admin lifts it |
- File 1: change "المتجر مقفول (closed by the merchant or platform)" to "closed by the merchant only"; add badges "لسه بيجهّز" and "قيد المراجعة"; delete the note "قيد المراجعة never a merchant status".
- Merchant overview and orders list: draw the "قيد المراجعة" banner (reason, "رسايل التأكيد واقفة، المتجر مفتوح والطلبات بتوصلك", "كلّم الدعم").
- Save-and-resume screen: badge "لسه بيجهّز · مش ظاهر للعملاء".
- Merchants list (admin): add "لسه بيجهّز" to the status filter.
- Closing the store: state what happens to orders waiting for confirmation ("الطلبات اللي مستنية تأكيد بتفضل زي ما هي، ورسايلها بتكمّل").

R1-4 (HIGH) Refusal at the door: add a merchant setting in Returns: "لو العميل رفض الشحنة: مش بيدفع حاجة (الافتراضي) / بيدفع الشحن بس". The shipping page currently says "مش هتدفع غير الشحن" and the terms say "مش بيتحصّل منك أي مبلغ". Use one sentence everywhere (shipping page, terms, FAQ, tracking "returned", WhatsApp "returned"), bound to the setting.

R1-5 (HIGH) The order fee is KEPT on returned orders and on reveal-then-cancel. Admin currently refunds it: "رجوع رسوم طلب #20931 مرتجع" (ستايل هاوس, in audit log, ledger and approvals). Change the example to a valid refund reason: "رسالة تأكيد اتبعتت مرتين". Keep the rule text: "الرسوم بترجع بتسوية بس لو الغلط من المنصة".

R1-6 (HIGH) A reveal button on a paused order must stay disabled until a top-up is done AND the message has been delivered and 6 hours have passed (a top-up does not skip the message).

R1-7 Remove the visible note «افتراض: «Prompt 1b» ما وصلناش» from admin "Move to a dedicated database".
```

---

## R5-2: One sample-data sheet (send second)

```text
Round 5, prompt 2 of 7. The same order, person or product still has different values in different frames. Use EXACTLY these values in every file (storefront, merchant, admin, spec). Reply with a table: sheet line → frames changed.

Today = الأربع 16 ديسمبر 2026, "now" = 1:20 م. No event after now.

PEOPLE
- Owner: هالة منصور (المالكة), 010 1234 5678, hala@lamsa.com. Replace every "كريم" / "Karim Fathy" / karim@lamsa.com used as the owner or as the person doing a top-up or cancel (greetings, English sign-up, email login, wallet "بواسطة", team).
- Staff: مصطفى عادل (مسؤول الطلبات, 012 3456 7890), يوسف (الشحن). ONE roster in every team screen.
- Customers are never staff names or staff numbers. 011 2345 6789 belongs to one customer only.

PRODUCTS (one price and one data set everywhere)
- فستان كتان ميدي 749 · تيشيرت قطن بيزك 249 · عباية كريب سادة 799 · كوتشي أبيض كلاسيك 649 · فستان زيتي طويل بأكمام 999 (not 1,099).
- Sizes S–XXL, "XXL خلص" (the size sheet and sold-out frames show XS–XL: fix them).
- Desktop products list = the same 24 products as the phone list.
- Volt: Nova 12 128 GB = 14,499 everywhere; warranty "ضمان الوكيل سنتين" everywhere; one rating per product.
- بيت العسل: one product name, one price, one rating per product.

SHIPPING
- Zones as drawn: القاهرة والجيزة 50 · الإسكندرية والدلتا 60 · القناة وسيناء 70 · الصعيد 75 · الوادي الجديد ومطروح: مش بنشحن.
- Free shipping: from 3,000 ج.م (products after discount). It currently says 1,500 in shipping settings, discounts, cart bar and policy.
- Replace "شحن لكل المحافظات" with "شحن لـ 25 محافظة · 2 لـ 6 أيام".
- Bosta is the only connected carrier: 55 ج.م for Cairo in every picker, pickup "من 10 ص لـ 4 م" everywhere. J&T, Mylerz, Aramex: "مش مربوطة · اربط".

ORDERS (total = products + zone shipping; fee tier on products only: <500 → 5, 500–2,000 → 15, >2,000 → 30)
- #10489 فستان كتان ميدي · مدينة نصر · 749+50 = 799 · waiting · fee if confirmed 15 · COD.
- #10488 تيشيرت ×2 · الإسكندرية · 498+60 = 558 · waiting · fee if confirmed 5 (currently 15).
- #10486 فستان كتان ميدي · سارة عبد الرحمن · المعادي، القاهرة · 010 4455 6677 · 749+50 = 799 · delivered 11:46 ص · confirmed 11:58 ص · fee 15 · مؤكد, not shipped (remove it from Shipments "مستني المندوب" and from admin "shipped 1:05 م / الجيزة").
- #10484 فستان صيفي مشجر · ريم حسن · الدقي · card · 949+50 = 999 in list, detail and ledger · fee 15 on 949 (currently 949 / 999 / 1,120).
- Card examples use #10484 or #10490, never #10489 (card tracking and "checking payment" frames).
- #10477 · فيصل · 1,098+50 = 1,148 · no reply · one revealed name wherever revealed.
- #10474 كوتشي أبيض كلاسيك · المنصورة · 649+60 = 709 (currently 674).
- #10466 كوتشي أبيض + 1 · طنطا · 863+60 = 923 · placed إمبارح 11:20 م · delivered 11:21 م · revealed النهارده 9:40 ص by مصطفى عادل · fee 15 on 863 (ledger says 860) · customer أحمد سمير.
- #10461 عباية كريب سادة ×3 · مدينة نصر · 2,397+50 = 2,447 (tracking shows "عباية كتان مفتوحة" in المعادي: fix).
- Paused scenario: #10531–#10533 only. Storefront duplicate example uses #10488 / #10481 (not #10482).
- Waiting fees: 15+5+15+15 → "4 طلبات ≈ 50 ج.م" (currently ≈ 45) in wallet and overview.
- Coupons: the storefront codes (EID10 …) must exist in merchant Discounts.

WALLET
- Balance 1,240 after #10486 (−15 at 11:58 ص). Keep the now-unique top-up references.
- Fawry code validity: one value (24 h) for merchant and admin.
- Today's reveals = 1 (team counter currently says 3).

TIME AND WORDS
- 18 ديسمبر 2026 = الجمعة.
- Every time in Arabic frames uses ص/م, including WhatsApp frames (no "18:02"). Replies come after taps.
- Status words: "مستني التأكيد", "من غير رد", "اتشحن", "اتسلّم" (remove "بانتظار التأكيد", "بلا رد", "تم الشحن", "تم التوصيل").
- Countdown "بعد 5 س 56 د" everywhere (not "5:56:00").
- Return window counted from delivery: "استبدال واسترجاع 14 يوم من الاستلام".
```

---

## R5-3: Design system and visual quality (send third)

```text
Round 5, prompt 3 of 7: design system. The visual direction is strong; keep it (warm neutrals, status palette, token layers, 44/52/48 sizes, RTL arrows, isolated digits, IBM Plex Sans Arabic + IBM Plex Sans). Fix these items and reply with an ID table.

R3-1 (HIGH, export bug) Brand themes are not rendering: the theme style attribute contains double quotes inside double quotes (style="…--font-display:Alexandria,"IBM Plex Sans Arabic",…"), which ends the attribute early, so brand fonts and radius never show (132 places, all storefront frames). Use single quotes inside the value or set variables with style.setProperty. Re-check every storefront frame visually afterwards.

R3-2 (MUST) No text below 13px anywhere. Fix the classes .count, .tab .n, .wa-when, .wa-quick small, .vt th, .ot .sub, and the inline 11–12px usages: merchant bottom-nav labels (→13/18, weight 500), checkout consent line, "كده هتبان الرسالة", unit prices, card-brand chips, WhatsApp times, admin chart labels. Add token --fs-min:13px. Product details body → 16px.

R3-3 (MUST) 44px tap targets on real phones: .btn-sm is 44px by default; allow 36px only at (min-width:1024px) and (pointer:fine). It currently depends on an inline width:390px, so it fails on real phones and on the 375px frames.

R3-4 Focus: two-tone ring "outline:2px solid var(--focus); outline-offset:2px; box-shadow:0 0 0 4px var(--bg)" plus --focus-inverse #ffffff on dark surfaces (sidebars, toast, bulk bar, offline banner). Error-state inputs must still show focus. Remove all:unset from the "شيل الصورة" button.

R3-5 Colour tokens (old → new):
- --ink-3 (light): #736c60 → #6e675c (now ≥ 4.5:1 on surface-2, danger-soft, info-soft).
- New --rating: #b07800 light / #f2b93b dark for star icons (accent #e8a200 is 2.19:1).
- New on-inverse status colours for icons on the dark toast: #5cc792 / #f8877d / #f0b54a / #82b9e0.
- WhatsApp: tokenise the bubble #e7f8dd; link #027eb5 → #026d9c; time colour → var(--ink-2) at 13px.
- Interactive borders (inputs, selectable cards): var(--line) → var(--line-strong).
- Brand generator rule: if the brand colour is light, on-brand = ink #1a1815; assert brand ≥ 3:1 on bg and brand-text ≥ 4.5:1 on bg, surface and brand-soft.

R3-6 Admin vs merchant separation: admin chrome tokens --chrome-admin #102a43 / --chrome-admin-ink #f0f4f8 (currently hard-coded #16181d, which looks identical to the merchant sidebar #1a1815), plus a thin role band "إدارة المنصة".

R3-7 Typography:
- Keep IBM Plex Sans Arabic (UI) and IBM Plex Sans (English).
- Remove Inter from the design system, Store design and the spec.
- Brand display fonts: Alexandria (fashion), Noto Kufi Arabic (electronics, line-height ≥ 1.45), Almarai (food and beauty), IBM Plex Sans Arabic (general), one weight (700) each.
- Arabic UI line-height ≥ 1.45. No letter-spacing or italic on Arabic.
- On Arabic pages, point --font-en at IBM Plex Sans Arabic so no second family downloads.
- Loading note in the spec: self-hosted woff2 subsets.
  - Storefront: Plex Arabic 400 (preload) + 700 + the store's display font at 700 (font-display:optional).
  - Dashboards: Plex Arabic 400–700 + Plex Sans 400/600 (swap).
  - Remove the duplicate @import, and use a metric-matched fallback.

R3-8 Scale drift:
- Add type token t-ui 15/24 (15px is used ~1,150 times); map 19 → 18 and 20/22 → 21.
- Radius scale xs4 · sm8 · md12 · lg16 · xl24 (8px and 12px are used ~560 times off-scale); brand radius options 0/8/12/16.
- One Switch component (there are two: .sw green and .tg ink).
- One table component.

R3-9 Remove the 🔗 emoji in the page editor (use the link icon + aria-label).

R3-10 ConfirmationTimeline: full chain in AR and EN: اتعمل الطلب → اتبعتت الرسالة → اتسلّمت (أو ما وصلتش) → اتقرت → اتأكد / اتلغى / ما ردش → اتكشف (لو حصل) → اتشحن → اتسلّم / رجع. In English use "Message delivered" vs "Order delivered". Add "مؤكد · بالكشف" to the Tabs preview.

R3-11 Voice: the neutral column in "Voice preview" lists "امسح الفلاتر" (imperative): use the noun form "مسح الفلاتر". Store لمسة is محايد: make its whole storefront neutral ("اختيار المقاس الأول", "بالضغط على «الطلب الآن» بتوافق…", "آراء العملاء", no "اختار / عايز / انت / عايزه"). Store design says the voice reaches WhatsApp while Settings says WhatsApp stays neutral: decide "WhatsApp follows the store voice" and keep ONE control (Store design), linked from Settings.
```

---

## R5-4: Storefront (send fourth)

```text
Round 5, prompt 4 of 7: storefront (files 2 and 5). Reply with an ID table.

R4-1 Desktop checkout: city as the searchable list filtered by governorate; second phone right after phone.
R4-2 Cart coupon states: applied + remove, invalid, expired, minimum not met; carried to checkout.
R4-3 Card "checking payment" frame and card-paid tracking: "اتدفع بالكارت | 999 ج.م" (currently "تدفع عند الاستلام"). Add an annotation: an unpaid card order expires after 30 minutes and is offered as COD.
R4-4 Footer on every storefront frame, desktop included: من إحنا، الخصوصية، الشروط، الشحن والاسترجاع، تواصل معانا، تتبّع الطلب.
R4-5 Category modes on Home and listing: Volt gets a compare strip and a specs line on cards; بيت العسل gets bundles "3 بـ…", a reorder strip, and weight + pack offer on cards.
R4-6 Old "Product sold out" and "Track · find your order": replace placeholder "01xxxxxxxxx" with the +20 Field; consent line on back-in-stock; one button label; rate-limit message after 5 wrong lookups.
R4-7 English LTR frames still missing: about, terms, shipping and returns, contact/FAQ, tracking (confirmed, cancelled, out for delivery, delivered, returned, card), checkout errors (price changed, quantity reduced, coupon), "back online, order sent" in Arabic too. The EN switch on listing, filter sheet, shipping/returns and contact keeps the same page (it currently goes to HomeEn).
R4-8 Saudi checkout: show "05X XXX XXXX" accepted and normalised to +966 5X; add a Saudi order-placed frame and one Gulf WhatsApp message.
R4-9 Review link on the same domain as the tracking link; states "link already used" and English review page.
R4-10 WhatsApp "cancelled": Arabic shows only "رجّع الطلب", English only "Restore order"; draw the reply after restoring ("رجّعنا طلبك، ومستنيين تأكيدك").
R4-11 Tracking texts for "cancelled by the store", "auto-cancelled after 3 days", "paused (message coming soon)" and "message not delivered" (from R1-2).
R4-12 Listing: "no results after filtering" state with "مسح الفلاتر".
R4-13 Privacy page: "المتجر بيشوف اسمك ورقمك وعنوانك بعد ما تأكد الطلب، أو لو ما ردّتش خلال 6 ساعات والمتجر طلب يشوفها".
R4-14 Inline order form: draw its merchant switch in Store design and its "size not chosen" error.
R4-15 Search results page (14 results) using the listing layout.
```

---

## R5-5: Merchant dashboard (send fifth)

```text
Round 5, prompt 5 of 7: merchant (files 3, 4, 6). Reply with an ID table.

R5-1 Remove the old screens that contradict the new ones: old team permission matrix (keep the 7-row matrix + one roster), old desktop products list (8 products), old desktop product editor, old desktop overview tiles (use مستني / من غير رد / اتسلّم / نسبة المرتجع). The two screens both captioned "Shipping settings": keep the zone editor only.
R5-2 Sign up: add an email field (AR + EN).
R5-3 Day-1 overview: KPI tiles shown empty ("—") above the setup checklist.
R5-4 Onboarding step 5: show "lamsa-eg.[platform].com" (the custom domain only after it's connected). The step 1/7 fee copy also mentions card-paid orders. English onboarding: 4 style options (add شبابي), "colors" (US spelling), step 8 per store type.
R5-5 Edit confirmed order: the fee is charged once at confirmation; if an edit moves the products into another tier, show "الرسوم مش بتتغير بعد التأكيد" (no second charge). Draw "locked after shipping".
R5-6 Report a problem: the report and the admin adjustment refer to the same order, and the adjustment time comes after the report.
R5-7 Bulk shipping failures list only confirmed orders (remove #10477).
R5-8 Payments: "Go live" step (turn Test off, confirmation); Kashier fields have their own sample values.
R5-9 Domains: one A-record IP and one SSL renewal date everywhere.
R5-10 Customers: "إلغاء الحظر" (unblock) action.
R5-11 Close store: show what happens to waiting orders (see R1-3) and use the same closed-page text the shopper sees.
R5-12 English dashboard: owner Hala, "≈ EGP 50", "Placed today 6:11 AM", "Automatic · −15 EGP", "Top-up · Paymob · Mobile wallet", one duration format "5h 56m", "Based on products after discount, excluding shipping".
R5-13 Ledger: show a card-paid fee row charged while paused (balance may go below −50), with the badge "مدفوع بالكارت".
```

---

## R5-6: Platform admin (send sixth)

```text
Round 5, prompt 6 of 7: admin (file 7). Reply with an ID table.

R6-1 Databases (decision: ONE shared database + dedicated databases for the biggest stores, SQL Server Express, 10 GB per database, alert at 7 GB):
- System health: remove "410 من 1,000"; dedicated table shows "1.9 من 10 جيجا" and the last backup per database.
- Merchants list: database column + filter (مشتركة / مخصّصة).
- Move dialog: warning "القاعدة المخصصة على Express حدها برضه 10 جيجا"; the storefront keeps accepting orders during the move ("المتجر بيستقبل طلبات عادي، بتتسجّل بعد النقل"); only the dashboard is read-only; add the merchant notification line and text.
- Style Corner has one move date everywhere.
R6-2 Fee settings save: required reason; fee history includes the alert change 100 → 150; the simulation uses the dashboard's volume and average fee (13.8).
R6-3 Abuse: add the signal "صاحب أكتر من متجر / نفس الجهاز"; "اقفل الحالة" opens a dialog with a required reason; the merchants-list count "قيد المراجعة 4" matches the stores under review in the cases.
R6-4 Integrations: "قوالب متوافق عليها 18 من 18 · عربي + إنجليزي"; "رسايل ما وصلتش"; TP-2026-118187 failed in both the webhook queue and the ledger detail; Paymob "last failure" agrees between Integrations and settings.
R6-5 Numbers that must agree:
- today's chart bar = today's KPI up to 1:20 م;
- one period label for WhatsApp messages;
- confirm messages = COD orders that were sent;
- stores on WhatsApp include grace-period stores;
- ستايل هاوس adjustment has one date and status across audit log, ledger and approvals;
- "طلبها فريق الدعم" → the requester's name;
- "الشهر ده" and "آخر 30 يوم" show different numbers.
R6-6 Order lookup #10486 matches the sample sheet (confirmed 11:58 ص, not shipped, المعادي، القاهرة); no customer-data view logged before a valid reason exists.
```

---

## R5-7: Spec (send last)

```text
Round 5, prompt 7 of 7: update the spec to describe exactly what is drawn after prompts 1–6. Reply with the list of sections changed.

- Screen counts per page (recount after your changes), admin section (18+ screens, 10 menu items; remove "nine screens / C1–C8"), total screen count.
- Status table (R1-3), undeliverable message (R1-2), refusal setting (R1-4), fee kept on returns (R1-5), paused reveal rule (R1-6).
- Database section (R6-1): shared + dedicated, Express 10 GB each, alert at 7 GB, move behaviour; remove "connections".
- WhatsApp: 9 messages × AR + EN = 18 approved templates, plus the "ما وصلتش" branch.
- Design system: R3 changes (13px floor, focus, colour tokens, fonts without Inter, loading strategy, scales, single Switch).
- Glossary and the sample-data sheet from prompt 2, as an appendix.
```
