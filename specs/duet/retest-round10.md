# Round 10 retest · branch duet/round-10

Tested on 22 December 2026: commit `8c67d2d`, compared with `main` (`bb3b913`). Every board was drawn in a real browser, measured, and its text compared with main. New screens were also checked by eye.

## Result

**Rounds 8, 9 and 10 are in and the main rules are right. Not ready to merge yet:** 9 screens are cut off, 2 have broken HTML, and some samples contradict each other. All fixes are in one message: [13-round10-corrections.md](13-round10-corrections.md).

| Check | Result |
|---|---|
| Boards | 457 (435 before, 22 new, none removed) |
| Script errors, screens too wide | 0 |
| Screens cut at the bottom | 9, plus 1 panel that hides its buttons |
| Broken HTML tags | 2 (OP-20, SH-15), both new in this export |
| Text under 13px | 3 component previews |
| Unstyled dropdowns, stretched chips (round 8) | 0 |
| `.bin` copies of files 5 and 6 | Identical to the `.txt` files |
| Design spec (docx, pdf) | Updated for rounds 9 and 10 |

## Rules that passed

- Customer data has 3 modes. لمسة stays مخفي everywhere.
- No shipment before confirmation, in every mode.
- The order fee is taken once, even when the merchant and the customer confirm at the same moment.
- Confirming by hand is blocked when the balance would go under −50.
- The merchant cannot change the delivery code.
- Without internet, only كاش and كارت على الماكينة work.
- 14,330.76 + 218.24 = 14,549, and the trial balance is 3,251,599 on both sides.
- Contract profiles and business types both add up to 1,391 companies.
- The 4 fixed rules have the same words on every screen.

## What is wrong

| ID | Problem | Weight |
|---|---|---|
| R11-01, 02 | OP-20 and SH-15 have tags closed in the wrong order. On OP-20 this stretches 3 buttons | High |
| R11-03, 04 | Cut screens, and hidden «إلغاء» and «احفظ» buttons | High |
| R11-05 | Radio groups share names, so choices look empty (e.g. ستايل هاوس · ظاهر) | High |
| R11-06 | Egypt's legal review shows as not finished, but two Egyptian stores already use جزئي and ظاهر | High |
| R11-07 | فولت asks the admin for a change it can make itself. Our round 10 message caused this one | High |
| R11-08 to 10 | Delivery attempts of فولت and توزيع الصفا: different values, names and dates | High |
| R11-11, 12 | «الربط» is closed in the profile of companies that use it | High |
| R11-13 | With المبيعات closed, the home still shows its quote and its agent's cash | Medium |
| R11-14 to 20 | Single values that differ between screens | Medium |
| R11-21 | Privacy line missing on English error states and the Saudi checkout | Medium |
| R11-22, 23 | Two boards named PA-08, and small captions | Low |

**R10-27 is only partly done**, as Duet itself reported: the settings screens in files 4, 10, 11, 12 and 13 were not checked against the settings catalogue. A short second message for this is at the end of the corrections file.

Older points left out of the message: some buttons on phone screens are 36px high, and «أكبر المتاجر» has a slightly different title on 7-01 than on the new admin home.

## Decision needed: two versions of the same two rules

Duet did not work from the 5 boxes in [09-round7-corrections.md](09-round7-corrections.md). It worked from the messages on `main` (09-retest-fixes, 10, 11, 12). Boxes 1 to 4 agree with what it drew. Box 5 does not:

| | On main, already drawn | Box 5 and the specs on this branch |
|---|---|---|
| Wrong code 3 times, or code never arrived | Signature + photo, then the branch reviews | Delivery is blocked: call the branch |
| Code channels | WhatsApp, then SMS, then email. Admin only | WhatsApp. The company can change it |
| Machine fee sample | 1.5% (218.24) | 2% (290.98) |
| Account 1340 | مدفوعات لسه ما وصلتش البنك | فلوس كارت لسه ما وصلتش البنك |
| Other side of the entry | العملاء | المبيعات، الضريبة، الشحن |

**Recommendation: keep main's version.** It is already drawn, it follows "everything is configured", and a courier at the door is not stuck. The risk is that a courier could skip the code and only take a photo, so the review «محتاج مراجعة» must stay mandatory.

Until this is decided, do not send box 5 to Duet. This branch also conflicts with `main` in 3 files (README, `specs/duet/00-README.md`, spec 009). Choosing main's version settles spec 009.
