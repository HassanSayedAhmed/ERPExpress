# Round 5 report (21 December 2026)

Files: 1 Design system · 2 Storefront product/checkout/order placed · 3 Merchant orders/detail/wallet · 4 Onboarding and store design · 5 Storefront home/listing/cart/tracking/system · 6 Merchant sign in/overview/products/shipping/settings · 7 Platform admin · Spec (Word + PDF).

## 1. Status per ID

| ID | Status | Files and frames |
|---|---|---|
| B-01 | Done | 3, 6, 7, spec: fee base on every tier line |
| B-02 | Done | 3, 6, 7, spec |
| B-03 | Done | 3, 7 (adjustment reasons, rule text), spec |
| B-04 | Done | 3, 7, spec |
| B-05 | Done | 3, 6, spec (pause sentence) |
| B-06 | Done | 3, 6, 7 (admin "مخفي"), spec |
| B-07 | Done | 1, 5, 6, 7 (18 templates), spec |
| B-08 | Done | 3, 5, spec |
| B-09 | Done | 3, 5, 6, spec |
| B-10 | Done | 1, 3, 4, 5 new "Store still setting up" (AR + EN), 6, 7, spec |
| B-11 | Done | 6 (7 permissions), 7 (dialogs, audit log), spec |
| B-12 | Done | all files (13 px floor, 44 px small buttons, states) |
| B-13 | Done | all files, spec Appendix A |
| B-14 | Done | 5, spec |
| B-15 | Done | 7, spec |
| B-16 | Done | 4, 6, spec |
| B-17 | Done | 2, 3, 5 new "Tracking · … not delivered" frame 12, 6, 7, 1, spec |
| B-18 | Done | 5 Arabic pages plus "English · about, privacy, terms, shipping, contact", English tracking returned, 6 Returns block, spec |
| B-19 | Done | 3 "Possible duplicate and edit order", spec |
| B-20 | Done | 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending", 5 card frames, spec |
| B-21 | Done | 4, 6, spec |
| B-22 | Done | 3, 6, 7 scenario frames, spec |
| CR-01 | Done | 7 "Integration settings and customer data", "Abuse cases" |
| CR-02 | Done | 7 "Order lookup (new)" + new "Order lookup · revealed for 30 minutes, message not delivered, auto-cancelled" |
| CR-03 | Done | 3, 6 ("Ad pixels" line), 7 |
| CR-04 | Done | 2 "Order placed · fix number, resend limit, paused, no WhatsApp" + English; 5 "Tracking · cancelled by store, auto-cancelled, paused, not delivered, too many tries" frame 12 (AR) and English tracking |
| CR-05 | Done | 3 new "Orders · message not delivered", order-detail state, reveal dialog variant; 6 "WhatsApp messages" line |
| CR-06 | Done | 1 ConfirmationTimeline, MaskedCustomer; 7 lookup + Integrations; spec |
| CR-07 | Done | 1 global states intro, StatusBadge |
| CR-08 | Done | 3 new "Orders · سيناريو: المتجر قيد المراجعة"; 6 new "Overview · سيناريو: المتجر قيد المراجعة"; 4 "Save and resume", "Store is live" |
| CR-09 | Done | 5 new "Store still setting up" (AR + EN) |
| CR-10 | Done | 7 "Merchants", "Merchant detail, move database"; 6 "Store settings" |
| CR-11 | Done | 3, 6, English frames |
| CR-12 | Done | 7 "Audit log (new)", "Wallets and adjustments", "Adjustment approvals", "Admin action confirmations" |
| CR-13 | Done | 3 "Possible duplicate and edit order" |
| CR-14 | Done | 3 "Order detail: cancelled, card-paid, paused", "Orders · confirmation paused" |
| CR-15 | Done | 7 "Move to a dedicated database", spec |
| SD-01 … SD-15 | Done | applied in files 1–7 and the spec (Appendix B holds the sheet) |
| SD-16 | Done | every order amount, WhatsApp total, counter and reference checked against SD-01…SD-15 frame by frame. Fixes in this pass: file 2: 2 (reviewer name in two product frames); file 5: 6 (reviewer name in three home frames, #10449 size M to match the merchant side, "Total" in place of "Pay on delivery" on cancelled and returned orders, neutral wording on Back in stock); files 1, 3, 4, 6, 7: 0 |
| SW-01 … SW-09 | Done | files 3, 4, 5, 6 as listed in the request |
| SW-10 | Done | 5 card frames now #10484 |
| SW-11 … SW-13 | Done | 7, 3 |
| SW-14 | Done | every WhatsApp total rechecked one by one in files 1, 2, 5 and 6: #10489, #10486 799, #10445 699; all match |
| SW-15 … SW-19 | Done | 3, 5, 6, 4, 2 |
| SW-20 | Done | Team "النهارده 1", TP-2026-118171, 24 ساعة on both sides, "4 طلبات ≈ 50 ج.م" (5 Arabic, 2 English), tabs 2 + 2, balance 1,240 all rechecked |
| SW-21 … SW-28 | Done | 1, 3, 4, 5, 6, 7 |
| DS-01 | Done | lib themes, previews, file 4 preview: no double quotes in style values |
| DS-02 | Done | shared classes + every inline 11–12 px moved to 13 px; --fs-min |
| DS-03 | Done | long-form storefront text, policies, reviews, empty and error bodies at 16 px |
| DS-04 | Done | .btn-sm 44 px with the desktop media query; file 4 Store design 375 px frames rechecked |
| DS-05 | Done | focus ring + halo, --focus-inverse on inverse surfaces, error inputs |
| DS-06 | Done | tokens added and used; every interactive border on --line-strong |
| DS-07 | Done | image-error token, switch thumb, swatch #a63358 |
| DS-08 | Done | admin chrome #102a43 + "إدارة المنصة" band on all 19 admin screens |
| DS-09 | Done | Inter removed everywhere |
| DS-10, DS-11, DS-12 | Done | line height at least 1.45 everywhere; --font-en is Plex Sans Arabic on Arabic pages; no @import, one font request per page, strategy in file 1 theming notes and the spec. The tabular-figures check on the real Plex Arabic subset could not be measured here |
| DS-13 | Done | inline 15 px text moved to the t-ui class; 19→18, 20/22→21 |
| DS-14 | Done | radii only 4/8/12/16/24/999 in every file |
| DS-15 | Done | 6/10/14 px spacing moved to the 4 px grid in every file and the shared CSS |
| DS-16 | Done | one Switch component (.switch) in every file |
| DS-17, DS-18 | Done | one Table component (.tbl) replaces .ot and both .wt; every chevron flips in right-to-left |
| DS-19 | Done | file 6 page editor: link icon button with aria-label "انسخ الرابط" |
| DS-20 … DS-25 | Done | file 1 previews |
| DS-26 | Done | Arabic-digit, short and wrong-prefix states drawn in file 2 "Checkout · Arabic digits, phone errors…" |
| DS-27, DS-28 | Done | file 1 |
| DS-29 | Done | ConfirmDialog D16 line added |
| S-01, S-02 | Done | 2 "Checkout · desktop" (searchable city, second number under mobile); 5 new "Cart · coupon states" |
| S-03 | Done | 2 "Checkout · card" on #10484 with the A2 note; 5 card frames |
| S-04 … S-09 | Done | footer on every storefront frame; Volt and Honey House homes; sold out and lookup fields; English boards; offline → sent; 2 new "Checkout · Saudi Arabia…" |
| S-10 | Done | 5 new "Review page · link used, English" |
| S-11, S-12 | Done | 5 "WhatsApp · every message", tracking boards |
| S-13 … S-16 | Done | 5 new "Listing · in stock only, filtered empty, search results"; privacy text; 4 Store design switch preview; search suggestions |
| S-17 | Done | Arabic and English pages, tracking returned, WhatsApp returned |
| S-18 | Done | لمسة frames neutral; "تعديل الرقم" on Order placed |
| S-19, S-20 | Done | 25 governorates, 3,000, sizes S–XXL with "XXL خلص" on every chip row |
| S-21 … S-23 | Done | 2 new "Checkout · Arabic digits, phone errors, only item sold out, store closed"; duplicate order #10481/#10488 |
| S-24 | Done | 2 fix-number sheet and note |
| S-25 … S-28 | Done | paused #10531 note; store closed string in 5 and 6; cart CTA and 3,000; old "Track · out for delivery" deleted |
| S-29 | Done | installments through the store's payment gateway |
| S-30, S-31 | Done | unserved-governorate note; English polish |
| M-01 … M-29 | Done | files 3, 4, 6; new 6 "Products · reviews (التقييمات)", 3 "Orders · new lists: loading, error, offline", 3 "Order detail: message not delivered, under review, restored, auto-cancelled, card pending" |
| A-01 … A-13 | Done | file 7 |
| SP-01 … SP-11 | Done | spec rewritten |
| SP-12 | Done | spec lists what changed; counts updated to 208 |

## 2. Acceptance checks

Pass: all 48, AC-01 to AC-48 (AC-10 spot-checked).

AC-47 now passes: new boards "English · loading, slow network, errors, offline" (file 5) and "English · product, checkout and order placed: loading, sending, error, offline" (file 2).

Checked again after this pass: AC-03, 04, 26, 29, 33, 34, 36, 37, 39.

## 3. Screen count

| File | Before Round 5 | Now |
|---|---|---|
| 1 Design system | 24 | 24 |
| 2 Storefront: product, checkout, order placed | 22 | 28 |
| 3 Orders, detail, wallet | 26 | 30 |
| 4 Onboarding and store design | 20 | 20 |
| 5 Storefront: rest | 38 | 49 |
| 6 Merchant: rest | 39 | 40 |
| 7 Platform admin | 18 | 19 |
| Total | 187 | 210 |

Deleted: file 6 older "Shipping settings" desktop frame; file 5 old "Track · out for delivery" (the frame inside "Tracking · waiting, confirmed, out for delivery, delivered" replaces it).

## 4. Partly or not done, and unclear choices

- Nothing is partly done.
- DS-12: the tabular-figures check on the served Plex Arabic subset can only be measured on the real build.

Unclear choices:
- #10477's second item is the plain blouse 349, per SD-10.
- #10485 shopper invented as ياسمين خالد; #10491 used for the merchant card-pending example.
- Saudi example order #2041, سارة العتيبي, 189 + 25 = 214 ر.س; the unserved city is القريات.
- Spacing 6/10/14 px rounded down (4/8/12) so no frame grows; radius ties rounded up (10→12, 6→8).
- Store design rows use the t-ui class (15/24), so their line height moved from 22 to 24.
- The page editor link button uses the label "انسخ الرابط" as asked, though in an editor it inserts a link.
- Fee simulation, WhatsApp counts, dedicated database store names, Kashier ids and reviewers invented as before.

## 5. Status

Everything in Round 5 is done. Nothing is left to continue from.
