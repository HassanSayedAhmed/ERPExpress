# Tasks: ERP Foundation (002)

**Input**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Built together with**: [010 tasks](../010-configuration-engine/tasks.md). It is one build with one order. Tasks here are T001 to T148; tasks of 010 are T201 to T281, so no number repeats.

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
| 1 | 1 | 002 phases 1 and 2: setup and base | T001–T046 | One company cannot see another |
| 2 | 2 | 010 phases 1 to 5: settings core, US3, US7, US4 | T201–T241 | A setting is changed, planned and restored |
| 3 | 3 | 010 phase 6: contract profiles (US2) | T242–T248 | A profile is ready for the first company |
| 4 | 3 | 002 phase 3: create a company (US1) | T047–T070 | An owner signs in to a new company, and can export its data |
| 5 | 3 | 010 phase 7: open and close (US1) | T249–T258 | A closed service disappears everywhere |
| 6 | 3 | 002 phase 4: structure, people, roles (US3) | T071–T084 | A branch accountant sees one branch |
| 7 | 4 | 002 phases 5 and 6: search, homes, approvals, notifications (US4, US5) | T085–T105 | A document waits for approval |
| 8 | 4 | 010 phases 8 to 10: lists, company settings, second approval (US5, US6, US7) | T259–T274 | A fee needs a second admin |
| 9 | 5 | 002 phase 7: implementer (US2) | T106–T128 | A setup moves from sandbox to production |
| 10 | 5 | 010 phase 11: business types (US8) | T275–T277 | A company starts from a new type |
| 11 | 6 | 002 phases 8 to 10: billing, overview, partners (US1, US6, US7) | T129–T140 | Services are charged each month |
| 12 | 6 | Polish of both | T141–T148, T278–T281 | Both quickstarts pass |

---

## Phase 1: Setup (stage 1)

**Purpose**: the folders, the hosts, the build, and the four trials that can still change a choice.

- [x] T001 Create the solution `Erp.slnx` with `global.json` (.NET 10), `Directory.Build.props` (nullable on, warnings are errors) and `Directory.Packages.props` (one place for versions), and the empty folders of [plan.md](plan.md) "Source Code"
- [x] T002 Create the projects `src/Kernel/`, `src/Platform/`, and for each module a pair `X.Contracts` and `X` under `src/Modules/` (Configuration, Tenancy, Access, Organization, Customization, Approvals, Audit, Messaging, Wallet, Workspace), after T001
- [x] T003 Create the hosts `src/Hosts/Api/`, `src/Hosts/Worker/` and `src/Hosts/Migrator/`. Each loads the modules from one list in `src/Platform/Modules/ModuleList.cs`, after T002
- [x] T004 [P] Create the Angular 22 workspace in `web/` with the apps `admin` and `dashboard`, the libraries under `web/projects/shared/` (`ui`, `config`, `api`, `texts`), and the script `start:all` in `web/package.json`
- [x] T005 [P] Create the test projects `tests/<Module>.UnitTests/`, `tests/<Module>.IntegrationTests/`, `tests/ArchitectureTests/` and `tests/Kits/ModuleTestKit/`. Integration tests use a real SQL Server (T-27), with one helper in `tests/Kits/Database/TestDatabase.cs`, after T002
- [x] T006 [P] Set up Playwright in `tests/e2e/playwright.config.ts` with the projects `foundation` and `settings`, each run in Arabic right to left and in English left to right
- [x] T007 [P] Add `.editorconfig`, the .NET analyzers, and ESLint with Prettier in `web/eslint.config.js`. A lint rule refuses `left` and `right` in styles (T-25)
- [x] T008 Add the build in `.github/workflows/build.yml`: build, unit tests, architecture tests, integration tests on SQL Server, web build and e2e, after T005 and T006
- [ ] T009 [P] Trial 1: test the real size limit of SQL Server 2025 Express on the chosen server, with a script in `tests/Trials/ExpressLimit/`. Write the result under T-03 in [research.md](research.md) and take it to the owner (S-02). It needs the server, so the owner chooses it first. It stops no other task, because the code reads the limit from the server. It must be done before the first live company
- [x] T010 [P] Trial 2: measure row-level security on 5 million rows in `tests/Trials/RowSecurity/`, and write the result under T-05 in [research.md](research.md)
- [x] T011 [P] Trial 3: try the native JSON type with EF Core 10 in `tests/Trials/JsonColumn/`, and write under T-16 in [research.md](research.md) if we use it or a text column
- [x] T012 [P] Trial 4: try full-text search on cleaned Arabic words in `tests/Trials/ArabicSearch/`, and write the result under T-19 in [research.md](research.md)

**Checkpoint**: the empty solution builds, and the results of trials 2, 3 and 4 are written. Trial 1 can come later. If a trial changes a choice, update [research.md](research.md) before phase 2.

---

## Phase 2: Foundational (stage 1)

**Purpose**: the walls between companies, sign-in, audit and events. Nothing else can start before this phase.

### Tests

- [x] T013 [P] Integration test in `tests/Platform.IntegrationTests/CompanyWallsTests.cs`: a user of فولت cannot read or write a ستايل كورنر record through the API, through EF, or with a hand-written query using the app's database user (quickstart 3)
- [x] T014 [P] Integration test in `tests/Audit.IntegrationTests/AuditLogTests.cs`: a failed audit line fails the change; an audit line cannot be changed or deleted (quickstart 19); a personal field leaves only its name and a reference (quickstart 17); a reason with a phone number is refused (quickstart 18)
- [x] T015 [P] Integration test in `tests/Platform.IntegrationTests/EventTests.cs`: an event is saved with its change or not at all, a listener gets events in order for each record, and a repeat changes nothing
- [x] T016 [P] Integration test in `tests/Access.IntegrationTests/ForgotPasswordTests.cs`: a code works once and for 10 minutes, 5 wrong passwords lock the sign-in, an unknown account gets the same answer, and old sessions end (FR-008, quickstart 28)
- [x] T017 [P] Architecture tests in `tests/ArchitectureTests/ModuleRulesTests.cs` for rules 1 to 4 of [module-services.md](contracts/module-services.md) §8: only `Contracts` are shared, no query without the company filter, no join between the two stores, no direct use of the server clock, and no personal field in an event (§3)

### Implementation

