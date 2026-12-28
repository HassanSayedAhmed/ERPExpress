# Research: ERP Foundation (002), with the shared base for 010

**Date**: 2026-12-22 | **Plan**: [plan.md](plan.md) | **Spec**: [spec.md](spec.md)

This file answers the technical questions the specs leave open. T-01 to T-29 are shared by 002 and 010. The choices about settings are C-01 to C-16 in [010 research.md](../010-configuration-engine/research.md).

- **Fixed by the constitution**, not chosen here: .NET 10 modular monolith, Angular, SQL Server Express at launch, one shared database plus dedicated ones, a VPS, on-demand SSL.
- **Everything else below is a recommendation.** The owner or the technical lead can change it before the build starts. The last column says how hard it is to change later.
- Decisions L, F, A and G in [open-items.md](../open-items.md) are not decided here.

## Summary of technical choices

| ID | Question | Recommendation | Later change |
|---|---|---|---|
| T-01 | .NET version | .NET 10 LTS, not 11 | easy |
| T-02 | Angular version and layout | Angular 22, one workspace with three apps | medium |
| T-03 | SQL Server version | **SQL Server 2025 Express** (50 GB per database, not 10) | medium |
| T-04 | Where platform data lives | One shared database, two separate areas: platform store and company store | hard |
| T-05 | How companies are kept apart | Filter in the code **and** row-level security in the database | hard |
| T-06 | Record ids | 64-bit, ordered by time, unique across databases | very hard |
| T-07 | How modules talk | Contracts between modules, checked by tests. No mediator or message-bus library | medium |
| T-08 | How events travel | A permanent event table, written with the data | hard |
| T-09 | Background jobs | Hangfire (free edition) in a separate worker | easy |
| T-10 | Sign-in | Sessions kept on the server, no self-contained tokens | medium |
| T-11 | Implementer and support access | A time-limited grant for one company | easy |
| T-12 | Roles for platform admins | The same role engine, in the platform's own company | medium |
| T-13 | Audit log | Written with the change, no edit or delete right, a daily seal, old months archived | hard |
| T-14 | Protecting personal data | Marked fields, a separate history, encryption outside the database | hard |
| T-15 | Forms, workflows, roles, templates | One versioned store of config items | hard |
| T-16 | Custom field values | JSON on the record, plus an index table for search and unique | hard |
| T-17 | Conditions and formulas | Conditions built in the screen, small formulas, no scripts | medium |
| T-18 | Workflow engine | Our own small approval engine | medium |
| T-19 | Search | A search table with cleaned Arabic text and full-text search | easy |
| T-20 | Document numbers | Taken inside the document's own transaction | medium |
| T-21 | Sandbox | A linked company in the same database | hard |
| T-22 | Excel files | ClosedXML, and a streaming reader for large files | easy |
| T-23 | Attachments | Outside the database, behind one interface | easy |
| T-24 | Notifications | One matrix, one delivery table, channels plugged in | easy |
| T-25 | Languages in the web apps | Texts loaded at run time | medium |
| T-26 | Hosting and backup | Linux VPS, Caddy, encrypted backups every 15 minutes | medium |
| T-27 | Tests | Real SQL Server, not a fake one | easy |
| T-28 | Wallet record and service charges | A wallet per company **and currency** in the table. Each charge has a unique key | hard |
| T-29 | Customer, vendor, agent, carrier | Separate records with one shared way to point to them | hard |

**Look first at the hard ones**: T-04, T-05, T-06, T-08, T-13, T-14, T-15, T-16, T-21, T-28 and T-29.

## Base

### T-01 .NET 10

- **Decision**: .NET 10 (LTS). Microsoft supports it until 14 November 2028 [1].
- **Rejected**: .NET 11. It came out on 10 November 2026, but it is a short-term release and its support ends on the same day [1].

### T-02 Angular 22

- **Decision**: Angular 22. It is active until June 2027 and supported until June 2028. Major versions now come once a year [2]. One workspace: `admin` (platform admin and implementer), `dashboard` (company), `storefront` (server-rendered, built in the first slice), and shared libraries.
- **Rejected**: one app for everybody. A company user would download admin code.

### T-03 SQL Server 2025 Express

- **Decision**: SQL Server 2025 Express. Microsoft's edition table gives it **50 GB** per database. The 2022 edition has 10 GB [3][4]. It also includes full-text search, which the plain 2022 Express does not.
- **What stays small in both**: 1,410 MB of memory for data and the lesser of 1 socket or 4 cores, **for each server instance**. All databases on one instance share them. Memory, not disk, will be the first limit.
- **What Express does not have**, and what we do about it:

