# Contract: what happens, and what is saved together

**Used by**: Tenancy, Storefront, Ordering, Delivery, Customers, Messaging, Wallet, Operations. **Reasons**: [research.md](../research.md). It goes on from [order-flow.md](../../013-first-slice/contracts/order-flow.md) of 013, and its rules hold: each numbered block is one transaction, and nothing is sent outside inside it.

The order of locks (P-02) gets one more at the end: **order → wallet → stock → discount**.

## 1. Sign-up

| # | Step | If not |
|---|---|---|
| 1 | The market is open (ST-205), the terms in force are the ones shown, the fields are right | 409 `sign_up_closed`, `terms_changed` · 422 |
| 2 | Count the code for the phone and the connection (ST-208). Save SignUp with the hash of the code. The worker sends it by the first way that is ready (ST-207) | 429 with the time to wait |
| 3 | The right code, in time, under 5 tries | 422, the same text for each reason |
| 4 | The phone has a user → `has_account`. Otherwise make the user | |
| 5 | Lock the user row. Count the companies (ST-209) | 409 `company_limit` |
| 6 | Make the company with the steps of 002 T058, on the profile of ST-206, with no invitation. Save TermsAcceptance and OwnerMark. Empty the contact fields of SignUp | a stopped step goes on from where it was, with the same `SignUpId` |

- The answer of block 2 is the same for a phone that has an account and one that does not.
- «ما وصلش؟» is block 2 again with the next way. The old code stops.
- **Another company for a signed-in person** (`/api/me/companies`): steps 1, 5 and 6, with no code and no password. The limit is `User.CompanyLimit`, or ST-209 when it is empty.
- **A market opens** (ST-205): each SignUpInterest of it gets one message, `market_open`, and its phone is emptied.
- Step 6 crosses the two stores, so it is several transactions that can be repeated, as in 002.

## 2. The link, the steps and publishing

| Action | Together |
|---|---|
| Choose a link | A row in StorefrontHost, `reserved`. The unique host decides who gets it. 409 `link_taken` with 3 free ones |
| Save a step | The real record, and its SetupTask |
| Change the link later | The new row is `active` and primary, and the old one is `redirect` until ST-212 |
| Publish | All the needs of ST-215 are read again. Something is missing → 409 `not_ready` with the list. Approval is on → `waiting`. Otherwise the storefront is open, the host is `active`, and `store.published` |

**Change the country** (one transaction in each store, that can be repeated): only while the wallet has no line and the company has no order → otherwise 409 `market_fixed`. The new market is open (ST-205) → otherwise 409 `sign_up_closed`. Then the market, the country, the base currency and the currency of the empty wallet change, the shipping prices come from the new market, `ShippingSeenAt` is emptied, and the terms of the new market are asked.

**Documents** (ST-213) that are not all accepted:

| Asked | What is refused |
|---|---|
| before publishing | publishing, 409 `not_ready` with the list |
| before the first top-up | that top-up, 409 `documents_needed` |
| after a number of orders | by ST-243: nothing, with a reminder to the merchant and a line for the admin, or a new top-up |

Orders, messages and the store go on in each case.

The step "shipping" is done when the page of prices was opened with the prices of today (`ShippingSeenAt`).

## 3. Sending and closing an order

`Move(shipment, to, reason, lines, person or source)` is the only door. Hand, carrier (003) and courier (009) all use it.

**Delivery does not know orders.** The owner of the source gives it an `IShipmentSource`: Ordering for an order and for a return request, and later 009 for a transfer. It locks and checks the source (step 1), and does steps 4 and 5. So Ordering knows Delivery, and never the other way.

| # | Step | If not |
|---|---|---|
| 1 | The source locks its row (the Order), then Delivery locks the Shipment. For the first step: the order is confirmed or preparing, and the way is open (ST-218 for by hand) | 409 `not_confirmed`, `way_closed` |
| 2 | The step is allowed from where it is (009 FR-041), or it is a correction with a reason and the permission `orders.correct_step` | 409 `step_not_allowed` |
| 3 | Save ShipmentEvent and the Shipment. A delivery saves the quantities, and works out the cash to collect again | |
| 4 | The source moves its own state by the table of N-07 | |
| 5 | The source changes the stock: at the first «اتشحن», the reservation is `used` and the pieces leave with a movement `sale`. At «رجع», the good pieces come back with a movement `return` | |
| 6 | Publish `shipment.moved` and `order.shipped`, `order.delivered` or `order.returned`. Queue the message of ST-220 | |

- **Many orders together**: each order is its own transaction. The answer lists each one with its result. An address that is not complete is a result, not an error of the whole call.
- **The packing slip** is made when asked, through the gate, and never saved.

## 4. A problem report and an adjustment

