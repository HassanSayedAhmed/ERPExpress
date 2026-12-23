# Tasks: ERP Foundation (002)

**Input**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Built together with**: [010 tasks](../010-configuration-engine/tasks.md). It is one build with one order. Tasks here are T001 to T136; tasks of 010 are T201 to T279, so no number repeats.

**Tests**: included, because the spec of 010 asks for them (FR-091) and the plan names them (T-27, C-16). In each phase, write the tests first and see them fail.

## Format

`- [ ] ID [P] [Story] what to do, with the file`

- **[P]**: can run beside the other [P] tasks around it, because the files are different. If the task says "after T…", that task comes first.
- **[Story]**: the user story in [spec.md](spec.md). Setup, base and polish tasks have none.
- **`Table.Field` with data-model.md**: the rule for that field is in [data-model.md](data-model.md). Follow it there. It is not repeated here.
- T001 is a task. T-01 (with a dash) is a technical choice in the 002 research.
- "Screen 5" is the row number in the spec table of screens. ER-03, PA-02 and SH-07 are the drawings in the design files.

## The one order for 002 and 010

Do not finish one file and then start the other. Follow this table:

| Step | Stage | Do | Tasks | Then this works |
|---|---|---|---|---|
| 1 | 1 | 002 phases 1 and 2: setup and base | T001–T039 | One company cannot see another |
| 2 | 2 | 010 phases 1 to 5: settings core, US3, US7, US4 | T201–T240 | A setting is changed, planned and restored |
| 3 | 3 | 010 phase 6: contract profiles (US2) | T241–T247 | A profile is ready for the first company |
| 4 | 3 | 002 phase 3: create a company (US1) | T040–T057 | An owner signs in to a new company |
| 5 | 3 | 010 phase 7: open and close (US1) | T248–T255 | A closed service disappears everywhere |
| 6 | 3 | 002 phase 4: structure, people, roles (US3) | T058–T070 | A branch accountant sees one branch |
| 7 | 4 | 002 phases 5 and 6: search, homes, approvals, notifications (US4, US5) | T071–T094 | A document waits for approval |
| 8 | 4 | 010 phases 8 to 10: lists, company settings, second approval (US5, US6, US7) | T256–T272 | A fee needs a second admin |
| 9 | 5 | 002 phase 7: implementer (US2) | T095–T116 | A setup moves from sandbox to production |
| 10 | 5 | 010 phase 11: business types (US8) | T273–T275 | A company starts from a new type |
| 11 | 6 | 002 phases 8 to 10: billing, overview, partners (US1, US6, US7) | T117–T128 | Services are charged each month |
| 12 | 6 | Polish of both | T129–T136, T276–T279 | Both quickstarts pass |

---

## Phase 1: Setup (stage 1)

**Purpose**: the folders, the hosts, the build, and the four trials that can still change a choice.

- [ ] T001 Create the solution `Erp.slnx` with `global.json` (.NET 10), `Directory.Build.props` (nullable on, warnings are errors) and `Directory.Packages.props` (one place for versions), and the empty folders of [plan.md](plan.md) "Source Code"
- [ ] T002 Create the projects `src/Kernel/`, `src/Platform/`, and for each module a pair `X.Contracts` and `X` under `src/Modules/` (Configuration, Tenancy, Access, Organization, Customization, Approvals, Audit, Messaging, Wallet, Workspace), after T001
- [ ] T003 Create the hosts `src/Hosts/Api/`, `src/Hosts/Worker/` and `src/Hosts/Migrator/`. Each loads the modules from one list in `src/Platform/Modules/ModuleList.cs`, after T002
- [ ] T004 [P] Create the Angular 22 workspace in `web/` with the apps `admin` and `dashboard`, the libraries under `web/projects/shared/` (`ui`, `config`, `api`, `texts`), and the script `start:all` in `web/package.json`
- [ ] T005 [P] Create the test projects `tests/<Module>.UnitTests/`, `tests/<Module>.IntegrationTests/`, `tests/ArchitectureTests/` and `tests/Kits/ModuleTestKit/`. Integration tests use a real SQL Server (T-27), with one helper in `tests/Kits/Database/TestDatabase.cs`, after T002
- [ ] T006 [P] Set up Playwright in `tests/e2e/playwright.config.ts` with the projects `foundation` and `settings`, each run in Arabic right to left and in English left to right
- [ ] T007 [P] Add `.editorconfig`, the .NET analyzers, and ESLint with Prettier in `web/eslint.config.js`. A lint rule refuses `left` and `right` in styles (T-25)
- [ ] T008 Add the build in `.github/workflows/build.yml`: build, unit tests, architecture tests, integration tests on SQL Server, web build and e2e, after T005 and T006
- [ ] T009 [P] Trial 1: test the real size limit of SQL Server 2025 Express on the chosen server, with a script in `tests/Trials/ExpressLimit/`. Write the result under T-03 in [research.md](research.md) and take it to the owner (S-02). It needs the server, so the owner chooses it first
- [ ] T010 [P] Trial 2: measure row-level security on 5 million rows in `tests/Trials/RowSecurity/`, and write the result under T-05 in [research.md](research.md)
- [ ] T011 [P] Trial 3: try the native JSON type with EF Core 10 in `tests/Trials/JsonColumn/`, and write under T-16 in [research.md](research.md) if we use it or a text column
- [ ] T012 [P] Trial 4: try full-text search on cleaned Arabic words in `tests/Trials/ArabicSearch/`, and write the result under T-19 in [research.md](research.md)

