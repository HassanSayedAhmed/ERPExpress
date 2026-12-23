# Acceptance Scenarios (100): Platform Design Baseline

**Feature**: [spec.md](spec.md) · **Constitution**: `.specify/memory/constitution.md` v1.0.0 · **Design export checked**: round 4 (17 Dec 2026, 187 screens)

> **Old scores (note of 2026-12-23).** The verdicts below are from round 4 (187 screens). The drawings are now at round 11 (468 screens). The 9 blocked scenarios are drawn now, by text evidence. The 72 partial ones were not scored again. See [analysis §17](../analysis-cross-feature.md#17-completeness-review-of-specs-and-designs-2026-12-23), Z-24.

Each scenario is written in Spec Kit Given/When/Then form and traced to the exact screen captions that support every step. A script checked all 344 caption references against the design files, and every one exists.

**Verdicts**
- ✅ executable: every step is drawn and consistent with the rules and the sample data.
- ⚠️ partial: drawn, but a number, a text or a state contradicts the rules or another screen.
- ❌ blocked: a needed screen or state is missing, or the drawing breaks a constitution MUST.

## Summary

| Area | Scenarios | ✅ | ⚠️ | ❌ |
|---|---|---|---|---|
| Shopper / storefront | SC-001 – SC-050 | 11 | 38 | 1 |
| Merchant dashboard | SC-051 – SC-086 | 5 | 27 | 4 |
| Platform admin | SC-087 – SC-100 | 3 | 7 | 4 |
| **Total** | **100** | **19** | **72** | **9** |

**Blocked (❌)**
- SC-044: «لسه بيجهّز» storefront page.
- SC-061: fee tier and base.
- SC-072: undeliverable WhatsApp message (D16).
- SC-079: free-shipping threshold and refusal at the door (D17).
- SC-086: merchant «قيد المراجعة» banner.
- SC-089: database filter.
- SC-094: reason on a fee change.
- SC-095: multi-store/device signal and the reason dialog for closing a case.
- SC-096: digits shown on an unconfirmed order in the admin.

**Conclusion**: every one of the 100 scenarios has screens for its main path. In other words, the screen inventory is complete enough to build on. 81 are not yet "clean": 9 lack a screen or state, or the drawing breaks a MUST, and the other 72 are drawn but carry contradicting numbers or wording. Every gap line below is phrased as a designer instruction and is consolidated in [duet-prompts.md](duet-prompts.md).

---

### SC-001 · Fashion home → category listing · P1 · ⚠️
**Given** لمسة (fashion, محايد) on a 390 px phone, cart badge 2 **When** the shopper opens Home, taps "فساتين", then "اعرض 8 كمان" **Then** the listing shows "فساتين | 23 من 48 منتج", 4:5 cards with a 44×44 quick-add, the sold-out card "خلصت", the footer links, and every product has the same price as on Home.
- Principles: VII, IX, X · Screens: [5] "Home"; [5] "Category listing"; [5] "Home · desktop"; [5] "Category listing · desktop"
- Gap: (1) "فستان زيتي طويل بأكمام" costs 1,099 on Home, Home · English and Home · desktop, but 999 on the listing. Use 999 everywhere. (2) The announcement "شحن لكل المحافظات" and the footer "الدفع عند الاستلام في كل المحافظات" contradict the zone table (no shipping to الوادي الجديد ومطروح). Change them to "شحن لـ 25 محافظة · 2 لـ 6 أيام". (3) "الشحن مجاني فوق 1,500 ج.م" → 3,000. (4) "آراء العميلات" → "آراء العملاء"; on desktop, "استبدال 14 يوم" → "استبدال واسترجاع 14 يوم".

### SC-002 · Electronics store home and listing (فولت) · P2 · ⚠️
**Given** فولت in electronics mode **When** the shopper opens Home, then "موبايلات" **Then** Home follows the electronics order (hero product, categories, best sellers, compare strip, reviews, trust), the cards carry a specs line, and the prices and ratings match the product page.
- Principles: VII, IX · Screens: [5] "Home and listing · electronics and food"; [2] "Product page · electronics · Arabic"; [2] "Product page · electronics · desktop"
- Gap: no compare strip and no specs line on the cards (Theming → Category modes requires both). Volt home says "ضمان الوكيل سنة", the product page says "سنتين". "موبايل نوفا 12، 128 جيجا" is 15,999 in the listing but 14,499 in the compare table. "نوفا 12 برو" is rated "4.7 (88)" on the listing but "4.6 · 312 تقييم" on the product page. No announcement bar or footer on these frames.

### SC-003 · Food store home and listing (بيت العسل) · P2 · ⚠️
**Given** بيت العسل in food-and-beauty mode **When** the shopper opens Home, then "عسل" **Then** Home shows the hero offer, bundles ("3 بـ…"), best sellers, a reorder strip, reviews and trust; the cards show weight plus a pack offer; the product names and ratings match the product page.
- Principles: VII, IX · Screens: [5] "Home and listing · electronics and food"; [2] "Product page · food and beauty · Arabic"
- Gap: no bundles section and no reorder strip; the cards show only a rating. The card says "عسل سدر جبلي 500 جم · 4.9 (203)", the product page says "عسل سدر طبيعي من جنوب سيناء · 4.9 · 540 تقييم": use one name and one rating. No footer.

### SC-004 · Search: suggestions and no results · P2 · ⚠️
**Given** لمسة **When** the shopper types "فستان ك", then searches "جيبة جينز" **Then** the suggestions list products at their catalogue prices plus "كل نتايج «فستان ك» (14)"; no results shows "ملقيناش «جيبة جينز»", category chips and "ممكن يعجبك".
- Principles: VII, IX, X · Screens: [5] "Search · suggestions"; [5] "Search · no results"; [1] "EmptyState preview"
- Gap: the suggestion "فستان كتان زيتي طويل · 1,099 ج.م" is "فستان زيتي طويل بأكمام · 999 ج.م" on the listing: use one name and one price. The results page (14 results) is not drawn: annotate that it reuses the Category listing layout. No English search frames.

### SC-005 · Filters and the filtered-empty state · P2 · ⚠️
**Given** the فساتين listing (23 of 48) **When** the shopper opens "فلترة", picks M + "لحد 1,000" + "المتاح بس", taps "اعرض 23 منتج", then adds a filter that matches nothing **Then** the chips "مقاس M | شيل الفلتر" show; the empty result shows an EmptyState with "امسح الفلاتر".
- Principles: X · Screens: [5] "Listing · filter sheet"; [5] "Category listing"; [5] "Category listing · desktop"
- Gap: the filtered-empty state is not drawn (Global states requires it). The listing shows the sold-out "فستان كتان مكسّر بحزام" even though "المتاح بس" should hide it: show the toggle state explicitly. The EN switch on the filter sheet goes to HomeEn instead of the same page.

### SC-006 · Sold out and back-in-stock alert · P2 · ⚠️
**Given** "فستان كتان مكسّر بحزام" 799 ج.م with every size sold out **When** the shopper picks M, enters 010 1234 5687 and taps "قولّي لما يرجع" **Then** the consent line "موافق إن المتجر يبعتلي رسالة واتساب واحدة لما المقاس يرجع" is visible, then the confirmation "تمام. هنبعتلك رسالة واحدة على واتساب لما مقاس M يرجع." appears with "إلغاء التنبيه".
- Principles: VII, X · Screens: [5] "Back in stock and quick reorder"; [5] "Product sold out"; [5] "English · privacy, not found, closed, sold out"; [2] "Product page · size first and add to cart"
- Gap: the old "Product sold out" frame still has the placeholder "01xxxxxxxxx", the label "رقم واتساب" and no consent line: replace it with the +20 Field and consent from the new frame, or delete it. Sizes show S–XL or S–L instead of S–XXL. "عايزه لما يرجع؟" is masculine → "تنبيه لما يرجع؟". No invalid-number error. The EN sold-out frame has no phone field and no consent. The merchant files never show back-in-stock requests.

### SC-007 · Fashion: size first · P1 · ⚠️
**Given** فستان كتان ميدي at 749 ج.م with no size preselected **When** the shopper taps the sticky "اختيار المقاس الأول", the size sheet opens and they pick M **Then** the bar becomes "أضف للسلة | اطلب الآن · 749 ج.م"; a sold-out size is disabled and offers "قولّي لما يرجع".
- Principles: VII, IX · Screens: [2] "Product page · size first and add to cart"; [2] "Product page · fashion · Arabic"; [1] "StickyOrderBar preview"; [1] "Voice preview"
- Gap: the sheet and chips show XS–XL with "XL خلص", but the product page, filters and copy say S–XXL with "XXL خلص". Use S–XXL and "XXL خلص" everywhere, including the checkout errors, inline form and slow-network frames. The button says "اختار المقاس الأول", a masculine form on a محايد store → "اختيار المقاس الأول" (Voice card). The size guide table stops at XL: add an XXL row.

### SC-008 · Electronics product page, cash on delivery · P1 · ✅
**Given** موبايل نوفا 12 برو 256 جيجا at 18,999 ج.م (was 21,499), "فاضل 4 قطع" **When** the shopper picks 256 جيجا and a colour, checks the specs and compare table, and taps "اطلب الآن · الدفع عند الاستلام" **Then** checkout opens with 18,999 ج.م, and the trust lines show "ضمان الوكيل سنتين" and "افتح العلبة واتأكد قبل ما تدفع".
- Principles: V, VII · Screens: [2] "Product page · electronics · Arabic"; [2] "Product page · electronics · desktop"; [2] "Checkout · desktop"
- Gap: none on this page. The cross-file warranty and price mismatches are logged under SC-002 and SC-010.

### SC-009 · Food product page: pack, bundle, reorder · P2 · ✅
**Given** عسل سدر on a phone that ordered before ("طلبته قبل كده · عسل سدر 500 جم · 22 نوفمبر") **When** the shopper picks 500 جم (420 ج.م, 84 ج.م / 100 جم) or the bundle (890 instead of 1,035), or taps "اطلبه تاني" **Then** checkout opens with the chosen pack; ingredients, storage and shelf life are visible.
- Principles: VII · Screens: [2] "Product page · food and beauty · Arabic"; [5] "Back in stock and quick reorder"
- Gap: none. The unit-price line is 12 px (see SC-050).

### SC-010 · Inline order form on the product page (merchant option) · P1 · ⚠️
**Given** the merchant turned on the inline order form **When** the shopper picks M and fills منى أحمد / 010 1234 5687 / القاهرة / مدينة نصر / the address **Then** the summary shows "المنتج 749 · الشحن للقاهرة 50 · الإجمالي 799" and the button "اطلب الآن · 799 ج.م"; a submit with gaps shows "كمّل الخانات اللي باللون الأحمر عشان نبعت طلبك." and focuses the first error.
- Principles: VII, X · Screens: [2] "Product page · inline order form (merchant option)"; [4] "Store design · sections"
- Gap: the merchant toggle is not drawn in [4] Store design: add a switch "فورم الطلب في صفحة المنتج" with a preview. The electronics variant says "ضمان الوكيل سنة" → "سنتين". The sizes are XS–XL. The error frame has no "size not chosen" error. Say whether the inline form is COD-only (no card row, no coupon) or add both.

### SC-011 · "Order now" vs "Add to cart" · P1 · ✅
**Given** the cart holds "بلوزة قطن سادة" L 349 (badge 1) **When** the shopper picks M on the dress and taps "أضف للسلة" **Then** the toast "اتضاف للسلة · اعرض السلة" shows and the badge reads 2. **When** they tap "اطلب الآن · 749 ج.م" instead **Then** checkout lists only the dress (749 + shipping) and the cart still holds the blouse.
- Principles: VII · Screens: [2] "Product page · size first and add to cart"; [2] "Checkout · Arabic"; [1] "Toast preview"
- Gap: none.

### SC-012 · Cart with a sold-out line and the free-shipping bar · P2 · ⚠️
**Given** a cart with the dress M 749, the blouse L 349 and "فستان كتان مكسّر بحزام" M, sold out an hour ago **When** the shopper opens Cart **Then** the line "مقاس M خلص من ساعة | مش محسوب في الإجمالي" shows with "شيله من السلة", "المنتجات (2) 1,098 ج.م", shipping "بيتحسب على حسب المحافظة", and the free-shipping progress line "فاضلك … والشحن يبقى مجاني".
- Principles: X, IX · Screens: [5] "Cart"; [5] "English · cart, tracking, card payment"; [6] "Shipping settings"
- Gap: the progress bar's maximum is 1,500 (aria-valuemax), but the threshold is 3,000: fix it here and in [6] "Shipping settings" ("من 1,500"). The Arabic button "إتمام الطلب" has no amount, while EN says "Check out · EGP 1,098" and the undo frame says "إتمام الطلب · 349 ج.م": pick one pattern. The blouse is "أوف وايت" here and "أبيض" in other frames.

### SC-013 · Coupons: applied in the cart, carried to checkout, error states · P2 · ⚠️
**Given** a cart of 749 and an active code EID10 (10 %) **When** the shopper applies EID10 in Cart and goes on to checkout **Then** checkout shows the chip "EID10" with remove ("شيل الكود EID10"), the line "خصم (EID10) −75 ج.م", the total 724 and "اطلب الآن · 724 ج.م". EID01 shows "الكود ده مش صحيح…", RAMADAN shows "الكود ده انتهى يوم 10 ديسمبر.", and BIG100 shows "الكود ده لطلب من 1,000 ج.م. فاضلك 251 ج.م.".
- Principles: X, IX · Screens: [2] "Checkout · coupon states"; [5] "Cart"; [6] "Discounts"
- Gap: Cart has only the empty code input. Draw the 4 coupon states in Cart (applied + remove, invalid, expired, minimum not met) and the chip carried into checkout. The codes EID10, RAMADAN and BIG100 don't exist in the merchant's [6] "Discounts" (SAIF15, LAMSA100, BLACKFRI): use the same codes on both sides, for example LAMSA100 for the "من 1,000 ج.م" minimum case.

### SC-014 · Remove with undo, then the empty cart · P2 · ✅
**Given** a cart with the dress 749 and the blouse 349 **When** the shopper taps "شيل" on the dress **Then** the toast "شلنا الفستان من السلة · رجّعه" stays for 6 s (read by screen readers) and the button reads "إتمام الطلب · 349 ج.م"; "رجّعه" restores the dress. Removing the last item shows "سلتك فاضية", "تسوّق الفساتين" and the best sellers.
- Principles: X · Screens: [5] "Loading, slow network, errors, undo"; [5] "Cart · empty"; [1] "Toast preview"
- Gap: none. The EN undo toast is not drawn (low).

### SC-015 · Checkout: governorate first, then an unserved governorate · P1 · ✅
**Given** checkout for the dress (749) with no governorate chosen **Then** the button reads "اطلب الآن" with no amount, the summary shows "الشحن | بعد اختيار المحافظة" and "الإجمالي | 749 ج.م + الشحن", and the area field says "اختار المحافظة الأول". **When** the shopper picks مطروح **Then** "للأسف مش بنشحن للمحافظة دي دلوقتي. | كلّم المتجر لو محتاج حل تاني." appears, shipping reads "مش متاح" and the total "—". **When** they pick القاهرة **Then** "الشحن للقاهرة 50 ج.م" and "اطلب الآن · 799 ج.م".
- Principles: VII, X (full total before ordering) · Screens: [2] "Checkout · governorate and city"; [2] "Checkout · Arabic"
- Gap: none. Optional: annotate that the button is disabled while an unserved governorate is selected.

### SC-016 · City search, type-it fallback and second phone (phone layout) · P1 · ✅
**Given** القاهرة is chosen **When** the shopper types "مدينة ن" **Then** the list shows "مدينة نصر · أول / تاني / الحي العاشر" plus "مش لاقيها؟ اكتبها". Typing "عزبة النخل الغربية" shows "هنستخدم اللي كتبته. المندوب هيكلمك لو احتاج يتأكد." The optional second phone ("لو الأول مقفول") sits right under the phone.
- Principles: VII · Screens: [2] "Checkout · governorate and city"; [2] "Checkout · Arabic"
- Gap: none. The shopper-name mismatch (منى / منة / Menna / Mona) is logged under SC-045.

### SC-017 · Desktop checkout · P2 · ⚠️
**Given** فولت on desktop, Nova 12 Pro 18,999, الجيزة **When** the shopper fills the form **Then** the city is the same searchable list filtered by governorate, the second phone sits directly under the phone, the total is 19,049 with "اطلب الآن · 19,049 ج.م", and a card row appears only if the merchant has a gateway.
- Principles: VII, IX · Screens: [2] "Checkout · desktop"; [2] "Order placed · desktop"
- Gap: the city is a plain input ("[value:الشيخ زايد]") with no search list and no "مش لاقيها؟ اكتبها". "رقم تاني" comes after the address: move it under "رقم الموبايل" (Prompt 6 #1 is still open).

### SC-018 · Phone validation, including Arabic-Indic digits · P1 · ⚠️
**Given** checkout **When** the shopper types "٠١٠١٢٣٤٥٦٨٧", "010 123" or "0191234567" **Then** the Arabic digits are converted and shown as "010 1234 5687" after "+20"; a short number shows one error sentence; a wrong prefix shows "الرقم لازم يكون 11 رقم ويبدأ بـ 010 أو 011 أو 012 أو 015.".
- Principles: VII, IX, X · Screens: [1] "Field preview"; [2] "Product page · inline order form (merchant option)"; [2] "Checkout · errors · English"; [2] "Checkout · Arabic"
- Gap: the Arabic-digit conversion exists only in the prototype script (`replace(/[٠-٩]/…)`). Draw a Field state with Arabic digits typed and converted. Two different short-number errors exist ("الرقم ناقص. اكتب 11 رقم يبدأ بـ 01" and the design-system string): keep one. The Field preview sample "0101234567" has 10 unformatted digits with no error: fix it. Pasting "+20 10…" or "0020…" is not drawn.

### SC-019 · Duplicate pending order · P1 · ⚠️
**Given** 010 1234 5687 already has #10482 with the same items waiting for WhatsApp **When** the shopper taps "اطلب الآن" **Then** "عندك طلب زي ده … (#10482)" shows with the primary "افتح واتساب وأكّده" and the secondary "لأ، ده طلب جديد", in Arabic and English.
- Principles: IV, IX · Screens: [2] "Checkout · duplicate, sending, offline"; [2] "Checkout · errors · English"; [3] "Possible duplicate and edit order"
- Gap: the merchant side flags "#10488 … ممكن يكون مكرر من #10481", the storefront uses #10482, and #10482 isn't in the sample sheet: use one pair in both files. Annotate what "لأ، ده طلب جديد" produces on the merchant side (the "ممكن يكون مكرر" badge).

### SC-020 · Size sold out at submit · P1 · ⚠️
**Given** the dress in size M is in checkout **When** M sells out at submit **Then** the focused banner "مقاس M خلص دلوقتي. اختار مقاس تاني أو شيله من الطلب." shows with size chips, "اختار مقاس تاني" / "شيله من الطلب" and "بياناتك زي ما هي"; the typed data is kept, in Arabic and English.
- Principles: X · Screens: [2] "Checkout · errors when sending"; [2] "Checkout · errors · English"
- Gap: the chips show XS–XL (EN: XS–L): use S–XXL with "XXL خلص". Draw the case where this was the only item: "شيله" leads to an empty order with a way back to the product.

### SC-021 · Price changed and quantity reduced at submit · P1 · ✅
**Given** the dress at 749 **When** its price becomes 799 before submit **Then** the banner "سعر الفستان اتغيّر من 749 لـ 799 ج.م…" shows the old price struck through, "الإجمالي الجديد 849" and "اطلب الآن · 849 ج.م". **Given** طرحة شيفون ×3 with 2 left **Then** "فاضل 2 بس… غيّرنا الكمية من 3 لـ 2" shows 370 + 50 = 420 and "اطلب الآن · 420 ج.م"; the typed data is kept.
- Principles: X (full total before ordering) · Screens: [2] "Checkout · errors when sending"
- Gap: none in Arabic. The English versions are missing (see SC-045).

### SC-022 · Double tap and offline while sending · P1 · ⚠️
**Given** a complete form at 799 **When** the shopper double-taps "اطلب الآن" **Then** the button locks with "بنبعت طلبك…" and "متقفلش الصفحة. ضغطة واحدة كفاية.", and only one order is created. **When** the network drops **Then** "النت فصل. هنبعت الطلب أول ما النت يرجع." and "مستنيين النت…" show with the data kept; on reconnect a "back online, order sent" banner appears and Order placed opens.
- Principles: X · Screens: [2] "Checkout · duplicate, sending, offline"; [1] "NetworkBanner preview"; [2] "Order placed · Arabic"
- Gap: the reconnect banner exists only in English ("Back online. Your order was sent."). Add the Arabic string, for example "النت رجع، وطلبك اتبعت.", and draw the step from offline to Order placed.

### SC-023 · Order placed, then fix the number · P1 · ⚠️
**Given** #10489 placed (799, القاهرة، مدينة نصر) **Then** Order placed shows "هنبعت على 010 1234 5687 · عدّله", a message preview labelled "كده هتبان الرسالة", "ابعتها تاني بعد 0:45", the next steps and "تابع طلبك". **When** the shopper taps "عدّله" and enters 011 2345 6789 **Then** the sheet says "هنعدّل نفس الطلب #10489 ونبعت رسالة التأكيد على الرقم الجديد." with "احفظ وابعت تاني | فاضل مرتين".
- Principles: IV, IX · Screens: [2] "Order placed · Arabic"; [2] "Order placed · fix number, resend limit, paused, no WhatsApp"; [2] "Order placed · English"
- Gap: 011 2345 6789 is also the desktop shopper's number in [2] "Checkout · desktop" and سارة عبد الرحمن's number in [3] "Order detail · confirmed, choose carrier" (the sheet says 010 4455 6677). Give each person their own number.

### SC-024 · Resend limit reached · P2 · ⚠️
**Given** all 3 sends to 011 2345 6789 are used and the order isn't confirmed **When** the shopper looks at Order placed **Then** they see "بعتنا الرسالة 3 مرات…", resend is disabled, and the next step is honest.
- Principles: III, IV, X · Screens: [2] "Order placed · fix number, resend limit, paused, no WhatsApp"
- Gap: "المتجر هيكلمك على الرقم ده يأكد الطلب" promises a call the merchant can't make: the number stays hidden until confirmation or a paid reveal, and reveal is allowed only 6 h after delivery. Use instead "لو الرسالة وصلتك، اضغط «تأكيد الطلب» في واتساب. لو ما اتأكدش خلال 3 أيام بيتلغي لوحده." and keep "المتجر ممكن يكلمك" for the undelivered case (D16). Show "ابعتها تاني" visibly disabled. Say whether editing the number resets the counter.

### SC-025 · Confirmations paused (wallet below −50) · P1 · ⚠️
**Given** لمسة is at "التأكيد متوقف" **When** the shopper places #10531 **Then** Order placed says "استلمنا طلبك · رسالة التأكيد هتوصلك على واتساب قريب على 010 1234 5687", with no "بعتنالك", no resend timer and no mention of the balance; tracking says the same thing; after the top-up the confirmation message arrives and the shopper confirms as usual.
- Principles: II, IV, VI · Screens: [2] "Order placed · fix number, resend limit, paused, no WhatsApp"; [5] "WhatsApp · every message · Arabic"; [3] "Orders · confirmation paused"
- Gap: the frame uses #10489, but paused orders are #10531–#10533. Tracking has no paused variant: [5] "Tracking · waiting, confirmed, out for delivery, delivered" shows "افتح واتساب" and "ابعت الرسالة تاني", which is wrong when nothing was sent yet. Add a tracking frame "رسالة التأكيد هتوصلك على واتساب قريب" with no buttons. Say that the 3-day auto-cancel counts from delivery after the top-up.

### SC-026 · Number not on WhatsApp (D16) · P1 · ⚠️
**Given** the message to 010 1234 5687 can't be delivered **When** the shopper looks at Order placed or tracking **Then** they see "الرقم ده مش عليه واتساب. صلّح الرقم، أو المتجر ممكن يكلمك على الرقم ده" with "عدّل الرقم"; the merchant sees "ما وصلتش" and can reveal right away.
- Principles: III, IV, X · Screens: [2] "Order placed · fix number, resend limit, paused, no WhatsApp"; [3] "Order detail · waiting for WhatsApp"; [1] "ConfirmationTimeline preview"
- Gap: the copy "المتجر هيكلمك يأكد الطلب" is a promise: use the D16 sentence. Tracking has no such state: add a "الرسالة ما وصلتش" frame with "عدّل الرقم". The merchant files have no "ما وصلتش" badge and no reveal-now dialog ("الرسالة ما وصلتش، فمستناش 6 ساعات"). ConfirmationTimeline has no "ما وصلتش" step. No English frame.

### SC-027 · Confirm on WhatsApp · P1 · ⚠️
**Given** #10486 (فستان كتان ميدي ×1, 799 ج.م), whose message "طلبك من لمسة رقم 10486…" from the platform number was delivered at 11:46 ص **When** the shopper taps "تأكيد الطلب" at 11:58 ص **Then** the reply "لمسة: تم تأكيد طلبك رقم 10486. هنبعتلك رابط التتبع أول ما يتشحن." arrives, and the merchant sees سارة عبد الرحمن · المعادي · 010 4455 6677.
- Principles: I, III, IV · Screens: [5] "WhatsApp · confirm order"; [1] "WhatsAppTemplates preview"; [3] "Order detail · confirmed, choose carrier"
- Gap: the storefront side is executable. The merchant detail shows 011 2345 6789 instead of the sample number 010 4455 6677.

### SC-028 · Cancel on WhatsApp, then restore within 30 min · P1 · ⚠️
**Given** #10445 (1,148 ج.م), message at 9:05 ص **When** the shopper taps "إلغاء الطلب" at 9:20 ص, then "رجّع الطلب" at 9:35 ص **Then** a reply confirms the restore, the order goes back to its previous state, and tracking reflects it.
- Principles: IV, IX · Screens: [5] "WhatsApp · cancel order"; [5] "WhatsApp · every message · Arabic"; [5] "WhatsApp · every message · English"; [5] "Tracking · cancelled, returned, card, not found"
- Gap: the restore outcome isn't drawn: no reply (for example "لمسة: رجّعنا طلبك رقم 10445. نأكده ونشحنه؟") and no template for it. Decide whether a restore means confirmed or waiting again, and update the "9 × AR/EN = 18" template count. The Arabic frames show both "رجّع الطلب" and "Restore order": Arabic gets only "رجّع الطلب", English only "Restore order". ConfirmationTimeline has no "اترجّع" step.

### SC-029 · Button tapped after the restore window · P2 · ⚠️
**Given** #10445 was cancelled at 9:20 ص **When** the shopper taps "تأكيد الطلب" at 10:02 ص, after the 30 minutes **Then** the reply "لمسة: الطلب ده اتلغى قبل كده، تقدر تطلب تاني من lamsa.com" carries a time after the tap.
- Principles: IV, IX · Screens: [5] "WhatsApp · cancel order"; [5] "WhatsApp · every message · Arabic"; [5] "WhatsApp · every message · English"
- Gap: correct in "WhatsApp · cancel order". In both "every message" frames the tap is at 18:02 and the reply at 10:21: the reply comes before the tap, on a 24-hour clock, without ص/م. Every bubble there says "10:21": give each message a realistic ص/م time.

### SC-030 · No reply: reminder at 2 h, auto-cancel at 3 days · P2 · ⚠️
**Given** a message delivered with no reply **When** 2 h pass **Then** exactly one reminder arrives, "لمسة: طلبك رقم … لسه مستني ردك. نأكد الطلب ونشحنه؟", with both buttons. **When** 3 days pass with no reply and no reveal **Then** "اتلغى طلبك رقم … لأن مفيش رد وصلنا خلال 3 أيام" arrives and tracking says the order cancelled itself.
- Principles: IV · Screens: [5] "WhatsApp · reminder, auto-cancel, returned, English"; [5] "WhatsApp · every message · Arabic"; [5] "Tracking · cancelled, returned, card, not found"; [2] "Order placed · Arabic"
- Gap: the tracking "cancelled" frame draws only "انت لغيته من واتساب…"; the "store cancelled" and "auto-cancelled" texts are only an annotation. Draw both, for example "اتلغى لوحده يوم 15 ديسمبر لأن مفيش رد خلال 3 أيام" (an order delivered 12 Dec, so no date after today). The auto-cancel example uses #10474, which the merchant files still show as "من غير رد": use another number. The reminder frame has no timestamps: show the delivery time and the reminder 2 h later, in ص/م.

### SC-031 · Shipped: token link opens tracking · P1 · ⚠️
**Given** #10461 is confirmed and shipped with بوسطة **When** the shopper taps "lamsa-eg.[platform].com/t/Hm42p…" **Then** tracking opens without asking for the order number or phone, and shows "خارج للتوصيل", the carrier, the shipment number, "جهّز 2,447 ج.م كاش" and the open-box line.
- Principles: VII, IX, D14 · Screens: [5] "WhatsApp · shipped and delivered"; [5] "Track · out for delivery"; [5] "Tracking · waiting, confirmed, out for delivery, delivered"
- Gap: #10461 shows "عباية كتان مفتوحة · زيتي · L · 3 قطع" for "هبة إبراهيم · القاهرة، المعادي"; the sample says "عباية كريب سادة ×3 · مدينة نصر" (2,397 + 50 = 2,447 is right). The shipment number has two formats ("48213307" and "4821 9930 17"). There are two out-for-delivery designs (the old "Track · out for delivery" and frame 3 of the new screen): keep one.

### SC-032 · Delivered, then a review · P2 · ⚠️
**Given** #10461 was delivered (اتسلّم 4:12 م) **When** the shopper taps "lamsa.com/r/Hm42p…", gives 5 stars, writes a text, adds a photo and taps "ابعت التقييم" **Then** "شكرًا على رأيك · تقييمك هيظهر … بعد ما المتجر يراجعه" shows; only the first name and city are published; no account is needed.
- Principles: VII, IX · Screens: [5] "WhatsApp · shipped and delivered"; [5] "Review page"; [5] "Tracking · waiting, confirmed, out for delivery, delivered"
- Gap: the review link uses "lamsa.com/r/…" and the tracking link "lamsa-eg.[platform].com/t/…": use the store's one primary domain for both. The review page says "طلب #10489 · اتسلّم 16 ديسمبر" while the delivered message is for #10461: align them. No "link already used / already reviewed" state, although the annotation says the link works once per product. No English review page. The merchant files have no screen to moderate reviews.

### SC-033 · Parcel refused at the door, returned (D17) · P1 · ⚠️
**Given** the merchant's Returns setting is "لو العميل رفض الشحنة: مش بيدفع حاجة" (the default) **When** the shopper refuses #10449 at the door **Then** the shipping page, terms, FAQ, the tracking "رجع للمتجر" state and the WhatsApp "returned" message all say the same sentence.
- Principles: X (no dark patterns), IX · Screens: [5] "Shipping and returns"; [5] "Store pages · about, privacy, terms"; [5] "Tracking · cancelled, returned, card, not found"; [5] "WhatsApp · every message · Arabic"; [6] "Store settings"
- Gap: the shipping page says "ترفضها ومش هتدفع غير الشحن"; terms, tracking and WhatsApp say "مش بيتحصّل منك أي مبلغ". Use one sentence bound to the setting. The merchant Returns setting with its two options is not drawn in file 6. The tracking "returned" timeline has "رجع للمتجر 17 ديسمبر", after today (16 Dec).

### SC-034 · Tracking every state from the token link · P1 · ⚠️
**Given** orders in each state **When** the shopper opens the token link **Then** the waiting (open WhatsApp, resend, auto-cancel note), confirmed/preparing, out for delivery, delivered ("قيّم"), cancelled (and by whom), returned and paid-by-card frames each show the right total and dates.
- Principles: IV, V, IX · Screens: [5] "Tracking · waiting, confirmed, out for delivery, delivered"; [5] "Tracking · cancelled, returned, card, not found"; [1] "ConfirmationTimeline preview"
- Gap: every state uses #10489. The merchant files show #10489 as placed "النهارده 12:19 م", but tracking shows "14 ديسمبر · 10:12 ص". Use one sample order per state: waiting #10489 (today, 12:19 م), confirmed #10486 (11:58 ص), out for delivery #10461, card #10484. The card frame ends with "تدفع عند الاستلام | 799": use "اتدفع بالكارت". The paused and "ما وصلتش" states are missing. The returned state is dated 17 Dec, in the future.

### SC-035 · Lookup by order number and phone, order not found · P1 · ⚠️
**Given** the shopper has no link **When** they enter 10461 and 010 1234 5687 and tap "اعرض الطلب" **Then** the order opens. With 10498 they see "ملقيناش طلب بالرقم ده والموبايل ده. اتأكد من الاتنين وجرّب تاني.", with both fields kept.
- Principles: III, VII, D14 · Screens: [5] "Track · find your order"; [5] "Tracking · cancelled, returned, card, not found"
- Gap: "Track · find your order" still has the placeholder "01xxxxxxxxx" and no +20: use the Field from the not-found frame. Two button labels exist ("اعرض الطلب" and "دوّر على الطلب"): keep one. Add a "too many tries, try again in 10 minutes" state, because lookup by number + phone can be brute-forced. No English lookup frames.

### SC-036 · Paid by card, so no WhatsApp step · P1 · ⚠️
**Given** لمسة connected its own Paymob, and the shopper picks "كارت" and sees "ادفع 799 ج.م بالكارت | الدفع بيروح للمتجر مباشرة" **When** they are redirected ("بنوديك لصفحة الدفع… بيانات الكارت بتتكتب هناك") and pay **Then** they see "اتدفع، وطلبك اتأكد · مش محتاج تأكيد على واتساب", no confirmation message is sent, and the merchant sees "مدفوع بالكارت".
- Principles: I, V · Screens: [2] "Checkout · card, no gateway, several items"; [5] "Card payment · sending to payment page"; [5] "Card payment · paid"; [5] "English · cart, tracking, card payment"; [3] "Order detail: cancelled, card-paid, paused"
- Gap: the storefront card orders are #10490 and #10489 (فستان كتان ميدي, 799), while the merchant card sample is #10484 (فستان صيفي مشجر · ريم حسن · الدقي · 949 + 50 = 999). Use #10484 everywhere. The card tracking frame still says "تدفع عند الاستلام".

### SC-037 · Card declined, then retry or switch to cash · P1 · ✅
**Given** a card order of 799 **When** the bank declines **Then** "الدفع ما تمش · البنك رفض العملية… طلبك لسه محفوظ" shows with "جرّب تاني بالكارت" and "خليها دفع عند الاستلام"; choosing cash starts the normal WhatsApp confirmation.
- Principles: V, X · Screens: [5] "Card payment · failed"; [5] "Card payment · checking, came back without paying"
- Gap: none, apart from the order number (see SC-036).

### SC-038 · Card pending, or back without paying · P1 · ⚠️
**Given** a redirect to Paymob **When** the shopper comes back before the gateway answers **Then** "بنتأكد من الدفع… متقفلش الصفحة" shows with "لو اتخصم منك… خلال 10 دقايق، كلّم المتجر". If they came back without paying, they see "رجعت من صفحة الدفع من غير ما تدفع · طلبك محفوظ، ومفيش فلوس اتخصمت" with "كمّل الدفع · 799 ج.م" and "خليها دفع عند الاستلام".
- Principles: V, X · Screens: [5] "Card payment · checking, came back without paying"; [5] "English · cart, tracking, card payment"
- Gap: the checking frame ends with "تدفع عند الاستلام | 799 ج.م": use "هتدفع بالكارت | 799 ج.م". It uses #10489, the cash sample: use #10484. There is no rule for how long an unpaid card order lives: add one, with its copy (for example "الطلب محفوظ لمدة 60 دقيقة") and a merchant status "مستني الدفع", which no merchant file has.

### SC-039 · No gateway, or only the merchant gateway's methods · P2 · ✅
**Given** لمسة has no gateway **Then** the payment section shows only "الدفع عند الاستلام", the button is "اطلب الآن · 799 ج.م", and nothing explains the missing card. **Given** a gateway with فيزا / ماستركارد / ميزة **Then** only those appear and the summary reads "الإجمالي" (not "عند الاستلام").
- Principles: V · Screens: [2] "Checkout · card, no gateway, several items"; [6] "Payment methods"
- Gap: none.

### SC-040 · Installments only when the merchant's gateway offers them · P3 · ⚠️
**Given** فولت's own gateway offers installments **Then** the electronics page shows the block "قسّطه من 1,584 ج.م في الشهر على 12 شهر…". **Given** it doesn't **Then** no block appears anywhere.
- Principles: V · Screens: [2] "Product page · electronics · Arabic"; [2] "Product page · electronics · desktop"; [6] "Payment methods"
- Gap: the provider is still a placeholder, "[شركة التقسيط]". [6] "Payment methods" doesn't show whether the merchant's gateway offers installments. Nothing shows where the shopper picks installments: annotate "التقسيط بيتختار في صفحة الدفع بتاعة البوابة" on the card checkout.

### SC-041 · Store closed by the merchant · P1 · ⚠️
**Given** the merchant tapped "اقفل المتجر مؤقتًا" **When** a shopper opens an ad link to a product **Then** they see "المتجر مقفول مؤقتًا · لمسة مش بتستقبل طلبات جديدة… لو طلبت قبل كده، طلبك شغّال" with "تتبّع الطلب" and "اسأل المتجر على واتساب"; there is no order button; messages for existing orders keep going.
- Principles: VI · Screens: [5] "Store closed"; [5] "English · privacy, not found, closed, sold out"; [6] "Store settings"
- Gap: the merchant setting tells the merchant customers will see «المتجر مقفول دلوقتي», but the storefront says «المتجر مقفول مؤقتًا»: use one string. Draw what happens to a shopper already in checkout when the store closes (the submit error "المتجر وقّف الطلبات دلوقتي").

### SC-042 · Unknown store address and missing page · P2 · ✅
**Given** an unknown subdomain such as xyz.[platform].com **Then** the platform page "المتجر ده مش موجود" shows with no store name or colours, in Arabic and English. **Given** a deleted product URL on لمسة **Then** "الصفحة دي مش موجودة" shows with search, "ارجع للرئيسية" and the categories, in Arabic and English.
- Principles: VI, VII, X · Screens: [5] "Store not found · platform level"; [5] "Page not found"; [5] "English · privacy, not found, closed, sold out"
- Gap: none.

### SC-043 · Store under review: the storefront stays open · P1 · ⚠️
**Given** an admin put لمسة "قيد المراجعة" with a reason **When** a shopper browses and places a cash order of 799 **Then** the storefront is open and the order is accepted; Order placed shows the paused-style copy (no "بعتنالك", no resend timer, no reason given); card orders are accepted and confirmed at payment; the confirmation goes out once the admin lifts the status.
- Principles: VI, VIII · Screens: [2] "Order placed · fix number, resend limit, paused, no WhatsApp"; [1] "StatusBadge preview"; [7] "Abuse cases"
- Gap: [1] Global states still says "المتجر مقفول (closed by the merchant or platform)" and "«قيد المراجعة» is only an abuse-case label in admin, never a merchant status", which contradicts Principle VI. Add the "قيد المراجعة" and "لسه بيجهّز" badges to StatusBadge. Annotate the paused Order placed variant as also used under review, and drop "قريب" (a review can take days): "رسالة التأكيد هتوصلك على واتساب. مش محتاج تعمل حاجة دلوقتي." The merchant banner (reason, "رسايل التأكيد واقفة، المتجر مفتوح والطلبات بتوصلك", "كلّم الدعم") is missing from files 3 and 6.

### SC-044 · Store still being set up (لسه بيجهّز) · P2 · ❌
**Given** a merchant hasn't finished onboarding **When** a shopper opens lamsa-eg.[platform].com **Then** a platform-level page says "المتجر ده لسه بيتجهّز", with no products and no way to order, in Arabic and English.
- Principles: VI · Screens: none. The closest is [5] "Store not found · platform level".
- Gap: draw the page in Arabic and English with the platform name only (as in "Store not found"), the line "المتجر ده لسه بيتجهّز. ارجع بعد شوية.", and no ordering. Add "لسه بيجهّز" to [1] "StatusBadge preview" and to [4] "Store is live" (before it is published).

### SC-045 · English LTR funnel; the language switch keeps the page · P1 · ⚠️
**Given** a shopper on the Arabic product page **When** they tap EN and order **Then** the same product page opens in English LTR, followed by checkout, its errors, Order placed, WhatsApp in English and tracking in English; "عربي" brings them back to the same page.
- Principles: IV, VII · Screens: [2] "Product page · fashion · English"; [2] "Checkout · English"; [2] "Checkout · errors · English"; [2] "Order placed · English"; [5] "WhatsApp · every message · English"; [5] "English · cart, tracking, card payment"; [5] "English · privacy, not found, closed, sold out"; [5] "Home · English"
- Gap: there are no English frames for the listing, filter sheet, search, the electronics and food product pages, the inline form, checkout price changed / quantity reduced / coupon / card / governorate states, the Order placed variants (fix number, paused, no WhatsApp), tracking beyond "waiting" (confirmed, out for delivery, delivered, cancelled, returned, card, not found, lookup), the review page, about, terms, shipping and returns, and contact / FAQ. The EN link goes to HomeEn on "Category listing", "Listing · filter sheet", "Contact and FAQ", "Trust lines bound to settings" and "Loading, slow network, errors, undo"; on the English privacy page, "عربي" goes to Main (Home). The shopper is called منى / منة / Menna / Mona: pick one.

### SC-046 · Saudi checkout · P2 · ⚠️
**Given** a Saudi store (SAR, Gulf voice) **When** the shopper types "055 123 4567" and fills Region → City → District and the optional short national address RRRD2929 **Then** the number is normalized to "+966 55 123 4567"; shipping goes by city ("الشحن إلى الرياض 25 ر.س"), the total is 214 ر.س and the button reads "اطلب الآن · 214 ر.س" in Gulf copy.
- Principles: VII · Screens: [2] "Checkout · Saudi Arabia"; [1] "Voice preview"; [1] "Price preview"
- Gap: the frame shows only "55 123 4567" after +966: draw the leading-0 input and its normalization (Prompt 6 #10). There is no Saudi Order placed, no Saudi WhatsApp frame (Gulf strings exist only in the Voice card), no city that isn't served, and no English Saudi checkout.

### SC-047 · Privacy policy, terms and consent · P1 · ⚠️
**Given** checkout **Then** the consent line "بالضغط على اطلب الآن انت موافق على سياسة الاسترجاع وسياسة الخصوصية" links to both pages, each with "آخر تحديث". **When** the shopper reads privacy **Then** it says exactly when the store sees their data (after confirmation, after a paid reveal 6 h with no reply, or right away when the message can't be delivered) and how to ask for deletion.
- Principles: III, X · Screens: [2] "Checkout · Arabic"; [5] "Store pages · about, privacy, terms"; [5] "English · privacy, not found, closed, sold out"
- Gap: privacy says "المتجر بيشوف اسمك ورقمك وعنوانك بعد ما تأكد الطلب بس", which hides the paid reveal and D16. Use "…بعد ما تأكد الطلب، أو لو ما ردّتش خلال 6 ساعات من وصول الرسالة، أو لو الرسالة ما وصلتش، والمتجر طلب يشوفها" (AR and EN). The consent line is 12 px: make it 13 px or more. The store has two contact numbers (About: "010 5550 1122", Contact: "010 0555 0182"): use one. The terms' refusal clause conflicts with the shipping page (SC-033).

### SC-048 · Trust lines bound to the merchant's settings · P1 · ⚠️
**Given** the zone table (Cairo 50 / 2–3 days … الصعيد 75 / 4–6, no الوادي الجديد ومطروح) and returns turned on **Then** every trust line (header, product page, TrustStrip, FAQ, policy) shows numbers from that table, and the returns line disappears when returns are off.
- Principles: X, IX · Screens: [5] "Trust lines bound to settings"; [1] "TrustStrip preview"; [2] "Product page · fashion · Arabic"; [5] "Shipping and returns"; [4] "Store design · sections"
- Gap: the binding is drawn, but most frames still say "شحن لكل المحافظات" / "لكل المحافظات" / "شحن لكل مصر" / "الدفع عند الاستلام في كل المحافظات": change them to "شحن لـ 25 محافظة · 2 لـ 6 أيام". TrustStrip says "يوصلك القاهرة يوم الخميس 18 ديسمبر", but 18 Dec 2026 is a Friday. Free shipping is "1,500" in the policy and FAQ: it should be 3,000. The Store design preview says "استبدال 14 يوم | من غير أسئلة", which contradicts the policy (tags on, not worn): use "استبدال واسترجاع 14 يوم".

### SC-049 · Slow network, skeletons, load error · P2 · ✅
**Given** a 3G connection **When** the shopper opens Home, a listing or a product **Then** skeletons the size of the real content appear (no spinner); the product page shows "النت بطيء. تقدر تختار المقاس وتطلب، الصور هتكمّل تحميل." with the order button reachable; a failed listing shows "معرفناش نحمّل المنتجات · اتأكد إن النت شغال وجرّب تاني." with "جرّب تاني".
- Principles: X · Screens: [5] "Loading, slow network, errors, undo"; [1] "Skeleton preview"; [1] "NetworkBanner preview"; [1] "ErrorState preview"
- Gap: none. Minor: the slow-network product page shows sizes S–L only (see SC-007).

### SC-050 · Accessibility across the shopper funnel · P1 · ⚠️
**Given** a screen-reader user on a 360 px Android **When** they go from product to tracking **Then** all text is 13 px or more (body 16), tap targets are 44×44 or more, a checkout error banner takes focus, the undo toast is announced, English frames have English aria-labels, and colour is never the only signal.
- Principles: X · Screens: [2] "Checkout · errors when sending"; [5] "Loading, slow network, errors, undo"; [2] "Product page · fashion · English"; [2] "Checkout · card, no gateway, several items"; [5] "WhatsApp · every message · Arabic"
- Gap: text below 13 px in the source: the consent line (12 px, AR/EN/SA), "كده هتبان الرسالة" / "This is how the message looks" (12 px), the food unit prices "96 ج.م / 100 جم" (12 px), the card brand labels فيزا / ماستركارد / ميزة (11 px) and the WhatsApp timestamps (11 px). Raise them to 13 px or more. Focus on the error banner and the announced undo toast are annotated (good), and the English product page has English aria-labels ("Product photos", "Photo 1"), so keep that pattern.

---

## Summary

| Verdict | Count | IDs |
|---|---|---|
| ✅ executable | 11 | 008, 009, 011, 014, 015, 016, 021, 037, 039, 042, 049 |
| ⚠️ partial | 38 | 001–007, 010, 012, 013, 017–020, 022–036, 038, 040, 041, 043, 045–048, 050 |
| ❌ blocked | 1 | 044 (no "لسه بيجهّز" storefront page) |

Priorities: P1 = 30, P2 = 19, P3 = 1. All 161 screen references were checked against the `######## SCREEN:` captions, and every one exists.

**Root causes behind most ⚠️ (one fix clears several scenarios):**
1. Prompt 6 storefront fixes are mostly not in this export: S–XXL sizes (007, 010, 020, 049), free shipping at 3,000 (001, 012, 048), "لكل المحافظات" trust lines (001, 048), desktop city and second phone (017), coupon states in the cart (013), card tracking line (034, 036, 038), Saudi 05X (046), review domain (032), AR/EN restore buttons (028), privacy reveal wording (047), consent line 13 px (047, 050).
2. D16 (undeliverable message) and D17 (refusal at the door) are not applied: 024, 026, 033, 034, 047.
3. Status model: [1] still contradicts Principle VI ("closed by the merchant or platform", "قيد المراجعة never a merchant status"); no "لسه بيجهّز" page: 043, 044.
4. Sample data drifts between files (#10489 / #10490 / #10484, #10461, 011 2345 6789, coupon codes, warranty, prices 999/1,099 and 14,499/15,999): 001–004, 019, 023, 025, 027, 031, 034, 036.
5. Missing states: filtered-empty (005), restore reply (028), auto-cancel tracking text (030), paused and undelivered tracking (025, 026), unpaid card order expiry (038), lookup rate limit (035), English frames (045).

---

### SC-051 · Merchant signs up with a WhatsApp code · P1
- **Given** a new merchant on the sign-up page. **When** she enters هالة منصور, 010 1234 5678 and a password, accepts the terms, taps «ابعت الكود» and types the 6-digit WhatsApp code. **Then** the account is created and onboarding step 1 opens.
- **Principles:** IX (phone format), X · **Screens:** F6 «Sign up» → F6 «WhatsApp code» → F4 «1 · Store name»; English: F6 «English» (frames 1 and 2)
- **Verdict:** ⚠️ · **Gap:** Add an «الإيميل» field to «Sign up» and to the English sign-up (alerts go by WhatsApp + email; email login already exists in «Sign in states»). In F6 «English», change the name "Karim Fathy" to "Hala Mansour".

### SC-052 · Login errors, locked account and forgot password · P1
- **Given** a registered merchant. **When** she enters a wrong password, then a wrong or expired code, then fails 5 times, then uses «نسيت كلمة السر». **Then** she sees «فاضلك 3 محاولات», «الكود غلط/انتهى (صالح 10 دقايق)» and «الحساب اتقفل 15 دقيقة … 12:45 م». After resetting by WhatsApp code she gets «احفظ وادخل» and other devices are signed out.
- **Principles:** X (error states) · **Screens:** F6 «Log in», F6 «Sign in states» (frames 1–6), F6 «New password»
- **Verdict:** ⚠️ · **Gap:** In «Sign in states» frame 6, the email login value is "karim@lamsa.com". Change it to "hala@lamsa.com" (the owner is هالة).

### SC-053 · Onboarding steps 1 to 8 (fashion) and publish · P1
- **Given** a merchant who just verified her phone. **When** she completes name → type «أزياء وموضة» → مصر/ج.م → brand + style → generated preview → link lamsa-eg → skips the top-up → first product, then taps «انشر المتجر». **Then** «لمسة شغال» shows the link lamsa-eg.[platform].com and the next steps.
- **Principles:** VI (لسه بيجهّز → شغال), VII, I · **Screens:** F4 «1 · Store name», «2 · Category», «3 · Country and currency», «4 · Brand description and logo», «5 · Generated store preview», «5 · Generated store preview · desktop», «6 · Store link», «7 · First top-up (optional)», «8 · First product», «Store is live»
- **Verdict:** ⚠️ · **Gap:**
  1. «5 · Generated store preview · desktop» shows the URL "lamsa.com". Use "lamsa-eg.[platform].com", because no custom domain exists yet.
  2. The preview trust line "شحن لكل المحافظات" contradicts the no-ship zones. Use "شحن لـ 25 محافظة · 2 لـ 6 أيام".
  3. Steps 1 and 7 say the fee applies "بس" (only) to confirmed or revealed orders. Add "أو يدفع بالكارت" (Principle I: three charge moments).

### SC-054 · Step 8 changes with the store type, and English onboarding · P2
- **Given** a merchant who picked «إلكترونيات», «أكل وتجميل» or «متجر عام» at step 2 (Arabic or English). **When** she reaches step 8. **Then** she sees the matching fields: specs + warranty / weight + ingredients / simple description with "ضيف اختيارات".
- **Principles:** VII (category modes, English LTR) · **Screens:** F4 «Step 8 by store type», F4 «English onboarding 1–4», F4 «English onboarding 5–8»
- **Verdict:** ⚠️ · **Gap:**
  1. English step 4 has only 3 styles. Add "Youthful" (Arabic has 4: هادي وناعم / جريء / كلاسيك / شبابي).
  2. Change "colours" to "colors".
  3. Draw English step 8 for electronics and food (only fashion is drawn).
  4. عسل سدر جبلي costs 420 in step 8 and in «Product by store type» but 450 in the «Store design · brand, live preview» product preview. Use one price.

### SC-055 · Save and resume while the store is still being set up («لسه بيجهّز») · P1
- **Given** a merchant who closed the app at step 5. **When** she signs in again. **Then** the home page shows «كمّل تجهيز متجرك · الخطوة 5 من 8» and the status «لسه بيجهّز» («متجرك لسه بيتجهّز · مش ظاهر للعملاء»), and resuming keeps every choice.
- **Principles:** VI (status table), IX (one StatusBadge) · **Screens:** F4 «Save and resume» (frames 1–2)
- **Verdict:** ⚠️ · **Gap:**
  1. Change the greeting "أهلًا كريم" to "أهلًا هالة".
  2. Replace "المتجر لسه مش منشور" with the StatusBadge «لسه بيجهّز» + "متجرك لسه بيتجهّز · مش ظاهر للعملاء". The badge is also missing from F1 «StatusBadge preview».

### SC-056 · Store design: regenerate, undo, unsaved changes, contrast warning · P2
- **Given** a merchant in Store design. **When** she taps «اعمل ألوان وخطوط جديدة من الوصف», confirms, then taps «تراجع», then sets the button colour #E8D9A8. **Then** a confirm dialog states what changes and what stays. The unsaved bar shows «تجاهل / احفظ». Undo restores the old palette. A contrast warning «1.6 من 4.5» offers the accessible colour #7A6431.
- **Principles:** VII (one smart theme), X (WCAG AA) · **Screens:** F4 «Design: regenerate, undo, unsaved, contrast, language» (frames 1–4), F4 «Store design · brand, live preview», F4 «Store design · phone»
- **Verdict:** ✅ · **Gap:** none.

### SC-057 · How the store addresses shoppers (customer voice) · P2
- **Given** a merchant who wants a feminine voice. **When** she picks «مؤنث» in Store design. **Then** every storefront page uses the feminine forms, and the WhatsApp templates stay gender-neutral (Principle IV: one canonical gender-neutral set).
- **Principles:** VII (one voice across the funnel), IV, IX · **Screens:** F4 «Design: store type and address fields» (frame 3), F6 «Settings and team»
- **Verdict:** ⚠️ · **Gap:**
  1. Store design says the voice applies "من الرئيسية لحد رسالة واتساب", while Settings says "رسايل واتساب بتفضل محايدة دايمًا". Change the Store design line to "…لحد صفحة الطلب. رسايل واتساب محايدة دايمًا".
  2. In «Settings and team», replace the duplicate radio group with a link «غيّرها من تصميم المتجر», and use the same example words in both places («اطلبي دلوقتي» vs «اطلبي الآن»).

### SC-058 · First top-up during onboarding (optional) · P2
- **Given** a merchant at step 7. **When** she picks 500 and pays, or taps «تخطّى، هشحن بعدين». **Then** the fee table 5 / 15 / 30 and its base are shown before paying, and the copy says confirmations keep going until −50. Paying opens the Paymob flow; skipping continues to step 8.
- **Principles:** II, I, X (fee shown before spending) · **Screens:** F4 «7 · First top-up (optional)» → F3 «Top up» / F3 «Wallet top-up through Paymob»
- **Verdict:** ✅ · **Gap:** none. "500 ج.م تكفي حوالي 33 طلب" matches a 15 average.

### SC-059 · Orders list on desktop: filters, and bulk shipping for confirmed orders only · P1
- **Given** 96 orders in the last 7 days. **When** the merchant filters by date / governorate / carrier / payment and selects rows. **Then** only confirmed and card-paid rows can be selected («الطلبات المؤكدة بس اللي تتشحن»). The bulk bar offers «اعمل شحنات · اطبع البوالص · صدّر». Unconfirmed rows show «الرقم يظهر بعد التأكيد» + governorate · city only.
- **Principles:** III, IX · **Screens:** F3 «Orders · desktop, filters and bulk actions»
- **Verdict:** ⚠️ · **Gap:** Fix these rows to match the sample sheet:
  1. #10466: the customer shows the staff name «مصطفى عادل» and "النهارده 9:31 ص". Use «أحمد سمير», placed «إمبارح 11:20 م».
  2. #10474: the total is 674. Use 709 (649 + 60).
  3. #10445: the total is 674. Use 699 (649 + 50, because القليوبية is in zone 1).
  4. Tab labels say «بلا رد». Use «من غير رد» (glossary).

### SC-060 · Orders on mobile: filter sheet and long-press bulk select · P2
- **Given** the merchant on a phone. **When** she opens «فلترة», applies filters, then long-presses orders. **Then** a sheet shows date / governorate / carrier / payment with «اعرض 96 طلب». Only confirmed orders become selected; #10489 stays unselectable with the hint «الطلبات المؤكدة بس اللي تتشحن».
- **Principles:** III, X (44 px targets) · **Screens:** F3 «Orders on mobile: filters and bulk», F3 «Orders · Arabic phone»
- **Verdict:** ⚠️ · **Gap:**
  1. #10466 shows «مصطفى عادل» (staff). Use «أحمد سمير».
  2. In «Orders · Arabic phone», #10484 shows a card total of 949. Use 999 (949 + 50).

### SC-061 · The fee tier and its base agree on every screen · P1
- **Given** #10488 (تيشيرت ×2 = 498 + 60 = 558), #10484 (949 card) and #10466 (863 revealed). **When** the merchant views the orders list, the order detail, the wallet ledger and the overview. **Then** #10488 shows «5 ج.م · شريحة أقل من 500 · على 498 ج.م», #10484 shows a 15 fee on 949, #10466 shows a 15 fee on 863, and «مستني تأكيد: 4 طلبات ≈ 50 ج.م».
- **Principles:** I (NON-NEGOTIABLE: tier and base), IX (one dataset) · **Screens:** F3 «Orders · desktop, filters and bulk actions», F3 «Wallet · Arabic phone», F3 «Wallet · desktop, ledger and alert», F6 «Overview KPIs and alerts», F3 «English: orders, detail, reveal, wallet, top-up»
- **Verdict:** ❌ · **Gap:**
  1. #10488 is charged 15 on 498 products. Change it to 5 with the base shown.
  2. The ledger says "#10484 على 1,120" and "#10466 على 860". Use 949 and 863 (Arabic and English).
  3. "4 طلبات ≈ 45" appears in the wallet, the overview and English. Use "≈ 50" (15 + 5 + 15 + 15).

### SC-062 · Countdown on a waiting order starts at delivery · P1
- **Given** #10489, message delivered at 12:20 م. **When** the merchant opens it at 12:24 م. **Then** the timeline marks «اتسلّمت 12:20 م · عداد الـ 6 ساعات بدأ من هنا» and the reveal button reads «الكشف متاح بعد 5 س 56 د».
- **Principles:** IV (timer from delivery), IX (formats) · **Screens:** F3 «Order detail · waiting for WhatsApp», F3 «Orders · Arabic phone»
- **Verdict:** ⚠️ · **Gap:** The timeline row says «تقدر تكشف البيانات بعد 5:56:00». Change it to «بعد 5 س 56 د». In English use one format, "5h 56m": the list says "reveal in 5 h 56 min".

### SC-063 · Reveal a no-reply order after 6 hours · P1
- **Given** #10477, delivered 6:12 ص, no reply, balance 1,240. **When** the merchant taps «اكشف البيانات · 15 ج.م» at 12:24 م and confirms. **Then** the dialog shows the fee (tier 500–2,000 on 1,098), «رصيدك الحالي 1,240 → بعد الكشف 1,225», and that the step cannot be undone. The customer's details appear, and the timeline shows «اتكشف 12:24 م · اتخصم 15».
- **Principles:** IV, I, X (fee before spending), VIII (logged by user) · **Screens:** F3 «Order detail · no reply, Reveal», F3 «Order detail · desktop», F3 «Order detail · no reply · English», F3 «English: orders, detail, reveal, wallet, top-up»
- **Verdict:** ⚠️ · **Gap:** The revealed customer of #10477 is «محمود سعيد · 010 9876 5412» here, but «عمرو شوقي · 011 2200 3344» in «Cancel and reveal dialogs», «Carriers and shipment errors» and F6 «Mobile A». Use one name and number.

### SC-064 · Reveal blocked below grace, and the customer confirms during a reveal · P1
- **Given** balance −40 and #10477 with no reply. **When** the merchant taps reveal. **Then** she sees «رصيدك مش كفاية للكشف … −40 → −55» with «اشحن المحفظة». And if the customer confirms while the reveal dialog is open, the order shows «اتخصمت مرة واحدة عند التأكيد».
- **Principles:** II (grace −50), I (one charge) · **Screens:** F3 «Cancel and reveal dialogs» (frames 3–4), F3 «Order detail: cancelled, card-paid, paused» (frame 4)
- **Verdict:** ⚠️ · **Gap:** Frame 4 shows #10477 «مؤكد النهارده 11:52 ص», which is before the reveal window opened (12:12 م), so a reveal could not have been in progress. Change the time to 12:24 م and use the same revealed name as SC-063.

### SC-065 · Cancel before or after confirmation, and cancel a possible duplicate · P1
- **Given** #10477 (unconfirmed), #10486 (confirmed, fee 15) and #10488 (possible duplicate of #10481). **When** the merchant cancels each one with a reason. **Then** #10477 shows «من غير رسوم» and its data stays hidden. #10486 shows «رسوم الـ 15 ج.م مش بترجع» and the option to notify the customer. #10488 offers «إلغاء المكرر (من غير رسوم)», and the comparison is made without showing the phone number.
- **Principles:** I, III, VIII (cancel permission) · **Screens:** F3 «Cancel and reveal dialogs» (frames 1–2), F3 «Order detail: cancelled, card-paid, paused» (frames 1–2), F3 «Possible duplicate and edit order» (frame 1)
- **Verdict:** ⚠️ · **Gap:**
  1. #10458 «لغاه كريم فتحي»: use a roster member (مصطفى عادل).
  2. Sara's phone is 010 4455 6677 in the dialogs but 011 2345 6789 in «Order detail · confirmed, choose carrier». Use 010 4455 6677.

### SC-066 · Edit a confirmed order that changes the tier · P2
- **Given** #10486 confirmed (749, fee 15). **When** the merchant changes the quantity to 3 (2,247) before shipping and saves. **Then** the new total is 2,297, the fee stays 15 with the line «الرسوم مش بتتغير بعد التأكيد», no wallet line is added, and the customer gets the new total. A lower tier gives no refund. Changing only the shipping fee never touches the fee.
- **Principles:** I (never changes after charge, A1), X · **Screens:** F3 «Possible duplicate and edit order» (frames 2–4)
- **Verdict:** ✅ · corrected 2026-12-22. The accepted design shows this rule, the tier-down case and the locked state after shipping.

### SC-067 · Report a problem, and the admin approves an adjustment · P1
- **Given** confirmed #10486 reported as «طلب وهمي». **When** support requests a +15 adjustment and a different finance admin approves it. **Then** the merchant sees «تحت المراجعة» → «اترجعت كتسوية +15» with a ledger row of type «تسوية» on the same order number, or «اترفض» with a reason.
- **Principles:** I (refund only by adjustment), VIII (approver ≠ requester) · **Screens:** F3 «Report a problem with this order» (frames 1–4), F7 «Adjustment approvals», F7 «Admin action confirmations» (frame 3)
- **Verdict:** ⚠️ · **Gap:** The merchant reports #10486 at 1:15 م, but the admin queue holds an adjustment for #10466 («اتكشف واترفض على الباب») requested at 12:10 م. Use one order and one reason on both sides, with the request time after the report time and the approval before the 4:02 م refund.

### SC-068 · Card-paid order, including while confirmations are paused · P1
- **Given** #10484 paid by card through the merchant's Paymob (949 + 50 = 999). **When** the payment succeeds, including while the balance is −52. **Then** the order skips WhatsApp, carries «مدفوع بالكارت», the fee of 15 on 949 is taken at payment (the balance may fall below −50), and the waybill is «مدفوع» with nothing to collect.
- **Principles:** V, II, I · **Screens:** F3 «Order detail: cancelled, card-paid, paused» (frame 3), F3 «Orders · desktop, filters and bulk actions», F3 «Wallet · below the grace limit», F6 «Payment methods»
- **Verdict:** ⚠️ · **Gap:**
  1. The amounts disagree: the list says 949, the detail says item 949 + «اتدفع 999» with no shipping line, and the ledger base is 1,120. Show 949 + 50 = 999 everywhere, with base 949.
  2. Add a ledger row in «Wallet · below the grace limit» showing a card fee taking the balance from −52 to −67.

### SC-069 · Delivered, returned and partially delivered orders keep the fee · P1
- **Given** #10452 delivered, #10449 refused at the door and #10450 partially delivered. **When** the merchant opens each one. **Then** each shows the fee with «مش بترجع», the return cost from Bosta, «رجّعها للمخزون», and a link to report a problem.
- **Principles:** I (fee kept), IX (totals) · **Screens:** F3 «Order detail: delivered, returned, partial» (frames 1–3)
- **Verdict:** ⚠️ · **Gap:**
  1. #10452 shows the item at «×1 299» with total 349, but the list shows 299. Use item 249 + 50 = 299.
  2. #10450's returned كوتشي is 299, but the product costs 649, and the list total is 1,248. Recompute it (949 + 649 + 60 = 1,658) or change the item.

### SC-070 · Only connected carriers can be picked, and bulk shipment failures · P1
- **Given** Bosta is the only connected carrier. **When** the merchant creates a shipment or bulk-ships 10 confirmed orders and 2 fail. **Then** only Bosta (55 ج.م للقاهرة) can be chosen and the others show «مش مربوطة · اربط». The result shows «8 اتعملوا، 2 فشلوا» with «عدّل العنوان» or «إعادة المحاولة» and one pickup window.
- **Principles:** Platform constraints (carriers), IX · **Screens:** F3 «Carriers and shipment errors» (frames 1–3), F3 «Order detail · confirmed, choose carrier», F6 «Shipping settings»
- **Verdict:** ⚠️ · **Gap:**
  1. Bosta shows «65 ج.م · 1–2 يوم» in «Order detail · confirmed, choose carrier». Use 55.
  2. Add Aramex «مش مربوطة · اربط».
  3. Use one pickup window, «من 10 ص لـ 4 م», instead of the current "10 ص لـ 2 م", "2–4 م" and "10 ص – 4 م".
  4. The failure list includes #10477, which is a no-reply order in the list. Use confirmed orders.

### SC-071 · Failed delivery actions, then receiving a return and restocking · P2
- **Given** #10461 out for delivery and the customer did not answer. **When** the merchant chooses «كلّم العميل», «حدد ميعاد تاني» or «رجّعها لي», and later receives return #10449 and taps «رجّعها للمخزون». **Then** she sees «المحاولة 1 من 3» and that Bosta retries tomorrow by default. The stock goes from 7 to 8 (or «المنتج فيه عيب» keeps it out), and the fee stays «15 ج.م · مش بترجع».
- **Principles:** I, X · **Screens:** F3 «Carriers and shipment errors» (frames 4–5), F3 «Order detail: delivered, returned, partial» (frame 2), F6 «Mobile A» (frame 1)
- **Verdict:** ✅ · **Gap:** none. The refusal-at-door rule is tested in SC-079.

### SC-072 · WhatsApp settings, and a message that can't be delivered (D16) · P1
- **Given** WhatsApp settings: platform number, fixed 6 h counted from delivery, a 2 h reminder, auto-cancel after 3 days. **When** an order's number is not on WhatsApp. **Then** the order shows «ما وصلتش · الرقم مش على واتساب», no timer runs, and «اكشف دلوقتي» opens the reveal dialog with «الرسالة ما وصلتش، فمستناش 6 ساعات».
- **Principles:** IV (undeliverable must not leave an order stuck), D16 · **Screens:** F6 «WhatsApp messages», F6 «Mobile A» (frame 2). The undeliverable state is not drawn anywhere in F3 / F4 / F6.
- **Verdict:** ❌ · **Gap:** Draw:
  1. A «ما وصلتش» badge in «Orders · Arabic phone» and in «Orders · desktop, filters and bulk actions».
  2. An order detail state with «اكشف دلوقتي» (no countdown).
  3. The reveal dialog variant.
  4. The «ما وصلتش» branch in F1 «ConfirmationTimeline preview».
  5. A line in «WhatsApp messages»: "لو الرقم مش على واتساب: مفيش عداد، وتقدر تكشف على طول".

### SC-073 · Wallet balance states and the low-balance alert · P1
- **Given** balances of 1,240 / 86 / −30 / −52. **When** the merchant opens the wallet. **Then** the card shows normal / «الرصيد قرّب يخلص» / «بالسالب … لحد −50» / «التأكيد متوقف», and the alert at 150 by WhatsApp + email can be saved from desktop or mobile.
- **Principles:** II, VI · **Screens:** F3 «Wallet · balance card states», F3 «Wallet · Arabic phone», F3 «Wallet · desktop, ledger and alert», F6 «Mobile A» (frame 4), F6 «Store settings» (frame 4)
- **Verdict:** ⚠️ · **Gap:**
  1. Change "مستني تأكيد: 4 طلبات ≈ 45" to "≈ 50".
  2. Use the one pause sentence «الرصيد نزل تحت −50 ج.م» instead of «عدّى حد السماح».

### SC-074 · Confirmations paused, then a top-up resumes them · P1
- **Given** a balance of −52 and orders #10531 to #10533 received with no message sent. **When** the merchant tops up 1,000. **Then** the balance shows «−52 ← 948», the 3 waiting messages go out, each 6 h timer starts from its own delivery, and #10533 shows «اتبعتت، مستنيين توصل». While paused, «اكشف البيانات» was locked behind «اشحن المحفظة عشان تكشف».
- **Principles:** II, VI (التأكيد متوقف), IV · **Screens:** F3 «Orders · confirmation paused», F3 «Order detail: cancelled, card-paid, paused» (frame 4), F3 «Wallet · below the grace limit», F3 «Wallet top-up through Paymob» (frame 6)
- **Verdict:** ✅ · **Gap:** none.

### SC-075 · Top up by card, mobile wallet or Fawry code (pending, expired) · P1
- **Given** a balance of 1,240. **When** the merchant pays 500 by card (success, then a declined card), by mobile wallet (in progress), or by Fawry code. **Then** card success shows 1,740 with TP-2026-118206. A decline shows «مفيش أي مبلغ اتخصم … 1,240 زي ما هو». The wallet payment shows «جاري الدفع». The Fawry code appears as «مستني الدفع» (TP-2026-118204) and does not count in the balance; once expired it offers «اطلع كود جديد».
- **Principles:** II (one gateway, Paymob) · **Screens:** F3 «Top up», F3 «Top up · paid», F3 «Top up · failed», F3 «Wallet top-up through Paymob» (frames 1–5)
- **Verdict:** ⚠️ · **Gap:**
  1. The expired code reference is TP-2026-118151. Use TP-2026-118171 (sample sheet).
  2. A Fawry code is valid for 24 h on the merchant side but «بتنتهي بعد 48 ساعة» in F7 «Integrations». Use one value.

### SC-076 · Ledger shows who did it (بواسطة) and the fee base · P1
- **Given** today's wallet activity. **When** the merchant filters the ledger by type («رسوم طلب / كشف / كارت / تسوية / شحن») and downloads the statement. **Then** each row shows time, type, order, tier base, «بواسطة» (تلقائي / staff name / الإدارة), amount and running balance, and the reveal row names the staff member.
- **Principles:** VIII (reveal logged by user), I · **Screens:** F3 «Wallet · desktop, ledger and alert», F3 «Wallet · Arabic phone»
- **Verdict:** ⚠️ · **Gap:**
  1. The top-up row says «بواسطة كريم فتحي». Use «هالة منصور» (sample owner), or add كريم to the one roster.
  2. Fix the bases "1,120" and "860" to 949 and 863 (see SC-061).

### SC-077 · Products: Arabic/English, variants, weight, SEO, draft, CSV errors, bulk price · P2
- **Given** the catalog of 24 products. **When** the merchant edits a product (Arabic + English tab, a variant grid, weight per variant, Google preview, status ظاهر/مسودة/مخفي), imports a 42-row sheet with 3 bad rows, and lowers 3 prices by 10 %. **Then** publishing requires a photo and a price, the sheet imports «39 كمسودات» with a list of row errors, and the price preview shows old → new with «حط السعر القديم كـ قبل الخصم».
- **Principles:** VII (English), IX (one dataset), X · **Screens:** F6 «Product editor, mobile», F6 «Product editor», F6 «Product by store type», F6 «CSV import», F6 «Products list states», F6 «Products, desktop», F6 «Products, phone»
- **Verdict:** ⚠️ · **Gap:**
  1. Rebuild «Products, desktop» and «Products, phone» (8 products) to the 24-product list with a Draft tab.
  2. Rebuild the desktop «Product editor» with the English tab, weight, SEO and draft.
  3. Use one price per product: فستان زيتي 1,099 → 999, تيشيرت 299 → 249.
  4. Use sizes S–XXL, not S–XL.

### SC-078 · Customers: confirmed only, and blocking a number · P2
- **Given** confirmed and revealed customers. **When** the merchant opens Customers, opens a profile and blocks the number with a reason. **Then** only confirmed or revealed people are listed (no waiting order is linked, and no «عميل راجع» on an unconfirmed order). Blocking shows «مش هيقدر يطلب … هيشوف الطلب ما تمّش».
- **Principles:** III · **Screens:** F6 «Customers», F6 «Customers states» (frames 1–3), F6 «Empty and error states» (frame 1)
- **Verdict:** ⚠️ · **Gap:**
  1. «مصطفى عادل · 012 1100 2299» is listed as a customer, but that is the staff name and the staff number used in «Team and permissions». Use «أحمد سمير» with a non-staff number.
  2. Draw the unblock path «الأرقام المحظورة» in «Store settings», which the dialog refers to.

### SC-079 · Shipping zones, free shipping set in one place, and refusal at the door (D17) · P1
- **Given** zones 50 / 60 / 70 / 75 and «الوادي الجديد ومطروح: مش بنشحن». **When** the merchant edits a zone, sets free shipping, and chooses the refusal rule. **Then** free shipping is set only in Shipping, at 3,000 on products after discount, and Discounts points there. The Returns setting reads «لو العميل رفض الشحنة: مش بيدفع حاجة / بيدفع الشحن بس».
- **Principles:** IX (one dataset), D17, X (honest totals) · **Screens:** F6 «Shipping settings» (both screens with this caption: the old table and the zone editor), F6 «Discounts», F6 «Store settings» (frame 5)
- **Verdict:** ❌ · **Gap:**
  1. Free shipping is 1,500 in both «Shipping settings» screens and in «Discounts». Use 3,000.
  2. The old table is missing the «مش بنشحن» row. Remove that screen or add the row.
  3. Draw the D17 Returns block (nothing is drawn).
  4. In «Store settings» frame 5, the return policy says "14 يوم … من يوم تأكيد الطلب". Change it to "استبدال واسترجاع 14 يوم من يوم التسليم".

### SC-080 · Payment methods: COD switch, connect Paymob or Kashier, test then live · P1
- **Given** no card gateway is connected. **When** the merchant turns COD off and saves, then connects Paymob in Test mode, tests the connection and goes live. **Then** saving is blocked with «متجرك محتاج طريقة دفع واحدة على الأقل». The connection shows «بنختبر… → متوصل» or «الـ HMAC مش مطابق · فشل», and Test mode shows «الطلبات بالكارت مش حقيقية».
- **Principles:** V (merchant's own gateway) · **Screens:** F6 «Payments states» (frames 1–4), F6 «Payment methods», F6 «Mobile A» (frame 3)
- **Verdict:** ⚠️ · **Gap:**
  1. Draw the "go live" step (switching Test off, with a confirmation «الطلبات الجاية حقيقية»).
  2. Kashier's Merchant ID and Payment page ID repeat Paymob's values (4418203 / 829104). Use distinct values.

### SC-081 · Domains: verification fails, SSL is issued, set primary, remove · P2
- **Given** the merchant adds lamsa.com. **When** she types an invalid or taken domain, adds DNS records that fail and are then fixed, then sets it as primary and removes shop.lamsa.com. **Then** she sees clear errors («ده مش دومين كامل», «مربوط بمتجر تاني»), the most likely failure cause, «شهادة الأمان بتطلع → طلعت» at no cost, the free subdomain always working and redirecting, and a remove confirmation.
- **Principles:** Platform constraints (on-demand TLS), X · **Screens:** F6 «Connect a domain», F6 «Domains states» (frames 1–5), F6 «Mobile B» (frame 4), F6 «Overview KPIs and alerts»
- **Verdict:** ⚠️ · **Gap:**
  1. The A record value is 203.0.113.10 in «Connect a domain» but 76.223.14.9 in «Domains states». Use one.
  2. The SSL renewal is «14 مارس» here but «2 مارس 2027» in F7 «Merchant detail, move database». Use one.

### SC-082 · Team permissions and the daily reveal limit · P1
- **Given** the owner invites مصطفى عادل as «مسؤول الطلبات» with reveal allowed and a limit of 10 a day. **When** he reaches 10 reveals. **Then** the invite lists 7 separate permissions (see orders / see customer data / reveal / cancel / export / see wallet / top up), and his reveal button locks with «وصلت لحد الكشف النهارده (10 من 10) … بيرجع بكرة 12 ص».
- **Principles:** VIII (separate permissions) · **Screens:** F6 «Team and permissions» (frames 1–3), F6 «Settings and team»
- **Verdict:** ⚠️ · **Gap:**
  1. There are two rosters: «Settings and team» (ندى رأفت، يوسف طارق، مصطفى 011 2904 3316) and «Team and permissions» (كريم فتحي، سارة حسن، مصطفى 012 1100 2299). Keep one roster (sample sheet: مصطفى عادل 012 3456 7890، يوسف).
  2. Delete the old matrix, which has no cancel / see-data / see-wallet rows.
  3. Change the counter «النهارده 3» to 1, to match the ledger.

### SC-083 · Close the store temporarily · P2
- **Given** an open store. **When** the owner turns on «اقفل المتجر مؤقتًا» with a message and an automatic reopen on 20 ديسمبر 9:00 ص. **Then** shoppers see «المتجر مقفول دلوقتي» and cannot order, older orders keep working, and only the merchant can close or reopen (the admin cannot).
- **Principles:** VI (المتجر مقفول, set only by the merchant) · **Screens:** F6 «Store settings» (frames 1–2), F7 «Merchant detail, move database» (status rules)
- **Verdict:** ⚠️ · **Gap:**
  1. State what happens to orders still waiting for confirmation when the store closes (are messages and timers still sent?). Add one line to frame 2, for example "الطلبات المستنية تأكيد بتكمّل عادي".
  2. F1 still says "closed by the merchant or platform". Change it to "the merchant only".

### SC-084 · Reports · P3
- **Given** the last 30 days. **When** the merchant opens Reports on desktop or mobile and downloads Excel. **Then** the funnel shows 412 → 322 → 318 → 293 / 25. Fees by tier add up (41×5 + 266×15 + 15×30 = 4,645), confirm vs reveal is 4,330 + 315, and the same 4,645 appears on admin merchant detail.
- **Principles:** I, IX · **Screens:** F6 «Reports», F6 «Mobile B» (frame 1), F6 «Empty and error states» (frames 2, 4), F7 «Merchant detail, move database»
- **Verdict:** ✅ · **Gap:** none.

### SC-085 · Dashboard in English · P2
- **Given** the merchant switches to English. **When** she signs up, enters the code and opens the overview, orders, reveal, wallet and top-up. **Then** every screen is LTR with "EGP 1,240", the same KPIs and rules, and the glossary "Order fee", "Top up wallet" vs "Create shipment".
- **Principles:** VII (English LTR), IX · **Screens:** F6 «English», F3 «English: orders, detail, reveal, wallet, top-up», F3 «Order detail · no reply · English»
- **Verdict:** ⚠️ · **Gap:**
  1. Change "Hi Karim" and "Karim Fathy" to Hala.
  2. Change "≈ EGP 45" to "≈ EGP 50".
  3. Change "by Karim Fathy" in the ledger to Hala.
  4. Change "on EGP 860" to "on EGP 863".
  5. Use one duration format, "5h 56m".

### SC-086 · Merchant sees the «قيد المراجعة» banner · P1
- **Given** an admin put لمسة under review with a reason. **When** the merchant opens the overview, the orders list or a waiting order. **Then** a banner shows the reason, «رسايل التأكيد واقفة، المتجر مفتوح والطلبات بتوصلك» and «كلّم الدعم». Waiting orders show no timer, and card orders are still accepted.
- **Principles:** VI (قيد المراجعة), X (honest) · **Screens:** only F7 «Admin action confirmations» (frame 4, a merchant mobile mock-up inside the admin file). There is nothing in F3 / F4 / F6.
- **Verdict:** ❌ · **Gap:** Draw the banner in F6 «Overview, phone», F6 «Overview, desktop», F3 «Orders · Arabic phone» and F3 «Orders · desktop, filters and bulk actions», plus an order-detail state «رسالة التأكيد متوقفة · المتجر قيد المراجعة». Add the «قيد المراجعة» badge to F1 «StatusBadge preview».

### SC-087 · Admin signs in with two-step verification · P1
- **Given** an admin with 2FA. **When** she enters email + password, then the 6-digit code from the authenticator app (or a backup code). **Then** she lands on the dashboard. An invited admin cannot sign in before enabling 2FA.
- **Principles:** VIII · **Screens:** F7 «Admin sign in and team» (frames 1–3), F7 «Admin team»
- **Verdict:** ✅ · **Gap:** none. Optional: add a wrong-code / locked state, like the merchant has.

### SC-088 · Admin dashboard · P2
- **Given** today until 1:20 م. **When** the owner opens the dashboard. **Then** it shows stores (1,416 = 1,409 shared + 7 dedicated), orders, confirmed, fee revenue (average 13.8), paused stores, top-ups, WhatsApp cost vs fees, and a "needs attention" list (DB at 6.4 / 10, abuse, adjustments).
- **Principles:** IX (numbers agree), Platform constraints · **Screens:** F7 «Dashboard»
- **Verdict:** ⚠️ · **Gap:**
  1. Today's chart bar (18.4 thousand) contradicts the KPI «اتأكدت 9,330 لحد 1:20 م». Make them equal.
  2. «طلبها فريق الدعم» should list who asked (عمر حمدي، منى زكي).

### SC-089 · Merchants list filtered by status and by database · P1
- **Given** 1,416 stores. **When** the admin filters by status (شغال / فترة السماح / التأكيد متوقف / مقفول / قيد المراجعة) and by database (مشتركة / مخصّصة). **Then** the counts match the dashboard and the abuse cases, and each row shows its database.
- **Principles:** VI, Platform constraints (shared + dedicated) · **Screens:** F7 «Merchants»
- **Verdict:** ❌ · **Gap:**
  1. Add a «قاعدة البيانات» column and a مشتركة / مخصّصة filter (neither is drawn).
  2. «قيد المراجعة 4» does not match the abuse screens, which show only 1 store under review. Show 4 or change the count.

### SC-090 · Merchant detail · P2
- **Given** لمسة. **When** the admin opens it. **Then** it shows owner هالة منصور, balance 1,240, grace −50, KPIs vs the category average, the status rules (closed by the merchant only), domains with SSL, database and size, recent ledger rows, and the actions «تسوية رصيد» / «حوّل لقيد المراجعة» / «انقله لقاعدة مخصّصة».
- **Principles:** VI, VIII · **Screens:** F7 «Merchant detail, move database»
- **Verdict:** ⚠️ · **Gap:** The lamsa.com SSL renewal date «2 مارس 2027» differs from the merchant's «14 مارس». Use one date. The rest is consistent: 4,645 fees, 322 confirmed, reveal row by مصطفى عادل.

### SC-091 · Put a store «قيد المراجعة» with a reason, then lift it · P1
- **Given** abuse case 92 for جملة المعادي. **When** a monitoring admin picks «حوّل لقيد المراجعة», selects a reason and the merchant message, then later «شيل قيد المراجعة» with a reason. **Then** the dialog shows the changes (شغال → قيد المراجعة, messages → متوقفة, storefront stays open). Lifting sends the 12 waiting messages. Both actions appear in the audit log with reason and IP.
- **Principles:** VI, VIII (reason + log) · **Screens:** F7 «Abuse monitoring», F7 «Admin action confirmations» (frames 1, 2, 4), F7 «Audit log (new)»
- **Verdict:** ✅ · **Gap:** none on the admin side (the merchant-side gap is in SC-086).

### SC-092 · Adjustment approved by a different admin; self-approval is blocked · P1
- **Given** عمر حمدي (support) requests +15 for لمسة. **When** منى زكي (finance) reviews it, and منى tries to approve her own «قهوة البن» request. **Then** منى can approve or reject (rejecting needs a reason and notifies the merchant), and on her own request «وافق» is disabled with «إنت اللي طلبت التسوية دي».
- **Principles:** VIII (approver ≠ requester), I · **Screens:** F7 «Wallets and adjustments», F7 «Adjustment approvals» (frames 1–4), F7 «Admin action confirmations» (frame 3), F7 «Admin team»
- **Verdict:** ⚠️ · **Gap:** The ستايل هاوس +45 adjustment is still pending in the queue, yet it is approved in the audit log (16 ديسمبر 1:14 م) and in the ledger (15 ديسمبر 4:15 م). Use one date and one status across the three screens.

### SC-093 · Refund the wallet balance to a merchant (refund type) · P3
- **Given** قهوة البن has 310 and is closed. **When** finance creates «استرداد رصيد للتاجر» by bank transfer with reference BNK-77120. **Then** the amount is capped at the current balance, it shows 310 → 0, and it needs a second approver.
- **Principles:** VIII, X (legal items open) · **Screens:** F7 «Adjustment approvals» (frames 4–5), F7 «Wallets and adjustments»
- **Verdict:** ⚠️ · **Gap:** The wallet refund on exit is still an open legal item (D15 / Principle X). Add a visible note on the form, "السياسة دي لسه تحت المراجعة القانونية", or hide the type until a lawyer approves it.

### SC-094 · Change the fee with a reason, an effective date and a merchant notice · P1
- **Given** the tiers 5 / 15 / 30. **When** the owner changes 15 → 18 from 1 January 2027, reviews the simulation and saves. **Then** the confirm dialog shows old → new, «بعد 16 يوم» (at least 14 days' notice), affected stores, projected revenue and the merchant WhatsApp text, requires a reason, and logs the change.
- **Principles:** VIII (reason required for fee changes), I · **Screens:** F7 «Fee settings», F7 «Fee save and simulation» (frames 1–2), F7 «Audit log (new)»
- **Verdict:** ❌ · **Gap:**
  1. Add a required «السبب» field to the «تحفظ الشرايح الجديدة؟» dialog (it is missing).
  2. Change the date input "2027-01-01" to "1 يناير 2027".
  3. Add «تنبيه الرصيد 100 ← 150» to the fee history (the audit log has it).
  4. The simulation average of 14.70 differs from the dashboard's 13.8. Use one.

### SC-095 · Abuse cases (fee evasion, fake orders, several stores on one device) closed with a reason · P1
- **Given** open cases. **When** the admin reviews a fee-evasion case, a fake-orders case and a "same owner / same device" case, then warns, blocks the number, or closes «من غير إجراء». **Then** every action, including closing, opens a dialog with a required reason and is logged.
- **Principles:** VIII, D10 (cancel rate monitored) · **Screens:** F7 «Abuse monitoring», F7 «Abuse cases» (frames 1–3)
- **Verdict:** ❌ · **Gap:**
  1. Add the signal «صاحب أكتر من متجر / نفس الجهاز» (farming the grace balance), with a tab and a row.
  2. Draw the close-case dialog with a required reason. Only the «اقفل الحالة من غير إجراء» button exists; the warning dialog is drawn, but not the close dialog.

### SC-096 · Order lookup with masked data; viewing needs a reason and never works for an unconfirmed order · P1
- **Given** confirmed #10486 and waiting #10489 at لمسة. **When** support searches each one, then requests «اعرض بيانات العميل» for #10486 with a reason for 30 minutes. **Then** #10486 shows only «مخفي» until the reason is given, then the data for 30 minutes (logged). #10489 shows «مخفي» with no name initials or digits, and the button is disabled.
- **Principles:** III (NON-NEGOTIABLE), VIII · **Screens:** F7 «Order lookup (new)», F7 «Integration settings and customer data» (frames 2–3), F7 «Audit log (new)»
- **Verdict:** ❌ · **Gap:**
  1. Frame 3 shows «م●●●● ع●●●» and «010 ●●●● 1234» for unconfirmed #10489. Show «مخفي» only.
  2. #10486 in the lookup contradicts the sample: it shows «اتشحن» with Bosta 1:05 م (it is not shipped), «منطقة 1 · الجيزة» (it is المعادي، القاهرة), and placed 11:52 ص (it is 11:46 ص).

### SC-097 · Audit log · P1
- **Given** 7 days of admin actions. **When** the owner filters by who, action, store and period and exports CSV. **Then** each row shows time, admin, action, store, before → after, reason and IP. The log is read-only and «محدش يقدر يعدّل أو يمسح سطر، حتى مالك المنصة».
- **Principles:** VIII (immutable log) · **Screens:** F7 «Audit log (new)»
- **Verdict:** ✅ · **Gap:** none. The ستايل هاوس date conflict is in SC-092.

### SC-098 · Move a store to a dedicated database (progress, success, rollback, move back) · P2
- **Given** tech zone at 0.62 GB on the shared 6.4 / 10 GB database. **When** the owner schedules «الليلة 3:00 ص» with a reason, watches progress, sees success, or sees a failure and rollback, and later tries to move ستايل كورنر back. **Then** counts are compared (orders, products, ledger). On a mismatch it rolls back with no lost order. Moving back is blocked when the shared database would pass 7 GB.
- **Principles:** Platform constraints (Express 10 GB, alert 7 GB), VIII · **Screens:** F7 «Move to a dedicated database» (frames 1–5), F7 «Merchant detail, move database», F7 «System health»
- **Verdict:** ⚠️ · **Gap:**
  1. Remove the visible note «افتراض: «Prompt 1b» ما وصلناش».
  2. Change "المتجر هيبقى للقراية بس" to "المتجر بيستقبل طلبات عادي، بتتسجّل بعد النقل · لوحة التاجر بس للقراية".
  3. Add «القاعدة المخصصة على Express حدها برضه 10 جيجا».
  4. Add the merchant-notification line and its text.

### SC-099 · System health: Express limits, alert at 7 GB, failed notifications · P1
- **Given** the shared database at 6.4 / 10 GB. **When** the owner opens System health. **Then** it shows the Express limits (space / CPU / memory), the 7 GB alert, the largest stores to move, dedicated databases each «x من 10 جيجا» with their last backup, SSL failures, and failed webhooks with «جرّب تاني».
- **Principles:** Platform constraints · **Screens:** F7 «System health», F7 «Dashboard»
- **Verdict:** ⚠️ · **Gap:**
  1. Remove «الاتصالات المفتوحة 410 من 1,000».
  2. In the dedicated databases table, show "1.9 من 10 جيجا" and add an «آخر نسخة احتياطية» column for each database.

### SC-100 · Integrations: Paymob methods, WhatsApp cost, webhook retry · P2
- **Given** platform integrations. **When** the owner checks WhatsApp, carriers, the Paymob wallet gateway (card / wallet / Fawry integration IDs, webhook status), the merchants' card gateways, WhatsApp cost per message type, and retries a failed Paymob webhook. **Then** the numbers agree across screens and the retry is logged.
- **Principles:** II (Paymob carries card, wallet and Fawry), IV, IX · **Screens:** F7 «Integrations», F7 «Integration settings and customer data» (frame 1), F7 «System health», F7 «Adjustment approvals» (frame 6)
- **Verdict:** ⚠️ · **Gap:**
  1. Change «قوالب متوافق عليها 9 من 9 | عربي» to «18 من 18 · عربي + إنجليزي».
  2. Add «رسايل ما وصلتش» (D16).
  3. TP-2026-118187: System health shows a failed webhook (3 of 5, timeout), but the ledger row detail says «إشعار Paymob وصل بعد 1.4 ثانية». Show it failed in both.
  4. Fawry expiry is 48 h here vs 24 h for the merchant. Use one value.

---

## Totals

| Verdict | Count | IDs |
|---|---|---|
| ✅ | 8 | 056, 058, 071, 074, 084, 087, 091, 097 |
| ⚠️ | 34 | 051–055, 057, 059, 060, 062–070, 073, 075–078, 080–083, 085, 088, 090, 092, 093, 098–100 |
| ❌ | 8 | 061 (fee tier and base), 072 (undeliverable WhatsApp, D16), 079 (free shipping 3,000 + refusal D17), 086 (merchant «قيد المراجعة» banner), 089 (database filter), 094 (reason on fee change), 095 (device signal + close dialog), 096 (unconfirmed order masked with digits) |

Merchant: SC-051 to SC-086 (36). Admin: SC-087 to SC-100 (14).
**Caption check:** all 183 caption references were checked by script against the "######## SCREEN:" lists in the v4 clean files. All exist in the file they are cited under. Note: F6 has two screens captioned «Shipping settings» (the old table and the zone editor).
**Key finding:** none of the round-3 Prompts 5–8 items appear in v4. There is no «قيد المراجعة» in F3 / F4 / F6, no «ما وصلتش», no «لسه بيجهّز», no 3,000 threshold, and no D17 setting. The «Prompt 1b» note is still visible in F7.
