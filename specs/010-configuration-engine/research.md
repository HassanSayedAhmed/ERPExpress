# Research: Everything Is Configured (010)

**Date**: 2026-12-22 | **Plan**: [plan.md](plan.md) | **Spec**: [spec.md](spec.md)

The stack, database, hosting, sign-in and job choices are shared by both features. They are in [002 research.md](../002-erp-foundation/research.md) as T-01 to T-29. This file holds only the choices about settings, C-01 to C-16.

Each choice below is a **recommendation**. The specs leave it open, and the product owner or the technical lead can change it before the build starts.

## Summary

| ID | Question the spec leaves open | Recommendation |
|---|---|---|
| C-01 | Where the starting settings live | A manifest file in each module, loaded as data |
| C-02 | How a catalogue row becomes something the code can read | One row → one or more setting keys |
| C-03 | Where values are stored | General levels in the platform store, company and below in the company's own store |
| C-04 | How the value in force is found | One algorithm, by date, from general to specific, stop at the first lock |
| C-05 | How profiles and business types keep versions | Published versions never change; a company points to one version |
| C-06 | How lists combine across levels | Item by item, not the whole list |
| C-07 | How code reacts to an item the admin added | By the item's behaviour fields, never by its name or code |
| C-08 | How a change reaches every screen in one minute | Version numbers, a 10-second check, and a push to open screens |
| C-09 | How old orders and documents keep their settings | Store the settings time and the values that matter |
| C-10 | How something closed disappears everywhere | One feature register that menus, search, reports and the API all read |
| C-11 | How forbidden pairs of settings are blocked | Named rules, checked on the result, now and on every planned date |
| C-12 | How the effect is shown before saving | A preview that returns a token; saving needs the token |
| C-13 | How the second approval works | The one approval engine of 002 |
| C-14 | How customer data stays hidden | One gate, a mark on personal fields, deny by default |
| C-15 | What a setting added by the admin can do | It works in rules, forms, templates and reports; it does not create new behaviour |
| C-16 | How the rule is kept alive | Tests that fail the build |

## C-01 Starting settings

- **Decision**: Each module ships a manifest (`settings.json`) with its settings: names, kind, default, range, levels, who may change it, effect text, example and dependencies. At each release the manifest is loaded into the catalogue tables. The code never holds a default.
- **Why**: FR-003 and FR-090. A setting cannot be forgotten, because the code can only ask for a key that is in a manifest.
- **Rows for modules that are not built yet** stay in [settings-catalog.md](settings-catalog.md) and are loaded when their module ships. An admin must not see a switch that does nothing.
- **A release never overwrites a value the admin set.** It may add settings, and may change a default. A changed default is listed in the release notes with the companies it touches.
- **Rejected**: entering settings by hand in the admin screens (nothing would tie them to the code); constants in code (breaks Principle XVI).

## C-02 From a catalogue row to setting keys

The catalogue is written for people. Some rows hold more than one value.

| Catalogue kind (rows) | Stored as | Example |
|---|---|---|
| switch, limit, number, choice, text, schedule | one key | ST-018 → `confirmation.no_reply_after` |
| switch each, or a limit with several members | one key for each member | ST-001 → `module.store.enabled`, `module.accounting.enabled` … |
| switch + limit, choice + limit, switch + rule | one key with a small object, changed as one unit | ST-044 → `wallet.debt_floor` = on, warn, block, scope |
| list whose items the admin can add | an option list | ST-064 → `delivery.failure_reasons` |
| list that picks from a closed set | one key with several choices | ST-010 → `customer_data.open_fields` |
| rule, workflow, template, layout, roles | a row that opens the 002 editor (FR-061) | ST-118 → role home |

- **Decision**: a key is the unit that is inherited, locked, changed and approved. The ST number stays on it for the reader.
- **Why**: a company that overrides ST-044 overrides the whole rule (001 FR-069). A company that opens one module must not touch the others.
- «من غير حد» is a real value, `unlimited`. It is not an empty value, which means "inherit".
- An amount always has a currency. A market cannot be turned on until every amount setting it uses has a value in its currency (FR-062).

## C-03 Where values are stored