**Checkpoint**: the empty solution builds, and the four results are written. If a trial changes a choice, update [research.md](research.md) before phase 2.

---

## Phase 2: Foundational (stage 1)

**Purpose**: the walls between companies, sign-in, audit and events. Nothing else can start before this phase.

### Tests

- [ ] T013 [P] Integration test in `tests/Platform.IntegrationTests/CompanyWallsTests.cs`: a user of فولت cannot read or write a ستايل كورنر record through the API, through EF, or with a hand-written query using the app's database user (quickstart 3)
- [ ] T014 [P] Integration test in `tests/Audit.IntegrationTests/AuditLogTests.cs`: a failed audit line fails the change; an audit line cannot be changed or deleted (quickstart 19); a personal field leaves only its name and a reference (quickstart 17); a reason with a phone number is refused (quickstart 18)
- [ ] T015 [P] Integration test in `tests/Platform.IntegrationTests/EventTests.cs`: an event is saved with its change or not at all, a listener gets events in order for each record, and a repeat changes nothing
- [ ] T016 [P] Architecture tests in `tests/ArchitectureTests/ModuleRulesTests.cs` for rules 1 to 4 of [module-services.md](contracts/module-services.md) §8: only `Contracts` are shared, no query without the company filter, no join between the two stores, and no direct use of the server clock

### Implementation

- [ ] T017 [P] Make the 64-bit id maker and its JSON form as text in `src/Kernel/Ids/RecordId.cs` (T-06)
- [ ] T018 [P] Make `Money`, the clock service and the error codes in `src/Kernel/Values/Money.cs`, `src/Kernel/Time/IClock.cs` and `src/Kernel/Errors/ErrorCode.cs`. Follow rules 4 and 5 of data-model.md "Rules for every table"
- [ ] T019 [P] Make the condition tree and the small formulas in `src/Kernel/Rules/Condition.cs` and `src/Kernel/Rules/Formula.cs`, with a readable sentence in Arabic and English for each. No scripts (T-17)
- [ ] T020 Make the platform store and the company store in `src/Platform/Data/PlatformStore.cs` and `src/Platform/Data/CompanyStore.cs`, with two connections that never share a transaction, and one transaction for all modules inside a company (T-04, T-07), after T017
- [ ] T021 Put the common table rules in `src/Platform/Data/TableConventions.cs`: company first in keys and indexes, scope columns, UTC, row version with the message «اتعدّل من … · اعرض الفرق», the `Custom` JSON column, `ConfigAt`, and the mark for personal fields (data-model.md "Rules for every table", 1 to 11), after T020
- [ ] T022 Create the platform tables Tenant, DataStore and StorefrontHost in `src/Modules/Tenancy/Tenancy/Data/`. Constraints are in data-model.md: `Tenant.Code`, `Tenant.Kind`, `Tenant.Environment`, `Tenant.SandboxOfTenantId`, `Tenant.BaseCurrency`, `Tenant.Status`, `Tenant.GoLiveOn`, `DataStore.Kind`, `DataStore.SizeLimit`, `StorefrontHost.Host`, `StorefrontHost.State`, `StorefrontHost.LastError`. After T021
- [ ] T023 Add the first wall in `src/Platform/Data/CompanyFilter.cs`: a named EF filter on every company table that no code can lift (T-05), after T021
- [ ] T024 Add the second wall in `src/Platform/Data/RowSecurity/`: a security policy for every company table, the company id set read only on the connection, and a separate read-only user for cross-company lists with each use logged (T-05), after T023
- [ ] T025 [P] Create User, Session, Membership and Invitation in `src/Modules/Access/Access/Data/Platform/`. Constraints are in data-model.md: `Session.Kind`, `Session.TenantId`, `Session.DeviceId`, `Session.EndedAt`, `Session.EndReason`, `Membership.State`, `Invitation.ExpiresAt`, `Invitation.UsedAt`. After T021
- [ ] T026 [P] Create Partner, Implementer and AccessGrant in `src/Modules/Tenancy/Tenancy/Data/Access/`. Constraints are in data-model.md: `Implementer.PartnerId`, `AccessGrant.Kind`, `AccessGrant.Area`, `AccessGrant.Modules`, `AccessGrant.EndsAt`, `AccessGrant.EndedAt`, `AccessGrant.EndedBy`. After T021
- [ ] T027 Build the audit log in `src/Modules/Audit/Audit/`: AuditEntry in both stores, RecordHistory, a save hook that writes in the same transaction, a database user with no edit or delete right, and the check that refuses a phone number in a reason (FR-027, T-13, T-14). Constraints are in data-model.md: `AuditEntry.ActorKind`, `AuditEntry.OnBehalfOf`, `AuditEntry.AccessGrantId`, `AuditEntry.Action`, `AuditEntry.RecordLabel`, `AuditEntry.Changes`, `AuditEntry.Reason`, `AuditEntry.LegalEntityId`, `AuditEntry.BranchId`, `RecordHistory.AuditEntryId`. After T021
- [ ] T028 Build events in `src/Platform/Events/`: BusinessEvent, EventDelivery, `Publish`, `Listen` and `Read from the start` ([module-services.md](contracts/module-services.md) §3). Constraints are in data-model.md: `BusinessEvent.StorefrontId`, `BusinessEvent.IsMoney`, `BusinessEvent.Data`, `EventDelivery.State`. After T021
- [ ] T029 Set up Hangfire in `src/Hosts/Worker/Jobs/` with the company time zone, retries, and the event delivery job (T-09), after T028
- [ ] T030 [P] Add the nightly seal in `src/Modules/Audit/Audit/Jobs/SealDayJob.cs` (AuditSeal: day, line count, hash) and its copy off the server, after T027 and T029
- [ ] T031 Build sign-in in `src/Modules/Access/Access/SignIn/`: password, server session in a protected cookie, a session key for the app, a second factor for platform admins and implementers, and ending a session at once (T-10). Endpoints: `/api/auth/*` and `/api/me/companies`. After T025
- [ ] T032 Build "who and where" in `src/Platform/Context/`: read `X-Tenant`, check on every call that the person may enter the company by membership or by a valid AccessGrant, and set the company on the connection ([module-services.md](contracts/module-services.md) §1). `/api/admin/*` opens only for a person with an active Membership in the platform's own company, because the admin screens of 010 come before the roles of T045. After T031, T026 and T024
- [ ] T033 Set up the API in `src/Hosts/Api/`: one error shape, `Idempotency-Key`, `X-Config-Version`, no request bodies in logs, and a test in `tests/ArchitectureTests/ApiContractTests.cs` that compares the running API with [foundation-api.yaml](contracts/foundation-api.yaml), after T032
- [ ] T034 Build the store of config items in `src/Modules/Customization/Customization/Items/`: ConfigItem, ConfigItemVersion, draft and publish, a published version never changes, and the five operations each type registers ([config-package.md](contracts/config-package.md) §2). Constraints are in data-model.md: `ConfigItem.Key`, `ConfigItem.State`, `ConfigItemVersion.State`, `ConfigItemVersion.PackageId`. Roles need it in stage 3, so it is built here. After T027
- [ ] T035 Finish `src/Hosts/Migrator/`: update every database one by one, stop and report on a failure, and `--reset --seed test` with three databases and the test companies فولت, ستايل كورنر and the platform's own company ([quickstart.md](quickstart.md) "Prepare"). Add `--first-admin` for a new server: it makes the platform's own company and one admin, who sets a password and a second factor at the first sign-in. After T022, T034, T028 and T032
- [ ] T036 [P] Build the shared parts in `web/projects/shared/ui/` from the design file `1 Design system.txt`: buttons, fields, dates, tables, dialogs, and the empty, loading, error and offline states. Light theme always, start and end instead of left and right, Western digits (FR-050, 001 FR-077), after T004
- [ ] T037 [P] Load texts at run time in `web/projects/shared/texts/`, with a switch between Arabic and English at any time (T-25, FR-050, ST-137). Check the licence and Angular 22 support of Transloco first, after T004
- [ ] T038 Build the two shells in `web/projects/admin/src/app/shell/` and `web/projects/dashboard/src/app/shell/` from `8 App shell and navigation.txt` (SH-01 to SH-05, SH-15, SH-18), with sign-in and the choice of company, after T036, T037 and T031
- [ ] T039 [P] Write `deploy/`: Caddy, the services, and encrypted backups (full each night, log every 15 minutes, a copy in another place) with a restore script `deploy/backup/restore.ps1` (T-26)