- [x] T018 [P] Make the 64-bit id maker and its JSON form as text in `src/Kernel/Ids/RecordId.cs` (T-06)
- [x] T019 [P] Make `Money`, the clock service and the error codes in `src/Kernel/Values/Money.cs`, `src/Kernel/Time/IClock.cs` and `src/Kernel/Errors/ErrorCode.cs`. Follow rules 4 and 5 of data-model.md "Rules for every table"
- [x] T020 [P] Make the condition tree and the small formulas in `src/Kernel/Rules/Condition.cs` and `src/Kernel/Rules/Formula.cs`, with a readable sentence in Arabic and English for each. No scripts (T-17)
- [x] T021 Make the platform store and the company store in `src/Platform/Data/PlatformStore.cs` and `src/Platform/Data/CompanyStore.cs`, with two connections that never share a transaction, and one transaction for all modules inside a company (T-04, T-07), after T018
- [x] T022 Put the common table rules in `src/Platform/Data/TableConventions.cs`: company first in keys and indexes, scope columns, UTC, row version with the message «اتعدّل من … · اعرض الفرق», the `Custom` JSON column, `ConfigAt`, and the mark for personal fields (data-model.md "Rules for every table", 1 to 11), after T021
- [x] T023 Create the platform tables Tenant, DataStore and StorefrontHost in `src/Modules/Tenancy/Tenancy/Data/`. Constraints are in data-model.md: `Tenant.Code`, `Tenant.Kind`, `Tenant.Environment`, `Tenant.SandboxOfTenantId`, `Tenant.BaseCurrency`, `Tenant.Status`, `Tenant.GoLiveOn`, `DataStore.Kind`, `DataStore.State`, `DataStore.SizeLimit`, `StorefrontHost.Host`, `StorefrontHost.State`, `StorefrontHost.LastError`. After T022
- [x] T024 Add the first wall in `src/Platform/Data/CompanyFilter.cs`: a named EF filter on every company table that no code can lift (T-05), after T022
- [x] T025 Add the second wall in `src/Platform/Data/RowSecurity/`: a security policy for every company table, the company id set read only on the connection, and a separate read-only user for cross-company lists with each use logged (T-05), after T024
- [x] T026 [P] Create User, Session, SignInCode, Membership and Invitation in `src/Modules/Access/Access/Data/Platform/`. Constraints are in data-model.md: `User.State`, `User.LockedUntil`, `SignInCode.Channel`, `SignInCode.ExpiresAt`, `SignInCode.UsedAt`, `Session.Kind`, `Session.TenantId`, `Session.DeviceId`, `Session.EndedAt`, `Session.EndReason`, `Membership.State`, `Invitation.ExpiresAt`, `Invitation.UsedAt`. After T022
- [x] T027 [P] Create Partner, Implementer and AccessGrant in `src/Modules/Tenancy/Tenancy/Data/Access/`. Constraints are in data-model.md: `Implementer.PartnerId`, `Implementer.State`, `AccessGrant.State`, `AccessGrant.ReadOnly`, `AccessGrant.Kind`, `AccessGrant.Area`, `AccessGrant.Modules`, `AccessGrant.EndsAt`, `AccessGrant.EndedAt`, `AccessGrant.EndedBy`. After T022
- [x] T028 Build the audit log in `src/Modules/Audit/Audit/`: AuditEntry in both stores, RecordHistory, a save hook that writes in the same transaction, a database user with no edit or delete right, and the check that refuses a phone number in a reason (FR-027, T-13, T-14). Constraints are in data-model.md: `AuditEntry.ActorKind`, `AuditEntry.OnBehalfOf`, `AuditEntry.AccessGrantId`, `AuditEntry.Action`, `AuditEntry.RecordLabel`, `AuditEntry.Changes`, `AuditEntry.Reason`, `AuditEntry.LegalEntityId`, `AuditEntry.BranchId`, `RecordHistory.AuditEntryId`. After T022
- [x] T029 Build events in `src/Platform/Events/`: BusinessEvent, EventDelivery, `Publish`, `Listen` and `Read from the start` ([module-services.md](contracts/module-services.md) §3). Constraints are in data-model.md: `BusinessEvent.StorefrontId`, `BusinessEvent.IsMoney`, `BusinessEvent.Data`, `EventDelivery.State`. After T022
- [x] T030 Set up Hangfire in `src/Hosts/Worker/Jobs/` with the company time zone, retries, and the event delivery job (T-09), after T029
- [x] T031 [P] Build a small email sender in `src/Platform/Email/EmailSender.cs`: a text in Arabic and English, a retry by a job, and a local folder in tests. The invitation and the password code need it before notifications exist, and notifications use the same sender later. After T030
- [x] T032 [P] Encrypt secrets in `src/Platform/Security/SecretStore.cs`: the keys of the second factor now, gateway keys later. The key stays outside the database (T-14)
- [x] T033 [P] Add the nightly seal in `src/Modules/Audit/Audit/Jobs/SealDayJob.cs` (AuditSeal: day, line count, hash) and its copy off the server, after T028 and T030
- [x] T034 Build sign-in in `src/Modules/Access/Access/SignIn/`: password, server session in a protected cookie, a session key for the app, a second factor for platform admins and implementers, and ending a session at once (T-10). Endpoints: `/api/auth/sign-in`, `/api/auth/second-factor/setup`, `/api/auth/second-factor`, `/api/auth/sign-out` and `/api/me/companies`. After T026 and T032
- [x] T035 Build the forgotten password in `src/Modules/Access/Access/SignIn/ForgotPassword.cs` with `/api/auth/forgot-password` and `/api/auth/reset-password`, and the lock after 5 wrong passwords (FR-008). The code goes by email, and by WhatsApp when that channel ships. After T034 and T031
- [x] T036 Build "who and where" in `src/Platform/Context/`: read `X-Tenant`, check on every call that the person may enter the company by membership or by a valid AccessGrant, and set the company on the connection ([module-services.md](contracts/module-services.md) §1). `/api/admin/*` opens only for a person with an active Membership in the platform's own company, because the admin screens of 010 come before the roles of phase 3. After T034, T027 and T025
- [x] T037 Set up the API in `src/Hosts/Api/`: one error shape, `Idempotency-Key` with IdempotentCall and its nightly clean-up (data-model.md "Events"), `X-Config-Version`, no request bodies in logs, and a test in `tests/ArchitectureTests/ApiContractTests.cs` that compares the running API with [foundation-api.yaml](contracts/foundation-api.yaml) and [settings-api.yaml](../010-configuration-engine/contracts/settings-api.yaml). A path that is not built yet is in a list in the test, and the list is empty at the end of stage 6. After T036
- [x] T038 Build the store of config items in `src/Modules/Customization/Customization/Items/`: ConfigItem, ConfigItemVersion, draft and publish, a published version never changes, and the five operations each type registers ([config-package.md](contracts/config-package.md) §2). Constraints are in data-model.md: `ConfigItem.Key`, `ConfigItem.State`, `ConfigItemVersion.State`, `ConfigItemVersion.PackageId`. Add the endpoints `/api/app/config-items/*`. Roles, workflows, homes and notifications need them in stages 3 and 4, so they are built here. After T028 and T037
- [x] T039 Build the list service in `src/Modules/Workspace/Workspace/Lists/`: filters, columns, SavedView, bulk actions, and one export that passes the permission and the audit log, with `/api/app/saved-views/{listKey}` (FR-042). The customer data gate of 010 phase 5 joins the same export. After T037
- [x] T040 Finish `src/Hosts/Migrator/`: update every database one by one, stop and report on a failure, and `--reset --seed test` with three databases and the test companies فولت, ستايل كورنر and the platform's own company ([quickstart.md](quickstart.md) "Prepare"). Each later phase adds its own tables to the seed. Add `--first-admin` for a new server: it makes the platform's own company and one admin, who sets a password and a second factor at the first sign-in (FR-004, quickstart 27). After T023, T038, T029 and T036
- [x] T041 [P] Build the shared parts in `web/projects/shared/ui/` from the design file `1 Design system.txt`: buttons, fields, dates, tables, dialogs, and the empty, loading, error and offline states. Light theme always, start and end instead of left and right, Western digits (FR-050, 001 FR-077), after T004
- [x] T042 [P] Load texts at run time in `web/projects/shared/texts/`, with a switch between Arabic and English at any time (T-25, FR-050, ST-137). Check the licence and Angular 22 support of Transloco first, after T004
- [x] T043 [P] Build the shared list in `web/projects/shared/ui/list/`: filters, saved views, columns, bulk actions, export, and an empty state that teaches (FR-042, US4.3), after T041 and T039
- [x] T044 [P] Build the title, purpose and «?» help, and the one ConfirmDialog with effect, amounts and undo, in `web/projects/shared/ui/page/` and `web/projects/shared/ui/confirm/` (FR-044, FR-045, SH-13), after T041
- [x] T045 Build the two shells in `web/projects/admin/src/app/shell/` and `web/projects/dashboard/src/app/shell/` from `8 App shell and navigation.txt` (SH-01 to SH-05, SH-15, SH-18), with sign-in, the setup of the second factor, the forgotten password (drawn in `6 Merchant - sign in, overview, products, shipping, settings.txt`), the choice of company, and «افتحها من الكمبيوتر» with a link to copy when the admin app opens on a phone (Assumptions). After T041, T042 and T035
- [ ] T046 [P] Write `deploy/`: Caddy, the services, and encrypted backups (full each night, log every 15 minutes, a copy in another place) with a restore script `deploy/backup/restore.ps1`, a test restore each week in `deploy/backup/test-restore.ps1`, and an encrypted server disk (T-14, T-26)