| Missing [3] | Our answer |
|---|---|
| SQL Server Agent | jobs run in our worker (T-09) |
| disk-level encryption (TDE), encrypted and compressed backup | encrypt the server disk, and compress and encrypt backup files ourselves (T-14, T-26) |
| change data capture | our own event table (T-08) |
| readable second copy | reports are A-01, before the plan of 004 |
| online index rebuild | maintenance at night |

- The limit and the alert are read from the server and from ST-152. No code says "10".
- **Trial 1, first look** (2026-12-23, `tests/Trials/ExpressLimit/`, SQL Server 2025 Express 17.0.4025.3 on Windows, a developer machine): a file of 11 GB was accepted. A file of 51 GB was refused with error 1827, "licensed limit of 51200 MB per database". So the limit on this machine is 50 GB. **S-02 stays open**: run the same script on the chosen server.
- The constitution, 001 FR-054 and ST-152 say 10 GB. They stay as they are until the test below (S-02).
- **Test in the first week, then report to the owner**: Microsoft's page for Linux still lists 10 GB for Express in our search results. Test the real limit on the chosen system before buying the server.

### T-04 Two stores

- **Decision**: one shared database, as the constitution says, with two areas that never mix:
  - **Platform store**: companies directory, users and sessions, catalogue, platform and market values, profiles, partners.
  - **Company store**: everything that belongs to a company. It exists in the shared database and in each dedicated database, with the same tables.
- The code opens them with two different connections, and never joins them or changes both in one transaction. In development and tests they are **two separate databases**, so a mistake fails at once.
- **Why**: a company in a dedicated database must behave exactly like one in the shared database. If the two areas were mixed, code would work for shared companies and fail for dedicated ones.
- Work that touches both (creating a company) runs in steps that can be repeated safely.
- **Rejected**: a separate platform database from day one (more to back up, no gain yet; the design allows it later by changing one connection).

### T-05 Keeping companies apart

- **Decision**: two layers.
  1. EF Core named filters add the company to every query. EF Core 10 allows several named filters, and one can be lifted without the others [5]. We never lift the company filter.
  2. SQL Server row-level security checks the same company id, set on the connection as read only. It hides other companies' rows and refuses writes to them [6][7].
- Cross-company screens (FR-060) use a separate, read-only database user and a short list of named queries. Each use is logged.
- **Why both**: one forgotten filter or one hand-written query would show a company another company's data. EF's documentation does not say that filters cover raw SQL.
- Temporal history tables do not inherit the rule [6]. We do not use them.
- **Cost**: a small check on each row read. Measure it in the first load test.
- **Trial 2** (2026-12-23, `tests/Trials/RowSecurity/`, 5 million rows, 1,400 companies, Express): **accepted**. Without a company filter in the query, the database gave only the 3,571 rows of the company on the connection.

| Query | Without, ms | With, ms | Times |
|---|---|---|---|
| one record | 0.004 | 0.005 | 1.25 |
| a list of 50 | 0.016 | 0.024 | 1.50 |
| the sum of one company | 0.319 | 0.375 | 1.18 |

### T-06 Ids

- **Decision**: a 64-bit number made by the app from time, server number and a counter. It is sent as text in JSON, because JavaScript loses digits above 53 bits. The company id is a 32-bit number and comes first in every key.
- **Why**: a company can move between databases (001 FR-055) without changing any id, and new rows go to the end of the table. It is half the size of a GUID, which matters with 1.4 GB of memory.
- **Rejected**: automatic numbers (repeat across databases); GUID (larger, and version 7 is not in order for SQL Server).
- Ids are never used as a secret. Tracking links use a separate random code.

### T-07 Modules

- **Decision**: each module has two projects: `X.Contracts` (what others may use) and `X`. Each has its own tables and its own EF context. Calls inside one company share one transaction. Tests fail when a module touches another module's tables or internals.
- **No MediatR**: its project page now asks for a licence key [8]. Plain classes are enough. **No message bus**: there is one server, and T-08 covers the need.

### T-08 Events

- **Decision**: `BusinessEvent` is written in the same transaction as the change. The worker delivers it to each listener at least once, in order for each record, and listeners ignore repeats.
- **Money events are never deleted.** When 005 is built, it reads them from the start and posts the old ones (001 "First build slice").
- An event holds ids, amounts and codes. It never holds a customer's name, phone or address.

### T-09 Jobs