**Checkpoint (stage 1)**: two companies exist, and one cannot see the other, not even with a hand-written query. **Next: 010 phases 1 to 5 (stage 2).**

---

## Phase 3: User Story 1 - Platform admin creates a company and assigns services (P1) 🎯 (stage 3)

**Goal**: the admin creates a company with its services. The owner is invited, signs in and sees only what is open.

**Independent test**: create «لمسة للتجارة» with «المتجر الإلكتروني» and «الحسابات». The owner signs in and sees only those two services, plus the free ones.

**Needs**: 010 stage 2, and 010 phase 6 (US2) for the profile and the business type of a new company.

### Tests

- [ ] T040 [P] [US1] Integration test in `tests/Tenancy.IntegrationTests/CreateCompanyTests.cs`: a new company has everything in US1.1, and a stop in the middle followed by the same request gives one complete company (quickstart 1 and 2)
- [ ] T041 [P] [US1] Integration test in `tests/Wallet.IntegrationTests/ChargeTests.cs`: the same charge key twice gives one line, two charges at the same moment keep the balance right, and no charge passes the limit of its purpose
- [ ] T042 [P] [US1] E2E test in `tests/e2e/foundation/create-company.spec.ts`: from the create wizard to the first screen of the owner

### Implementation

- [ ] T043 [P] [US1] Create the structure tables in `src/Modules/Organization/Organization/Data/`: LegalEntity, Branch, Warehouse, Storefront, StorefrontCounter, ExchangeRate (FR-001, FR-005). Constraints are in data-model.md: `Branch.Code`, `Branch.IsSalesPoint`, `Warehouse.BranchId`, `Storefront.BranchId`, `Storefront.StockWarehouseId`, `Storefront.Status`, `ExchangeRate.Source`
- [ ] T044 [P] [US1] Create Member, RoleAssignment and MemberSignInMonth in `src/Modules/Access/Access/Data/Company/`. Constraints are in data-model.md: `Member.ManagerMemberId`, `Member.State`, `RoleAssignment.Scope`, `RoleAssignment.LegalEntityIds`, `RoleAssignment.BranchIds`, `MemberSignInMonth.Month`
- [ ] T045 [US1] Add the config item type `role` and the starting roles in `src/Modules/Access/Access/Roles/`: permissions, field rules and default scope (ST-117). The platform's own company gets the platform roles (FR-004, FR-024, T-12), after T034 and T044
- [ ] T046 [P] [US1] Create Wallet and WalletEntry in `src/Modules/Wallet/Wallet/Data/`. One place in the code decides how many wallets a company may have, and today it opens one, so F-01 stays open. Constraints are in data-model.md: `Wallet.Currency`, `WalletEntry.Type`, `WalletEntry.ChargeKey`, `WalletEntry.StorefrontId`, `WalletEntry.Base`, `WalletEntry.Method`, `WalletEntry.ActorId`
- [ ] T047 [US1] Build the wallet service in `src/Modules/Wallet/Wallet/WalletService.cs`: can charge, charge, add, balance and lines, with one money event for each line ([module-services.md](contracts/module-services.md) §6), and `GET /api/app/wallets`. Load the limits ST-043 and ST-044 with the wallet manifest, because the charge needs them now. After T046
- [ ] T048 [P] [US1] Load ModuleDefinition from the manifests in `src/Modules/Tenancy/Tenancy/Services/ModuleCatalogue.cs`: the eight services of FR-010 with what each one needs
- [ ] T049 [US1] Build company creation in `src/Modules/Tenancy/Tenancy/Creation/`: the repeatable steps in data-model.md "Creating a company", with `Tenant.ProvisioningStep` from data-model.md. It makes the first legal entity, branch, warehouse, storefront (if the store is on), wallet, owner and linked sandbox record, after T043, T045, T047 and T048
- [ ] T050 [US1] Build the account status in `src/Modules/Tenancy/Tenancy/Status/AccountStatus.cs`, with the moves in data-model.md for `Tenant.Status` and `Tenant.StatusReason`, and its effect on storefronts (FR-003, Principle VI), after T049
- [ ] T051 [US1] Build the invitation in `src/Modules/Access/Access/Invitations/`: an email, a link the admin can copy, the end time from ST-171, and accept. The email goes through a small sender in `src/Platform/Email/EmailSender.cs`, because notifications come later, and T089 uses the same sender. WhatsApp joins with the first slice or 003 (T-24), after T049
- [ ] T052 [US1] Turn a service on or off through the change path of 010 in `src/Modules/Tenancy/Tenancy/Services/ServiceSwitch.cs`: start its checklist (SetupTask) when it opens, keep its data read only when it closes, and let accounting events continue (FR-012, US1.3). Constraint in data-model.md: `SetupTask.State`. After T049
- [ ] T053 [US1] Build the price of a service in `src/Modules/Wallet/Wallet/Services/ServiceEstimate.cs`: price, expected charge for the current month by day, balance and charge date, from ST-037 and ST-038 (FR-011, FR-011a), with `GET /api/app/modules` and its estimate, after T047
- [ ] T054 [US1] Add the endpoints `/api/admin/tenants*`, `/api/invitations/*`, `/api/me/start` and `/api/app/account/pause` in `src/Modules/Tenancy/Tenancy/Api/` and `src/Modules/Access/Access/Api/`, after T050, T051 and T052
- [ ] T055 [P] [US1] Build screen 18 in `web/projects/admin/src/app/companies/`: list, create wizard and company page, from `7 Platform admin.txt` (PA-02), after T054
- [ ] T056 [P] [US1] Build screen 19 in `web/projects/admin/src/app/services/`: services, what each needs, prices and bundles by market with dates, limits, and «هيأثر على كام شركة» from the 010 preview (PA-03), after T053
- [ ] T057 [P] [US1] Build screen 3 in `web/projects/dashboard/src/app/settings/services/`: open services, and «تبان ومقفولة» with «اطلبها», from `14 ERP setup and implementer console.txt` (ER-01), after T053