### What is still open in stage 1

Each task was compared with the code in `main` (commit `3b81219`) on 2026-12-24. A task is ticked only when every part of its text is in the code. T016, T025, T026, T027, T031, T035, T038 and T039 were finished later on the same day, T005, T041, T043, T044 and T045 on 2026-12-27, and T007, T017, T022 and T023 on 2026-12-28. **44 of 46 are done and ticked. The two that are left wait for the first server.**

| Task | State | What is missing |
|---|---|---|
| T009 | waits | The script ran on a developer machine only. The owner chooses the server first (S-02) |
| T046 | waits | The code is complete. **The Linux parts were never run**, so it needs the first server (S-02): start `erp-backup@full` by hand and look for the line `files.… saved` (deploy/README.md, part 4) |

Notes on ticked tasks:

- T007: the rule is in `web/lint/sides.js`, with its own tests in `web/lint/sides.test.js`, and `npm run lint` runs both. It reads style files, the styles of a component, and `style`, `[style.…]`, `[ngStyle]`, `align` and `<style>` in templates. It refuses `left` and `right` as a whole word of CSS, so also `border-top-left-radius` and `background-position: left top`. In a style file a class name such as `.left` is refused too.
- T017: an event follows the same check as a saved answer (`SavedAnswer.FirstRefused`), at every depth. It may hold ids, amounts, times, numbers and choices. Any text is refused until the code marks it with `NotPersonal`, now in `src/Kernel/Values/`, so that the `Contracts` of a module can use it. The check cannot know that a marked text is really a code, so the person who reviews the change looks at each new mark. A test makes the catalogue of all modules, so a wrong event fails the build and not the first use on a server.
- T022: `<erp-fault>` says who saved first and when, on every screen that shows a refusal. «من دقيقتين» is used for the first day, then the date and the time. A screen that edits a record gives `[compare]`, which reads the record again, and then «اعرض الفرق» shows both values of each field that is different. The person saves their change, takes the saved one, or closes and goes on typing. **No screen edits a record yet**, so today only the page of the shared parts uses it, and its server is played by the test. Each new edit screen must give `[compare]`: it is not checked by a tool.
- T023: `DataStore.State` is active, updating or failed, as in data-model.md. `retired` was never used and is removed. The Migrator writes the state of each company store around its update. If the Migrator is killed in the middle, the state stays `updating` until the next run. The state is not in the audit log, because no person changes it. Nothing reads it yet: the health screen (T142) shows it.
- T006, two runs at the same time: two worktrees that ran the browser tests together broke each other, because both made the same databases again. `E2E_SLOT=1` gives a run its own ports and databases.
- T005, the kit: `services.AddStandIns(new StandIns())` in `tests/Kits/ModuleTestKit/` puts a stand-in in the place of every service that a module calls and that exists today. It works without a database, and on `TestDatabase.NewServices` with `HasDatabase = true`. A service can stay real. `SameRulesTests` runs the same tests on the real service and on its stand-in for config items, events, the audit log, emails, companies and the permission of a list, so these cannot become different. Sessions and grants have tests of their stand-in only. An event, an email or an item stays in its stand-in when the transaction fails later, so a test about that needs the real service. The list stand-in does not filter or sort.
- T005, what comes later: approvals, wallet, numbering, custom fields, attachments, search, import, company export and files out are not built, so they have no stand-in yet. The table in [module-services.md](contracts/module-services.md) §8 names the task of each one. Rule 5 in `tests/ArchitectureTests/ModuleRulesTests.cs` fails the build when one of them adds an interface without a stand-in.
- T005, the test projects: each module with code has its own `<Module>.IntegrationTests`, and the build fails without it. A module that is still empty gets its project with its first code, because a project with no tests fails the run. `<Module>.UnitTests` is made only where a part needs no database: today that is Access.
- T005, a fault found on the way: about once in many runs, the test users could not be made, because a new step of 30 seconds began between the second factor code and its check. `Seeder.AddUserAsync` now tries once more with a new code. It is about test users only. Real sign-in was not wrong.
- T008: the build file is complete. Its result on GitHub was not seen in this check.
- T025: the worker asks every 5 seconds, so it writes about 17,000 log lines a day for each company store. `Worker:EventDeliverySeconds` changes this.
- T027: nothing gives a grant yet. T061 does, and it must let the owner agree to an implementer's grant on production (`waiting_owner` → `active`), or refuse it (`ended`). The API contract has no address for this answer yet, so T061 adds one.
- T031: the sender takes a text in both languages from its caller, and only the password code uses it so far. The text of the invitation is part of T060. It was tested with a small mail server of the tests, not with a real provider and not with encryption (`StartTls`, `Tls`). The first server needs the `Email__*` values (deploy/README.md, part 2).
- T032: the code is in `src/Platform/SecretKeys.cs`, not in `src/Platform/Security/SecretStore.cs`.
- T033: the job writes the seal and its copy to a folder. Taking that folder off the server is part of T046. .NET gives each key file the mode `0600` whatever `UMask` says, so the backup service, and not SQL Server, has the right `CAP_DAC_READ_SEARCH`.
- T037: `X-Config-Version` was always 0 in stage 1. It is real since 010 T217.
- T035: a person with a phone and no email gets no code until the WhatsApp channel ships, and the answer does not say so. The screen says it, and sends the person to the one who added them. No screen can add an email to a person yet. A wrong, old or used code and an unknown account all get `code_not_right` (410). The count of wrong passwords is in memory, so a restart before the fifth one starts it again. The lock itself is in the database.
- T045: the forgotten password is one page in both apps, `/forgot-password`. It differs from the drawing in four things. The words say email, not WhatsApp (T-24). One field takes the number or the email. The code and the new password are on one page, because the server checks them together. «فاضلك محاولتين» and the time when the lock ends are not shown, because the server does not send them. The person signs in again after the change, so the second factor is still asked. The email is in the language saved for the person (Arabic until they can change it), not in the language of the page.
- T045, the state of the account: `/api/me/companies` sends `status`, and `statusReason` for the owner only, because a reason can say what a customer or a person did. The dashboard shows a banner on every page for every state except «شغال», and a mark beside the name in the choice of company. «ليه؟» opens the reason under the banner. The unpaid state of a service is T133.
- T045, what the next tasks must do for it: no company has an owner in `Tenant.OwnerUserId` until T058, so nobody sees a reason before it. No screen or endpoint changes the state until T059 and T066, so the browser tests change the answer of the server. The banner of «قيد المراجعة» says that the messages that confirm orders wait, which is the default of ST-032. When stage 2 brings ST-032, T059 must send what is paused, and the banner must say that and not a fixed text.
- T045, differences from the drawing (SH-18): the drawing says the orders of the store will not be confirmed and the review usually takes one working day. The banner says that the confirmation messages wait (001 FR-053), and gives no time, because no rule has one. The time when the review started and «كلّم الدعم» (file 6) are not shown: the time is not stored, and the support page has no task yet.

