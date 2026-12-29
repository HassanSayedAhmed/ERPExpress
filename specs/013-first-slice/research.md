# Research: First build slice (013)

**Date**: 2026-12-28 · **Spec**: [spec.md](spec.md) · **Plan**: [plan.md](plan.md)

The base choices (T-01 to T-29 in [002](../002-erp-foundation/research.md), C-01 onward in [010](../010-configuration-engine/research.md)) hold here and are not repeated. This file has only what the slice adds.

## Summary

| # | Subject | Choice | Hard to change later? |
|---|---|---|---|
| P-01 | New modules | Catalog, Inventory, Customers, Ordering, Storefront. WhatsApp goes in Messaging, top-up in Wallet | medium |
| P-02 | Confirmation in one step | One database transaction, with a fixed order of locks | **hard** |
| P-03 | Stock | A balance row with a guarded update, movements that never change, a queue of reservations | **hard** |
| P-04 | Customer data on an order | A separate table, always encrypted, beside the order | **hard** |
| P-05 | Matching a phone | Keyed hash, with a different key for each company | **hard** |
| P-06 | Order state and its labels | One state on the order. The labels are worked out | medium |
| P-07 | The WhatsApp question and its timers | One row for each order with the next step and its time | medium |
| P-08 | Answers from WhatsApp and Paymob | Save first, then work. A small route table finds the company | medium |
| P-09 | When a message counts as arrived | "delivered" or "read" | easy |
| P-10 | Top-up | The balance changes only after Paymob is asked again, server to server | easy |
| P-11 | Fee schedule | Read from settings at the charge moment, copied on the order | medium |
| P-12 | Variants | A row for each combination, with a key that makes it unique | medium |
| P-13 | Places | One platform list with codes: governorate, then city or area | medium |
| P-14 | Store app | Angular with server rendering, one fixed inner host | easy |
| P-15 | Trial of the tables | 39 rules, two races and a size test on SQL Server 2025 | — |

---

### P-01 Modules

- **Decision**: `Catalog` (cat), `Inventory` (inv), `Customers` (cus), `Ordering` (ord), `Storefront` (web). `Messaging` gets WhatsApp and `Wallet` gets top-ups.
- **Why**: 007 completes the catalogue and the stock, 008 completes customers and orders. If one module held all of it, both features would change the same code.
- **Rejected**: one "Store" module. Faster now, but 007 would have to split it.
- Ordering calls Inventory, Wallet and Customers through their contracts. None of them knows about orders: they get a source kind and an id.

### P-02 Confirmation in one step

- **Decision**: state, reservation, fee, wallet line, customer and events are saved in one transaction. Locks are always taken in this order: **order → wallet → stock rows by variant id**.
- **Why**: a half-confirmed order would show the customer's data with no fee, or take a fee with no order. A fixed order of locks means two confirmations cannot wait for each other for ever.
- The second confirmation finds the order already confirmed and changes nothing. Behind it, two unique keys hold the rule in the database: one `OrderFee` for each order, and the charge key `order_fee:{order id}`.
- All of these tables are in the same company database (T-04), so one transaction is possible.
- Nothing is sent inside the transaction. Messages are rows that the worker sends.

### P-03 Stock

- **Decision**:
  - `StockBalance` has on hand and reserved. Available is worked out by the database.
  - Reserving is one guarded update: it adds to reserved only if enough is available. No row changed means there is not enough.
  - A line that finds no stock is a reservation in the state «waiting». New stock goes to the oldest one.
  - `StockMovement` changes only what is on hand. A reservation is not a movement.
- **Why**: the trial had 8 sessions asking 320 times for 100 pieces. Exactly 100 were given.
- **Rejected**: counting the movements each time (slow, and two can pass at once); reserving at the order (a wave of fake orders would empty the store).
- Quantity has 4 decimals from the start, because 007 brings units such as kilos.

### P-04 Customer data on an order

- **Decision**: name, phones, email, district, street, landmark and note are in `OrderContact`, one row for each order. The app encrypts each field, before and after the confirmation. Governorate and city stay on the order.
- **Why**:
  - T-14 asks for encryption while the order waits. Keeping it after that needs no rewrite at the most critical moment, and has one rule in place of two.
  - A query on orders cannot show a phone by mistake, because it is not in that table.
  - Deleting personal data (001 FR-081) empties one row. The order, the fee and the numbers stay.