**Checkpoint**: quickstart 1 and 2 pass. The monthly charge itself is phase 8. **Next: 010 phase 7 (US1).**

---

## Phase 4: User Story 3 - Owner manages structure, people and roles (P1) (stage 3)

**Goal**: the owner adds branches, warehouses, storefronts, agents and people, and each person sees only their part.

**Independent test**: add «فرع المعادي» with «مخزن المعادي», and invite «محاسب الفرع» for that branch only. They see only its records.

### Tests

- [ ] T058 [P] [US3] Integration test in `tests/Access.IntegrationTests/ScopeAndFieldTests.cs`: a branch role sees and writes only its branch, a person with two roles gets the wider scope for each permission, and a hidden field is gone from API, list and export (quickstart 6 and 7)
- [ ] T059 [P] [US3] Integration test in `tests/Organization.IntegrationTests/StructureTests.cs`: a second storefront has its own link, status and order numbers with the same wallet; a new role on «تامر» keeps the record and the custody key; a sales point is still one branch (quickstart 5, 8 and 9)
- [ ] T060 [P] [US3] E2E test in `tests/e2e/foundation/structure-and-roles.spec.ts`: add a branch, invite a person, sign in as them

### Implementation

- [ ] T061 [P] [US3] Create Agent, AgentRole and AgentDevice in `src/Modules/Organization/Organization/Data/Agents/` (FR-006). Constraints are in data-model.md: `Agent.UserId`, `Agent.CustodyKey`, `AgentRole.Role`
- [ ] T062 [US3] Build the structure service in `src/Modules/Organization/Organization/Structure/`: add, change and archive legal entities, branches, warehouses and agents, unique codes, and the limits of ST-004, after T061
- [ ] T063 [US3] Build storefronts in `src/Modules/Organization/Organization/Storefronts/`: branch, stock source, slug and host, status, and `TakeOrderNumber` from StorefrontCounter (FR-005). `grace` and `confirmations_paused` come from the wallet and are not stored, after T062
- [ ] T064 [P] [US3] Build currencies, exchange rates typed by hand, number and date formats, and fiscal calendars in `src/Modules/Organization/Organization/Money/` (FR-002, FR-051)
- [ ] T065 [US3] Apply roles on the server in `src/Modules/Access/Access/Enforcement/`: `Can`, field rules, and the record scope as a second named filter (FR-024, T-12). The 010 access check runs first, and a role can only narrow it, after T045
- [ ] T066 [US3] Build the team in `src/Modules/Access/Access/Team/`: invite, disable, roles of a person, sign-in months for active users, and the last owner cannot be removed, after T065
- [ ] T067 [US3] Add the endpoints `/api/app/structure/*` and `/api/app/members*` in `src/Modules/Organization/Organization/Api/` and `src/Modules/Access/Access/Api/`, after T063 and T066
- [ ] T068 [P] [US3] Build screen 4 in `web/projects/dashboard/src/app/settings/structure/`: tree and form, map point, the sales point switch, storefronts and agents (ER-02), after T067
- [ ] T069 [P] [US3] Build screen 5 in `web/projects/dashboard/src/app/settings/people/`: permission grid, field rules, scope, invite, «الدور ده هيشوف إيه», and a warning before a person locks themselves out (ER-03), after T067
- [ ] T070 [P] [US3] Build the branch and storefront switcher and the scope banner in `web/projects/dashboard/src/app/shell/scope/`, hidden when there is only one (screen 22, SH-08), after T067

