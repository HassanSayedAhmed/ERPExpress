# Research: Store launch (014)

**Date**: 2026-12-28 · **Spec**: [spec.md](spec.md) · **Plan**: [plan.md](plan.md)

The base choices (T-01 to T-29 in [002](../002-erp-foundation/research.md), C-01 to C-16 in [010](../010-configuration-engine/research.md), P-01 to P-15 in [013](../013-first-slice/research.md)) hold here and are not repeated. This file has only what this feature adds.

## Summary

| # | Subject | Choice | Release | Hard to change later? |
|---|---|---|---|---|
| N-01 | Modules | Two new ones, Delivery and Operations. The rest joins the modules of 013 | A | medium |
| N-02 | Sign-up | One row before the company exists. The company is made only after the right code | A | medium |
| N-03 | Terms | The text is a setting with a date. An acceptance points to that exact value | A | easy |
| N-04 | Store link | One table of hosts for free links, old links and domains | A | **hard** |
| N-05 | Certificates | One wildcard certificate for free links, on-demand ones for own domains | A | easy |
| N-06 | The look | Made by our own rules. No outside AI service | A | easy |
| N-07 | Shipment | The table that 009 will complete, from the first parcel sent by hand | A | **hard** |
| N-08 | Work of the platform team | In the platform store, with read copies fed by events | A | medium |
| N-09 | Adjustment by two people | Asked in the platform store, added in the company store, with one key | A | medium |
| N-10 | Blocked number | A keyed hash in Customers, and one more reason to hold a message | A | easy |
| N-11 | Deleting a shopper's data | One request, one step for each company, and every module must say how it deletes | A | **hard** |
| N-12 | Standby number | Its own Meta portfolio. Only messages that never left can move | A | medium |
| N-13 | Discounts | A counter with a guarded update, and one line for each use | B | medium |
| N-14 | Card orders | The order waits for its charge moment. A notice is a signal, the gateway's answer decides | B | medium |
| N-15 | Exchange and return | One request record. The parcel is a shipment of N-07 | B | easy |
| N-16 | Cases | One table, one open case for each company and kind | A for two kinds, B | easy |
| N-17 | Cost of WhatsApp | Meta's daily cost, shared by the number of messages of each store | B | easy |
| N-18 | Gift balance | Grants with what is left of each, spent by end date | B | medium |
| N-19 | Moving a company | Copy while it works, then a short pause behind a gate in the database | B | **hard** |
| N-20 | Reviews and stock alerts | In Storefront. The alert is a marketing message for Meta | C | easy |
| N-21 | Pictures from links | Fetched by the worker, from public addresses only | C | easy |
| N-22 | Trial of the tables | See the results in N-22 | A | |

---

## Release A

### N-01 Modules

- **Decision**: a new module `Delivery` (schema `dlv`) and a new module `Operations` (platform store only). The other parts go where their data already is:

| Module | Gets |
|---|---|
| Tenancy | sign-up, acceptance of terms, documents, hosts and domains, moving a company |
| Storefront | look, pages, menus, discounts, reviews, stock alerts |
| Ordering | card payment, exchange and return, sending many orders |
| Customers | blocked numbers |
| Messaging | sender numbers, cost of WhatsApp, new message purposes |
| Wallet | gift balance, adjustments |
| Delivery | shipments and their steps |
| Operations | problem reports, cases, deletion requests, notes, the daily numbers of companies |

- **Why**: 009 is a large feature, and its shipment must not start life inside Ordering. The platform team's work reads from all modules, so it is a module at the end of the list, and nothing depends on it.
- **Rejected**: a "Launch" module. It would hold parts of eight subjects, and each later feature would have to take its part out.

### N-02 Sign-up

