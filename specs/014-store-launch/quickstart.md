# Quickstart: proving that the store launch works

**There is no code yet.** This is the target of the build. Prepare the system as in the [013 quickstart](../013-first-slice/quickstart.md), with the same sample company «لمسة» and the same test clock.

Stand-ins on the developer machine: Meta (messages, notices, a stopped number, the cost of a day), Paymob, Kashier, a DNS that answers what the test tells it, and Caddy's question about certificates. The small development page of 013 gets buttons for each. The contracts are [launch-api.yaml](contracts/launch-api.yaml) and [launch-flows.md](contracts/launch-flows.md).

## Automatic checks

```powershell
dotnet test
```
```powershell
npm --prefix web run e2e
```

The table rules can be tried alone, on a LocalDB instance of its own (SQL Server 2025). From Git Bash, with `sqlcmd` in the path: `bash tests/Trials/LaunchSchema/run.sh '(localdb)\LaunchTrial'`. It drops and makes the database `ErpTrial_Launch` only.

Scenarios 68 to 78 were added after the analysis of 28 December. They sit in the table of their release, so the earlier numbers did not change.

## Release A

| # | Do | Expect | Proves |
|---|---|---|---|
| 1 | Open ST-205 with no terms, then add terms and open it | Refused, then open | FR-001, R-10 |
| 2 | Sign up with a new phone and the right code | A company, a store in «لسه بيجهّز», a wallet, step 1 | US1.1 |
| 3 | Press «ما وصلش؟», then type the first code | The second way is used. The first code is refused | US1.2 |
| 4 | Sign up with a phone that has an account | The same page as any phone. After the code: «عندك حساب» | FR-003 |
| 5 | Ask for a 6th code in one day | Refused with the time to wait | FR-003 |
| 6 | Stop at step 5, sign in from another device | Step 5, with everything typed | US1.3 |
| 7 | Type a link that is taken | Three free ones | US1.4 |
| 8 | Publish with no shipping price seen, then with everything | The list of what is missing, then the store opens on another phone | US1.7, US1.5 |
| 9 | Open the link of a store that is not published | «المتجر ده لسه بيتجهّز», with no name and no products | US1.6 |
| 10 | Set ST-205 to «بموافقة الأدمن», refuse one | The merchant reads the reason | US1.8 |
| 11 | Open the sign-up page of a closed market | It says so, and takes a phone for later. No account | US1.9 |
| 12 | Change the link, open the old one, and take it from another store | It goes to the new one. Taking it is refused for 90 days | FR-006 |
| 13 | Leave a store for 1 day, 90 days and 14 more | One reminder, one warning, then the link is free. What was typed is there | FR-014 |
| 14 | Send an order by hand while ST-218 is closed, then open it | The way is not there, then «اتشحن», the message and the link | US2.1, FR-020 |
| 15 | Try to send an order that waits for confirmation | No button, and the API refuses | US2.2 |
| 16 | Deliver one piece of two | «اتسلّم جزئيًا», the cash to collect is lower, the fee is the same | US2.3 |
| 17 | Return a parcel with one good piece and one bad | One piece back in stock, the cost saved | US2.4 |
| 18 | Send 10 orders, 2 with a bad address | 8 sent, 2 listed | US2.5 |
| 19 | Mark one delivered by mistake and correct it | Two lines, with a reason | Edge case |
| 20 | Send an order with a carrier stand-in | The same steps move by themselves on the same screens | US2.6 |
| 21 | Report a double charge. Approve it with the same admin, then with another | Refused, then +15 in the wallet and on the order | US3.1 to US3.3 |
| 22 | Stop the worker between the wallet line and «done», start it again | One line of +15 | N-09 |
| 23 | Refuse a report about a parcel refused at the door | The merchant reads the reason. The fee stays | US3.4 |
| 24 | Block a number, order from it, wait for ST-019 | No message, no fee, ends by itself | US3.5 |
| 25 | Unblock it while an order waits | The message goes out | US3.6 |
| 26 | As support, open the customer data of a confirmed order and of a waiting one | 30 minutes, and a closed button | US4.2, US4.3 |
| 27 | Change a fee band from a future date | Old, new, and the last 30 days with both | US4.4 |
| 28 | Start five different admin actions, one with no reason | One dialog. The one with no reason cannot be sent | US4.1 |
| 29 | Put a company in «قيد المراجعة» | Messages stop as in ST-032, the store stays open, the merchant reads the reason | US4.5 |
| 30 | As support, open a wallet and try to approve an adjustment | Reading and asking work. Approving is refused | US4.6 |
| 31 | Send «امسح بياناتي» with one delivered order and one on its way, in two stores | One waits for its order. Then both are empty | US5.1, US5.2 |
| 32 | Send it with no phone in the notice, and no message it answers | A link, then a message to that phone, then the request | FR-047 |
| 33 | Search the lists, exports, messages, logs and events for the name, phone and address of the last deletion | Nothing | SC-005 |
| 34 | Stop the main number with 20 messages waiting and one in `sending`. Move 30 minutes | 20 leave from the standby number, oldest first. The one in `sending` does not go twice | US5.3 |
| 35 | Cancel an order before confirmation and move 90 days | The contact is empty, and the counts are the same | US5.4 |
| 68 | Publish a new version of the terms with a date, and sign in as an old owner after it | The question comes at the sign-in. The store stays open | FR-004 |
| 69 | Sign in with an account that owns a company, open another, then let the admin allow two | Refused, then opened with no new code | FR-005 |
| 70 | Change the country before the first wallet line, then after it | The currency, prices and terms change. Then it is refused | Edge case |
| 71 | Ask for a document before publishing, before the first top-up, and after 10 orders | Publishing is refused. The top-up is refused. A reminder only, and the store stays open | FR-007, ST-243 |
| 72 | Save a product with a forbidden word, twice | Saved both times. One open case, which closes only with a reason | FR-008 |
| 73 | One phone has an old cancelled order and a delivered one. Move 90 days | Only the cancelled one is empty | FR-044 |
| 74 | Delete the data of a shopper whose number is blocked | The request ends, and the number is still blocked | FR-045, N-11 |
| 75 | Type a manual order for a blocked number | A warning, and it can be saved | FR-032 |
| 76 | Let the main number reach its limit for the day | It stops with the reason `limit`, and the standby one sends after ST-181 | FR-046, ST-240 |