**Checkpoint (stage 3)**: US1 and US3 of 002, and US1 to US3 of 010, work together.

---

## Phase 5: User Story 4 - Anyone finds anything in two steps (P1) (stage 4)

**Goal**: one search, one home for each role, and one pattern for lists and documents.

**Independent test**: press Ctrl+K, type «مندوب أحمد», and open the result. A new user sees a role home with today's tasks and a checklist.

### Tests

- [ ] T071 [P] [US4] Integration test in `tests/Workspace.IntegrationTests/SearchTests.cs`: Arabic word forms find the same record, results respect scope and closed services (quickstart 4), and hidden names and phones are never in the search table
- [ ] T072 [P] [US4] E2E test in `tests/e2e/foundation/find-anything.spec.ts`: the palette by keyboard only, the role home, an empty list, and a saved view

### Implementation

- [ ] T073 [US4] Build search in `src/Modules/Workspace/Workspace/Search/`: SearchEntry, the Arabic cleaner, full-text search, update in the transaction, and `GET /api/app/search` (FR-041, T-19)
- [ ] T074 [P] [US4] Add the config item type `role_home` and the starting homes in `src/Modules/Workspace/Workspace/Homes/` (FR-040, ST-118): cards, alerts, shortcuts, KPIs and the setup checklist
- [ ] T075 [P] [US4] Build the list service in `src/Modules/Workspace/Workspace/Lists/`: filters, columns, SavedView, bulk actions, and one export that passes the permission, the gate of 010 and the audit log (FR-042)
- [ ] T076 [P] [US4] Build attachments in `src/Modules/Workspace/Workspace/Attachments/`: files outside the database, real type check, size and types from ST-127 and ST-173, and a permission check on each open (FR-026, T-23)
- [ ] T077 [US4] Build screen 2 in `web/projects/shared/ui/command-palette/`: records from the API, and screens, settings and actions from the start data, with recent items and keyboard use (SH-07), after T073
- [ ] T078 [US4] Build screen 1 in `web/projects/dashboard/src/app/home/` (SH-11), after T074
- [ ] T079 [P] [US4] Build the shared list in `web/projects/shared/ui/list/`: filters, saved views, columns, bulk actions, export, and an empty state that teaches (FR-042, US4.3), after T075
- [ ] T080 [P] [US4] Build the shared document page in `web/projects/shared/ui/document/`: header, lines, totals, timeline, attachments, related documents and one main action (FR-043), after T076
- [ ] T081 [P] [US4] Build the title, purpose and «?» help, and the one ConfirmDialog with effect, amounts and undo, in `web/projects/shared/ui/page/` and `web/projects/shared/ui/confirm/` (FR-044, FR-045, SH-13)

**Checkpoint**: quickstart 4 passes, and every list and page of phases 3 and 4 uses the shared parts.

---

## Phase 6: User Story 5 - Approvals and notifications work the same everywhere (P2) (stage 4)

**Goal**: one approval engine and one notification matrix for every module.

**Independent test**: a stand-in document of 72,000 ج.م waits for the finance manager, is locked, and comes back with a reason.

### Tests

- [ ] T082 [P] [US5] Integration test in `tests/Approvals.IntegrationTests/ApprovalTests.cs` with a stand-in document: amount rule, lock, refuse without a reason, send again, delegation «بالنيابة عن», escalation, nobody approves their own request, and an old document keeps its workflow version (quickstart 14, 15 and 16)
- [ ] T083 [P] [US5] Integration test in `tests/Messaging.IntegrationTests/NotificationTests.cs`: the matrix chooses people and channels, a failed email is tried again, a sandbox sends nothing outside, and no hidden customer data is in a message
- [ ] T084 [P] [US5] E2E test in `tests/e2e/foundation/approvals.spec.ts`: request, inbox, refuse with a reason, change and send again

### Implementation