- T038: until roles are applied (T078), only members of the platform's own company pass a permission check (`PlatformMembersOnly` in `src/Platform/Context/Permissions.cs`). So a company cannot use these endpoints yet, and nothing is open by mistake. The permissions are `config_item.<type>.view`, `.edit` and `.publish`. No type is registered yet: each comes with its own task. `sentence` of the contract is not in the answer, because no type gives one yet. A restore (`restoresVersionNo`) is refused while there is a draft. `needs_sandbox` is T118.
- T039: a module registers a list with `ListSource<T>` and calls `ILists.PageAsync` in its own route. No module has a list yet, so the tests use a list of their own. The same permission rule as T038 holds: `<list>.view`, `<list>.export`, one for each action, and `saved_view.share`. The limits (50 rows in a page, at most 200, 50,000 rows in a file, 200 records in one action, 100 values in one filter) are in the section `Lists` of the server's settings, and move to the settings catalogue in stage 2. A column that reads a field with `[Personal]` is left out of the list, the search and the file until the gate joins (010 T238, T239). An export leaves the number of rows and the format in the audit log, not the filters, because a person can type anything in them. A bulk action saves each record alone and has no `Idempotency-Key`: the step checks the state of the record. A choice column has no order. Measured on a developer machine with 50,000 rows: a page in less than 80 ms for 95 of 100 calls, a CSV file in 0.3 s and an Excel file in 2.2 s.
- T039, on GitHub: the build of commit `30d6d1d` failed, because the sample list of the tests cut its SQL script at the line ends of Windows. The code of the product was not wrong. The fix is in `tests/Kits/Database/ParcelList.cs`. The build of the next commit, `1c50e66`, passed on GitHub, which runs on Linux.
- T041: `Formats` in `web/projects/shared/ui/src/formats.ts` is the one place for numbers and dates. Every time is in the zone of the company, which `/api/me/companies` now sends (`timeZone`). The week starts on Saturday (`Formats.weekStart`) until it is a setting (stage 2). A day is typed (1/12/2026, also with Arabic digits) or picked. A fifth state, `denied`, was added for «مش متاح ليك».
- T043: a screen writes `<erp-list key="…" source="…">`. The fields of a row must have the keys of the columns. Differences from the drawing: the person chooses the columns but not their order, and the tabs with counts above the shipments list belong to that screen. The filters, the order and the view are in the address of the page. The words of the search are not, because a person can type the phone of a customer. The columns and narrow rows are kept in the browser, not on the account. Without a connection the list shows the offline state, not the last rows. A company user gets «مش متاح ليك» until T078, by the same rule as T038.
- T041 and T043, for tests: no module has a list yet. So `tests/Kits/SampleApi` is the real API with a sample list where everything is allowed, and the page `/c/<company>/parts` shows every part. Both are for a developer's machine: the page is not in the real build, and the program stops outside Development. The browser tests now run on this API, so they do not test permissions of the list on the server. `ListTests` does.
- T043, the same company page is never used again for another company (`NewPageForEachCompany` in the dashboard's `app.config.ts`), so rows of one company cannot stay on the screen in another.
- T044, the top of a page: every screen starts with `<erp-page-head>`. Its title, purpose, help and example are required, so a screen that forgets one does not build. `<erp-help>` is the same «?» beside a field or a number. «المزيد» uses it now. The pages that say «الشاشة دي لسه بتتبني» do not: each screen brings its own words when it is built. The help of each setting comes from the manifest (010).
- T044, the question: `Confirm.ask({…})` in `web/projects/shared/ui/src/confirm/confirm.ts` is the one ConfirmDialog. It always says whether the step can be undone. It shows the amounts, what changes, and asks for a reason when the API needs one (3 letters or more). The work runs inside it, so a refusal of the server is read there and a second press does not send it twice. Every way out is a no. A delete that can come back does not ask: it uses a toast with «تراجع». Two parts of the drawings are left for the screens that need them: the message to the company in the admin questions (no API sends one yet), and «اشحن المحفظة» in the place of the button when the balance is not enough (wallet).
- SH-13: the rest of the help system has no task yet: the menu of «؟» (مقالات، جولة سريعة، الجديد، كلّمنا), the help centre, the tours, and the link «اعرف أكتر» in «?». Its words are not written either (G-05). No button for them is shown until then.

**Order for the rest**: T009 and T046 wait for the server (S-02). Nothing else is left in stage 1.

**Checkpoint (stage 1)**: two companies exist, and one cannot see the other, not even with a hand-written query. **Next: 010 phases 1 to 5 (stage 2).**

---

## Phase 3: User Story 1 - Platform admin creates a company and assigns services (P1) 🎯 (stage 3)

**Goal**: the admin creates a company with its services. The owner is invited, signs in and sees only what is open.

**Independent test**: create «لمسة للتجارة» with «المتجر الإلكتروني» and «الحسابات». The owner signs in and sees only those two services, plus the free ones.

**Needs**: 010 stage 2, and 010 phase 6 (US2) for the profile and the business type of a new company.

### Tests

- [ ] T047 [P] [US1] Integration test in `tests/Tenancy.IntegrationTests/CreateCompanyTests.cs`: a new company has everything in US1.1, and a stop in the middle followed by the same request gives one complete company (quickstart 1 and 2)
- [ ] T048 [P] [US1] Integration test in `tests/Wallet.IntegrationTests/ChargeTests.cs`: the same charge key twice gives one line, two charges at the same moment keep the balance right, and no charge passes the limit of its purpose
- [ ] T049 [P] [US1] Integration test in `tests/Workspace.IntegrationTests/DataExportTests.cs`: one file for each kind, no hidden customer data, it works in a closed company, and an implementer is refused (FR-007, quickstart 29)
- [ ] T050 [P] [US1] Integration test in `tests/Tenancy.IntegrationTests/AccessGrantTests.cs`: no grant means no access, the end closes the sessions at once, the owner can end it, and the audit log stays (quickstart 20)
- [ ] T051 [P] [US1] E2E test in `tests/e2e/foundation/create-company.spec.ts`: from the create wizard to the first screen of the owner

### Implementation

- [ ] T052 [P] [US1] Create the structure tables in `src/Modules/Organization/Organization/Data/`: LegalEntity, Branch, Warehouse, Storefront, StorefrontCounter, ExchangeRate (FR-001, FR-005). Constraints are in data-model.md: `Branch.Code`, `Branch.IsSalesPoint`, `Warehouse.BranchId`, `Storefront.BranchId`, `Storefront.StockWarehouseId`, `Storefront.Status`, `ExchangeRate.Source`
- [ ] T053 [P] [US1] Create Member, RoleAssignment and MemberSignInMonth in `src/Modules/Access/Access/Data/Company/`. Constraints are in data-model.md: `Member.ManagerMemberId`, `Member.State`, `RoleAssignment.Scope`, `RoleAssignment.LegalEntityIds`, `RoleAssignment.BranchIds`, `MemberSignInMonth.Month`
- [ ] T054 [US1] Add the config item type `role` and the starting roles in `src/Modules/Access/Access/Roles/`: permissions, field rules and default scope (ST-117). The platform's own company gets the platform roles (FR-004, FR-024, T-12), after T038 and T053
- [ ] T055 [P] [US1] Create Wallet and WalletEntry in `src/Modules/Wallet/Wallet/Data/`. One place in the code decides how many wallets a company may have, and today it opens one, in the base currency. The rule is one for each currency (F-01, decided 2026-12-28, 001 FR-083). Constraints are in data-model.md: `Wallet.Currency`, `Wallet.State`, `WalletEntry.Type`, `WalletEntry.ChargeKey`, `WalletEntry.StorefrontId`, `WalletEntry.Base`, `WalletEntry.Method`, `WalletEntry.ActorId`
- [ ] T056 [US1] Build the wallet service in `src/Modules/Wallet/Wallet/WalletService.cs`: can charge, charge, add, balance and lines, with one money event for each line ([module-services.md](contracts/module-services.md) §6), and `GET /api/app/wallets`. Load the limits ST-043 and ST-044 with the wallet manifest, because the charge needs them now. After T055
- [ ] T057 [P] [US1] Load ModuleDefinition from the manifests in `src/Modules/Tenancy/Tenancy/Services/ModuleCatalogue.cs`: the eight services of FR-010 with what each one needs
- [ ] T058 [US1] Build company creation in `src/Modules/Tenancy/Tenancy/Creation/`: the repeatable steps in data-model.md "Creating a company", with `Tenant.ProvisioningStep` from data-model.md. It makes the first legal entity, branch, warehouse, storefront (if the store is on), wallet, owner and linked sandbox record, after T052, T054, T056 and T057
- [ ] T059 [US1] Build the account status in `src/Modules/Tenancy/Tenancy/Status/AccountStatus.cs`, with the moves in data-model.md for `Tenant.Status` and `Tenant.StatusReason`, and its effect on storefronts (FR-003, Principle VI). The banner in the shell must follow ST-032 (see the notes of T045 in stage 1). After T058
- [ ] T060 [US1] Build the invitation in `src/Modules/Access/Access/Invitations/`: an email, a link the admin can copy, the end time from ST-171, and accept. WhatsApp joins with the first slice or 003 (T-24). After T058 and T031
- [ ] T061 [US1] Build access from outside in `src/Modules/Tenancy/Tenancy/Access/Grants.cs` on AccessGrant: give, end, and close the sessions at the end, for an implementer (sandbox) and for support, with a reason and the end time of ST-120 (FR-030, FR-061, T-11). Creating a company can name its implementer. Endpoints: `/api/admin/access-grants` and `/api/app/access-grants*`. After T058
- [ ] T062 [US1] Create TenantOverview in `src/Modules/Tenancy/Tenancy/Overview/`, filled from events, with the columns that the list of companies needs: status, services, storefronts, branches, wallet balance, implementer and go-live. Phase 9 adds the rest. After T058
- [ ] T063 [US1] Turn a service on through the change path of 010 in `src/Modules/Tenancy/Tenancy/Services/ServiceSwitch.cs`: start its checklist (SetupTask) when it opens (FR-012). Closing a service is not offered yet. 010 phase 7 adds it, with the closing check. Constraint in data-model.md: `SetupTask.State`. After T058
- [ ] T064 [US1] Build the price of a service in `src/Modules/Wallet/Wallet/Services/ServiceEstimate.cs`: price, expected charge for the current month by day, balance and charge date, from ST-037 and ST-038 (FR-011, FR-011a), with `GET /api/app/modules` and its estimate, after T056
- [ ] T065 [US1] Build the export of all company data in `src/Modules/Workspace/Workspace/DataExport/` with DataExport and `/api/app/data-exports*` (FR-007): a job, one file for each kind, ST-003 for closed services, the time of ST-177, and an audit line for each export and download. Files go through one interface, `src/Platform/Files/FileStore.cs`, that attachments use later (T-23). Constraints are in data-model.md: `DataExport.State`, `DataExport.StorageKey`, `DataExport.FailReason`, `DataExport.ReadyAt`, `DataExport.ExpiresAt`. After T058 and T039
- [ ] T066 [US1] Add the endpoints `/api/admin/tenants*`, `/api/invitations/*`, `/api/me/start` and `/api/app/account/pause` in `src/Modules/Tenancy/Tenancy/Api/` and `src/Modules/Access/Access/Api/`, after T059, T060, T063, T061 and T062
- [ ] T067 [P] [US1] Build screen 18 in `web/projects/admin/src/app/companies/`: list, create wizard and company page, from `7 Platform admin.txt` (PA-02), after T066
- [ ] T068 [P] [US1] Build screen 19 in `web/projects/admin/src/app/services/`: services, what each needs, prices and bundles by market with dates, limits, and «هيأثر على كام شركة» from the 010 preview (PA-03), after T064
- [ ] T069 [P] [US1] Build screen 3 in `web/projects/dashboard/src/app/settings/services/`: open services, and «تبان ومقفولة» with «اطلبها», from `14 ERP setup and implementer console.txt` (ER-01), after T064
- [ ] T070 [P] [US1] Build the export page in `web/projects/dashboard/src/app/settings/data-export/`: ask, progress, download and the end time. It is not drawn yet, so use the shared page and list parts. After T065

**Checkpoint**: quickstart 1, 2, 20 and 29 pass. The monthly charge itself is phase 8. **Next: 010 phase 7 (US1).**

---

## Phase 4: User Story 3 - Owner manages structure, people and roles (P1) (stage 3)

**Goal**: the owner adds branches, warehouses, storefronts, agents and people, and each person sees only their part.

**Independent test**: add «فرع المعادي» with «مخزن المعادي», and invite «محاسب الفرع» for that branch only. They see only its records.

### Tests

- [ ] T071 [P] [US3] Integration test in `tests/Access.IntegrationTests/ScopeAndFieldTests.cs`: a branch role sees and writes only its branch, a person with two roles gets the wider scope for each permission, and a hidden field is gone from API, list and export (quickstart 6 and 7). Run the customer data gate test of 010 phase 5 again with real roles
- [ ] T072 [P] [US3] Integration test in `tests/Organization.IntegrationTests/StructureTests.cs`: a second storefront has its own link, status and order numbers with the same wallet; a new role on «تامر» keeps the record and the custody key; a sales point is still one branch (quickstart 5, 8 and 9)
- [ ] T073 [P] [US3] E2E test in `tests/e2e/foundation/structure-and-roles.spec.ts`: add a branch, invite a person, sign in as them

### Implementation

- [ ] T074 [P] [US3] Create Agent, AgentRole and AgentDevice in `src/Modules/Organization/Organization/Data/Agents/` (FR-006). Constraints are in data-model.md: `Agent.UserId`, `Agent.CustodyKey`, `Agent.Active`, `AgentRole.Role`, `AgentRole.Active`
- [ ] T075 [US3] Build the structure service in `src/Modules/Organization/Organization/Structure/`: add, change and archive legal entities, branches, warehouses and agents, unique codes, and the limits of ST-004, after T074
- [ ] T076 [US3] Build storefronts in `src/Modules/Organization/Organization/Storefronts/`: branch, stock source, slug and host, status, and `TakeOrderNumber` from StorefrontCounter (FR-005). `grace` and `confirmations_paused` come from the wallet and are not stored, after T075
- [ ] T077 [P] [US3] Build currencies, exchange rates typed by hand, number and date formats, and fiscal calendars in `src/Modules/Organization/Organization/Money/` (FR-002, FR-051)
- [ ] T078 [US3] Apply roles on the server in `src/Modules/Access/Access/Enforcement/`: `Can`, field rules, and the record scope as a second named filter (FR-024, T-12). The 010 access check runs first, and a role can only narrow it. `Can` replaces `PlatformMembersOnly` behind `IPermissions` (T038), and the field rules join the columns of a list in `ListRun.Columns` (T039). After T054
- [ ] T079 [US3] Build the team in `src/Modules/Access/Access/Team/`: invite, disable, roles of a person, sign-in months for active users, and the last owner cannot be removed, after T078
- [ ] T080 [US3] Add the endpoints `/api/app/structure/*` and `/api/app/members*` in `src/Modules/Organization/Organization/Api/` and `src/Modules/Access/Access/Api/`, after T076 and T079
- [ ] T081 [P] [US3] Build screen 4 in `web/projects/dashboard/src/app/settings/structure/`: tree and form, map point, the sales point switch, storefronts and agents (ER-02), after T080
- [ ] T082 [P] [US3] Build screen 5 in `web/projects/dashboard/src/app/settings/people/`: permission grid, field rules, scope, invite, «الدور ده هيشوف إيه», and a warning before a person locks themselves out (ER-03), after T080
- [ ] T083 [P] [US3] Show people from outside in `web/projects/dashboard/src/app/settings/people/outside/`: who, why, until when, and «إنهاء الدخول» (FR-030, screen 5). After T061 and T080
- [ ] T084 [P] [US3] Build the branch and storefront switcher and the scope banner in `web/projects/dashboard/src/app/shell/scope/`, hidden when there is only one (screen 22, SH-08), after T080

**Checkpoint (stage 3)**: US1 and US3 of 002, and US1 to US3 of 010, work together.

---

## Phase 5: User Story 4 - Anyone finds anything in two steps (P1) (stage 4)

**Goal**: one search, one home for each role, and one pattern for lists and documents.

**Independent test**: press Ctrl+K, type «مندوب أحمد», and open the result. A new user sees a role home with today's tasks and a checklist.

### Tests

- [ ] T085 [P] [US4] Integration test in `tests/Workspace.IntegrationTests/SearchTests.cs`: Arabic word forms find the same record, results respect scope and closed services (quickstart 4), and hidden names and phones are never in the search table
- [ ] T086 [P] [US4] E2E test in `tests/e2e/foundation/find-anything.spec.ts`: the palette by keyboard only, the role home, an empty list, and a saved view

### Implementation

- [ ] T087 [US4] Build search in `src/Modules/Workspace/Workspace/Search/`: SearchEntry, the Arabic cleaner with the rule for «ال» (T-19), full-text search, update in the transaction, and `GET /api/app/search` (FR-041, T-19)
- [ ] T088 [P] [US4] Add the config item type `role_home` and the starting homes in `src/Modules/Workspace/Workspace/Homes/` (FR-040, ST-118): cards, alerts, shortcuts, KPIs and the setup checklist
- [ ] T089 [P] [US4] Build attachments in `src/Modules/Workspace/Workspace/Attachments/`: files outside the database, real type check, preview, size and types from ST-127 and ST-173, and a permission check on each open, with `/api/app/attachments` (FR-026, T-23). Constraint in data-model.md: `Attachment.State`. It uses the FileStore of T065
- [ ] T090 [US4] Build screen 2 in `web/projects/shared/ui/command-palette/`: records from the API, and screens, settings and actions from the start data, with recent items and keyboard use (SH-07), after T087
- [ ] T091 [US4] Build screen 1 in `web/projects/dashboard/src/app/home/` (SH-11), after T088
- [ ] T092 [P] [US4] Build the shared document page in `web/projects/shared/ui/document/`: header, lines, totals, timeline, attachments, related documents and one main action (FR-043), after T089

**Checkpoint**: quickstart 4 passes.

---

## Phase 6: User Story 5 - Approvals and notifications work the same everywhere (P2) (stage 4)

**Goal**: one approval engine and one notification matrix for every module.

**Independent test**: a stand-in document of 72,000 ج.م waits for the finance manager, is locked, and comes back with a reason.

### Tests

- [ ] T093 [P] [US5] Integration test in `tests/Approvals.IntegrationTests/ApprovalTests.cs` with a stand-in document: amount rule, lock, refuse without a reason, send again, delegation «بالنيابة عن», escalation, nobody approves their own request, and an old document keeps its workflow version (quickstart 14, 15 and 16)
- [ ] T094 [P] [US5] Integration test in `tests/Messaging.IntegrationTests/NotificationTests.cs`: the matrix chooses people and channels, a failed email is tried again, a sandbox sends nothing outside, and no hidden customer data is in a message
- [ ] T095 [P] [US5] E2E test in `tests/e2e/foundation/approvals.spec.ts`: request, inbox, refuse with a reason, change and send again

### Implementation

- [ ] T096 [US5] Add the config item type `workflow` in `src/Modules/Approvals/Approvals/Definitions/` (condition, steps, approvers, escalation, needed reasons), using the conditions of T020 (FR-023)
- [ ] T097 [US5] Build the approval engine in `src/Modules/Approvals/Approvals/Engine/`: ask, lock, decide, withdraw, and the event with the decision ([module-services.md](contracts/module-services.md) §5). Constraints are in data-model.md: `ApprovalRequest.State`, `ApprovalRequest.Amount`, `ApprovalRequest.ClosedAt`, `ApprovalStep.Mode`, `ApprovalStep.DueAt`, `ApprovalStep.EscalatedAt`, `ApprovalStep.State`, `ApprovalDecision.Decision`, `ApprovalDecision.OnBehalfOf`, `ApprovalDecision.Reason`. After T096
- [ ] T098 [P] [US5] Build Delegation in `src/Modules/Access/Access/Delegations/` with `POST /api/app/delegations`: from, to, dates and reason (FR-023)
- [ ] T099 [US5] Add the escalation job in `src/Modules/Approvals/Approvals/Jobs/EscalateJob.cs`, after T097
- [ ] T100 [US5] Build notifications in `src/Modules/Messaging/Messaging/`: the matrix with the types `notification_rule` and `notification_template` (ST-122, ST-123), Notification, NotificationDelivery, in-app and email (with the sender of T031), retry, and one interface for later channels. The WhatsApp confirmation texts show as read only. Register the events of earlier phases too: the end of a contract (ST-139) and a changed data mode (010 US4.6). Constraint in data-model.md: `NotificationDelivery.State` (FR-025, T-24)
- [ ] T101 [US5] Add the endpoints `/api/app/approvals*` and `/api/app/notifications` in `src/Modules/Approvals/Approvals/Api/` and `src/Modules/Messaging/Messaging/Api/`, after T097 and T100
- [ ] T102 [P] [US5] Build screen 10 in `web/projects/dashboard/src/app/approvals/`, used by the admin app too: document preview, why it needs you, approve or refuse, delegate, after T101
- [ ] T103 [P] [US5] Build screen 9 in `web/projects/dashboard/src/app/settings/workflows/`: conditions, steps, versions, and the plain sentence (ER-07), after T101
- [ ] T104 [P] [US5] Build screen 11 and the notification panel in `web/projects/dashboard/src/app/settings/notifications/` and `web/projects/shared/ui/notifications/` (SH-10), after T101
- [ ] T105 [P] [US5] Build screen 12 in `web/projects/dashboard/src/app/settings/audit/` with `GET /api/app/audit` and `GET /api/app/audit/personal/{historyId}`, the logged view of a personal value (ER-08, FR-027), after T028

**Checkpoint (stage 4)**: 010 phase 10 (second approval) can start, because it uses this engine. The first build slice of 001 can start here if the owner wants it earlier (plan.md "Build stages").

---

## Phase 7: User Story 2 - Implementer configures a company without code (P1) (stage 5)

**Goal**: an implementer builds the setup in the sandbox and moves it to production in one step, with the owner's approval.

**Independent test**: in the sandbox, add the field «رقم السجل التجاري» to the branch and an approval over 50,000 ج.م, then promote. Production shows both, and the audit log shows the promotion. (The spec says the vendor; that record arrives with 007.)

### Tests

- [ ] T106 [P] [US2] Integration test in `tests/Customization.IntegrationTests/PromotionTests.cs`: all or nothing with one failing item (SC-005), a conflict that a person must choose, an admin-only setting left out, a changed package needs a new approval, and an implementer cannot change a role directly in production (quickstart 10 to 13a)
- [ ] T107 [P] [US2] Integration test in `tests/Customization.IntegrationTests/NumberingTests.cs`: two saves at the same moment give two numbers, a failed save loses none, a new year starts again, and a gap is logged (quickstart 22)
- [ ] T108 [P] [US2] Integration test in `tests/Customization.IntegrationTests/CustomFieldTests.cs`: all types, unique, required, hidden by role, personal, and an archived field still shown on old records
- [ ] T109 [P] [US2] Integration test in `tests/Workspace.IntegrationTests/ImportTests.cs`: 1,000 agents with 12 wrong rows, dry run first (quickstart 23)
- [ ] T110 [P] [US2] E2E test in `tests/e2e/foundation/sandbox-to-production.spec.ts`: wizard, field, compare, request and approve

### Implementation

- [ ] T111 [US2] Build custom fields in `src/Modules/Customization/Customization/Fields/`: the 10 types, checks, `CustomFieldIndex` for filter and unique, archive instead of delete (FR-020, ST-008, T-16). Constraints are in data-model.md: `CustomFieldIndex.TextValue`, `CustomFieldIndex.NumberValue`, `CustomFieldIndex.DateValue`. After T038
- [ ] T112 [P] [US2] Register the package types `legal_entity`, `branch`, `warehouse`, `setting`, `option` and `label` with their five operations in `src/Modules/Organization/Organization/Packaging/` and `src/Modules/Configuration/Configuration/Packaging/` ([config-package.md](contracts/config-package.md) §2)
- [ ] T113 [P] [US2] Add the type `form_layout` in `src/Modules/Customization/Customization/Layouts/`. A needed system field cannot be hidden (FR-021), after T038
- [ ] T114 [P] [US2] Build numbering in `src/Modules/Customization/Customization/Numbering/`: the type `number_series`, NumberCounter, NumberGap, `Take` and `Preview` ([module-services.md](contracts/module-services.md) §4, FR-022, ST-111). Constraint in data-model.md: `NumberCounter.BranchId`. After T038
- [ ] T115 [US2] Build the sandbox in `src/Modules/Customization/Customization/Sandbox/`: copy production's setup, keep the base, masked sample data, a masked full copy only on request, nothing leaves it, and a value the platform admin changes for the company reaches the sandbox in the same transaction (FR-033, ST-007, [config-package.md](contracts/config-package.md) §6), after T111
- [ ] T116 [US2] Build packages in `src/Modules/Customization/Customization/Packages/`: build, compare three states, conflicts, leave out admin-only settings, and file export and import. Constraints are in data-model.md: `ConfigPackage.Source`, `ConfigPackage.State`, `ConfigPackage.DecidedBy`, `ConfigPackage.DecisionNote`, `ConfigPackage.AppliedAt`, `ConfigPackage.FailedChange`, `PackageChange.Kind`, `PackageChange.Conflict`, `PackageChange.LeftOutReason`. After T115 and T112
- [ ] T117 [US2] Build the promotion in `src/Modules/Customization/Customization/Packages/ApplyPackage.cs`: the five steps of [config-package.md](contracts/config-package.md) §5 in one transaction, after the owner's approval of the exact content, after T116 and T097
- [ ] T118 [US2] Refuse with `needs_sandbox` when an implementer changes an «الأدمن والحساب» config item directly in production (010 phase 9 does the same for settings), in `src/Modules/Customization/Customization/Items/PublishItem.cs`. When ST-007 is off for the company, the message says that the owner changes it (FR-033, S-03), after T116
- [ ] T119 [US2] Let an implementer into production only after the owner approves it, in `src/Modules/Tenancy/Tenancy/Access/ProductionAccess.cs`. It uses the approval engine, and the grant waits as `waiting_owner` (Assumptions, T-11). After T097 and T061
- [ ] T120 [US2] Build the six starter templates as packages in `src/Modules/Customization/Customization/Templates/`, with «هيتضاف إيه» before applying. Items of a service that is not built yet wait, and are offered when it ships (FR-032), after T116
- [ ] T121 [P] [US2] Build the import in `src/Modules/Workspace/Workspace/Import/`: Excel and CSV, column mapping, dry run and real run with the same code, results, and the row limit ST-172. Kinds now: agents, branches, warehouses (FR-034, T-22). Constraint in data-model.md: `ImportRun.State`
- [ ] T122 [US2] Build the setup wizard service in `src/Modules/Tenancy/Tenancy/Setup/`: the 10 steps of FR-031, progress, skip and continue later. Steps of features that are not built stay hidden, after T120
- [ ] T123 [US2] Add the endpoints `/api/app/sandbox/*`, `/api/app/packages*`, `/api/app/setup` and `/api/app/imports*` in `src/Modules/Customization/Customization/Api/`, `src/Modules/Tenancy/Tenancy/Api/` and `src/Modules/Workspace/Workspace/Api/`, after T117, T118, T119, T121 and T122
- [ ] T124 [P] [US2] Build screens 6 and 7 in `web/projects/dashboard/src/app/settings/fields/` and `web/projects/dashboard/src/app/settings/layouts/`, with a live preview (ER-04, ER-05), after T123
- [ ] T125 [P] [US2] Build screen 8 in `web/projects/dashboard/src/app/settings/numbering/`, with the next number and the gap log (ER-06), after T123
- [ ] T126 [P] [US2] Build screen 13 in `web/projects/dashboard/src/app/import/` (ER-09), after T123
- [ ] T127 [P] [US2] Build screens 14 and 15 in `web/projects/admin/src/app/implementer/`: my companies with progress, and the wizard (ER-10, ER-11), after T123
- [ ] T128 [P] [US2] Build screens 16 and 17 in `web/projects/admin/src/app/implementer/packages/` and `web/projects/dashboard/src/app/settings/packages/`: templates, compare, send, and the owner's approval (ER-13), after T123

**Checkpoint (stage 5)**: an implementer takes a company from a template to production without code.

---

## Phase 8: Services billing (completes User Story 1) (stage 6)

**Goal**: services are charged from the wallet on the 1st for the month that ended.

**Independent test**: run the charge twice for the same month. There is one line for each service, and an unpaid service is read only until a top-up.

### Tests

- [ ] T129 [P] [US1] Integration test in `tests/Wallet.IntegrationTests/MonthlyChargeTests.cs` for quickstart 24, 25, 25a and 25b: days, two runs, a balance for one service of two, both values of ST-176, and the oldest line paid first

### Implementation

- [ ] T130 [US1] Build the monthly charge in `src/Modules/Wallet/Wallet/Services/MonthlyCharge.cs`: days on, active users, bundles, the price in force, the charge day ST-038, and the days counted by ST-176 (FR-011, FR-011b, T-28). Constraints are in data-model.md: `ModuleCharge.Period`, `ModuleCharge.Days`, `ModuleCharge.State`, `ModuleCharge.WalletEntryId`, `ModuleCharge.InvoiceLineRef`. The count for an agent with two roles stays in one replaceable place until F-09 is answered. After T056
- [ ] T131 [US1] Build the unpaid state in `src/Modules/Wallet/Wallet/Services/UnpaidServices.cs`: never below ST-043, pay in catalogue order, «موقوف لعدم الرصيد» as read only, and try again on each top-up, oldest first. Constraint in data-model.md: `ModuleState.State`. After T130
- [ ] T132 [US1] Send the reminders of ST-143 with the exact missing amount in `src/Modules/Wallet/Wallet/Jobs/ChargeReminderJob.cs`, after T130 and T100
- [ ] T133 [P] [US1] Show the charges in `web/projects/dashboard/src/app/settings/services/charges/` with `GET /api/app/module-charges`, and the unpaid state in the shell (SH-18), after T131

**Checkpoint**: quickstart 24 to 25b pass.

---

## Phase 9: User Story 6 - Platform admin sees all companies (P2) (stage 6)

**Goal**: one screen with stores, branches, agents, vendors, sales and alerts for every company.

**Independent test**: open «التشغيل», filter by a service, and open one company in read-only support mode with a reason.

### Tests

- [ ] T134 [P] [US6] Integration test in `tests/Tenancy.IntegrationTests/OverviewTests.cs`: numbers match the events, a number of a feature that is not built shows «—», and support access needs a reason, is read only, ends on time and is logged

### Implementation

- [ ] T135 [US6] Add the other numbers to TenantOverview in `src/Modules/Tenancy/Tenancy/Overview/`: agents by role, unpaid service months, alerts, setup progress and the time of the last update. Vendors, orders, sales and cash show «—» until their feature ships (FR-060). After T062
- [ ] T136 [US6] Build support mode in `src/Modules/Tenancy/Tenancy/Access/SupportMode.cs` on the grants of T061: open a company from the overview with a reason, read only by default, and log each view (FR-061). After T061
- [ ] T137 [US6] Build screen 21 in `web/projects/admin/src/app/operations/` with the meaning of each number and the support banner (PA-05), after T135 and T136

**Checkpoint**: US6.1 passes with the numbers that exist. US6.2 (agent cash alert, ST-145) waits for 009.

---

## Phase 10: User Story 7 - Implementers and partners (P3) (stage 6)

**Goal**: the admin registers partners, gives them companies for a time, and follows progress.

**Independent test**: register a partner with one implementer, assign them to a company, and see the setup progress and the end date.

### Tests

- [ ] T138 [P] [US7] Integration test in `tests/Tenancy.IntegrationTests/PartnerTests.cs`: an implementer of a stopped partner has no access, the alert before the end comes on time, and progress is right for each company

### Implementation

- [ ] T139 [US7] Build partners and their implementers in `src/Modules/Tenancy/Tenancy/Partners/` with `/api/admin/partners`, the alert ST-174 before the end, and setup progress for each company (FR-030). Constraint in data-model.md: `Partner.State`. After T061
- [ ] T140 [US7] Build screen 20 in `web/projects/admin/src/app/partners/` (PA-04), after T139

**Checkpoint (stage 6)**: all stories of 002 work.

---

## Phase 11: Polish and checks

- [ ] T141 [P] Move audit months older than ST-175 to an archive database that the audit screen still reads, in `src/Modules/Audit/Audit/Jobs/ArchiveMonthJob.cs`. Nothing is deleted (ST-121, L-07)
- [ ] T142 [P] Show database size against the limit read from the server, with the alert of ST-152, the last backup, the last test restore and failed jobs in `web/projects/admin/src/app/health/`, with the data from `src/Modules/Tenancy/Tenancy/Health/` (`DataStore.LastBackupAt`)
- [ ] T143 [P] Measure the targets of plan.md "Performance Goals" with 1,400 companies in `tests/Trials/Load/`, and write the numbers in [plan.md](plan.md)
- [ ] T144 Restore last night's backup on another machine with `deploy/backup/restore.ps1`, and write the steps in `deploy/RECOVERY.md` (quickstart 26), after T046
- [ ] T145 [P] Run accessibility checks and all e2e tests in both directions in `tests/e2e/accessibility.spec.ts` (Principle X)
- [ ] T146 [P] Do a security review of sign-in, grants, the two walls, files and exports, and write the result in `specs/002-erp-foundation/checklists/security.md`
- [ ] T147 Test with people: SC-003 with 5 users for each role, SC-004, and SC-001 without the steps of 005 and 006. Write the results in `specs/002-erp-foundation/checklists/usability.md`
- [ ] T148 Check that all 35 settings of this build are loaded and tested (010 plan.md "What works with this build"), then run every row of [quickstart.md](quickstart.md) and correct the guide where the build differs

---

## Dependencies

```text
phases 1, 2 ─> [010 phases 1–6] ─> US1 ─> [010 US1] ─> US3 ─> US4 ─> US5 ─> US2 ─> billing (US1)
                                                                     │              └─> US6 ─> US7
                                                                     └─> [010 US5, US6, second approval]
```

- **US1** needs the settings core and the profiles of 010.
- **US3** needs a company (US1).
- **US4** needs records to find (US3). Its shared list and page parts are already in phase 2, because every screen uses them.
- **US5** needs people and roles (US3).
- **US2** needs approvals (US5), roles as config items (US3), and the implementer's access (US1).
- **Billing** needs the wallet of US1 and the messages of US5.
- **US6 and US7** need companies (US1). They can start any time after US3 if there are people for them.

## Parallel examples

| Phase | Together |
|---|---|
| 1 | T009, T010, T011 and T012: the four trials |
| 2 | T018, T019 and T020 in the kernel, beside T041 and T042 on the web |
| US1 | T052, T053, T055 and T057; later T067, T068, T069 and T070 |
| US3 | T074 and T077; later T081, T082, T083 and T084 |
| US4 | T088 and T089, beside T087 |
| US5 | T098 beside T096; later T102, T103 and T104 |
| US2 | T113, T114 and T121; later the five screens T124 to T128 |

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
| Password code on WhatsApp | no channel yet. It goes by email (FR-008) | the first slice or 003 |
| Exchange rates from a connection (FR-051) | no connections yet. They are typed by hand | 003 |
| Certificates for storefront domains (T-26) | no storefront app yet. StorefrontHost is ready | the first slice (001) |
| A second wallet for another currency | decided (001 FR-083). The table allows it, and it is opened with the first market after Egypt | — |
| FR-062 to FR-066 | they are feature 010 | 010 tasks |