- **Decision**:
  - `SignUp` holds what the person typed and the code, before there is a user or a company. The password is hashed at once.
  - After the right code: the phone has a user → the answer is «عندك حساب» and the sign-in page. Otherwise the user is made, and the company with the steps of 002 (T058).
  - `Tenant.SignUpId` is unique, so a repeated step finds the same company.
  - The number of companies of one person (ST-209) is counted under a lock on the user row. A person who has an account opens another company after signing in, with no code. Without this, the limit could never be more than one, and a team member of one store could not open their own.
  - What the merchant types in the eight steps is saved in the real records of the company. The state of each step is a `SetupTask` of 002. There is no second copy.
- **Why**: a company made before the code would let anyone fill the database with empty companies. The code comes first, and the phone is known only to the one who holds it.
- **Limits of ST-208** are one counter row for each phone and day, and for each connection and day, with a guarded update. Two requests at once cannot both take the last one.
- An unproved sign-up is deleted after 24 hours (ST-238). It is personal data of someone who never became a customer.
- **The code on WhatsApp** uses Meta's authentication template. Its text is fixed by Meta, and we choose only the language and the end time [1]. So the drawn message text cannot be used, and the store voice does not apply to it.
- **Rejected**: making the user first with a "not proved" state. Every other query on users would have to remember it.

### N-03 Terms

- **Decision**: the text of the terms is the value of ST-210, for each market, in Arabic and English, with a start date and the date from which old merchants are asked. `TermsAcceptance` keeps the id of that value.
- **Why**: a value of 010 is never edited, has a date, a person and a reason, and stays readable. A second table with versions would repeat it.
- FR-001 (sign-up cannot open before the terms) is a named rule on the settings, R-10.

### N-04 Store link

- **Decision**: `StorefrontHost` of 002 holds every host that opens a store: the free link, an old link that redirects, and an own domain. The host is unique on the platform, in one table, for shared and dedicated databases.
- A free link has the state `reserved` from the moment it is typed until the store is published. A change makes a new row, and the old one becomes `redirect` until the time of ST-212. A link given up becomes `released`, and the next store takes that row with a guarded update.
- **Own domains wait in another table**, `DomainClaim`. If a claim took the host at once, anyone could type `lamsa.com` and block its real owner. Several stores may claim one host. The first one whose records are found gets the row.
- The two records are: one that points to our server, and a TXT record with the token of this claim. The first alone is not enough: it stays there after a store removes the domain.
- **Rejected**: the link only on `Storefront.Slug`. That table is in the company store, so it cannot be unique across databases. `Slug` stays as a copy for display.

### N-05 Certificates

- **Decision**: one wildcard certificate for `*.{platform domain}`, and an on-demand certificate for each own domain.
- **Why**: Let's Encrypt gives at most 50 new certificates in 7 days for one registered domain [2]. All free links share our domain. With one certificate for each, the 51st merchant in a week would have a store that does not open. A wildcard needs the DNS challenge, so our DNS provider must be one that Caddy supports [3].
- Caddy asks us before it makes an own certificate, and wants an answer in a few milliseconds with no DNS lookup [4]. So the ask is one read of `StorefrontHost` by its key, and says yes only for `active`.
- **The state of a certificate is measured, not reported**: the worker opens each own domain once a day and reads the end date. Caddy renews when a third of the time is left [5]. When less than a quarter is left, the merchant and the admin are told. The names of Caddy's own events were not found in the pages we read, so nothing depends on them.

### N-06 The look

- **Decision**: our own rules make the look. The category and the style choose a base. The main colour comes from the logo, and with no logo from words in the description. Fonts come from a short list of pairs with Arabic. The result goes through the contrast check, which moves a colour until it passes. «اعمل واحد تاني» takes the next result.
- **Why**: it costs nothing for each merchant, answers at once, gives the same result for the same input, and the text of the merchant does not leave our server.
- **Cost**: the description has a small effect. The rules read known words, not meaning. If the test of SC-001 shows that merchants want more, another maker can sit behind the same interface (`ILookMaker`), and the contrast check stays ours.
- A look is one JSON body with a version. Saving makes a new version and points the store at it. Changes that are not saved live in the browser only.