## Release B

| # | Do | Expect | Proves |
|---|---|---|---|
| 36 | Change colours, leave, come back, save, restore | Asked first. The old look comes back exactly | US6.1, US6.3 |
| 37 | Choose a button colour of 1.6 to 1 | Refused, with the nearest colour | US6.2 |
| 38 | Write a phone number in a page | Refused with its place | US6.5 |
| 39 | Add a domain with one record, then both | Which one is missing, then «آمن» | US6.4 |
| 40 | Claim one domain from two stores | The one with its own TXT record gets it | N-04 |
| 41 | Close the store until Sunday, move the clock | Closed page, waiting orders go on, opens by itself | US6.6 |
| 42 | Use EID10 on 749 | −75, total 724 with shipping 50, fee on 674 | US7.1 |
| 43 | Use LAMSA100 on 749, a used phone, and an ended code | A reason for each, before sending | US7.2, US7.4 |
| 44 | Two shoppers send at once with the last use of a code | One gets it. The other sees the new total, and what was typed is there | US7.3 |
| 45 | Cancel an order with a code before confirmation | The use is free again | US7.5 |
| 46 | Pay by card, with the notice sent twice | One fee, «مدفوع بالكارت» | US8.1 |
| 47 | Come back from the gateway without paying. Wait 30 minutes | Pay again or cash. Then ended, no fee, pieces free | US8.2 |
| 48 | Pay after the end, with pieces and without | Confirmed. The other: «اتدفع بعد ما الطلب اتلغى», no fee | US8.3 |
| 49 | Change to cash, confirm on WhatsApp, then the payment arrives | Paid, one fee, nothing to collect | N-14 |
| 50 | Return part of the money in the gateway | The amount and the date | US8.4 |
| 51 | Pay with a test connection | «تجربة», no fee, not in the reports | FR-072 |
| 52 | Break the connection to the gateway and open the checkout | No card, cash stays, the merchant is told | US8.5 |
| 53 | Ask for an exchange, accept it with the new piece missing, then with it there | The merchant is told. Then a shipment, and no new fee | US9.1, FR-082 |
| 54 | Open the order on day 15 | No button, and the date it ended | US9.2 |
| 55 | Refuse a request with no reason, then with one | Refused, then the shopper reads it | US9.3 |
| 56 | Receive a returned piece, write how the money went back | The order shows both. The fee stays | US9.4 |
| 57 | Close ST-186 and record a request by hand | The same record and the same steps | US9.5 |
| 58 | Make one case of each kind | One open case each, and nothing stopped | US10.1, US10.2 |
| 59 | Give a store a WhatsApp cost over 25% of its fee for 7 days | It is listed with both numbers | US10.3 |
| 60 | Take back two top-ups of one company | It is in the review list with both lines | US10.4 |
| 61 | Give 50, then 60 more on the same day by the same person | The first is there. The second waits for another person | US10.5, FR-092 |
| 62 | Stop the worker in each step of a move | The company is where it was, or in the new place. Never both | US10.6 |
| 77 | Pay late for an order whose code has no use left, with both values of ST-244 | Stays cancelled, and the merchant is told. Then: confirmed with its discount, and the counter does not move | FR-071 |
| 78 | Export more rows than ST-194, then a small file | Refused. The small one has the name and the time, and the owner gets one summary | FR-095 |

## Release C

| # | Do | Expect | Proves |
|---|---|---|---|
| 63 | Rate a delivered product, twice | One review, hidden until it is approved | US11.1, US11.2 |
| 64 | Leave a phone for a size, add stock | One message, then no phone in the table | US11.3 |
| 65 | Let 4 people wait for one size and open the product | «تنبيهات لما يرجع: 4», no names or numbers | US11.4 |
| 66 | Import 42 rows, 3 bad, one picture link to an address inside the network | 39 drafts, 3 to download, the picture refused | US12.1, US12.2, N-21 |
| 67 | Change 30 prices by 10% | Old and new first. Old orders the same | US12.3 |

## Numbers to measure

| What | Target | From |
|---|---|---|
| 200 sign-ups at once, 20 for one link | one gets the link, 0 companies twice or in part | SC-003 |
| First message from the standby number | under 5 minutes after ST-181 | SC-006 |
| 100 shoppers, a code with 50 uses | exactly 50 | SC-007 |
| 500 card payments, each notice twice, some late | one fee for each paid order, 0 unpaid confirmed | SC-008 |
| Moving 100,000 orders while shoppers order | the same count and balance. The pause is under 30 seconds | SC-009 |
| Caddy's question | under 10 ms at the server for 95% | N-05 |

Four more are checked by tests on every run: everything typed is there on another device (SC-002), no adjustment without two people and a wallet line while ST-045 is on (SC-004), each of ST-205 to ST-244 on and off in a test company (SC-011), and all scenarios in both languages, on both sizes, with the AA check (SC-012).

SC-001 and SC-010 need people, not a script: 10 merchants who never saw the system, and one support person.