- **Cost**: no search by name or street of an order that waits. That is also the rule (001 FR-013). After the confirmation, the search uses the customer record.
- An encrypted field is about 150 characters longer than its text, so the columns are wider than the form.

### P-05 Matching a phone

- **Decision**: the phone is first written in one form (+201…), then hashed with a key that is outside the database and mixed with the company's number.
- **Why**: a plain hash of a phone can be guessed in minutes, because there are few phones. With a key for each company, nobody can compare the customers of two companies.
- **Cost**: a limit that covers all stores together (one phone in 5 stores) cannot be read from these hashes. ST-023 counts in one company. The hash is deleted with the personal data.
- Losing the key breaks duplicates and limits, not orders. It is backed up with the other keys (`Secrets:KeyFolder`).

### P-06 Order state

- **Decision**: `Order.State` has the nine states of 008 FR-002 and nothing else. «من غير رد», «في الانتظار», «الرسالة ما وصلتش», «مؤكد · بالكشف» and the like are read from `OrderConfirmation.State`, `HoldReason` and `ChargeMoment`.
- **Why**: X-06 and Y-01 in the analysis came from two lists of states that did not agree.
- The database refuses a confirmed order with no charge, and a cancelled order that does not say who cancelled it.

### P-07 Timers

- **Decision**: `OrderConfirmation` keeps the next step and its time. The worker asks every minute which orders are due, and does one step in one transaction, after a lock on the order.
- **Why**: a planned job for each order has to be found and cancelled when the shopper answers. One that is forgotten cancels a confirmed order. Here the answer just empties the next step.
- When the server was off for 5 hours, the next run does what is due now and does not send an old reminder: if the time of the later step has come, the earlier ones are skipped.
- The settings (ST-017 to ST-020) are read at the order's settings time, so a change does not move the timers of orders already made.

### P-08 Answers from outside

- **Decision**: the webhook checks the signature, saves the body in `WebhookInbox`, and answers at once. The worker does the rest.
- **Why**: Meta sends again for up to 7 days when it gets no good answer, and says that notices can come late, twice and out of order [1]. A slow answer makes it worse.
- The number is shared by all companies, so the notice does not say whose order it is. `WhatsAppRoute` links the message id to the company, and `TopUpRoute` links the payment order to it. Both are in the platform store with no customer data.
- An answer is matched by the id of the message it answers, not by the phone. Meta says the phone may be missing from the notice [2]. The button text comes back as the label [2], so the label is mapped to its action for each template and language.
- The body can hold a phone, so it is encrypted, and emptied when the work is done.

### P-09 When a message counts as arrived

- **Decision**: "delivered" or "read". Meta may skip "delivered" when the message is read at once [3]. The state only moves forward: a late "sent" changes nothing, and a "delivered" after a "failed" wins, because the shopper has the message.
- "failed" has one broad code for several reasons (not on WhatsApp, blocked, and others) [4]. So the merchant sees «الرسالة ما وصلتش», and not a reason we do not know.

### P-10 Top-up

- **Decision**: the notice from Paymob is a signal only. The app checks the signature, then asks Paymob for the payment, and compares the amount, currency and state before adding anything.
- **Why**: the signature covers a fixed list of fields. Our own reference is not one of them [5]. The payment order id is, so that is what finds the top-up.
- The wallet line uses the key `top_up:{payment id}`, and a reversal `top_up_back:{payment id}`. The same notice twice changes nothing.
- A top-up still open after its time is asked about once more before it becomes «انتهى».
- **To check in the test account**: how a reversal from the bank is reported. The pages we read show refund and void only. Until then the admin can also record it by hand.

### P-11 Fee schedule

- **Decision**: bands are a setting (ST-033, ST-034), read at the charge moment. `OrderFee` keeps the band, base, amount, schedule and version.
- **F-17**: a band has only its upper end. The next one starts right after it, so no amount falls between two. ST-199 can round the base before the band is chosen. The base that is saved is the real one.
- `Order.FeeBase` is worked out from the totals of today. `OrderFee.Base` is the one that was charged. An edit after the confirmation changes the first and never the second.

