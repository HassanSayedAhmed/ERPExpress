# Round 6 retest · Claude Duet export of 21 December 2026

**What was tested:** Duet's export on branch `claude/project-thread-zm6f06` (commits ba11745 and 19cae42), now merged into `main`. It has 14 files and 434 screens: files 1–7 updated and files 8–14 new. The checks were:
- every task ID and Q-check in the 8 round-6 messages (the master message and 01b–07);
- the acceptance checks in [tasks.md](tasks.md);
- a glossary and masking sweep across all 14 files (T222).

**Method:** every file was parsed into per-screen text. Eight independent checkers each took one message, ID by ID, and looked for:
- exact Arabic copy;
- arithmetic;
- the same sample matching across files;
- the business rules in the constitution.

The highest-severity findings were then re-checked by hand against the designs. Duet's own reports ([Round 5 report.md](../../Round%205%20report.md), [Round 6 report.md](../../Round%206%20report.md)) say every ID is "Done" and every Q-check "Pass". The retest does not confirm that.

**Send to Duet:** [08-retest-fixes.md](08-retest-fixes.md) has 8 boxes, one per message, reconciled across messages.

## 1. Scorecard

| Message | Files | Pass | Partial | Fail | Wrong | Detail |
|---|---|---|---|---|---|---|
| Master (AC-01…AC-48) + sweep | 1–7, sweep 1–14 | 38 | 9 | 1 | 0 | [01-master.md](retest-round6/01-master.md) |
| 01b · delta | 1, 2, 3, 6, 7 | 17 | 8 | 0 | 1 | [01b.md](retest-round6/01b.md) |
| 02 · shell and components | 1, 8, 7 | 34 | 22 | 0 | 2 | [02.md](retest-round6/02.md) |
| 03 · delivery and courier app | 9, 8 | 31 | 17 | 0 | 0 | [03.md](retest-round6/03.md) |
| 04 · accounting, invoices, tax | 10, 3, 7 | 25 | 13 | 0 | 1 | [04.md](retest-round6/04.md) |
| 05 · integrations and reports | 11, 12, 6, 7 | 18 | 14 | 0 | 5 | [05.md](retest-round6/05.md) |
| 06 · purchasing, inventory, sales | 13, 2, 3, 6, 7 | 36 | 13 | 0 | 0 | [06.md](retest-round6/06.md) |
| 07 · ERP setup and admin | 14, 7, 8 | 20 | 8 | 0 | 0 | [07.md](retest-round6/07.md) |
| **Total** | | **219** | **104** | **1** | **9** | 333 checks · 66 % pass |

Nothing is missing. Every requested screen exists, and the one Fail is an emoji rule (AC-37). The gaps are of two kinds:
- **Thin coverage:** missing list states, English variants and some edit states.
- **Sample drift:** the same order or invoice shows different numbers or dates in different files.

## 2. P1: business-rule breaks (fix first)

| # | Rule | Where | What is wrong |
|---|---|---|---|
| 1 | Masking (Principle III, AC-01) | File 11 "IN-05 Logs" + file 13 orders list | VLT-5530140 is «مستني التأكيد» in file 13, but its carrier payload shows "M*** H***" and "010*****455". An unconfirmed order shows initials and phone digits. |
| 2 | Two Paymob roles never share a screen (05 Q-01) | File 7 old "Integrations" frame; IN-10 icon | The old frame was kept and shows both roles. Both roles also use the same "PM" tile. |
| 3 | Blocking a number (01b decision 7) | File 6 "Customers states" 3–4, "Store settings" | The old model is still there: «مش هيقدر يطلب من متجرك تاني», a list with full phone digits, no source order and no reason. |
| 4 | A posted or reversed entry can't be re-posted (005 R1) | File 10 "FN-04" reversed frame | The «رحّل» button is still enabled on a reversed entry. |
| 5 | «موقوف لعدم الرصيد» means the balance is not enough (002) | File 14 ER-01 what-if frames, file 8 SH-18 | The suspended frames still say «رصيدك 2,310 ج.م يكفي». |
| 6 | Door refusal is a merchant setting (D17, AC-26) | File 5 "Store pages · terms" | The fixed sentence «لو رفضتها، مش بيتحصّل منك أي مبلغ» sits next to the setting-bound sentence. |