1. The merchant sends the report: the order is charged, ST-221 has not ended, and none is open → OrderReport, `report.opened`.
2. Support answers. **Refused**: the answer is saved, `report.answered`. **An adjustment**: WalletAdjustment `waiting`. The merchant sees nothing yet.
3. Another person in finance approves → `approved`.
4. In the company store: `Wallet.Add` with the key `adjustment:{id}`, the linked line, and the part of the fee that was a gift goes back to its grant.
5. `done` with the id of the line, the report is `adjusted`, `report.answered`.

Steps 3 to 5 can stop anywhere and go on. The worker looks for `approved` ones that are not done.

## 5. A blocked number

- **Block**: only from an order whose phone the person can see now. Save BlockedNumber. Orders of that phone that still wait are held in the same transaction.
- **A new order** (013 §1 step 5): a match gives the reason `blocked_number`, first in the order of reasons, with `cancel` at the order time + ST-019.
- **A manual order**: a match gives a warning in the answer of the check before saving. The person can go on. Nothing is held.
- **Unblock**: orders still held for it are checked for the other reasons, and go on.

## 6. Deleting a shopper's data

| # | Step |
|---|---|
| 1 | «امسح بياناتي» arrives. Find the phone (N-11). Save ErasureRequest, and answer the shopper with the last date |
| 2 | For each company: hash of the phone → does it know it? If yes, ErasureStep with the number of open orders |
| 3 | An admin presses, or it runs by itself (ST-225). For each step with no open order or return: **one transaction in that company** calls every eraser, and saves the counts |
| 4 | A blocked step is tried again when its order ends (`order.delivered`, `order.returned`, `order.cancelled`, `return.finished`) |
| 5 | All steps are done → the phone is emptied, `done`. Each merchant is told about its own orders by number |

**An eraser** gets the company and what to erase, and gives back how many rows it emptied. What to erase is one of two: **a shopper** (the phone hash and the customer id), or **one order**. The second is for the nightly cleaning of cancelled orders (FR-044). It touches the rows of that order only, and never the other orders of the same phone.

It empties, and does not delete the row. A second run finds nothing and is not an error. After step 3 a check looks for the phone hash in every table of the company except BlockedNumber, whose mark stays (N-11). If it finds one, the step is not done, and the admin is told which table.

An order made after the request is a new order, with its own data.

## 7. The WhatsApp number

- **Stop**: by Meta's notice, by 20 failures in a row that are about our number and not the shopper, by the limit of the day (both in ST-240), or by hand. `StoppedAt` starts the clock of ST-181.
- **Switch** (one transaction): the old one loses `IsSending`, and the new one gets it. It is refused when the new one is not `active`.
- **Send** (013 §9 step 1): the worker takes a `waiting` row and writes the number that sends now on it. From here the row never changes its number.
- **The limit of the day**: Meta refuses because of it, or our count reaches `DailyLimit` → `stopped` with the reason `limit`. When Meta accepts again the number is `active`, but it does not send until someone goes back to it.
- **Go back**: by hand, with a reason.

## 8. Discounts

- **In the cart**: read only. The answer says the discount, or why not: `not_found`, `not_started`, `ended`, `minimum` with what is missing, `used_up`, `used_by_you` (only after the phone is typed).
- **At sending** (013 §1, after step 3): the guarded update of the counter, then DiscountUse and OrderDiscount. If it fails, nothing is saved, and the answer is 409 `cart_changed` with the new total. The browser keeps what was typed.
- **Given back**: in the transaction that cancels an order before its charge.
- **An edit after the charge** works out a percentage again from OrderDiscount. An amount stays, up to the products. The use does not change.

## 9. Card orders

| # | Step |
|---|---|
| 1 | Send the order as 013 §1, with no OrderConfirmation. Reserve the pieces. Save CardPayment `waiting` until ST-142. No pieces → 409 `cart_changed` |
| 2 | After it is saved: ask the gateway for a payment page. It fails → the shopper may pay again or choose cash |
| 3 | A notice, or the shopper comes back, or the time ends → **ask the gateway** |
| 4 | Paid: lock the order, then 013 §2 from step 3, with the moment `card` and the purpose `order_card`, which has no balance check. The pieces are already reserved |
| 5 | Time ended and not paid: order cancelled by `system`, pieces and discount released, no fee |
| 6 | «خليها دفع عند الاستلام»: ask the gateway first. Not paid → payment `converted`, then ST-180: a normal question, or confirmed with the moment `converted` |

**A payment after the end**

| The order is | Then |
|---|---|
| cancelled by the time, and the pieces are there | the discount is used again as in §8, then confirmed as in step 4, with `IsLate` |
| cancelled by the time, the pieces are there, and its code has no use left | ST-244: stays cancelled like the line below, or confirmed with OrderDiscount as it was. Then the DiscountUse stays `given_back` and the counter does not move |
| cancelled by the time, and a piece is missing | stays cancelled. The payment is `paid`, the merchant is told to return the money |
| cancelled by a person | the same as the line above |
| cash on delivery, not confirmed yet | confirmed as in step 4. The WhatsApp question is closed |
| cash on delivery, already confirmed | marked paid. No second fee. The cash to collect is 0 if it was not delivered |