### N-07 Shipment

- **Decision**: `Shipment`, `ShipmentLine` and `ShipmentEvent` in the new module Delivery, with the 19 statuses of 009 from the first day. Shipping by hand is a carrier kind, `by_hand`.

| Merchant presses | Status of 009 | Order state |
|---|---|---|
| اتشحن | 10 خرجت للتوصيل | shipped |
| اتسلّم · اتسلّم جزئيًا | 11 | delivered |
| ماتسلّمش (with a reason) | 12 | shipped |
| هنحاول تاني | 13, then 10 | shipped |
| رجع | 17 | returned |

- **Why**: 003 and 009 then add carriers and not a second history. The order page, the messages and the reports read one table.
- The order moves because the shipment says so (008 FR-002). Delivery calls the owner of the source in the same transaction (`IShipmentSource`), so it does not know orders. `shipment.moved` is published for the others.
- A correction is a new event that points to the wrong one. Nothing is edited.
- The link for the shopper must be on the site written on the carrier's item in ST-219, or on a site of ST-228. Otherwise a fake store could send its shoppers to any page. So only the admin writes the site of a carrier. A name that the merchant adds has no site.

### N-08 Work of the platform team

- **Decision**: what the platform team works on is in the platform store: problem reports, documents, cases, deletion requests, adjustments. Numbers of companies come from `TenantDay`, a read copy fed by events, one row for each company and day.
- **Why**: the companies are in several databases. A list that asks each one is slow, and stops when one is down.
- "Similar companies" = the same market and business type, in the same band of confirmed orders. With fewer than 5 (ST-242), the page says «مفيش شركات كفاية للمقارنة» and shows no number.
- A problem report is written by the merchant and read by the platform, so it is in the platform store too, with the company on each row. The API filters it like the invitation of 002.
- **Finding an order** needs the company and the number, because numbers repeat between stores. One query on that company's store. **Finding a top-up** by its reference reads `TopUpRoute`. The reference is unique in a company only, so the answer can be a short list.
- **The customer data of one order** (001 FR-052): `OrderViewGrant` has the person, the order, the reason and the end. The gate of 010 reads it (line 6 of its table). A support grant of 002 opens a company, and never this data.

### N-09 Adjustment by two people

- **Decision**: `WalletAdjustment` in the platform store: asked by, amount, reason, report → decided by → added to the wallet with the key `adjustment:{id}` → done. The database refuses the same person twice.
- The two stores cannot share a transaction (T-04). If the server stops between the wallet line and «done», the next run adds nothing, because of the key, and writes «done».
- While ST-045 is off, one person is enough, and the row says that no second was needed.

### N-10 Blocked number

- **Decision**: `BlockedNumber` in Customers holds the keyed hash of P-05, the order it came from, the reason and the person. A new order whose hash matches is saved with its message `held`, reason `blocked_number`.
- **A held message has no timer in 013**, and the database enforces it. This order has to end by itself (Principle IV), so this one reason may have the step `cancel`, counted from the order. The rule in the database is widened for it alone.
- After «شيل الحظر» the other reasons are checked, and the message goes out.
- FR-033 (a block for the whole platform) has a setting, ST-223, that cannot be opened. No table is made for it before L-05. The hashes of P-05 cannot serve it, because each company has its own key, and that is on purpose.

### N-11 Deleting a shopper's data

- **Decision**:
  1. The request keeps the phone, encrypted, until it is done. Then it is emptied. The admin never sees it.
  2. The worker works out the hash of the phone for each company and looks for it. That is one index read for each company, about 1,400 in all.
  3. Each company found is a step with its own state. A step with an order still on its way, or an open return, waits for it. The others go on.
  4. Each module registers what it deletes (`IErasePersonalData`), as it registers its export. **A table with a 🔒 field and no eraser fails the build.**
