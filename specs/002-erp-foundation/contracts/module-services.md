# Contract: services every module uses

**Used by**: 001 and 003 to 009. **Owner**: 002. Settings, access and the customer data gate are in [settings-resolution.md](../../010-configuration-engine/contracts/settings-resolution.md). What a module registers is in [module-manifest.md](../../010-configuration-engine/contracts/module-manifest.md).

A module uses these services and never builds its own. "In the transaction" means it succeeds or fails together with the module's own change.

## 1. Who and where

| Operation | Gives |
|---|---|
| Current place | company, legal entity, branch, sandbox or production |
| Current person | user, member, grant if any, preview or not |
| Can | permission + record → yes or no, with the reason |
| Field rule | record kind + field → hidden, read only, editable |

The record scope (own, branch, company, all) is added to every query by the base. A module gives it the branch and the owner of its records.

## 2. Audit

- Create, change, approve and delete attempts of a marked record are logged by the base, in the transaction.
- The module logs what the base cannot see: `Log(action, record, reason)` for post, export, view of personal data.
- Before and after come from the model. Personal fields go to `RecordHistory` (T-14). A module cannot write free "details" text.

## 3. Events

| Operation | Rules |
|---|---|
| Publish(event) | in the transaction. The type must be in the manifest. A personal field in it, at any depth, fails the build. A text is refused until it is marked `NotPersonal`: a code or a document number |
| Listen(type, handler) | at least once, in order for each record. The handler must accept a repeat |
| Read from the start(types) | for a feature that ships later, such as 005 |

Money events must carry: amount, currency, record, legal entity, branch, storefront if any, `ConfigAt`, and the other party as kind + id.

## 4. Numbers

`Take(document type, legal entity, branch, date) → number`. In the transaction, as the last step. `Preview` shows the next number without taking it. The storefront order number is `TakeOrderNumber(storefront)`.

## 5. Approvals

| Operation | Notes |
|---|---|
| Ask(subject, amount, fields) | finds the workflow in force. Answer: not needed, or waiting |
| Is locked(subject) | true while waiting |
| Decided (event) | approved or rejected, with the reason. The module then does its step |
| Withdraw(subject, reason) | by the requester |

The module does not know who approves.

## 6. Wallet

| Operation | Rules |
|---|---|
| Can charge(company, currency, amount, purpose) | checks the limits for this purpose (grace, debt floor), and gives the missing amount |
| Charge(company, currency, amount, **charge key**, reference, base) | in the transaction. The same key again returns the first line and charges nothing |
| Add(company, currency, amount, key, reference) | top-up or adjustment |
| Balance and lines | with permission |

- One order fee uses the key `order_fee:{order id}`. This is what makes "once per order" true when the shopper and the merchant confirm at the same moment (010 US4.5).
- The rules for which purpose may go below which limit are settings (ST-043, ST-044), not code in the caller.

## 7. Other services

| Service | Operations |
|---|---|
| Custom fields | read, check and save the values of a record; add their filters to a list |
| Attachments | add, list, open with a permission check, archive |
| Notifications | none to call. An event starts them through the matrix |
| Search | give the search text of a record; the base updates it in the transaction |
| Import | register a kind: template columns, check one row, save one row |
| Company data export | register a kind: its columns and how to read its rows (002 FR-007). A record kind without it fails the build |
| Email | none to call, except the invitation and the password code of 002. Everything else goes through the matrix |
| Lists | filters, saved views, columns, export, all through the access check and the gate |
| Files out | every export goes through one service: permission, gate, audit line |

## 8. Rules checked by tests

1. A module uses only the `Contracts` of another module.
2. No query without the company filter. No use of the cross-company user outside the platform screens.
3. No join or shared transaction between the platform store and the company store.
4. No time taken from the server clock directly. One clock service gives it, so tests can move time.
5. Each service above has a stand-in for module tests, in `tests/Kits/ModuleTestKit/StandIns.cs`. A service that is not built yet gets its stand-in in the task that builds it, and the build fails without it.

| Stand-in | Services |
|---|---|
| Ready | clock, ids, permissions, companies, names of people, audit log, events, email, sessions, access grants, config items, lists, settings version, settings and access answers (010) |
| With its task | wallet (T056), company export and files (T065), search (T087), attachments (T089), approvals (T097), custom fields (T111), numbers (T114), import (T121), the customer data gate (010) |
