# Implementation Plan: ERP Foundation

**Branch**: `002-erp-foundation` | **Date**: 2026-12-22 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/002-erp-foundation/spec.md`

**Planned together with**: [010 Everything is configured](../010-configuration-engine/plan.md). The two are one build. This plan holds the shared technical base, the folders, the build stages and the open questions for both.

## Summary

The base that every other feature stands on: client companies and their structure, people and roles, services paid from the wallet, configuration without code, approvals, notifications, search, audit, and the screens of the platform admin and the implementer.

The technical approach in six lines:

1. **One .NET 10 application** split into modules, one worker for jobs, and Angular 22 screens (T-01, T-02, T-07).
2. **One shared SQL Server database and dedicated ones** with the same tables. Platform data and company data never mix (T-04).
3. **Two walls between companies**: a filter in the code and a rule in the database (T-05).
4. **One versioned store** for everything an implementer builds, so history, difference and promotion are written once (T-15).
5. **The sandbox lives beside the company** in the same database, so a promotion is one transaction (T-21).
6. **Events and audit lines are saved with the change**. Later features, such as accounting, can read the old events (T-08, T-13).

## Technical Context

**Language/Version**: C# 14 on .NET 10 LTS; TypeScript with Angular 22

**Primary Dependencies**: ASP.NET Core, EF Core 10, SignalR, Hangfire (free edition), ClosedXML, Caddy. No MediatR and no message bus

**Storage**: SQL Server 2025 Express: one shared database, and dedicated ones for the largest companies. Files outside the database

**Testing**: xUnit, integration tests on a real SQL Server, structure tests, the module test kit (010), Playwright

**Target Platform**: one Linux VPS behind Caddy (Windows if the check in T-03 fails); modern browsers. Platform admin and implementer screens are desktop only; company screens also work on phones

**Project Type**: modular monolith with web dashboards. The Android agent app belongs to 009

**Performance Goals** (engineering targets of this plan, to be measured in the build):

| What | Target |
|---|---|
| Open a list or a record, 95 of 100 calls | under 300 ms on the server |
| Start data for a screen | under 200 ms |
| Ctrl+K results | under 300 ms |
| Promote a package of 200 changes | under 10 s |
| Dry run of 10,000 import rows | under 60 s |

**Constraints**: 1,410 MB of data memory and 4 cores for each SQL Server instance; no customer personal data in the audit log; a promotion is all or nothing; every text in Arabic and English

**Scale/Scope**: about 1,400 companies at launch (010 Assumptions), 10 times more later; 22 screens in 002 and 9 in 010

**NEEDS CLARIFICATION**: none that blocks. The owner answered S-01 to S-08 on 2026-12-22. S-02 returns after the first-week test ([research.md](research.md#questions-and-gaps-found-in-the-specs))

## Constitution Check

*Checked before research and again after the design. Constitution v2.0.0.*

| Principle | Result | How this plan meets it |
|---|---|---|
| I Pay for confirmed orders | ✅ | The charge key makes "once per order" true in the database (T-28). Fee rules are in the first slice |
| II Prepaid wallet | ✅ | Services are charged from the same wallet, never below the grace limit. Unpaid = read only for that service |
| III Customer data | ✅ | Marked fields, one gate, no personal data in audit, events, search or logs (T-14, 010 C-14) |
| IV, V WhatsApp and cards | ✅ | Not in this build. The notification matrix shows the WhatsApp texts as read only |
| VI Store status | ✅ | Account status, storefront status and module state are three separate things in the data |
| VII Arabic first | ✅ | Texts at run time, right-to-left first, Western digits (T-25) |
| VIII Accountability | ✅ | Reason, confirmation and an audit line for every admin action. A second person approves |
| IX One source of truth | ✅ | One service list, one notification matrix, one wallet, one role engine. Glossary terms are used |
| X Honest, accessible screens | ✅ | Shared parts with empty, loading, error and offline states; checked with an accessibility tool in the build |
| XI Configurable core | ✅ | Config items, sandbox, packages, templates, version kept on each document |
| XII Accounting integrity | ✅ | Money events are permanent and carry what 005 needs. No accounting is built here |
| XIII Self-explanatory | ✅ | Role homes, Ctrl+K, checklists, one pattern for list, form, document and approval |
| XIV Integration first | ✅ | Events have names and versions from day one. 003 adds the public API and webhooks |
| XV Data and reporting | ✅ | Record scope and company rules sit below every query. Report storage is A-01, before 004 |
| XVI Everything is configured | ✅ | Numbers come from the catalogue; seven rows were added, ST-171 to ST-177 ([catalogue](../010-configuration-engine/settings-catalog.md)) |
| Four fixed rules | ✅ | Charge key · permanent money events · audit in the same transaction · config items instead of client code |
| Platform constraints | ✅ | Same architecture and database model. The size limit of Express is read from the server and tested in the first week; the texts stay until then (S-02) |

**After the design**: passes, with no violation to justify.

## Project Structure

### Documentation

```text
specs/002-erp-foundation/
├── plan.md
├── research.md                   # T-01 to T-29, and questions S-01 to S-08
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── foundation-api.yaml       # API of the dashboards
│   ├── module-services.md        # audit, events, numbers, approvals, wallet …
│   └── config-package.md         # sandbox → production
└── tasks.md                      # the one build order for 002 and 010
```

### Source Code (repository root)

```text
src/
├── Kernel/                       # ids, money, time, errors, conditions and formulas
├── Platform/                     # EF base, company filter, transactions, events, clock
├── Modules/
│   ├── Configuration/            # 010
│   ├── Tenancy/                  # companies, data stores, services, partners, grants, overview
│   ├── Access/                   # users, sessions, team, roles, delegation
│   ├── Organization/             # legal entities, branches, warehouses, storefronts, agents
│   ├── Customization/            # config items, custom fields, layouts, numbering, sandbox, packages, templates, setup
│   ├── Approvals/
│   ├── Audit/
│   ├── Messaging/                # notification matrix and delivery
│   ├── Wallet/                   # wallet record, service charges
│   └── Workspace/                # search, saved views, attachments, import, export of all company data
│       (each module: X.Contracts, X)
├── Hosts/
│   ├── Api/
│   ├── Worker/
│   └── Migrator/                 # updates every database, one by one
web/
├── projects/
│   ├── admin/                    # platform admin and implementer console
│   ├── dashboard/                # the company
│   └── shared/                   # ui, config, api client, texts
tests/
├── <Module>.UnitTests/
├── <Module>.IntegrationTests/
├── ArchitectureTests/
├── Kits/ModuleTestKit/
└── e2e/
deploy/                           # Caddy, services, backup scripts
```

**Structure Decision**: one repository, one back end, one web workspace. `storefront` joins `web/projects` in the first slice. The 14 design exports in the root stay where they are.

## Build stages

One order for 002 and 010. Each stage ends with something that can be shown.

| Stage | Contents | Shown at the end |
|---|---|---|
| **1. Base** | hosts, both stores, ids, company walls, sign-in, forgotten password, email sender, audit, events, jobs, backup, the store of config items, the shared list and page parts, the first admin of a new server | Two companies. One cannot see the other, not even with a hand-written query |
| **2. Settings core** (010) | catalogue, values and levels, changes, lists, access check, customer data gate, test kit, the tables of profiles and business types | A setting changed at five levels, planned, and restored |
| **3. Companies and people** | company creation, structure, storefront and agent records, team and roles, business types and contract profiles (010), services on and off, wallet record, access for implementers and support, export of all company data, first version of the overview | US1 and US3 of 002, US1 to US3 of 010 |
| **4. Shared services** | approvals, notifications, workflow builder, attachments, search, homes, settings screens of the company | US4 and US5 of 002; second approval on fees and data mode |
| **5. Implementer** | custom fields, layouts, numbering, sandbox, packages, production access for an implementer, templates, import, setup wizard | US2 of 002, from template to promotion |
| **6. Services billing and overview** | monthly charge, reminders, unpaid state, the full operations overview, support mode, partners | US6 and US7 of 002 |

- The owner's order is 002 and 010 first, then the first slice. This plan keeps it.
- For information: the slice uses stages 1 to 4 only. If the owner wants it earlier, it could start after stage 4, beside stages 5 and 6.

The tasks are in [tasks.md](tasks.md) and [010 tasks.md](../010-configuration-engine/tasks.md), in one order of 12 steps.

**First week, four small trials** that could change a recommendation: the size limit of Express on the chosen server (T-03), with the result sent to the owner (S-02); the cost of row-level security on 5 million rows (T-05); the JSON type with EF Core 10 (T-16); Arabic word search (T-19). The first one waits for the server and does not stop the others or the build: the code reads the limit from the server. It must be done before the first live company.

## Requirement coverage

| Requirements | Where |
|---|---|
| FR-001, FR-002 | data-model "Rules for every table", `Tenant`, `LegalEntity`; T-04, T-05 |
| FR-003 | `Tenant` states, storefront status, `ModuleState` |
| FR-004 | T-12; `Tenant.Kind` = platform |
| FR-005 | `Storefront`, `StorefrontHost`, `StorefrontCounter` |
| FR-006 | `Agent`, `AgentRole`; one `CustodyKey` |
| FR-007 | `DataExport`; export service in module-services §7; ST-003, ST-177 |
| FR-008 | T-10; `SignInCode`, `User.LockedUntil` |
| FR-010 | `ModuleDefinition`; module manifest (010) |
| FR-011, FR-011a, FR-011b | T-28; ST-037, ST-038, ST-143; `ModuleCharge`; module estimate in the API |
| FR-012 | `SetupTask`; access check and closing check (010) |
| FR-020, FR-021, FR-022, FR-023 | T-15 to T-18, T-20; config items, `NumberCounter`, `ApprovalRequest` |
| FR-024 | T-12; `RoleAssignment`; config item `role` |
| FR-025 | T-24; config items; `NotificationDelivery` |
| FR-026 | T-23; `Attachment`; ST-127 |
| FR-027 | T-13, T-14; `AuditEntry`, `RecordHistory` |
| FR-030, FR-061 | T-11; `AccessGrant` |
| FR-031, FR-032 | `SetupTask`; templates in [config-package.md](contracts/config-package.md) §7. Steps of features not built yet (chart of accounts, taxes, connections) are hidden until they ship |
| FR-033 | T-21; [config-package.md](contracts/config-package.md) |
| FR-034 | T-22; `ImportRun`. In this build: agents, branches, warehouses. The others register their kind when their feature ships |
| FR-040, FR-041, FR-042, FR-043, FR-044, FR-045 | config item `role_home`; T-19; `web/projects/shared`; `SavedView`; module manifest texts |
| FR-050, FR-051 | T-25; `ExchangeRate`; `Tenant` and `LegalEntity` calendars |
| FR-060 | `TenantOverview`; T-05 (cross-company reading). Numbers of features not built yet show «—» |
| FR-062, FR-063, FR-064, FR-065, FR-066 | feature 010 |

**One gap in this build**: US1 asks for the invitation by WhatsApp and email. WhatsApp sending arrives with the first slice or 003. Until then: email, and a link the admin can copy (T-24).

## What the first slice receives

For the plan of 001 "First build slice":

| Ready from here | Contract |
|---|---|
| Company, legal entity, branch, warehouse, storefront with its host, status and order counter | data-model, "Structure" |
| Wallet with company **and** currency, charge with a unique key, line columns of 001 FR-022 | module-services §6 |
| All settings of confirmation, fees and wallet, loaded from its own manifest | 010 module-manifest |
| Data mode, open fields and the gate; stand-in order tests to run again on real orders | 010 settings-resolution §5 |
| Events kept for 005, audit, notifications, search, attachments, lists | module-services |

It must add: product, stock, order, customer, top-up, order fees, WhatsApp sending, the storefront app, and rules R-01 and 001 FR-040 on real orders.

## Technical choices and open questions

- **29 shared choices** (T-01 to T-29) with a recommendation each: [research.md](research.md#summary-of-technical-choices). **16 choices for settings** (C-01 to C-16): [010 research.md](../010-configuration-engine/research.md#summary).
- **Questions**: S-01 and S-03 to S-08 are decided and written in the specs. S-02 waits for the first-week test: [research.md](research.md#questions-and-gaps-found-in-the-specs).
- **Not decided here**, and safe with any answer:

| Decision | How the design stays open |
|---|---|
| F-01 one wallet for each currency (**decided 2026-12-28**, 001 FR-083) | the currency is in the wallet key |
| F-02 gift balance is separate (**decided 2026-12-28**, 001 FR-082) | a second balance can be added |
| F-09 agent with two roles, monthly price: counted in both services (**decided 2026-12-28**, FR-011) | `AgentRole` keeps each role |
| L-01 balance when a company leaves | the wallet stays, frozen, in a closed company |
| L-04, L-07 how long data is kept | nothing is deleted. Personal data has its own tables, so it can be removed later |
| L-06 «جزئي» and «ظاهر» | off until ST-011 is on for the market |
| A-01 reports | the event table and the read copy do not depend on the answer |

## Risks

| Risk | What we do |
|---|---|
| Memory of Express (1,410 MB for each instance) runs out before disk | Small ids, few indexes, archive, load test in stage 1. Next step: a second instance for dedicated databases, then a paid edition |
| The audit log grows fast (T-13) | Archive by month from the start; size on the health screen |
| The base takes long before anything can be sold | Six stages, each shown at its end; the slice can move earlier if the owner wants |
| Service charges come after the month ends (S-05, founder decision). If a company leaves, or its balance runs out, **up to one month of service fees can be lost**. If the admin sets ST-176 to «تتحسب», the days a service is stopped are charged too, so an unpaid amount can grow each month and may not be collected | Accepted by the owner. The reminders of ST-143 come before the charge, an unpaid service becomes read only at once, and the charge is tried again on every top-up. The platform admin sees the unpaid months of each company |
| One missing filter shows another company's data | Two walls, a test on every table, a separate user for cross-company reading |
| Generic parts (config items, custom fields) become hard to understand | Fixed list of types, each with a typed shape and five operations. No scripts |
| One server: if it stops, everything stops | Backup every 15 minutes in another place, weekly test restore, written recovery steps |

## Complexity Tracking

No constitution violation to justify.