- **Why**: a list of tables in one place is right only on the day it is written. FR-045 must stay true when 009 and 012 add tables.
- **Whose request is it** (FR-047, F-23): the notice has the phone → use it. It has none, but answers one of our messages → `WhatsAppRoute` gives the message, its order and the phone. Neither → the shopper gets a link, types the order number and the phone, and we send a message with one button **to that phone**. The request starts when it is pressed.
- The last step is stricter than the spec asks. The merchant's team also knows the number and the phone of an order, and could delete a customer's data without them.
- The mark of a blocked number stays (spec, Assumptions, L-04). The hash on orders and customers goes.
- **Cancelled orders** (FR-044) use the same erasers each night for the orders older than ST-224, but for **one order**, not for the phone. By the phone they would also empty the other orders of the same shopper.
- The check after a deletion does not look at `BlockedNumber`. Its mark stays on purpose, and the request of a blocked shopper would never end.

### N-12 Standby number

What we read changes the picture of 001 FR-080:

| Fact | Effect |
|---|---|
| The sending limit belongs to the business portfolio, and all its numbers share it [6] | A standby number in the same portfolio does not help when the limit is the problem |
| A new portfolio can reach **250 people in 24 hours**. It goes to 2,000 after Meta verifies the business, or after good use, and higher after that [6] | This is for the whole platform, not for one store. It is the first wall after launch |
| The ban notice names the WhatsApp account, and has no phone number in it [7] | We read this as: a ban stops every number of the account |

- **Decision**: the standby number has its own WhatsApp account in its own portfolio, verified and with its templates approved before the first real merchant. This is work outside the code, and it is in the open items (F-25).
- `SenderNumber` keeps both numbers, their state and why. A number goes `stopped` from Meta's notice, from a run of errors, at its limit for the day (ST-240), or by hand. After ST-181 the next one takes over.
- **Only a message that never left can move**: rows in `waiting` get the new number. A row in `sending` or `sent` stays with the old one, because nobody knows if the shopper has it. This is how "no order gets two messages" (SC-006) holds.
- The waiting messages go out oldest first, and slower at the start, because the standby number is new for Meta.
- An answer to the old number still works: it is matched by the message id (P-08), not by the number.

## Release B

### N-13 Discounts

- **Decision**: `Discount.UsedCount` changes with a guarded update (`used < max`) in the transaction that saves the order. `DiscountUse` has one line for each order, unique. The database also refuses a second open use of a "once for each phone" discount by the same hash.
- **Why**: the same way as stock in P-03, which gave exactly 100 of 100 in the trial. Here 100 shoppers and 50 uses gave exactly 50 (N-22).
- The lock on the discount comes last in the order of P-02: **order → wallet → stock → discount**.
- Giving a use back: the line becomes `given_back` and the counter goes down, in the transaction that cancels the order.
- `OrderDiscount` copies the rule to the order, so a later change of the discount does not touch it, and an edit of the order can work it out again.
- The discount is shared over the lines by value. The last line takes the difference of the rounding, so the lines always add up to the total. A return needs this.
- The server works out the bigger of a code and an automatic discount (FR-062). The browser never sends an amount.

### N-14 Card orders

- **Decision**:
  - An unpaid card order is in the state `waiting_confirmation` of 008 FR-002, with the payment state `waiting` and no `OrderConfirmation` row. The label «مستني الدفع» is worked out.
  - The pieces are reserved when the order is sent. They are released when ST-142 ends.
  - A notice only wakes the worker. It asks the gateway, and compares the amount, the currency and the test flag, as in P-10.
- **Why no new state**: 008 says that its table is the only order state. "Waiting for its charge moment" covers both. The text of that row says "only orders sent for WhatsApp confirmation", so 008 needs one more word (see the table below).
- **What the gateways tell us**:

| | Kashier [8] | Paymob [9] |
|---|---|---|
| The same notice twice | can happen, and they say so | the page does not say. We assume yes |
| A `pay` notice | is not a success. The status inside is | the field `success` |
| Refund | events `refund` and `partial_refund`, with no field for the amount in the example | `is_refunded` is signed. The refunded amount is **not** signed |
| A dispute with the bank | no event listed | a field exists in the example and is not signed |