- **Decision**: Hangfire, free edition. Its licence is LGPL 3.0, free for commercial use, with SQL Server storage included [9]. It runs in a separate worker process, so a big import does not slow the screens.
- **Alternative**: Quartz.NET 4, Apache 2.0, for .NET 10 [10]. A good second choice if LGPL is a problem.
- Jobs run by the company's time zone.

## Access

### T-10 Sign-in

- **Decision**: one user for a person across companies. The password uses the ASP.NET Core hasher. The server keeps the session, and the browser holds only a random id in a protected cookie. The agent app uses the same session table with a random key. Platform admins and implementers must use a second factor. A person who needs one and has none sets it up at the first sign-in, before anything else opens. The session key changes after the right code.
- **Forgotten password**: a code sent to the person, with the times of FR-008. The code has 6 digits and is stored with the password hasher, because a plain hash of 6 digits is easy to guess. It ends after 5 wrong tries. Wrong passwords are counted for the person, whether the email or the phone was typed.
- **Why**: "the session ends at once" is needed for an expired implementer (Edge Cases) and a disabled courier (009 FR-050). A self-contained token (JWT) stays valid until it expires.
- One person with several companies picks one. Each call names the company in `X-Tenant`, and the server checks the right to it every time.

### T-11 Implementer and support access

- **Decision**: `AccessGrant` = person, company, sandbox or production, read only or not, from, to, reason. Without a grant that is valid now there is no access. The owner can end it (FR-030). Support starts read only and ends after ST-120.
- Actions under a grant show the grant in the audit log.

### T-12 Roles and the platform's own company

- **Decision**: the platform is itself a company (FR-004), so its admins are its users and use the same roles, approvals and inbox. Platform permissions can be given only there. This covers 010 FR-043.
- It uses its own profile, with every service open and a price of 0.
- A role is a list of permissions, field rules and a record scope: own, branch, company (legal entity) or all. The server applies the scope as a second named filter.
- A person with two roles gets the wider scope for each permission, not a mix of both.

### T-13 Audit log

