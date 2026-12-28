# Contract: what happens to an order, and what is saved together

**Used by**: Ordering, Inventory, Wallet, Customers, Messaging. **Reasons**: [research.md](../research.md) P-02 to P-11.

Each numbered block is **one transaction**. Everything in it is saved, or nothing is. Nothing is sent outside inside a transaction.

## 1. A shopper sends an order

Before: the prices, the shipping, the products and the storefront status are read again on the server. A difference is answered with 409 `cart_changed` and the list of differences. Nothing is saved.

| # | Step |
|---|---|
| 1 | The same `Idempotency-Key` → the first answer |
| 2 | A waiting order with the same phone hash and the same items (ST-029), and the shopper did not agree → 409 `possible_duplicate`, without the number of the other order |
| 3 | Take the number from `StorefrontCounter`. Save Order, OrderLine, OrderContact, OrderOrigin with the mode and settings time of now |
| 4 | Compare with orders cancelled before confirmation in the time of ST-027 → `ReenteredFromId` |
| 5 | Make OrderConfirmation: `held` when a reason exists (table below), otherwise `waiting` with one WhatsAppMessage row |
| 6 | Publish `order.placed` |

Limits (ST-023, ST-024) are counted before step 3. The limit is an alarm and not an exact wall: two orders in the same millisecond can pass together.

| Reason to hold | When | It ends |
|---|---|---|
| order_review | over the limits of phone, connection or device | a person releases or cancels it, or it is cancelled by itself (§4) |
| store_review | the storefront is «قيد المراجعة», and ST-032 has the messages | the admin lifts it |
| balance | the wallet is under ST-043 | a paid top-up |
| number_down | the shared number is stopped | the admin opens it |
| budget | the day is over ST-025 | the next day, or the admin raises it |

An order held for `order_review` is saved with the step `cancel`, at the order + ST-019. If the hold starts at a correction of the number, it counts from the correction. The other reasons have no step.

When a reason ends, the oldest orders go first. Each one is checked again for the other reasons.

## 2. The order is confirmed

The same block for all: the shopper on WhatsApp, a reveal, a hand confirmation, and a manual order without WhatsApp.

| # | Step | If not |
|---|---|---|
| 1 | Lock the Order row. It must be `waiting_confirmation` or `draft` | already confirmed → answer «already», change nothing |
| 2 | For a reveal or a hand confirmation: the permission, ST-021 or ST-022, the time `RevealFrom`, the daily limit ST-026, the store review (ST-032) | 403 or 409 with the reason |
| 3 | Work out the fee from the schedule of now and today's `FeeBase` | no schedule → stop, tell the admin. The order keeps waiting |
| 4 | Lock the Wallet row. Check the limit of this purpose | reveal, hand → 409 `needs_top_up` with the amount. Manual → the floor of ST-044 |
| 5 | Charge with the key `order_fee:{order id}`, also when the fee is 0. Save OrderFee | the key exists → the order was charged. Stop and tell the admin |
| 6 | For each line, by variant id: reserve, or put it in the queue | short → `StockState` = short. The order is still confirmed |
| 7 | Find or make the Customer and the address | |
| 8 | Set the state, the moment and the person. Close OrderConfirmation | |
| 9 | Publish `order.confirmed`, `wallet.order_fee_charged`, and `stock.reserved` or `stock.short`. Write the audit line | |

- **The shopper's answer has no balance check.** The order was accepted and the question was asked, so the fee may take the balance under the limit. The next messages then wait.
- For a reveal, the contact data is in the answer of the same call, after the transaction is saved.
- When a transaction is chosen by the database to stop (a deadlock), it runs again from step 1, up to 3 times.

## 3. A manual order

- Without «ابعت تأكيد واتساب»: §1 steps 3 and 4, then §2, in one transaction, with the moment `created`.
- With it: §1 as it is, with the channel `manual`. Limits of §1 do not apply, because the merchant typed it.
- Blocked by the debt floor: it is saved as `draft`, and the answer says how much to top up.

## 4. Timers

The worker asks each minute which companies have a due step, and then does one order in one transaction:

