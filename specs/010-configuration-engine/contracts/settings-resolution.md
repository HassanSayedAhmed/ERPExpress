# Contract: finding the value in force

**Used by**: every module. **Owner**: 010. **Choices**: C-04, C-08, C-09, C-10, C-14 in [research.md](../research.md).

## 1. Levels

From general to specific:

| # | Level | Store | Scope id |
|---|---|---|---|
| 0 | default | platform (`SettingDefinition`) | — |
| 1 | platform | platform | — |
| 2 | market | platform | market code |
| 3 | business type | platform (`SettingSetVersion`) | the version the company is on |
| 4 | profile (contract) | platform (`SettingSetVersion`) | the version the company is on |
| 5 | company | company | company id |
| 6 | legal entity | company | only for keys that allow it: tax, invoices, numbering |
| 7 | branch | company | branch id |
| 8 | record | company (`RecordSettingValue`) | only the record kinds named by the key |

A key says its most general and most specific level. «market → company» allows 2, 3, 4 and 5.

## 2. Algorithm

Input: `key`, `place` (company, and if known legal entity, branch, record), `time`.

1. Start with the default. Source = default.
2. For each level from 1 to 8 that the key allows and the place has:
   1. Take the row in force at `time`: the latest `EffectiveFrom` ≤ `time`, not cancelled.
   2. No row, or an «inherit» row: go on.
   3. Otherwise the row's value becomes the result, and its level the source.
   4. If the row is locked: stop. Nothing lower counts.
3. Return the value, the source level, the change behind it, and the locking level if any.

Because the walk starts from the general side, the higher of two locks wins (FR-021).

### Examples (also test cases)

| # | Key and values | Place | Result |
|---|---|---|---|
| E1 | ST-063: market 3, company 5 | company | 5 · الشركة |
| E2 | E1, then the company row is «inherit» | company | 3 · السوق |
| E3 | market 3 locked, company 5 | company | 3 · السوق, locked. The 5 stays saved and shows as not in force |
| E4 | market 3 locked, profile 4 locked | company | 3 · السوق |
| E5 | company `unlimited` | company | no limit |
| E6 | default only | any | the default · الافتراضي |
| E7 | company 5 from 1 January, asked on 31 December | company | 3 · السوق, planned: 5 from 1 January |
| E8 | ST-092: company «من غير», product «سيريال» | that product | سيريال · الصنف |
| E9 | E8 with the company value locked | that product | من غير · الشركة |
| E10 | an order made on 10 December, value changed on 12 December, asked with the order's `ConfigAt` | the order | the value of 10 December |

## 3. What modules call

| Operation | Input → output | Notes |
|---|---|---|
| Get | key, place → typed value | from memory; no database call except for record values |
| GetForRecords | key, record kind, ids → value for each | one call for a page of records |
| Explain | key, place → value at every level, source, lock, planned changes | for the settings screens (FR-022) |
| GetAt | key, place, time → value | for old orders and documents |
| GetOptions | list, place → active items in order, with behaviour fields | archived items only by id |
| Access | feature, person → open · read_only · shown_locked · hidden | section 4 |
| Current | company → snapshot with `AsOf` | copy `AsOf` to `ConfigAt` when a record is created |

A module never reads the settings tables itself.

## 4. Open, read only, locked or hidden

The first line that applies decides. A role can only narrow the result (FR-024). So lines 5 and 6 are asked also when line 3 or 4 applies: a person whose role does not reach a feature does not see it in a closed account either.

| # | Check | Result |
|---|---|---|
| 1 | The feature, or one above it, is off, and ST-002 is «تختفي» | hidden |
| 2 | The same, and ST-002 is «تبان ومقفولة» | shown_locked, with «اطلبها» |
| 3 | The account is «مقفولة بطلب الشركة» (002 FR-003) | read_only, export allowed |
| 4 | The module is «موقوف لعدم الرصيد» | read_only, export allowed |
| 5 | The role does not allow it | hidden |
| 6 | The role allows view only | read_only |
| 7 | Otherwise | open |

- Line 4 never stops storefront orders, WhatsApp confirmation or automatic accounting entries (001 FR-072).
- Closing Accounting closes its screens. The entries go on in the background (010 Edge Cases).
- **A form that was already open** when the feature closed can be saved until ST-140 ends (default 15 minutes). The server gives each form a signed opening time to check this: the header `X-Form-Opened` on the answer of a read. The screen sends the same header back with its save. It is for one person and one company. A wrong one is ignored, and the save is then checked like any other.
- **Which feature a call belongs to** comes from `routes` in the manifest. One gate asks before the endpoint runs, so no endpoint has to remember it.
- **Until roles (002 phase 4) and service payments (T056) are built**, two small stand-ins answer lines 4, 5 and 6: every service is paid, and a role takes nothing away. The permission check of 002 still runs beside this one.
- **Data of a closed feature** (ST-003): «للقراية بس» keeps it visible, without editing, where an open screen links to it, and in the company's data export (founder decision 2026-12-22, FR-012). «مخفية» removes it there too.

API answers:

| Result | Read | Write | `code` |
|---|---|---|---|
| hidden | 404 | 404 | `feature_unavailable` · «الخدمة دي مش متاحة في حسابك» |
| shown_locked | 403 | 403 | `feature_locked` |
| read_only | 200 | 409 | `feature_read_only` |

## 5. Customer data gate

Fields: name, phone, district, street, plus custom fields marked personal. Governorate and city always show.

Input: order, field, person, purpose (screen, export, notification, report, document, connection). The first line that applies decides:

| # | Case | Result |
|---|---|---|
| 1 | Preview session «اتفرّج كأنك الشركة» | hidden |
| 2 | Purpose is a connection, a carrier or an ad pixel, and the order is not past its charge moment | hidden, in every mode |
| 3 | The order is past its charge moment, or its party was known from the start (Principle III, Scope) | go to line 6 |
| 4 | The order's saved mode is «مخفي», or the field is not in its open fields | hidden: «يظهر بعد التأكيد» |
| 5 | The saved mode is «ظاهر», or the field is open in «جزئي» | go to line 6, and log the view |
| 6 | A platform admin or support person without a reason, this order, and time left (ST-013) | hidden |
| 7 | The role may not see customer data (001 FR-041) | hidden |
| 8 | Otherwise | shown |

- The answer never holds part of a hidden field, not even its length or last digits.
- The WhatsApp confirmation message is the one use of the phone before the charge moment.
- The mode comes from the order, not from today's setting. The order saved it when it was created.

## 6. Freshness

| Where | At most |
|---|---|
| The process that saved the change | at once |
| Other processes | 10 seconds |
| Open screens | 1 minute (FR-056) |
| Agent app | the next sync |
| A planned change | its exact time; screens within 1 minute |

Each API answer carries `X-Config-Version`. It has three parts: the number of the platform, the number of the company, and the last planned start. They only grow, so a screen knows which of two is newer. A call without a company carries the version of the platform only, and says nothing about a company.

**The push**: `/api/live/config?company={code}` is a WebSocket (SignalR). It needs the session, the right to the company, and a page of our own site. It sends one message, `config_version`, with the same text as the header: once when the screen connects, and again when the version of its company moves. It never sends a setting.

**What a screen does**: it asks `GET /api/app/config` when it opens, and again when it hears of a newer version, from the push or from any answer. After 45 seconds in which the server said nothing, it asks by itself. So a network that stops WebSocket delays a change, and does not lose it. A page in the background asks when the person comes back.