## 3. Main P2 themes

1. **Sample consistency across files.**
   - MAD-2026-00042 is dated 15 Dec in file 10 but "today" in file 13.
   - #3175 is still «مستني موافقة» in the B2B portal (file 8).
   - #10491 is used for two different orders.
   - MAD-2026-00031 has three different amounts.
   - The Helwan commission (12) contradicts the hand-over (5 × 10).
   - The OP-04 fee breakdown does not match its form.

   The fix messages set one value for each.
2. **List states (Q-08 / Q-09 in every message).** Roughly 45 lists across files 7–14 lack empty, loading, error or no-permission states.
3. **English variants.** These are incomplete:
   - ERP components: ScanStation, ChartCard, PrintPreview, SandboxAndSupport, ConfirmationTimeline.
   - The courier app: only «فلوسي» has English.
4. **Missing edit states.**
   - DocumentPage draws only «معتمد».
   - The tier editors have no overlap error.
   - The channel minimum card is never shown in its default OFF state.
   - The rule editor has no conflict warning.
   - Integrations have no broken-links or degraded state.
5. **Spec gaps in drawn screens.**
   - The AP-07 proof step has no signature pad or doorman photo.
   - OP-03 lacks its 6 tabs.
   - Log retention says 30 days instead of 90.
   - WooCommerce shows a quantity-price chip that WooCommerce core does not support.
   - The owner cannot see or revoke implementer access.
   - PA-04 has no partner list.
6. **Glossary (T222).**
   - «شريحة/شرايح» is used for quantity prices in files 2, 6 and 13.
   - The 🔊 emoji appears in 8 frames.
   - Neutral-voice slips in لمسة (files 2, 4, 5).

**Clean:**
- 0 uses of «عمولة» for the platform fee.
- 0 uses of «اشتراك».
- 0 places where shoppers, sales agents or the B2B portal see the order fee.
- All fee, tax and quantity arithmetic is correct, for example 28,290 · 22,857 · 25,565.64 · 1,140 = 300 + 360 + 240 + 240 · 12 × 225 = 2,700 · 4,645.
- Both sample journal entries balance.
- The courier tabs match spec 009.

## 4. Decisions taken in this retest

| Item | Decision | Changed |
|---|---|---|
| SH-16 courier tabs | Spec 009 wins: «النهارده · استلامات · توصيلات · فلوسي · حسابي». The «both» bar is «النهارده · توصيلات · عملائي · فلوسي · حسابي» + «+». | [ux-information-architecture.md](../ux-information-architecture.md) §4.5 and [02-shell-ia-design-system.md](02-shell-ia-design-system.md) SH-16 updated. Duet's delivery bar is correct. |
| MAD-2026-00042 date | Today, 16 Dec 2026: an invoice is issued when #3175 is confirmed. | Fix 2, 4 and 6. |
| Card-pending order number | #10493. #10491 stays the manual order and #10492 the blocked-number order. | Fix 1, 2 and 7. |
| Quantity-price wording | «مستوى كمية» instead of «شريحة» in every fix line. | Fix 1 and 7. |

## 5. Open items for the founder and specs (not Duet defects)

- Spec 009 FR-040 words three next-step lines differently from message 03 (#3, #5, #17), and seeds 16 + 5 reasons where the message lists 13 + 4. Duet followed the message. Align the spec when 009 is next touched.
- Answered by the founder after this retest:
  - The debt floor is an admin setting per market: on/off, −250 / −500, and it blocks card + manual orders (default), card only or manual only, with a per-company override (constitution 1.2.2, 001 FR-069). Added to the fix messages as DL-16.
  - The 2,000 ج.م delivery-code threshold is a platform default per market that the admin can change or turn off, and each account can change it (009 FR-065). Added to the fix messages as OP-20b.
- Legal items still open: C4, C5, C6, B-07, B-08, B-24, X-05–X-12 ([analysis-cross-feature.md](../analysis-cross-feature.md)).

## 6. Next round

1. Send [08-retest-fixes.md](08-retest-fixes.md) boxes 1 to 8.
2. Ask Duet to push the export to a new branch again.
3. Retest only the IDs listed in the fix boxes, plus the P1 table above.