- So the refunded amount is always asked from the gateway. A dispute is recorded by the merchant, from what the gateway told them, until a test account shows a reliable notice.
- The address of the notice has a random key for each connection. It says which company it is, with no route table.
- **A payment that comes after the order ended**: if the pieces are there, the order is confirmed and charged. If not, it gets the label «اتدفع بعد ما الطلب اتلغى» and no fee. Its discount was given back when it ended, so it is used again. If the code has no use left, ST-244 decides. If the order became cash on delivery meanwhile, it is marked paid, the WhatsApp question is closed, and the one fee stays one.
- **Test mode**: the order has `IsTest`, copied from the connection. Its charge moment is `test`, with no fee line. Reports, `TenantDay` and the simulation leave it out.
- The card is not offered when the connection is failing (003 FR-007), or when the debt floor blocks it (ST-044).

### N-15 Exchange and return

- **Decision**: `ReturnRequest` with lines, in Ordering. An accepted one makes a `Shipment` of the kind exchange or return. The state of the request follows the shipment, and ends when the money or the new piece has arrived.
- The new piece is a reservation with the source `return_request`, on the queue of P-03. There is no new order and so no new fee.
- The photo is an attachment that only this company can open. It can show a face or an address, so it is personal data and has an eraser.
- The number of pieces asked for can never be more than the number delivered. The check runs under the lock on the order.

### N-16 Cases

*FR-008 belongs to release A and sends a product to the review list. So the tables, the list and closing come in A. The other kinds and actions come in B.*

- **Decision**: a detector for each kind of alert reads `TenantDay`, `OwnerMark` or an event, and opens a `Case` or adds evidence to the open one. One open case for each company and kind, held by the database.
- The evidence is numbers and ids. The score is from 0 to 100, from how far the number is past its limit, so the list has an order. It decides nothing.
- **Same person, several accounts** (ST-192): the hashes of the owner's phone and device, and the domain, with one platform key. 001 FR-086 also names the card. The pages of Paymob we read show no fixed mark of a card, so that part waits for the test account.

### N-17 Cost of WhatsApp

- **What we read** [10][11]: the notice of a message says its category and if it is charged, and **no amount**. Meta charges when a message is delivered. The real cost comes from Meta's analytics, by day, number, country and category, and Meta calls it approximate. It is in the currency of the WhatsApp account.
- **Decision**: cost of a store in a day = its delivered messages in a category × (Meta's cost ÷ Meta's number of messages) for that day and category. The day's numbers are fetched again for 3 days, because they can change.
- So the total equals Meta's own cost, and we keep no price list. The page says «تكلفة تقريبية من أرقام Meta».
- The cost is turned into the store's currency with the rate table of the platform's own company (002 `ExchangeRate`).
- **New since 1 October 2026**: Meta also charges for free text replies, after 1,000 a month for each number, and for utility templates inside the 24-hour window [10]. Each «تم التأكيد» reply after the shopper presses the button now counts. The alert of ST-046 has to include it, and it does, because the numbers come from Meta.

### N-18 Gift balance

- **Decision**: `GiftGrant` has the amount, what is left, the end, the reason and the person. `GiftUse` says which grant paid which wallet line. `Wallet.GiftBalance` (013) is the sum of what is left.
- Between grants, the one that ends first is spent first. ST-184 chooses between gift and paid.
- A fee that comes back goes to the grants it came from. If a grant has ended, the money becomes a new grant with the time of ST-185, so the merchant does not lose it because of our mistake.
- The end of a grant is a wallet line of its own, `gift_ended`. The balance never changes without a line.
- Above ST-235 for one person in one day, the gift is a `WalletAdjustment` that waits for a second person (N-09).

### N-19 Moving a company

