# Round 7 retest and fixes · 22 December 2026

All 435 screens in files 1–14 were read, rendered and checked against the constitution (v1.2.2) and specs 001–009. The corrections are made directly in the exported files. Sample "now" stays Wednesday 16 December 2026, 1:20 م.

**Important:** the fixes are in the exported files, not in the Claude Duet project. Send the 5 messages in [specs/duet/09-round7-corrections.md](specs/duet/09-round7-corrections.md) to Duet before the next export, otherwise that export brings the old values back.

## Results

| Check (all 435 screens) | Before | After |
|---|---|---|
| Script errors, `undefined`, `NaN` | 0 | 0 |
| Page wider than its frame, or text under 13 px | 0 | 0 |
| Screens cut off at the bottom | about 80 | 0 |
| Tag balance; `.bin` and `.txt` copies of files 5 and 6 identical | OK | OK |
| Retired words («اشتراك», «رسوم المنصة») outside the glossary | 0 | 0 |
| Workflow and business errors listed below | present | fixed |

The checks compare rendered text and arithmetic. Every screen was read as text; only a selection of the changed screens was checked by eye. These are static designs, so no real order, payment or posting was run.

## 1. Business rules and workflow

| Screen | Was | Now |
|---|---|---|
| 9 OP-03, OP-09, AP-02, AP-06, AP-07 · VLT-5530127 | 14,549 «كاش», more than the 11,870 حسن holds | Paid «كارت على الماكينة»; no cash with the courier; cash is from 8 of the 9 deliveries; run sheet says «كاش متوقع» |
| 9 OP-11, OP-20 · «العميل رفض الاستلام» | Next step only charged shipping | «هترجع للتاجر · العميل هيدفع الشحن بس: 50 ج.م» |
| 7 PA-02 · قيد المراجعة dialog | «الطلبات الجديدة هتتوقف» | Store stays open and records orders; confirmation messages and reveal stop |
| 7 Fees · pause rule | «لما الرصيد يوصل» −50 | «ينزل عن» −50; the abuse case shows −55 |
| 7 PA-02 · جملة المعادي | شغال, −180 | قيد المراجعة, 640 (same as the stores list) |
| 8 SH-11, SH-19, SH-05 · owner approvals | «تسوية عادل كمال» | Payment PV-2026-0412; SH-09 names who approves each item (نهى, هشام, شريف) |
| 13 PI-06 · PO-2026-0117 | Sent to the vendor before approval | Approved 3:12 م, sent 3:40 م |
| 13 SL-02 | Shipment codes used as order numbers; a shipment for an unconfirmed order | #3171, #3168, #3179 with the right states |
| 13 SL-22 · #3175 | Created 10:50, before the 11:10 visit | 11:15 |
| 3 · #10531 and #10534 | Paused at 12:20, before the 12:40 pause; card order number out of sequence | 12:44 م; #10534 at 1:19 م |
| 4 English wallet step | Fee on confirm or reveal only | Also on orders paid by card |
| 2 English product page | Button added shipping before a governorate was chosen | 18,999 and 420 |
| 11 IN-18 · #3181 | Accepted by the accountant | Accepted by هشام لطفي |
| 14 ER-08 | لمسة employee in the فولت log | إسلام ممدوح |

## 2. Accounting and money