| Step | Does | Then |
|---|---|---|
| check_delivery | no «delivered» after ST-201 → `not_delivered`, opens the reveal | cancel, at sending + ST-019 |
| remind | one WhatsAppMessage `remind` | no_reply, at arrival + ST-018 |
| no_reply | opens the reveal | cancel, at arrival + ST-019 |
| cancel | cancels with no fee, by `system`. It is also the only step of an order held for `order_review` (§1) | — |

It locks the order first and reads the step again. If a later step is due too, the earlier ones are skipped.

## 5. Changes after that

| Action | Allowed | Effect |
|---|---|---|
| Cancel | before shipped | releases or ends the reservations, gives the pieces to the queue. The fee stays if it was charged |
| Restore | the shopper, until `RestoreUntil`, for an order cancelled by the shopper before confirmation | waiting again. `CancelAt` and the other times count from the first arrival. If one passed, it is done at the next run |
| Correct the number | the shopper on the order page, while waiting and under ST-200 | new hash, limits checked again, a new message. The old one no longer counts |
| Change items or address | the team, from waiting (only what they may see) to before shipped | lines, totals and reservations change. `OrderFee` does not |
| Release | the team, for `order_review` | its step is emptied, and the other reasons of §1 are checked again |

## 6. Events

Each has Id, record, time, legal entity, branch, storefront, person and `ConfigAt`. None has a personal field.

| Event | Money | Data beyond the base | Read by |
|---|---|---|---|
| `order.placed` | | channel, governorate, totals, currency | notifications, 003, 004 |
| `order.confirmed` | | moment, totals | 003, 004, 005, 006, 009 |
| `order.changed` | | what changed: items, address, totals | 003, 004 |
| `order.cancelled` | | before or after the charge, reason code | Inventory queue, 003, 004 |
| `order.restored`, `order.released` | | | 004 |
| `wallet.order_fee_charged` | ✅ | base, band, moment, schedule version | 005, 006 |
| `wallet.topped_up`, `wallet.top_up_reversed` | ✅ | method, payment fee, first line | 005, Messaging (sends what waits) |
| `stock.moved` | | variant, location, quantity, on hand after | 003, 005, 007 |
| `stock.reserved`, `stock.short`, `stock.released` | | variant, quantity, source | store pages, 003 |
| `product.changed` | | product id | store pages, 003 |

## 7. Services between modules

| Service | Operations | Rules |
|---|---|---|
| **Catalog** | read variants with price, state and weight · read products of a page | |
| **Inventory** | `Reserve(source, lines)` · `Release(source)` · `Change(source, lines)` · `Available(variants)` | in the caller's transaction. It sorts the variants itself |
| **Customers** | `FindOrMake(person, address)` · `HashPhone(text)` | the hash is made in one place only |
| **Wallet** | as in [002 §6](../../002-erp-foundation/contracts/module-services.md), with the purposes `order_answer`, `order_reveal`, `order_manual` | |
| **Fees** (in Ordering) | `FeeFor(base, channel, storefront, time)` | one place. The form, the reveal, the wallet page and the charge all call it |
| **WhatsApp** | `Queue(purpose, source, key, language)` · events `message.arrived`, `message.failed`, `message.answered` | the caller never gets the phone back |

Each one gets its stand-in in `tests/Kits/ModuleTestKit/StandIns.cs`, in the task that builds it.

## 8. Rules when a setting is saved

| Rule | Refuses |
|---|---|
| R-01 (010) | closing ST-016 while an order could never be confirmed. It starts with this feature |
| R-07 | closing cash on delivery while it is the only way to pay (001 FR-040) |
| R-08 | times in the wrong order: ST-017 < ST-018 < ST-019, and ST-201 < ST-019 |
| R-09 | bands that are not in rising order, or a last band that has an end |

## 9. Sending on WhatsApp

1. The worker takes a `waiting` row, sets `sending`, and saves.
2. It reads the contact through the gate with the purpose «confirmation message», and calls Meta.
3. It writes `WhatsAppRoute`, then `sent` with the id. In that order, so an answer always finds its company.
4. After a break between 2 and 3, nobody knows if the message left. It is sent once more. The shopper may see it twice, and the fee is still one.

A `delivered`, `read` or `failed` notice only moves the state forward (P-09).