- **Decision**: two places with the same row shape.
  - **Platform store**: catalogue, platform and market values, business types, contract profiles, which company is on which.
  - **Company store** (the database that holds the company): company, legal entity, branch and record values.
- **Why**: moving a sandbox package to production must be all or nothing (002 SC-005). Settings, custom fields, workflows and roles must then sit in one database and change in one transaction. It also moves with the company when it goes to a dedicated database.
- **Cost**: "how many companies have their own value" asks each database. There is one shared and a few dedicated databases, and the query is indexed, so this is cheap. No copied counters to keep right.
- **Rejected**: all values in the platform store (a promotion would span two databases); all values in the company store (a market change would need 1,400 writes).

## C-04 The value in force

- **Decision**: the algorithm in [contracts/settings-resolution.md](contracts/settings-resolution.md). It takes a key, a place (company, branch, record) and a **time**. Values are added, never edited, so the same question always gets the same answer.
- A future change is a row with a later start time. No job is needed to "switch it on", so a stopped server cannot miss it.
- **Rejected**: copying the resolved values to each company when something changes. One market change would write 1,400 × hundreds of rows, and the source of a value would be lost.

## C-05 Contract profiles and business types

- **Decision**: one mechanism, a **setting set**, of two kinds. A set has versions. A published version never changes. Each company points to one version of one profile and one version of one business type, with a start time.
- The three choices of FR-033 become simple: «كل الشركات» moves every company to the new version, «الشركات الجديدة بس» leaves them on the old one, and «شركات أختارها» moves some.
- New companies take the newest published version.
- Contract dates and the end action start as a copy from the profile and can differ for each company.
- The parts of a business type that are not values (custom fields, words, roles, chart of accounts) are a starter package. It is applied once, with the package mechanism of 002, and shown as a difference before applying.
- **Rejected**: editing a profile in place (cannot leave old companies as they are, and cannot show what a contract was last month).

## C-06 Lists across levels

- **Decision**: the list a company sees is all items from every level above it plus its own, item by item. A lower level can turn an inherited item off, rename it or move it, unless it is locked. It never copies the list.
- **Why**: if a company copied the list, a payment method the admin adds tomorrow would never reach it.
- The check "at least one active item" (FR-063) runs on the combined list, for each company it touches.

## C-07 Items the admin adds

- **Decision**: each list defines the fields an item needs. A payment method has: names in two languages, paid online or at the door, where the money goes (courier custody or clearing account), and the account. Code reads these fields. It never compares an item's name or code.
- **Why**: «يقدر يضيف أي حاجة» only works if a new item behaves without new code. It also gives FR-062 its check: an item with an empty needed field cannot be turned on.
- **Limit, said openly**: an item can only choose among behaviours that exist. A new way of moving money is a new product feature (FR-093).

## C-08 Reaching every screen in one minute

- **Decision**:
  1. Every saved change raises a version number: one for the platform, one for each company.
  2. Each server process reads the numbers every 10 seconds and rebuilds what changed. The process that saved the change does it at once.
  3. Open screens get a push message, then ask for the new settings. As a backup, every API answer carries the version number, so a screen that missed the push finds out on its next call. A quiet screen asks once every 45 seconds.
  4. The agent app gets the change at its next sync.
- **Why not only the .NET hybrid cache**: Microsoft documents that clearing by tag does not reach the memory of other servers. Version numbers work for one server today and for two tomorrow.
- A built set also stores the next planned change, and is rebuilt at that moment.

## C-09 Old orders and documents

- **Decision**: every order and document stores `ConfigAt`, the time of the settings it was made with. For values that decide money, privacy or approval, it also stores the value or its version: the fee tier, the data mode, the workflow version, the template version.
- `ConfigAt` is the time of the settings the server **used**, not the clock time, because a server may be a few seconds behind.
- **Rejected**: copying all settings to every order (large, and mostly unused).

## C-10 Closing something

- **Decision**: each module registers its features, and ties to each one its menu items, screens, search types, reports, notification events, permissions, API routes and jobs ([contracts/module-manifest.md](contracts/module-manifest.md)). One function answers "open, read only, shown locked, or hidden". Menus, search, reports, notifications and the API all ask it.
- An API route without a feature fails the build.
- **Why**: SC-004 asks for 0 places. A list that a test can walk through is the only way to prove it.