- [ ] T085 [US5] Add the config item type `workflow` in `src/Modules/Approvals/Approvals/Definitions/` (condition, steps, approvers, escalation, needed reasons), using the conditions of T019 (FR-023)
- [ ] T086 [US5] Build the approval engine in `src/Modules/Approvals/Approvals/Engine/`: ask, lock, decide, withdraw, and the event with the decision ([module-services.md](contracts/module-services.md) §5). Constraints are in data-model.md: `ApprovalRequest.State`, `ApprovalRequest.Amount`, `ApprovalRequest.ClosedAt`, `ApprovalStep.Mode`, `ApprovalStep.DueAt`, `ApprovalStep.EscalatedAt`, `ApprovalStep.State`, `ApprovalDecision.OnBehalfOf`, `ApprovalDecision.Reason`. After T085
- [ ] T087 [P] [US5] Build Delegation in `src/Modules/Access/Access/Delegations/` with `POST /api/app/delegations`: from, to, dates and reason (FR-023)
- [ ] T088 [US5] Add the escalation job in `src/Modules/Approvals/Approvals/Jobs/EscalateJob.cs`, after T086
- [ ] T089 [US5] Build notifications in `src/Modules/Messaging/Messaging/`: the matrix with the types `notification_rule` and `notification_template` (ST-122, ST-123), Notification, NotificationDelivery, in-app and email (with the sender of T051), retry, and one interface for later channels. The WhatsApp confirmation texts show as read only (FR-025, T-24)
- [ ] T090 [US5] Add the endpoints `/api/app/approvals*` and `/api/app/notifications` in `src/Modules/Approvals/Approvals/Api/` and `src/Modules/Messaging/Messaging/Api/`, after T086 and T089
- [ ] T091 [P] [US5] Build screen 10 in `web/projects/dashboard/src/app/approvals/`, used by the admin app too: document preview, why it needs you, approve or refuse, delegate, after T090
- [ ] T092 [P] [US5] Build screen 9 in `web/projects/dashboard/src/app/settings/workflows/`: conditions, steps, versions, and the plain sentence (ER-07), after T090
- [ ] T093 [P] [US5] Build screen 11 and the notification panel in `web/projects/dashboard/src/app/settings/notifications/` and `web/projects/shared/ui/notifications/` (SH-10), after T090
- [ ] T094 [P] [US5] Build screen 12 in `web/projects/dashboard/src/app/settings/audit/` with `GET /api/app/audit` and the logged view of a personal value (ER-08, FR-027), after T027

**Checkpoint (stage 4)**: 010 phase 10 (second approval) can start, because it uses this engine. The first build slice of 001 can start here if the owner wants it earlier (plan.md "Build stages").

---

## Phase 7: User Story 2 - Implementer configures a company without code (P1) (stage 5)

**Goal**: an implementer builds the setup in the sandbox and moves it to production in one step, with the owner's approval.

**Independent test**: in the sandbox, add the field «رقم السجل التجاري» to the branch and an approval over 50,000 ج.م, then promote. Production shows both, and the audit log shows the promotion. (The spec says the vendor; that record arrives with 007.)

### Tests

- [ ] T095 [P] [US2] Integration test in `tests/Customization.IntegrationTests/PromotionTests.cs`: all or nothing with one failing item (SC-005), a conflict that a person must choose, an admin-only setting left out, a changed package needs a new approval, and an implementer cannot change a role directly in production (quickstart 10 to 13a)
- [ ] T096 [P] [US2] Integration test in `tests/Customization.IntegrationTests/NumberingTests.cs`: two saves at the same moment give two numbers, a failed save loses none, a new year starts again, and a gap is logged (quickstart 22)
- [ ] T097 [P] [US2] Integration test in `tests/Customization.IntegrationTests/CustomFieldTests.cs`: all types, unique, required, hidden by role, personal, and an archived field still shown on old records
- [ ] T098 [P] [US2] Integration test in `tests/Workspace.IntegrationTests/ImportTests.cs`: 1,000 agents with 12 wrong rows, dry run first (quickstart 23)
- [ ] T099 [P] [US2] E2E test in `tests/e2e/foundation/sandbox-to-production.spec.ts`: wizard, field, compare, request and approve

### Implementation