| Screen | Was | Now |
|---|---|---|
| 1, 6, 8, 10, 12 · company «فلوس مع المناديب» | 15,080 (couriers only) | 35,080 = حسن 11,870 + سيد 3,210 + وليد 20,000. Delivery screens keep 15,080, and the OP-01 and OP-15 totals say «إجمالي مناديب التوصيل» |
| 10 FN-13 trial balance | No inventory, carrier or platform-wallet accounts | Added 1,126,450, 27,640 and 2,310; retained 1,687,860; both sides 3,237,050 |
| 10 FN-03, 1 DocumentPage | Today's entry JV-2026-004811 numbered below yesterday's | JV-2026-004815 |
| 10 FN-08, 8 SH-18 | RC-1175 from سنتر الهدى, not on their statement | مكتبة النور |
| 10 IV-05 | Invoice MAD-2026-00042 dated 15 December | 16 December |
| 10 IV-07b, IV-08, FN-04, FN-15 | Examples that contradict the live balances | Labelled «سيناريو» |
| 10 IV-09 | CN-2026-0007 for سنتر الهدى | CN-2026-0006 for مكتبة النور, 1,140 |
| 13 PI-15 | الشروق owed 0 | 56,900, matching the balances |
| 8 SH-17 | #3142 at 42,400 | 20,000 |
| 1 MoneyMilestones | Unpaid #3175 shown as collected | #3142, collected by وليد, RC-2026-1180 |
| 1 LineItems | Nova 12 retail 13,900 | 14,499; line 72,495 |
| 3 invoices | TP-2026-118163 dated 16 December | 15 December |
| 7 PA-06 | Wallets 2.84 million, December fees 2.04 million | 2.96 and 3.6 million. 3.6 is an estimate from the daily chart × 13.8 |
| 7 IV-10 | Fee invoices at the end of the month | First of the month |

## 3. One value everywhere

| Screen | Was | Now |
|---|---|---|
| 8 SH-07, SH-09 · PO-2026-0119 | النيل, 5 phones | الشروق: 300 cables 28,500 + 150 chargers 34,500 = 63,000 |
| 8 SH-11e warehouse home | PO-0117 from النيل, 120 pieces; TR-0044 | نوفا مصر, 40 pieces; TR-0045 |
| 8 SH-11f dispatcher | With agents 31, delivered 22, مدينة نصر | 15, 14, حلوان |
| 8 SH-11g sales manager | 612,000 of 900,000 | 380,300 of 650,000 (59%); وليد 66%, تامر 47% |
| 8 low-stock cards (AR and EN) | 3 left in المعادي | 8 available in سموحة |
| 7 and 8 admin counts | 9 abuse cases, 5 stopped, 4 failed top-ups | 11, 37, 9 |
| 7 SL-17 | 46 companies | 22 |
| 6, 12 bestsellers | 118/74/52 and 96/58/51 | 64/51/33, the same as the overview |
| 12 RP-09 | Sunday 14, 7 December and 30 November | 13, 6 December and 29 November |
| 13 stock | Sale 1:05 م from المعادي; cable 640 | 12:48 م from مع المناديب; 220 |
| 5 store categories | 48/22/31/14 products | 7/3/6/4, the same as the merchant's 24 products |
| 5 dresses list | Showed a blouse, a T-shirt and a sneaker; desktop page numbers | Dresses only; «شفت 5 من 6 · اعرض 1 كمان» on phone and desktop |
| 2, 3, 5 · #10531, #10458, #10484 | Different products per screen | Same item, address and total as the merchant's order |
| 3 · #10486, #10461 | Size S; «بيج · مقاس واحد» | M; «أسود · L» |
| 6 blocked number | أحمد فتحي, a delivered order | منى السيد #10449, refused at the door |
| 6 customer سارة | Delivered 3 of 3 | 2 of 3, 1,598 |
| 2 matching sneaker | 599, bundle 948 | 649, bundle 998 |
| 5 StoreTypes | Same phone twice; wrong honey unit prices | Nova 11 at 10,799; 29 and 42 per 100 g |
| 1, 5 review link | Link of another order | r/Hm42p |

Smaller fixes of the same kind are in the commit diff.

## 4. Founder decisions (22 December 2026)

Both are in box 5 of the Duet messages (R7-90 to R7-101). They are in specs 005 (FR-032) and 009 (FR-069). The exported files here do not show them yet.

1. **Delivery code with no network.** The code check is downloaded with the run sheet and verified on the phone, with the same 3 tries. The system checks it again when the delivery syncs.
2. **Card on the courier's machine.** The payment sits in «فلوس كارت لسه ما وصلتش البنك» until it is matched in FN-08 by operation number, amount and date. The machine fee posts as an expense.

The `.docx` and `.pdf` still quote JV-2026-004811 for MAD-2026-00042; the screens now say JV-2026-004815. Box 5 asks Duet to update it. A text search of the document for the main changed values found no other conflict; it was not re-read in full.