### P-12 Variants

- **Decision**: one row for each combination. `ChoiceKey` holds the ids of its values in order, and is unique in the product. A product with no options has one variant with an empty key.
- **Why**: orders, stock, barcodes and connected stores (003) all point to one thing, the variant, also for a simple product.

### P-13 Places

- **Decision**: a list in the platform store with codes, two levels, the same one 009 FR-002 needs. The order keeps the code. A city that is not in the list is typed, and kept as text.
- Egypt starts with its 27 governorates. The list of cities is prepared in the build and checked by a person.

### P-14 Store app

- **Decision**: `web/projects/storefront`, Angular with server rendering in Node.
- Angular's server checks the host name against a fixed list [6]. Our stores have new hosts every day. So Caddy sends every store to the app under one inner name, and puts the real host in its own header, which it always overwrites. The API finds the store from it (`StorefrontHost`).
- Pages for the shopper are kept in memory by store, language and version, for up to 1 minute (stock) or until a change. The cart lives in the browser. The server prices it again at checkout.
- Pictures are resized to a few widths when they are uploaded.

### P-15 Trial of the tables

`tests/Trials/SliceSchema/`, 2026-12-28, SQL Server 2025 Express (LocalDB 17.0.4025.3) on a developer machine. The trial builds the tables of [data-model.md](data-model.md) by hand, with the company wall.

| Test | Result |
|---|---|
| 42 cases, right and wrong data | 42 as expected |
| 320 requests from 8 sessions for 100 pieces | 100 given, reserved 100 of 100 |
| 40 orders, each charged by 8 sessions at once | 40 lines, balance equals the sum |
| Size of an order with 2 lines, contact and confirmation | 2.55 KB, so 1 million orders take about 2.5 GB, without events and audit |
| 300,000 orders, 300 companies: first page of waiting orders | 0.3 ms |
| the same: orders of one phone in the last hour | under 0.1 ms |
| the same: which companies have a due timer | 4 ms |

What it changed in the design:

- **An order over the limits ends by itself** (F-26, decided on 28 December). The rule of the held message now asks for its end, and three cases check it.
- **The base of the fee**: the first draft kept it on the order with a rule that it fits the totals. An edit after the confirmation would have been refused. Now it is worked out, and the charged base is on `OrderFee` (P-11).
- **An order whose message never arrived**: the first draft allowed a reveal time only after an arrival. Closing such an order would have been refused.
- **Two businesses with one phone** (008) are allowed. Two persons are not.

What it does not show: speed on the real server, and EF Core's own queries. The tasks measure both.

## Gaps found in the specs

| # | Gap | What the slice does | Where |
|---|---|---|---|
| G-1 | Which products show in which store, when a company has two | all in all. A table of exceptions can be added later | F-22 |
| G-2 | "امسح بياناتي" is matched by the phone (001 FR-081), and Meta may leave the phone out of the notice | not in the slice. The feature must match by message id too | F-23 |
| G-3 | The number of resends, the wait between them, the 30 minutes of "not arrived", and the life of a Fawry code were in the drawings and not in the catalogue | new settings ST-200, ST-201, ST-202 | catalogue |
| G-4 | No time limit for keeping the hashed connection and device | ST-203, 30 days | catalogue |

## Sources

Read on 28 December 2026.

1. [WhatsApp webhooks overview](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/overview)
2. [WhatsApp button notices](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/messages/button)
3. [WhatsApp status notices](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/messages/status)
4. [WhatsApp error codes](https://developers.facebook.com/documentation/business-messaging/whatsapp/support/error-codes)
5. [Paymob transaction callback and its signature](https://developers.paymob.com/paymob-docs/developers/webhook-callbacks-and-hmac/hmac/hmac-transaction-callback)
6. [Angular server options](https://angular.dev/api/ssr/AngularAppEngineOptions)

Not confirmed from a page we read, so the first task that uses it checks it: the name of Meta's signature header, and Paymob's call to ask about a payment.