- **Decision**:
  - Written by the server in the same transaction. If the log line fails, the change fails. No setting turns it off.
  - The application's database user can add and read lines, not change or delete them.
  - Each night a seal (a hash of the day's lines) is stored and copied off the server, so a later change can be proven.
  - Months older than ST-175 move to an archive database. The audit screen still reads them. Nothing is deleted until ST-121 allows it.
- **Rejected**: SQL Server Ledger tables. They exist in Express [3], but an append-only table cannot drop lines after the legal period, and moving a company would break its proof.
- **Size, as an example and not a forecast**: 1,400 companies × 50 orders a day × 5 lines × about 0.5 KB ≈ 0.17 GB a day. That fills 10 GB in about two months and 50 GB in about ten. So the archive is needed from the start.

### T-14 Personal data

- **Decision**:
  - Personal fields are marked in the model. The audit log stores «بيانات عميل · اتغيّرت» with a reference. The old and new values go to `RecordHistory`, which has the record's permission, mode and retention time (FR-027).
  - A reason is free text, so a person could type a phone number in it. The server refuses a reason that contains a phone number, and says why.
  - The app and error logs never hold request bodies.
  - The server disk is encrypted. Secrets (gateway keys) are also encrypted by the app, with the key outside the database.
- **For the first slice**: encrypt the contact fields of orders that wait for confirmation, with a keyed hash of the phone for matching.

## Configuration of a company

### T-15 Config items

- **Decision**: one versioned store for everything an implementer builds: custom fields, form layouts, numbering rules, workflows, roles, notification rules and templates, role homes; later also posting rules, tax rules, document templates and reports. Each item has a type, a stable key and versions. A published version never changes. The body is JSON, checked against the type's shape.
- **Why**: history, difference, restore, export and promotion are written once and work for every type.
- Records point to a **version**, so an old purchase order keeps its workflow.
- Data that grows (counters, approvals, role holders) is in normal tables.

### T-16 Custom field values

- **Decision**: values sit in one JSON column on the record. A field marked "filter" or "unique" also gets a row in `CustomFieldIndex`, by type, in the same transaction.
- **Why**: one read brings the whole record, and no customer ever causes a schema change (constitution, "Configuration storage").
- **Rejected**: one row per value (a list of 50 records with 10 fields needs 500 rows); spare columns (run out).
- SQL Server 2025 has a native JSON type in Express [3]. Try it with EF Core 10 in the first week. If it is not ready, a text column works the same way.
- **Trial 3** (2026-12-23, `tests/Trials/JsonColumn/`): **use the native JSON type**. With EF Core 10.0.16 and compatibility level 170, saving, reading, changing and searching inside the value work, also with Arabic text. The server refuses a text that is not JSON (error 13609).

### T-17 Conditions and formulas

- **Decision**: a condition is a small tree (field, comparison, value; and / or) built in the screen and stored as JSON. A calculated field uses `+ − × ÷`, round, minimum and maximum over fields of the same record. Both can be shown as a sentence, as screen 9 asks.
- **Rejected**: scripts. They are a security risk, and an implementer cannot read them.
- Workflows, notification rules, and later posting rules (005) use the same parts.

### T-18 Approvals

- **Decision**: our own engine: steps in order or together, approver by person, role or manager, escalation, delegation, reasons, versions (FR-023). A record that waits is locked for editing.
- **Rejected**: a general workflow product. It brings its own designer, words and storage, against Principle XIII ("one approval pattern"), for a need that is only approvals.
- A person never approves their own request, also through a delegation.

### T-19 Search and Ctrl+K

- **Decision**: a `SearchEntry` row for each record, with text cleaned by the app: أ إ آ → ا, ة → ه, ى → ي, no diacritics, Arabic and Western digits the same. SQL full-text search finds word starts. Screens, settings and actions come from the module manifests, not the table.
- Every result passes the access check and the record scope. Hidden names and phones are never written there (C-14).
- **Trial 4** (2026-12-23, `tests/Trials/ArabicSearch/`, 50,000 rows, 1,399 companies): **accepted, with one addition**. The search finds only word starts, so «معادي» does not find «المعادي». The cleaning must also save each word that starts with «ال» without it, and drop «ال» from what the person types. With this, all 8 test searches found their rows in 12 to 29 ms.
- LocalDB has no full-text search. Search tests need the full Express or Developer edition.
- **Later**: a search server, if a measured need appears.

### T-20 Document numbers

- **Decision**: one counter row for each series and period. The number is taken as the last step of saving the document, in the same transaction, so a failed save uses no number. A cancelled document keeps its number, and a missing number is written to the gap log.
- The storefront order number has its own counter (FR-005, FR-022).
- **Cost**: two saves on one series wait for each other for a moment. Different branches can have their own series.

### T-21 Sandbox and packages

- **Decision**: the sandbox is a second company record linked to the first, **in the same database**. Moving a package to production is then one transaction: all or nothing (SC-005).
- It sends nothing outside: messages go to a test inbox, and its wallet takes no real money.
- A package compares three states: production when the sandbox was last refreshed, production now, and the sandbox. If production changed meanwhile, the change shows as a conflict and a person chooses.
- The approval is tied to the exact content of the package. If the content changes, it needs a new approval.
- Details: [contracts/config-package.md](contracts/config-package.md).

## Shared services

- **T-22 Excel**: ClosedXML (MIT licence [11]) for templates and results; a streaming reader for large files. The import runs in the worker: upload → match columns → dry run → result. The dry run and the real run use the same code.
- **T-23 Attachments**: files on disk or an S3-type store, behind one interface. Never in the database (size). The server checks the real file type and gives each file only through a permission check.
- **T-24 Notifications**: an event → the matrix → one delivery row for each person and channel → send, retry, result. In this build: in-app and email. WhatsApp and SMS plug in from 003 or the first slice. US1 needs a WhatsApp invitation, so until then the owner's invitation goes by email and the admin can copy the link. Email leaves with MailKit 5 (MIT, .NET 10), checked on 2026-12-24. Microsoft advises against its own `SmtpClient` for new work. An email waits in a table, encrypted, and the worker sends it (data-model.md, `EmailMessage`).
- **T-25 Languages**: texts are loaded at run time, because the user can switch at any time (FR-050) and a company can rename words (010 FR-064). Angular's built-in translation makes one build for each language, so it does not fit. Use Transloco. Checked on 2026-12-24: version 8.4.1 has the MIT licence and accepts Angular 16 and later, and both apps build with it on Angular 22. Layouts use start and end, not left and right. Numbers stay Western.
- **T-26 Hosting**: a Linux VPS with Caddy in front. Caddy makes certificates for new domains on the first visit, and it must ask our API first if the domain is ours [12]. Backups: full each night, log every 15 minutes, compressed, encrypted, copied to another place, with a test restore each week. If the 50 GB check in T-03 fails on Linux, run the database on Windows.
- **T-27 Tests**: unit tests; integration tests on a real SQL Server (row security and locks do not exist in fakes); rules on the code structure; the module test kit of 010; Playwright for screens in both directions.

### T-28 Wallet record and service charges

- **Decision**: the wallet table has the company **and** the currency, and one wallet for each pair. The rule "how many wallets a company may have" is in one place in the code. Today it opens one, in the base currency.
  - The owner decided on 2026-12-28 (F-01): one for each currency. The same table takes more rows, and no column changes. The service charge uses the wallet of the base currency.
- Every line has a unique key, for example `module:accounting:2027-01`, so nothing is charged twice, even after a retry.
- The balance is changed under a lock on the wallet row, and each line keeps the balance after it.
- A service charge never takes the balance below the grace limit (ST-043), so order fees come first (FR-011b). When the balance covers only some services, they are paid in catalogue order.
- The charge on the 1st is for the month that ended: the days each service was on, and the users who signed in during that month (S-05). The days in «موقوف لعدم الرصيد» follow ST-176: not counted by default, or counted (S-08).
- Unpaid months add up, one line for each. A top-up pays the oldest month first, and the service opens again when none of its months is unpaid.
- The reminders of ST-143 come before the month ends, so they use the amount expected at that moment. A user who signs in later can raise it a little.
- 002 builds the record and the monthly charge. Top-up and order fees are in the first slice (001).

### T-29 Customer, vendor, agent, carrier

- **Decision**: no single "party" table. Each feature owns its record: agent (002, 008, 009), customer (001, 008), vendor (007), carrier (003, 009). Accounting and documents point to any of them with a pair: kind and id.
- **Why**: a customer has privacy rules that a vendor does not. One table would put both under the same rules.
- [analysis-cross-feature.md](../analysis-cross-feature.md) §5 names a shared base in 002. This pair is that base.

## Questions and gaps found in the specs

Found while planning. The owner answered them on 22 December 2026, and the specs were updated. S-02 is answered for now and returns after a test.

| ID | What we found | Decided rule | State |
|---|---|---|---|
| S-01 | 002 US1 scenario 3 said "no posting rule fires" when a service closes. FR-012 and 010 Edge Cases say the accounting entries continue | The entries continue in the background | fixed in 002 US1.3 |
| S-02 | The constitution, 001 FR-054 and ST-152 say Express has 10 GB per database. SQL Server 2025 Express has 50 GB (T-03) | No text changes now. The limit is read from the server. It is tested on the chosen server in the first week, and the result goes back to the owner | waits for the test. On 2026-12-27 the owner said the server is chosen later |
| S-03 | «الأدمن والحساب» did not say if the implementer is included | The implementer may prepare these settings in the **sandbox only**. They reach production only with the company owner's approval, also when the implementer has production access | *Founder decision 2026-12-22*, in 010 FR-040 and 002 FR-033 |
| S-04 | The specs did not say where the read-only data of a closed service can be read | Where an open screen links to it, and in the company's data export | *Founder decision 2026-12-22*, in 010 FR-012 |
| S-05 | The monthly charge on the 1st: for the month that ended, or the one that starts? | The month that ended, by day. The known downside is in the [plan risks](plan.md#risks) | *Founder decision 2026-12-22*, in 002 FR-011 and FR-011a |
| S-06 | Six or seven business types | Six at launch. The seventh, «شركة شحن», comes with 009 | fixed in 002 FR-032, 010 Assumptions, ST-135 |
| S-07 | 010 FR-020 named four records that can hold a value. ST-084 also uses the customer, and ST-166 the channel | Six records: product, warehouse, storefront, connection, customer, channel | fixed in 010 FR-020 |
| S-08 | From S-05: a service is read only because its charge was not paid. Are the read-only days charged too? | The platform admin chooses, with a new setting, ST-176. The default «متتحسبش» charges only the days the service was open. «تتحسب» charges them like any other day | *Founder decision 2026-12-22*: it is a setting, in 002 FR-011b. The default is our suggestion |

## Sources

Read on 22 December 2026.

1. [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
2. [Angular releases](https://angular.dev/reference/releases)
3. [Editions of SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025)
4. [Editions of SQL Server 2022](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2022)
5. [EF Core query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
6. [SQL Server row-level security](https://learn.microsoft.com/en-us/sql/relational-databases/security/row-level-security)
7. [sp_set_session_context](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-set-session-context-transact-sql)
8. [MediatR](https://github.com/jbogard/MediatR)
9. [Hangfire](https://github.com/HangfireIO/Hangfire) and its [editions](https://www.hangfire.io/pricing/)
10. [Quartz.NET](https://github.com/quartznet/quartznet)
11. [ClosedXML](https://github.com/ClosedXML/ClosedXML)
12. [Caddy automatic HTTPS](https://caddyserver.com/docs/automatic-https)
13. [Hybrid cache in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid) (used in C-08 of 010)
