# Quickstart: proving that the first slice works

**There is no code yet.** This is the target of the build. Prepare the system as in the [002 quickstart](../002-erp-foundation/quickstart.md). The sample company is لمسة للتجارة, with the storefront «لمسة», in EGP.

Meta and Paymob have stand-ins on the developer machine. A small page of the API host (development only) shows the messages, and has the buttons «وصلت», «ما وصلتش», «تأكيد», «إلغاء», and «اتدفعت». Time is moved with the test clock.

## Automatic checks

```powershell
dotnet test
```
```powershell
npm --prefix web run e2e
```

The table rules can be tried alone, on a LocalDB instance of its own. From Git Bash, with `sqlcmd` in the path: `bash tests/Trials/SliceSchema/run.sh '(localdb)\SliceTrial'`. It drops and makes the database `ErpTrial_Slice` only.

## Scenarios

| # | Do | Expect | Proves |
|---|---|---|---|
| 1 | Add «قميص كتان» with 2 colours and 3 sizes, 5 pieces each, and publish it | 6 variants. The page opens in both languages | US1.1, US1.2 |
| 2 | Change one quantity to 8 | A line of +3 with the reason and the person | US1.4 |
| 3 | Give القاهرة and الجيزة a zone of 50, and الجيزة an exception of 60 | الجيزة pays 60. The other 25 are listed as not served | US1.6 |
| 4 | Order 749 ج.م to القاهرة | 799 shown before sending. The merchant sees the governorate and no name or phone | US2.1, US2.7 |
| 5 | Send the same request twice with one key | One order | US2.2 |
| 6 | Send 4 orders from one phone in an hour | The 4th is «محتاج مراجعة», with no message and no fee | US2.5 |
| 7 | Press «وصلت», then «تأكيد» twice | «مؤكد», one piece reserved, one fee of 15, one customer | US3.1, US3.2 |
| 8 | Press «وصلت» and move the clock 2 h, 6 h, 3 days | One reminder, «من غير رد», cancelled with no fee | US3.3 |
| 9 | Cancel, then restore after 20 minutes. Then the same after 31 | It waits again. The second one gets a link | US3.4 |
| 10 | Move the clock 31 minutes with no «وصلت» | «الرسالة ما وصلتش», and «كشف» is open | US3.5 |
| 11 | Confirm two orders on the last piece | Both confirmed. One says «مفيش مخزون كفاية» | US3.6 |
| 12 | Stop the shared number, order, open it again | The message waits with the reason, then goes out | US3.7 |
| 13 | Make the balance −51, order twice, top up 500 | Both messages go out in order, in 1 minute | US4.2 |
| 14 | Send the Paymob notice twice, and one with a wrong signature | One line of 500. The wrong one is refused | US4.3 |
| 15 | Send a reversal | −500, linked to the first line | US4.6 |
| 16 | Reveal an order in «من غير رد», with a balance of −40 and then of 100 | First the exact amount to top up, then «مؤكد · بالكشف» | US5.1, US5.2 |
| 17 | Confirm by hand in a company in «ظاهر» | «مؤكد · من المتجر» and one fee | US5.3 |
| 18 | Put the company in «قيد المراجعة» | Reveal and messages stop. The admin opens the reveal in ST-032, and it works | US5.5 |
| 19 | Save a manual order of 749 with no WhatsApp | The fee is shown first, then charged when saved | US6.1, US6.2 |
| 20 | Bring the wallet to −500 and save another | Refused, kept as a draft | US6.3 |
| 21 | Change 1 piece to 3 after the confirmation | The total and the stock change, the fee does not | US7.3 |
| 22 | Order products for 2,000.50 with bands that end at 2,000 | The higher band. With ST-199 on «أقرب جنيه», the band is chosen for the rounded amount | F-17 |
| 23 | Try to close ST-016 in «مخفي» | Refused with the reason | R-01 |
| 24 | Search the logs, events, audit, exports and search table for the phone of order 4 | Nothing | SC-007 |
| 25 | Leave the 4th order of scenario 6, and move the clock 3 days | Cancelled by itself, with no message and no fee | US3.8 |

## Numbers to measure

| What | Target | From |
|---|---|---|
| 1,000 orders answered at once, every answer twice | one fee each, balance = sum of lines | SC-003 |
| 300 confirmations of 100 pieces | 100 reserved | SC-004 |
| The product page on a slow phone profile | ready in 2.5 s | SC-002 |
| From the order to the message | under 10 s for 95% | SC-005 |