- **Decision**:
  1. **Copy** all tables of the company while it works, in batches by key.
  2. **Catch up**: copy the rows whose row version is newer than the start of the last round, until a round is short.
  3. **Pause**: close the gate. New writes of this company wait, up to 30 seconds (ST-241). Copy the last rows. Compare for each table the number of rows, and for the wallet, the fees and the stock the sums too.
  4. **Switch** `Tenant.DataStoreId`, open the gate as `moved`. The waiting requests look up the place again and go on in the new database.
  5. If anything fails before step 4: open the gate, delete the copy, and nothing happened.
- **The gate** is one row for each company in its own store. Each write transaction reads it with a shared lock that it keeps to the end. The lock has to be asked for (`HOLDLOCK`): the database reads old row versions by default, and a plain read takes no lock. Without it the two places differed in the trial. The move takes the row for itself, so it waits for the transactions that are running, and stops the new ones. All write transactions already go through one class (`StoreSession`), so it is one place in the code.
- Rows that may be deleted (search entries, saved answers, old routes) are compared by key in the pause. Tables that are written once have no row version. They are followed by their id, with a margin for ids made at the same moment.
- The old rows stay, closed by the gate, until an admin presses «امسح النسخة القديمة» after looking at the new place. The move back is the same work.
- **Before starting**, the page shows the size of the company, the free space of the target, and a time measured from the last moves. With no earlier move it says that it does not know.
- **Rejected**: backup and restore (the shared database holds all companies); change data capture (not in Express, T-03); stopping the store during the copy (SC-009).

## Release C

### N-20 Reviews and stock alerts

- **Decision**: both in Storefront. A review is tied to a line of a delivered order, once. The page opens with the private link of the order, so there is no account and no new secret.
- The link to rate goes in a **message of its own**, some time after «اتسلّم». Meta puts a template that mixes an update with something promotional in the marketing category [12]. Keeping them apart protects the delivery message.
- **«رجع تاني»** is not named on Meta's page. Messages that push a purchase are marketing there, also when the user asked for them [12], so we plan for marketing: a higher price, and shoppers who stopped marketing messages do not get it. The shopper's agreement is saved with its time.
- These messages have their own purpose and the daily number of ST-236. They never use the budget of the confirmation messages (ST-025), and leave after them.

### N-21 Pictures from links

- **Decision**: the worker fetches a picture only over https, from an address that is public, checked again after each redirect. It has a time limit, the size of ST-127, and a check of the real file type.
- **Why**: a link in a file is written by a user and opened by our server. Without this, a file could ask the server to read pages inside our own network.
- A picture that fails is a line in the result file. The product is still added as a draft.
- The choice of columns is kept by the headings of the file (`ImportMap`), for the next file.
- The changes to many products use the list actions of 002, with a preview of old and new prices. Each product is saved alone, and the result lists those that failed.

### N-22 Trial of the tables

`tests/Trials/LaunchSchema/`, 2026-12-28, SQL Server 2025 Express (LocalDB 17.0.4025.3) on a developer machine. The trial makes the tables of 013, adds the 44 tables of [data-model.md](data-model.md) with the company wall, and then tries them. It was run four times.

| Test | Result |
|---|---|
| 80 cases, right and wrong data | 80 as expected |
| 100 orders from 20 sessions for a code with 50 uses | 50 got it. The counter and the lines agree |
| 20 stores ask for one link at once | 1 got it |
| 8 writers during the move of 100,000 rows, 3,000 to 9,400 writes in a run | no write lost, none doubled, and none in the old place after the switch |
| The pause of the move | 0.09 to 0.15 seconds |
| The same move with the lock of the gate taken out | the two places differed. The comparison saw it and stopped the move |

What it changed in the design:

- **A blocked order could not end by itself.** The rule of 013 "no timer while held" refused it. It is now widened for this reason (N-10), and in 013 for an order over the limits (F-26).
- **A condition with `NOT IN` is not allowed on an index in SQL Server.** The migrations have to write `State <> 'Refused' and State <> 'Finished'`.