- [ ] T100 [US2] Build custom fields in `src/Modules/Customization/Customization/Fields/`: the 10 types, checks, `CustomFieldIndex` for filter and unique, archive instead of delete (FR-020, ST-008, T-16). Constraints are in data-model.md: `CustomFieldIndex.TextValue`, `CustomFieldIndex.NumberValue`, `CustomFieldIndex.DateValue`. After T034
- [ ] T101 [P] [US2] Register the package types `legal_entity`, `branch`, `warehouse`, `setting`, `option` and `label` with their five operations in `src/Modules/Organization/Organization/Packaging/` and `src/Modules/Configuration/Configuration/Packaging/` ([config-package.md](contracts/config-package.md) §2)
- [ ] T102 [P] [US2] Add the type `form_layout` in `src/Modules/Customization/Customization/Layouts/`. A needed system field cannot be hidden (FR-021), after T034
- [ ] T103 [P] [US2] Build numbering in `src/Modules/Customization/Customization/Numbering/`: the type `number_series`, NumberCounter, NumberGap, `Take` and `Preview` ([module-services.md](contracts/module-services.md) §4, FR-022, ST-111). Constraint in data-model.md: `NumberCounter.BranchId`. After T034
- [ ] T104 [US2] Build the sandbox in `src/Modules/Customization/Customization/Sandbox/`: copy production's setup, keep the base, masked sample data, a masked full copy only on request, nothing leaves it, and a value the platform admin changes for the company reaches the sandbox in the same transaction (FR-033, ST-007, [config-package.md](contracts/config-package.md) §6), after T100
- [ ] T105 [US2] Build packages in `src/Modules/Customization/Customization/Packages/`: build, compare three states, conflicts, leave out admin-only settings, and file export and import. Constraints are in data-model.md: `ConfigPackage.Source`, `ConfigPackage.State`, `ConfigPackage.DecidedBy`, `ConfigPackage.DecisionNote`, `ConfigPackage.AppliedAt`, `ConfigPackage.FailedChange`, `PackageChange.Kind`, `PackageChange.Conflict`, `PackageChange.LeftOutReason`. After T104 and T101
- [ ] T106 [US2] Build the promotion in `src/Modules/Customization/Customization/Packages/ApplyPackage.cs`: the five steps of [config-package.md](contracts/config-package.md) §5 in one transaction, after the owner's approval of the exact content, after T105 and T086
- [ ] T107 [US2] Refuse with `needs_sandbox` when an implementer changes an «الأدمن والحساب» item directly in production, in `src/Modules/Customization/Customization/Items/PublishItem.cs`. When ST-007 is off for the company, the message says that the owner changes it (FR-033, S-03), after T105
- [ ] T108 [US2] Build the six starter templates as packages in `src/Modules/Customization/Customization/Templates/`, with «هيتضاف إيه» before applying. Items of a service that is not built yet wait, and are offered when it ships (FR-032), after T105
- [ ] T109 [P] [US2] Build the import in `src/Modules/Workspace/Workspace/Import/`: Excel and CSV, column mapping, dry run and real run with the same code, results, and the row limit ST-172. Kinds now: agents, branches, warehouses (FR-034, T-22). Constraint in data-model.md: `ImportRun.State`
- [ ] T110 [US2] Build the setup wizard service in `src/Modules/Tenancy/Tenancy/Setup/`: the 10 steps of FR-031, progress, skip and continue later. Steps of features that are not built stay hidden, after T108
- [ ] T111 [US2] Add the endpoints `/api/app/config-items/*`, `/api/app/sandbox/*`, `/api/app/packages*`, `/api/app/setup` and `/api/app/imports*` in `src/Modules/Customization/Customization/Api/`, `src/Modules/Tenancy/Tenancy/Api/` and `src/Modules/Workspace/Workspace/Api/`, after T106, T107, T109 and T110
- [ ] T112 [P] [US2] Build screens 6 and 7 in `web/projects/dashboard/src/app/settings/fields/` and `web/projects/dashboard/src/app/settings/layouts/`, with a live preview (ER-04, ER-05), after T111
- [ ] T113 [P] [US2] Build screen 8 in `web/projects/dashboard/src/app/settings/numbering/`, with the next number and the gap log (ER-06), after T111
- [ ] T114 [P] [US2] Build screen 13 in `web/projects/dashboard/src/app/import/` (ER-09), after T111
- [ ] T115 [P] [US2] Build screens 14 and 15 in `web/projects/admin/src/app/implementer/`: my companies with progress, and the wizard (ER-10, ER-11), after T111
- [ ] T116 [P] [US2] Build screens 16 and 17 in `web/projects/admin/src/app/implementer/packages/` and `web/projects/dashboard/src/app/settings/packages/`: templates, compare, send, and the owner's approval (ER-13), after T111

**Checkpoint (stage 5)**: an implementer takes a company from a template to production without code.

---

## Phase 8: Services billing (completes User Story 1) (stage 6)

**Goal**: services are charged from the wallet on the 1st for the month that ended.

**Independent test**: run the charge twice for the same month. There is one line for each service, and an unpaid service is read only until a top-up.

### Tests

- [ ] T117 [P] [US1] Integration test in `tests/Wallet.IntegrationTests/MonthlyChargeTests.cs` for quickstart 24, 25, 25a and 25b: days, two runs, a balance for one service of two, both values of ST-176, and the oldest line paid first

### Implementation

- [ ] T118 [US1] Build the monthly charge in `src/Modules/Wallet/Wallet/Services/MonthlyCharge.cs`: days on, active users, bundles, the price in force, the charge day ST-038, and the days counted by ST-176 (FR-011, FR-011b, T-28). Constraints are in data-model.md: `ModuleCharge.Period`, `ModuleCharge.Days`, `ModuleCharge.State`, `ModuleCharge.WalletEntryId`, `ModuleCharge.InvoiceLineRef`. The count for an agent with two roles stays in one replaceable place until F-09 is answered. After T047
- [ ] T119 [US1] Build the unpaid state in `src/Modules/Wallet/Wallet/Services/UnpaidServices.cs`: never below ST-043, pay in catalogue order, «موقوف لعدم الرصيد» as read only, and try again on each top-up, oldest first. Constraint in data-model.md: `ModuleState.State`. After T118
- [ ] T120 [US1] Send the reminders of ST-143 with the exact missing amount in `src/Modules/Wallet/Wallet/Jobs/ChargeReminderJob.cs`, after T118 and T089
- [ ] T121 [P] [US1] Show the charges in `web/projects/dashboard/src/app/settings/services/charges/` with `GET /api/app/module-charges`, and the unpaid state in the shell (SH-18), after T119

**Checkpoint**: quickstart 24 to 25b pass.

---

## Phase 9: User Story 6 - Platform admin sees all companies (P2) (stage 6)

**Goal**: one screen with stores, branches, agents, vendors, sales and alerts for every company.

**Independent test**: open «التشغيل», filter by a service, and open one company in read-only support mode with a reason.

### Tests

- [ ] T122 [P] [US6] Integration test in `tests/Tenancy.IntegrationTests/OverviewTests.cs`: numbers match the events, a number of a feature that is not built shows «—», and support access needs a reason, is read only, ends on time and is logged