**Money returned**: ask the gateway for the total returned, save one event for each reference, set `ReturnedAmount`, publish `payment.refunded`. The stock does not move.

## 10. Exchange and return

| Step | Together |
|---|---|
| Ask | The order is delivered, ST-187 has not ended, the quantities are under what was delivered and not asked before. ReturnRequest `new` |
| Accept | Exchange: reserve the new piece. Not there → the answer says so, and nothing is saved. Make the shipment, and the state follows it |
| Refuse | with a reason. The shopper gets it |
| Receive | the condition of each piece, and the stock movement `return` for the good ones |
| Finish | the money went back (way, amount, date), or the new piece was delivered |

## 11. Cases

A detector runs after its event, or once a day on `TenantDay`. It opens a case, or adds to the open one. It never changes a company. «قيد المراجعة» from a case is the action of 002 T059, with the case number in the reason.

## 12. Gifts

- **Give**: `Wallet.Add` with the type `gift`, and GiftGrant. Above ST-235 for one person in a day: §4 from step 2.
- **Spend**: inside `Charge`. By ST-184 the gift or the paid part goes first. `GiftPart` on the line, GiftUse for each grant, the one that ends first goes first.
- **End**: each night, a line `gift_ended` with what is left.

## 13. Moving a company

As N-19. During the pause a write waits up to ST-241 (30 seconds), and then answers 503 with `Retry-After`. The store app tries again by itself with the same `Idempotency-Key`, so the shopper sees only a slower button.

| Compared before the switch | |
|---|---|
| each table | number of rows |
| `Wallet`, `WalletEntry`, `OrderFee`, `StockBalance`, `Order` | sums too |

## 14. Events

Each has the base fields of 013 §6. None has a personal field.

| Event | Money | Data beyond the base | Read by |
|---|---|---|---|
| `sign_up.done`, `store.published`, `store.closed`, `store.opened` | | market | Operations, 004 |
| `shipment.moved` | | from, to, carrier kind, reason code | Ordering, 003, 004 |
| `order.shipped`, `order.delivered`, `order.returned` | | quantities, cash to collect | 005, 006, 004 |
| `shipment.return_cost` | ✅ | amount, carrier | 005 |
| `report.opened`, `report.answered` | | reason code, result | notifications |
| `wallet.adjusted`, `wallet.gift_given`, `wallet.gift_ended` | ✅ | reason code, linked line, gift part | 005 |
| `payment.received`, `payment.refunded`, `payment.disputed` | ✅ | gateway, amount, late or not | 005, 006 |
| `return.asked`, `return.accepted`, `return.refused`, `return.finished` | | kind, lines, who pays | notifications, 005 |
| `discount.used`, `discount.given_back` | | discount, amount | 004 |
| `domain.active`, `domain.failed`, `domain.certificate_ending` | | host | notifications |
| `number.stopped`, `number.switched` | | which, why | notifications to admins |
| `case.opened`, `case.closed` | | kind, score | notifications to admins |
| `review.received`, `stock_alert.sent` | | product | notifications |
| `erasure.done` | | order numbers of that company | notifications |

## 15. Services between modules

| Service | Operations | Rules |
|---|---|---|
| **Hosts** (Tenancy) | `Take(store, name)` · `Release` · `Find(host)` · `MayHaveCertificate(host)` | the last one is one read by key |
| **Discounts** (Storefront) | `Best(cart, code, phone hash)` · `Use(order)` · `GiveBack(order)` | in the caller's transaction |
| **Shipments** (Delivery) | `Make(source, lines, carrier)` · `Move` · `Of(source)` | in the caller's transaction |
| **IShipmentSource** (in the contracts of Delivery) | `LockAndCheck(source)` · `Moved(source, shipment, step)` | one for each kind of source. Delivery calls it, and uses no other module |
| **Payments** (003, with a stand-in until then) | `Start(order, amount)` · `Ask(reference)` · `IsHealthy(connection)` | never says "paid" from a notice |
| **Blocks** (Customers) | `IsBlocked(hash)` · `Block` · `End` | |
| **Gifts** (inside Wallet) | none to call. `Charge` and `Add` do it | |
| **IErasePersonalData** | `Erase(company, shopper or order) → counts` | one for each module that has a 🔒 field. Without it the build fails |
| **ILookMaker** (Storefront) | `Make(category, style, words, logo colour, turn) → look` | the same input gives the same look |

## 16. Limits on taking data out (FR-095)

They live in "Files out" of 002 §7, so every export has them: the rows of ST-194, the name and the time on the file, and an audit line. A daily job reads those audit lines and sends the owner one summary. The export of all company data has no row limit (001 FR-086).