What it does not show: the time of a move with all tables of a real company, over two databases and on the real server. A task measures it with 100,000 orders (SC-009).

---

## What earlier designs need because of this one

Nothing here is built yet, except `StorefrontHost`. Each change is additive.

| Where | What | Why |
|---|---|---|
| 001 FR-030, 009 FR-080 | a third way to send: by hand | spec FR-020, waits for F-24 |
| 008 FR-002, row «waiting for confirmation» | also a card order that is not paid yet | N-14 |
| 002 `StorefrontHost` | states `reserved`, `redirect`, `released`, and more fields | N-04. The code has pending, active and failed today |
| 002 `StoreSession` | reads the gate at the start of each write | N-19 |
| 013 `OrderConfirmation` | reason `blocked_number`, which always has the step `cancel`, like `order_review` | N-10 |
| 013 `WebhookInbox` | `kashier`, the company and the connection | N-14 |
| 013 `TopUpRoute` | `Reference`, for the search of the admin | N-08 |
| 002 `User` | `CompanyLimit` | N-02 |
| 013 `WhatsAppMessage` | more purposes, and the number that sent it | N-12, N-20 |

## Gaps found

| # | Gap | What this plan does | Where |
|---|---|---|---|
| G-5 | The whole platform can write to 250 people a day at the start, and two numbers in one portfolio share it | A standby number in its own portfolio, and both businesses verified before launch | **F-25**, new |
| G-6 | An order over the limits (`order_review`, 013) waits for a person with no end. If nobody opens it, it stays forever, against Principle IV | **Decided on 28 December**: it ends after ST-019 from the order, like a blocked one. Built in 013 (T350) | F-26 |
| G-7 | The states of a return (FR-080) have no way for the shopper to change their mind | The merchant closes it as refused, with the reason «العميل غيّر رأيه» in ST-232 | catalogue |
| G-8 | 001 FR-086 compares the card of two companies. The gateway pages show no fixed mark for a card | Phone, device and domain first | N-16 |
| G-9 | Moving a company while its implementer has the sandbox open: the sandbox is in the same database (T-21) | Both move together | N-19 |

## Sources

Read on 28 December 2026. [2] was read from search results only, because the page did not open. The first task that uses it checks it again.

1. [WhatsApp authentication templates](https://developers.facebook.com/documentation/business-messaging/whatsapp/templates/authentication-templates/authentication-templates) (from search results)
2. [Let's Encrypt rate limits](https://letsencrypt.org/docs/rate-limits/)
3. [Caddy, wildcard certificates](https://caddyserver.com/docs/caddyfile/patterns) (from search results)
4. [Caddy options: on-demand TLS](https://caddyserver.com/docs/caddyfile/options)
5. [Caddy automatic HTTPS](https://caddyserver.com/docs/automatic-https), with [4] for the renewal time
6. [WhatsApp messaging limits](https://developers.facebook.com/documentation/business-messaging/whatsapp/messaging-limits)
7. [WhatsApp account notices](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/account_update/)
8. [Kashier webhooks](https://developers.kashier.io/docs/webhooks) and their [contents](https://developers.kashier.io/docs/webhooks/payloads)
9. [Paymob transaction callback](https://developers.paymob.com/paymob-docs/developers/webhook-callbacks-and-hmac/hmac/hmac-transaction-callback)
10. [WhatsApp pricing](https://developers.facebook.com/documentation/business-messaging/whatsapp/pricing) and [the changes of October 2026](https://developers.facebook.com/documentation/business-messaging/whatsapp/pricing/non-template-messages)
11. [WhatsApp analytics](https://developers.facebook.com/documentation/business-messaging/whatsapp/analytics) and [status notices](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/messages/status)
12. [WhatsApp template categories](https://developers.facebook.com/documentation/business-messaging/whatsapp/templates/template-categorization)