### Implementation

- [ ] T123 [US6] Build TenantOverview in `src/Modules/Tenancy/Tenancy/Overview/`, filled from events, with the time of the last update (FR-060)
- [ ] T124 [US6] Build support access in `src/Modules/Tenancy/Tenancy/Access/SupportAccess.cs` on AccessGrant: reason, end time from ST-120, read only by default, and the owner can see and end it (FR-061), with `/api/admin/access-grants` and `/api/app/access-grants*`, after T026
- [ ] T125 [US6] Build screen 21 in `web/projects/admin/src/app/operations/` with the meaning of each number and the support banner (PA-05), after T123 and T124

**Checkpoint**: US6.1 passes with the numbers that exist. US6.2 (agent cash alert, ST-145) waits for 009.

---

## Phase 10: User Story 7 - Implementers and partners (P3) (stage 6)

**Goal**: the admin registers partners, gives them companies for a time, and follows progress.

**Independent test**: end an implementer's access while their console is open. The session closes, and the audit log stays.

### Tests

- [ ] T126 [P] [US7] Integration test in `tests/Tenancy.IntegrationTests/ImplementerAccessTests.cs`: no grant means no access, the end closes sessions at once, and the owner can end it (quickstart 20)

### Implementation

- [ ] T127 [US7] Build partners and implementer grants in `src/Modules/Tenancy/Tenancy/Partners/` with `/api/admin/partners`, the alert ST-174 before the end, and setup progress for each company (FR-030). Constraint in data-model.md: `Partner.State`. After T124
- [ ] T128 [US7] Build screen 20 in `web/projects/admin/src/app/partners/` (PA-04), after T127

**Checkpoint (stage 6)**: all stories of 002 work.

---

## Phase 11: Polish and checks

- [ ] T129 [P] Move audit months older than ST-175 to an archive database that the audit screen still reads, in `src/Modules/Audit/Audit/Jobs/ArchiveMonthJob.cs`. Nothing is deleted (ST-121, L-07)
- [ ] T130 [P] Show database size against the limit read from the server, the last backup and failed jobs in `web/projects/admin/src/app/health/`, with the data from `src/Modules/Tenancy/Tenancy/Health/` (`DataStore.LastBackupAt`)
- [ ] T131 [P] Measure the targets of plan.md "Performance Goals" with 1,400 companies in `tests/Trials/Load/`, and write the numbers in [plan.md](plan.md)
- [ ] T132 Restore last night's backup on another machine with `deploy/backup/restore.ps1`, and write the steps in `deploy/RECOVERY.md` (quickstart 26), after T039
- [ ] T133 [P] Run accessibility checks and all e2e tests in both directions in `tests/e2e/accessibility.spec.ts` (Principle X)
- [ ] T134 [P] Do a security review of sign-in, grants, the two walls, files and exports, and write the result in `specs/002-erp-foundation/checklists/security.md`
- [ ] T135 Test with people: SC-003 with 5 users for each role, SC-004, and SC-001 without the steps of 005 and 006. Write the results in `specs/002-erp-foundation/checklists/usability.md`
- [ ] T136 Check that all 34 settings of this build are loaded and tested (010 plan.md "What works with this build"), then run every row of [quickstart.md](quickstart.md) and correct the guide where the build differs

---

## Dependencies

```text
phases 1, 2 ─> [010 phases 1–6] ─> US1 ─> [010 US1] ─> US3 ─> US4 ─> US5 ─> US2 ─> billing (US1)
                                                                     │              └─> US6 ─> US7
                                                                     └─> [010 US5, US6, second approval]
```

- **US1** needs the settings core and the profiles of 010.
- **US3** needs a company (US1).
- **US4** needs records to find (US3). Its shared parts (`list`, `document`, `page`) can start earlier, beside US3.
- **US5** needs people and roles (US3).
- **US2** needs approvals (US5), and roles as config items (US3).
- **Billing** needs the wallet of US1 and the messages of US5.
- **US6 and US7** need companies (US1). They can start any time after US3 if there are people for them.

## Parallel examples

| Phase | Together |
|---|---|
| 1 | T009, T010, T011 and T012: the four trials |
| 2 | T017, T018 and T019 in the kernel, beside T036 and T037 on the web |
| US1 | T043, T044, T046 and T048; later T055, T056 and T057 |
| US3 | T061 and T064; later T068, T069 and T070 |
| US4 | T074, T075, T076 and T081 |
| US5 | T087 beside T085; later T091, T092 and T093 |
| US2 | T102, T103 and T109; later the five screens T112 to T116 |

## Strategy

- **First thing to show (MVP)**: steps 1 to 4 of the order table. The admin creates a company on a profile, and its owner signs in.
- **Then** one step at a time. Stop at each checkpoint, run its quickstart rows, and show it.
- **The first build slice of 001** can start after step 8, beside steps 9 to 12, if the owner wants it earlier.

## Not in these tasks

| What | Why | Comes with |
|---|---|---|
| WhatsApp invitation and WhatsApp or SMS notifications | no channel yet (T-24) | the first slice or 003 |
| Agent cash alert (US6.2, ST-145) | no custody yet | 009 and 005 |
| Chart of accounts, taxes and opening balances in the wizard and templates | those tables do not exist yet | 005 and 006 |
| Import of products, customers, vendors, accounts, stock and price lists | each kind registers when its feature ships | 001, 005, 007, 008, 009 |
| One wallet for each currency | the owner decides (F-01). The table allows it | — |
| FR-062 to FR-066 | they are feature 010 | 010 tasks |