## C-11 Forbidden pairs

Named rules run on the **result** for each company a change touches, at any level, in both directions:

| Rule | Blocks | From |
|---|---|---|
| R-01 | WhatsApp confirmation off (ST-016) while the phone is hidden or hand confirmation is off (ST-009, ST-010, ST-022) | 010 Edge Cases |
| R-02 | «جزئي» or «ظاهر» (ST-009) in a market without the legal review (ST-011) | FR-078 |
| R-03 | A module on while one it needs is off (ST-001) | FR-014, 002 FR-010 |
| R-04 | The last active item of a needed list turned off | FR-063 |
| R-05 | An item turned on while something it needs is missing | FR-062 |
| R-06 | A shorter time to keep the audit log (ST-121), until L-07 is answered | Assumptions |

- Later modules add their own rules, for example cash on delivery off with no card gateway (001 FR-040).
- **Planned changes**: two changes can each be fine alone and wrong together next month. So the rules run on every future date that already has a planned change.

## C-12 Showing the effect first

- **Decision**: `preview` returns the effect (companies, open orders, users, what stops, broken rules) and a token. `save` needs the token. The token stops being valid when one of the settings in it changes, so the second admin must look again and sees who changed it and when.
- Each module supplies its own counts, because only it knows its open work.

## C-13 Second approval

- **Decision**: a change to a group in ST-119 opens an approval request in the approval engine of 002, inside the platform's own company (002 FR-004). The approver must be another person. If the start date passes while it waits, the change starts when it is approved.
- The request and the change can sit in two databases. The decision therefore reaches the change as an event, and a repeated event changes nothing.
- **Why**: Principle XIII asks for one approval pattern.

## C-14 Customer data before confirmation

- **Decision**:
  - Personal fields carry a mark in the model. Anything that leaves the server (screens, exports, notifications, reports, search, connections, logs) passes through one gate that removes a marked field unless it is allowed.
  - The order stores its mode and open fields when it is created (C-09), so a later change does not touch it.
  - Search never stores a hidden name or phone. They are added when the order is confirmed.
  - A custom field on a customer can be marked personal. It stays hidden in «جزئي», because only the four listed fields can be opened.
- **Why deny by default**: a new report or export that forgets the rule shows nothing, instead of showing everything.

## C-15 Settings the admin adds

- **Decision**: the admin can add a setting. It can be used in workflow conditions, form rules, templates, report filters and labels. The form says that it does not change other parts of the product by itself.
- **Why**: a switch cannot do something that was never built. Saying so avoids a false promise.

## C-16 Keeping the rule alive

The build fails when:

1. a key is used in code and is missing from a manifest, or a manifest row has no default, effect text, level or owner;
2. a manifest row differs from the row with the same ST number in the catalogue file;
3. an API route, menu item, report, search type or notification event has no feature;
4. a feature has no test for on, off, and on again (FR-091);
5. a personal field leaves the server without the gate.

A number typed inside a business rule cannot be found by a tool with certainty. This stays a review item in [checklists/configurability.md](checklists/configurability.md).

## Catalogue rows whose default is not a value

FR-002 needs a real default. These rows describe one instead. The table says how each is loaded. No default changes its meaning.

| Row | Catalogue text | Loaded as |
|---|---|---|
| ST-001 | by profile | off for every module; the default profile opens the store |
| ST-009 | مخفي (default from profile) | مخفي |
| ST-015, ST-099 | off until set | off |
| ST-025 | max(30, 3 × average) | an object: at least 30, times 3, of the 30-day average |
| ST-057 | from business type | general store; each business type sets its own |
| ST-074, ST-086 | per price list, by commission plan | the choice "follow the price list" or "follow the plan" |
| ST-081, ST-085, ST-066 | none | an empty list, marked "may be empty" |
| ST-107 | market rules | empty; the market pack loads the rules (006) |
| ST-121 | longest legal period | `unlimited`, and it can only be shortened after L-07 is answered |

ST-121 does not answer L-07. It only makes sure that nothing is deleted before the lawyer answers.
