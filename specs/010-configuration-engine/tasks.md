# Tasks: Everything Is Configured (010)

**Input**: [plan.md](plan.md), [spec.md](spec.md), [settings-catalog.md](settings-catalog.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Built together with**: [002 tasks](../002-erp-foundation/tasks.md). It is one build with one order. Tasks here are T201 to T281; tasks of 002 are T001 to T148, so no number repeats.

**The order of the two files is one table**: [002 tasks, "The one order for 002 and 010"](../002-erp-foundation/tasks.md#the-one-order-for-002-and-010). Phases here are in build order, not in story number.

**Tests**: included, because the spec of 010 asks for them (FR-091) and the plan names them (T-27, C-16). In each phase, write the tests first and see them fail.

## Format

`- [ ] ID [P] [Story] what to do, with the file`

- **[P]**: can run beside the other [P] tasks around it, because the files are different. If the task says "after T…", that task comes first.
- **[Story]**: the user story in [spec.md](spec.md). Setup, base and polish tasks have none.
- **`Table.Field` with data-model.md**: the rule for that field is in [data-model.md](data-model.md). Follow it there. It is not repeated here.
- T001 is a task. T-01 (with a dash) is a technical choice in the 002 research.
- "Screen 5" is the row number in the spec table of screens. ER-03, PA-02 and SH-07 are the drawings in the design files.

| Phases here | Stage | Before them | After them |
|---|---|---|---|
| 1 to 5 | 2 | 002 phases 1 and 2 | phase 6 |
| 6 (US2) | 3 | phase 5 | 002 phase 3 |
| 7 (US1) | 3 | 002 phase 3 | 002 phase 4 |
| 8 to 10 (US5, US6, US7) | 4 | 002 phases 5 and 6 | 002 phase 7 |
| 11 (US8) | 5 | 002 phase 7 | 002 phases 8 to 10 |
| 12 | 6 | 002 phase 10 | — |

---

## Phase 1: Setup (stage 2)

**Purpose**: the shapes that every module uses to declare its settings.

**Needs**: 002 phases 1 and 2 (stage 1).

- [x] T201 Define the public shapes in `src/Modules/Configuration/Configuration.Contracts/`: setting key, place, level, value with its source, access answer, and the operations of [settings-resolution.md](contracts/settings-resolution.md) §3
- [x] T202 Define the manifest shapes and a JSON schema in `src/Modules/Configuration/Configuration.Contracts/Manifest/` for every part of [module-manifest.md](contracts/module-manifest.md) §1 and one interface for the questions of §2 (impact, open work, rules, option use), after T201
- [x] T203 [P] Make the sample module in `tests/Kits/ModuleTestKit/SampleModule/`: one feature, one list, one limit, one record, and open work with money and without. It also has test copies of ST-016, ST-022, ST-063 and ST-092, which load only in the test data. It stands in for modules that are not built ([quickstart.md](quickstart.md)), after T202

---

## Phase 2: Foundational (stage 2)

**Purpose**: the catalogue, the value in force, the one change path, and the access check. No story can start before this phase.

### Tests

- [x] T204 [P] Unit tests in `tests/Configuration.UnitTests/ResolutionExamplesTests.cs` for E1 to E10 of [settings-resolution.md](contracts/settings-resolution.md) §2
- [x] T205 [P] Random test in `tests/Configuration.UnitTests/ResolutionRandomTests.cs`: the fast snapshot gives the same answer as a slow, simple version of the algorithm
- [x] T206 [P] Integration test in `tests/Configuration.IntegrationTests/ManifestLoadTests.cs`: a new release adds settings, never overwrites a value the admin set, and lists changed defaults
- [x] T207 [P] Integration test in `tests/Configuration.IntegrationTests/ChangePathTests.cs`: no save without a valid preview, no save without a reason, the second admin must look again (quickstart 8), and rules also run on planned dates (C-11)

### Implementation

- [x] T208 Create the catalogue tables in `src/Modules/Configuration/Configuration/Catalogue/Data/`: SettingDefinition, SettingPolicy, FeatureDefinition and Market. Constraints are in data-model.md: `SettingDefinition.Key`, `SettingDefinition.Kind`, `SettingDefinition.ValueSchema`, `SettingDefinition.DefaultValue`, `SettingDefinition.Range`, `SettingDefinition.MostGeneralLevel`, `SettingDefinition.MostSpecificLevel`, `SettingDefinition.RecordTypes`, `SettingDefinition.ChangeRule`, `SettingDefinition.ChangeableBy`, `SettingDefinition.ClosedStyle`, `SettingDefinition.Origin`, `SettingDefinition.Status`, `SettingPolicy.ChangeableBy`, `SettingPolicy.VisibleToCompany`, `SettingPolicy.Range`, `FeatureDefinition.ParentKey`, `FeatureDefinition.Level`, `FeatureDefinition.IsProtected`, `Market.Status`
- [x] T209 Create SettingValue in both stores and RecordSettingValue in the company store, in `src/Modules/Configuration/Configuration/Resolution/Data/`. Rows are added, never edited. Constraints are in data-model.md: `SettingValue.Level`, `SettingValue.Value`, `SettingValue.IsInherit`, `SettingValue.IsLocked`, `SettingValue.IsRangeException`, `SettingValue.EffectiveFrom`, `SettingValue.CancelledAt`, `RecordSettingValue.RecordType`. After T208
- [x] T210 [P] Create OptionList, OptionItem and OptionState in `src/Modules/Configuration/Configuration/Catalogue/Lists/Data/`. Constraints are in data-model.md: `OptionList.MustHaveActive`, `OptionItem.Id`, `OptionItem.Fields`, `OptionState.State`, `OptionState.SortOrder`, `OptionState.NameAr`, `OptionState.NameEn`. After T208
- [x] T211 [P] Create SettingChange, ChangeBatch and ConfigVersion in `src/Modules/Configuration/Configuration/Changes/Data/`. Constraints are in data-model.md: `ChangeBatch.State`, `SettingChange.BatchId`, `SettingChange.TenantId`, `SettingChange.ActorKind`, `SettingChange.Reason`, `SettingChange.EffectiveFrom`, `SettingChange.State`, `SettingChange.ApprovalRequestId`, `SettingChange.ApprovedBy`, `SettingChange.RestoresChangeId`, `SettingChange.RestoresDate`. After T208
- [x] T212 [P] Create SettingSet, SettingSetVersion, SettingSetValue and TenantSettingSet in `src/Modules/Configuration/Configuration/SettingSets/Data/` (FR-031, FR-032, C-05). The resolver reads the business type and contract levels from them. Constraints are in data-model.md: `SettingSet.Kind`, `SettingSet.MarketCode`, `SettingSet.Status`, `SettingSet.CopiedFromId`, `SettingSetVersion.Status`, `SettingSetVersion.StartsOn`, `SettingSetVersion.EndsOn`, `SettingSetVersion.EndAction`, `SettingSetVersion.StarterPackageId`, `TenantSettingSet.Kind`, `TenantSettingSet.ContractStart`, `TenantSettingSet.ContractEnd`, `TenantSettingSet.EndAction`, `TenantSettingSet.CancelledAt`. After T208
- [x] T213 Build the manifest loader in `src/Modules/Configuration/Configuration/Catalogue/ManifestLoader.cs`: one catalogue row becomes one or more keys (C-02), and the rows in research.md "Catalogue rows whose default is not a value" load as written there (FR-002, FR-003), after T208 and T210
- [x] T214 Build the algorithm in `src/Modules/Configuration/Configuration/Resolution/Resolver.cs`: levels, time, inherit, lock, legal entity, branch and record (FR-020, FR-021, [settings-resolution.md](contracts/settings-resolution.md) §2), after T209 and T212
- [x] T215 Build the snapshot in `src/Modules/Configuration/Configuration/Resolution/SettingsSnapshot.cs`: all values of a company in memory, versions read every 10 seconds, a rebuild at the next planned change, and answers from memory when the store is slow (C-08), after T214
- [x] T216 Combine lists item by item across levels in `src/Modules/Configuration/Configuration/Catalogue/Lists/ListResolver.cs` (C-06), after T210 and T214
- [x] T217 Build the one change path in `src/Modules/Configuration/Configuration/Changes/`: preview with a token, save now or on a date, cancel before the start, reason, audit line and version number in one transaction (FR-050, FR-051, FR-052, C-12), after T211 and T215
- [x] T218 Build the rules R-01 to R-06 in `src/Modules/Configuration/Configuration/Changes/Rules/`, on the result, at any level, in both directions and on each planned date (C-11). Modules can add rules. A rule does nothing while its settings are not loaded, so R-01 starts with the first slice and is tested here with the sample module. After T217
- [x] T219 Build the access check in `src/Modules/Configuration/Configuration/Access/FeatureAccess.cs`: the seven lines of [settings-resolution.md](contracts/settings-resolution.md) §4, the API codes, the closed style ST-002, and the late save of an open form with ST-140 (FR-010 to FR-013, FR-015, FR-024). Lines 5 and 6 ask roles through an interface, with a stand-in until 002 phase 4, after T215
- [x] T220 Write the manifest of this module in `src/Modules/Configuration/Configuration/settings.json`, and an empty one for each 002 module in its own folder. Each later phase adds a row in the same change as the code that reads it, so no switch does nothing. At the end of stage 6 the 35 rows of plan.md "What works with this build" are loaded. ST-012, ST-022, ST-108, ST-141 and ST-145 wait for their feature, after T213
- [x] T221 Add the build checks of C-16 in `tests/ArchitectureTests/ConfigurationRulesTests.cs`: unknown key, missing text or default, a difference from [settings-catalog.md](settings-catalog.md), an item with no feature, a feature with no on, off, on test, and a module with settings that does not answer the questions of module-manifest §2 (FR-001, FR-090), after T220
- [x] T222 Finish the module test kit in `tests/Kits/ModuleTestKit/`: on, off, on again and shown locked for every feature, and the four checks for every setting (FR-091), after T219 and T203
- [x] T223 Build the server side of the push in `src/Hosts/Api/Realtime/ConfigHub.cs`: after a change or a planned start, tell the open screens of the companies it touches within 1 minute (FR-056, C-08), after T217
- [x] T224 [P] Build the web client in `web/projects/shared/config/`: settings, feature check, labels, the push message, and a refresh when `X-Config-Version` moves (FR-056), after T219 and T223

**Checkpoint**: E1 to E10 pass, and the sample module turns on, off and on again. **Reached on 2026-12-28.**

### Notes from the build of phases 1 and 2 (2026-12-28)

**Where things are**

- T202: the build makes `Manifest/manifest.schema.json` from the code, and `ConfigurationRulesTests` fails when the two differ. After a change of the shapes, run that test once with `ERP_WRITE_SCHEMA=1`.
- T209: the platform and the company have the same columns in two tables, one in each store.
- T211: one change for many companies has its lines in `ChangeBatchLine`. The table is there. The work that runs the lines is T234.
- T213: the migrator loads every `settings.json` after the migrations, and writes what it added, which defaults changed and for how many companies. A second run adds nothing.
- T219: the gate reads the feature of a route from `routes` in the manifest and asks before the endpoint runs. No endpoint calls the check itself.
- T220: this module has its first two rows, ST-002 and ST-140, because the access check reads them. The other nine modules have a file with a header only. Access also names its sign-in routes, which are always on.
- T221: two waiting lists are beside the test. `settings-not-loaded-yet.txt` has the five settings that the rules R-01 and R-02 read and that no module loads yet, and `routes-without-feature-yet.txt` has the routes of stage 1 that have no feature yet. A row that is done must leave its list, or the build fails. So both lists only get shorter.
- T222: a module gets the four checks of a feature and the four of a setting from `ModuleManifestTests`, with one small class of its own (`SampleManifestTests` is the example). `StandIns.Settings` gives settings to a module test that has no database.
- T223: `/api/live/config?company=…` is WebSocket only. It checks the session, the company and the site of the page. The server gives back the database connection of the sign-in check as soon as the screen is connected. Without this, about 100 open screens would take every connection.
- T224: `Settings` in `@erp/config` gives signals: `feature(key)`, `value(key)`, `options(list)`, `label(term)`. The shell of the company opens it. The admin app does not yet, because it has no company.

**What stands in for later work**

- Roles (002 phase 4) and unpaid services (T056): until then no role takes anything away and every service is paid. Two small classes at the end of `FeatureAccess.cs` say so.
- Menus, search, reports and notifications are not built. The kit checks their items through the answer of the access check. API routes are really called.
- The preview asks each module for its impact, and nothing is saved until every one answers. It does not ask for open work yet: until T252, a feature closes also when it has open money. The sample module already has open work for that test.
- The second approver comes with T273.

**What the next tasks must know**

- The change path does not check that a branch, a legal entity or a record exists, because those modules are not built. The task that builds each one adds the check.
- The rules look at the company, its legal entities and its branches. They do not look at the value of a single record.
- The first screen with a form must keep `X-Form-Opened` from its read and send it with its save (ST-140). The server side is ready and tested. No screen needs it yet.
- `tests/Kits/SampleApi` had a route that changed ST-002 for the browser tests. T229 gave the real one, so it is removed.
- A planned change starts at its time, but its row in `SettingChange` still says `scheduled` afterwards. **No task here writes `applied`** (data-model.md, SettingChange). T235 can read the time instead, or a small job can write it. It cannot be cancelled after its start in either case.
- The targets with 1,400 companies were not measured. That is T278.
- Every 10 seconds each process writes one log line for its version check, because every cross-company query is logged. This is about 8,600 lines a day for each process.
- SQL written by hand that looks for a key or a code gives it with `SqlCode.Of(...)`. EF sends a plain string as nvarchar and the columns are varchar. Then a lock on one row becomes a lock on every row of the company, and two saves at the same moment can stop each other (SQL error 1205, a 500 for the user). This happened in the check of pull request 8. An architecture test now refuses a query with a lock hint that gives a plain string.

---

## Phase 3: User Story 3 - Change a value and know where it comes from (P1) 🎯 (stage 2)

**Goal**: any setting can have a value at several levels, and the admin always sees which one is in force and why.

**Independent test**: set a limit at market, contract and company level. Remove the company value, then the contract value. The value and «جاية من» follow.

### Tests

- [x] T225 [P] [US3] Integration test in `tests/Configuration.IntegrationTests/ValueSourceTests.cs`: the source at each level, lock, «ارجع للموروث», «من غير حد», and a value outside a new range (US3.1 to US3.4, Edge Cases)
- [x] T226 [P] [US3] E2E test in `tests/e2e/settings/value-levels.spec.ts` for quickstart 7 and 10

### Implementation

- [x] T227 [US3] Build `Explain` in `src/Modules/Configuration/Configuration/Resolution/ExplainValue.cs`: the value at every level, its source, lock and planned changes (FR-022)
- [x] T228 [US3] Add «ارجع للموروث», lock and unlock, and range exceptions to `src/Modules/Configuration/Configuration/Changes/` (FR-021, FR-023)
- [x] T229 [US3] Add `GET /api/admin/settings`, `GET /api/admin/settings/{key}`, and the preview, save and cancel of changes in `src/Modules/Configuration/Configuration/Api/Admin/`, with search in Arabic and English (FR-004), after T227 and T228
- [x] T230 [P] [US3] Build screen 1 in `web/projects/admin/src/app/settings/list/`: market switch, groups, search, and the four fixed rules with a lock (FR-080, 002 FR-062, from `7 Platform admin.txt` PA-07), after T229
- [x] T231 [P] [US3] Build screen 2 in `web/projects/admin/src/app/settings/detail/`: effect text, the value at each level, who may change it, date, reason and history (PA-08), after T229

**Checkpoint**: a setting is changed at five levels and the source is always right. **Reached on 2026-12-30.**

### Notes from the build of phase 3 (2026-12-30)

**Where things are**

- T227: `ExplainValue` reads the stores and not the memory, so the drawer never shows a value that another server just changed. The list reads the memory, which can be 10 seconds behind.
- T229: `GET /api/admin/setting-places` gives the markets and the companies to choose from. It is new in the contract. The platform's own row is not a company there, and it does not count in «شركات قيمتها هتتغيّر».
- T230 and T231: screen 2 is a drawer over screen 1, as in PA-08. What is chosen is in the address of the page (`level`, `scope`, `group`, `q`, `key`), so a link opens the same thing and Back closes the drawer.
- T226: the two languages of the settings tests run one after the other, because the settings of the platform are one for everybody. Quickstart 10 is in `push.spec.ts`.
- `SettingSetsByHand` in the test kit puts a company on a business type and a contract. Remove it when T244 and T276 exist.

**Decisions**

- A range (`set_policy`) can be set at the platform and in a market. Its range is always inside the ranges above it, now and on each planned date. Who may change a setting, hiding it, and a policy for a contract or a company are T267. It is refused for settings that a single record can replace.
- When a new range leaves companies outside, the preview lists them, and the admin must choose: change them to the nearest allowed value, or keep them as exceptions. There is no default choice. The changes of the companies are saved first, each in its own store, and are cancelled together with a planned range.
- A value above the companies must fit the new range, or change in the same save.
- «ارجع للموروث» also takes away the lock and the exception. A lock without a value of its own keeps the value that is in force there.
- A lock cannot change while a later change of the same place is planned: the planned row would undo it. The answer is `planned_change_first`.
- A preview gets old only when something that reaches its place changes. A change in another market does not count.
- Screen 2 does not open the live connection. Quickstart 10 is about a screen of a company, and the admin app has no company. When two admins meet, the second save is refused with the name of the first one, the drawer reads the setting again, and what was typed stays.
- A planned change is shown by its time and not by its state, also when the page stays open past its start. The row in the store still says `scheduled` (see T235).
- A planned day starts at midnight in the time zone of the company. The platform and the markets use the time of Egypt until the markets have rows (T245).
- A market without a row is named from its country code until T245.

**What does not work from the screen yet**

- The values of a business type and of a contract show, and change with their own screens (T248, T277). So «المستوى» has only the platform, the market and the company.
- Lists, schedules and objects are shown and not edited (T264). «رجّع القيمة دي» is T233, «إعداد جديد» is T262, and who may change a setting is only text until T267.
- The history shows changes of the platform, the market and the company. Changes of business types and contracts come with T276.
- `tenantIds` with more than one company is refused until T234.

---

## Phase 4: User Story 7 - Review, schedule and undo changes (P2) (stage 2)

**Goal**: every change is in one log, can start later, and can be undone.

**Independent test**: change a value, plan another, restore the first. The log shows three lines with person, time, reason, old and new value.

**Why here**: the plan puts it in stage 2, because every later screen changes settings.

### Tests

- [ ] T232 [P] [US7] Integration test in `tests/Configuration.IntegrationTests/HistoryTests.cs`: a planned change starts on time with the worker stopped (quickstart 9), cancel, restore one value, restore a whole company to a date (quickstart 17), and an archived option comes back

### Implementation

- [ ] T233 [US7] Build restore in `src/Modules/Configuration/Configuration/Changes/RestoreChange.cs`: one value or a whole company at a date, always through the preview (FR-053)
- [ ] T234 [US7] Build changes for many companies in `src/Modules/Configuration/Configuration/Changes/BatchChange.cs`: the list first, one result for each company, continue after a stop (FR-055)
- [ ] T235 [US7] Build screen 7 in `web/projects/admin/src/app/settings/log/` with `GET /api/admin/setting-changes`: filters, old and new value, planned changes and «رجّع القيمة دي» (PA-14), after T233 and T234

**Checkpoint**: quickstart 9 and 17 pass. The second approval comes in phase 10.

---

## Phase 5: User Story 4 - What a merchant sees before confirmation (P1) (stage 2)

**Goal**: one gate decides when customer data leaves the server. It is ready before the first order exists.

**Independent test**: send a stand-in order through the gate in the three modes and for every purpose. No hidden field shows.

### Tests

- [ ] T236 [P] [US4] Test the whole table of [settings-resolution.md](contracts/settings-resolution.md) §5 in `tests/Configuration.IntegrationTests/CustomerDataGateTests.cs`: 3 modes, every field, every purpose, with stand-ins for roles and support access (quickstart 19, SC-008)
- [ ] T237 [P] [US4] Integration test in `tests/Configuration.IntegrationTests/DataModeRulesTests.cs`: R-01 and R-02 at each level, from a profile and with a date (quickstart 11 and 12). ST-016 and ST-022 come from the sample module

### Implementation

- [ ] T238 [US4] Build the gate in `src/Modules/Configuration/Configuration/CustomerData/CustomerDataGate.cs`: deny by default, no part of a hidden field, and one log line for each view of an open field (FR-070, FR-071, FR-074, FR-075, C-14)
- [ ] T239 [US4] Pass every way out through the gate: API answers, exports, notifications, search text and connections, with a hook in `src/Platform/Output/` and a check in `tests/ArchitectureTests/CustomerDataTests.cs`, after T238
- [ ] T240 [US4] Add the data mode and its open fields to the settings of a company in `src/Modules/Configuration/Configuration/CustomerData/DataMode.cs` (ST-009, ST-010): only the platform admin changes it, it stays off without ST-011, and an order copies it when it is made (FR-070, FR-078, C-09). A change writes an event, and the notice to the company comes with 002 phase 6 (US4.6), after T238
- [ ] T241 [P] [US4] Give the checkout privacy line for each mode as a ready text in `src/Modules/Configuration/Configuration/CustomerData/PrivacyLine.cs` for the first slice (FR-076)

**Checkpoint (stage 2)**: a setting is changed at five levels, planned and restored, and the gate passes its table. Hand confirmation, «كشف» and the cancel alert (FR-072, FR-073, FR-077) belong to the first slice of 001. **Next: phase 6, then 002 phase 3 (US1).**

---

## Phase 6: User Story 2 - A whole deal with one contract profile (P1) (stage 3)

**Goal**: one profile sets services, limits, prices, data mode and dates together.

**Independent test**: create a profile, put a new company on it, and compare. There are no differences.

### Tests

- [ ] T242 [P] [US2] Integration test in `tests/Configuration.IntegrationTests/ProfileTests.cs`: compare gives zero differences (quickstart 5), new companies only (quickstart 6), the end of a contract with its three actions, and always exactly one profile for each company
- [ ] T243 [P] [US2] E2E test in `tests/e2e/settings/contract-profile.spec.ts`: create, preview, apply to a company and compare

### Implementation

- [ ] T244 [US2] Build profiles in `src/Modules/Configuration/Configuration/SettingSets/Profiles.cs`: create, copy, draft, publish, compare, archive, and the three choices «كل الشركات», «الشركات الجديدة بس», «شركات أختارها» (FR-030, FR-033, FR-035)
- [ ] T245 [US2] Load the market مصر turned on, with its currency, phone and address form (ST-134), its default profile (ST-138) and the six business types of 002 FR-032 as first setting sets, in `src/Modules/Configuration/Configuration/SettingSets/Seed/`. 002 needs them to create a company. Add the profiles of quickstart.md "Test data" to the test seed. After T244
- [ ] T246 [US2] Build the end of a contract in `src/Modules/Configuration/Configuration/SettingSets/ContractEndJob.cs`: the alert ST-139 by email, then renew, default profile or read only. The account stays «شغال» (US2.4), after T244
- [ ] T247 [US2] Add `/api/admin/setting-sets*` in `src/Modules/Configuration/Configuration/Api/Admin/`, after T244
- [ ] T248 [P] [US2] Build screens 3 and 4 in `web/projects/admin/src/app/settings/profiles/`: list, dates, compare, and the six tabs. Prices change amounts only, never the way they are charged (FR-034, PA-10, PA-11), after T247

**Checkpoint**: 002 phase 3 (US1) can create companies now.

---

## Phase 7: User Story 1 - Open or close anything for a company (P1) (stage 3)

**Goal**: the admin closes a service or a feature for one company, and it disappears everywhere with its data kept.

**Independent test**: close the sample feature for فولت. No menu, search, form, report or API of فولت shows it, another company still has it, and opening it again brings everything back.

**Needs**: 002 phase 3 (US1).

### Tests

- [ ] T249 [P] [US1] Integration test in `tests/Configuration.IntegrationTests/CloseFeatureTests.cs`: what stops, what depends on it, open money blocks the closing, an old link, read-only data in its two places, and open again (quickstart 1 to 4, US1.1 to US1.5)
- [ ] T250 [P] [US1] E2E test in `tests/e2e/settings/close-service.spec.ts` that walks every menu, screen and search type after a closing and finds 0 places (SC-004)

### Implementation

- [ ] T251 [US1] Write the answers of the 002 modules that exist now (Tenancy, Access, Organization, Audit, Wallet) in `ModuleAnswers.cs` of each module folder under `src/Modules/`: impact, open work with money or not, rules and option use ([module-manifest.md](contracts/module-manifest.md) §2, FR-014, FR-050). Each later module writes its own in its phase
- [ ] T252 [US1] Build the closing check in `src/Modules/Configuration/Configuration/Access/ClosingCheck.cs` for a service (ST-001) or a feature: ask each module (T251) for impact and open work, within 2 seconds, and block on money (FR-014). Then add closing to ServiceSwitch of 002 phase 3: its data stays read only, and accounting events continue (002 FR-012, US1.3). Endpoint: `GET /api/admin/features/{key}/closing-check`
- [ ] T253 [US1] Show the data of a closed feature by ST-003 in `src/Modules/Configuration/Configuration/Access/ClosedData.cs`: read only from an open screen that links to it and in the export of all company data (002 FR-007), or hidden in both (FR-012), after T252
- [ ] T254 [P] [US1] Build «اتفرّج كأنك الشركة» in `src/Modules/Configuration/Configuration/Access/PreviewSession.cs`: read only, no customer data (FR-057), with `POST /api/admin/tenants/{id}/preview-session`
- [ ] T255 [US1] Give each settings group a permission in the platform roles, in `src/Modules/Configuration/Configuration/Access/AdminGroups.cs` (FR-043). It uses the roles of 002 phase 3. Before this task, every platform admin can change every setting
- [ ] T256 [P] [US1] Build screen 5 in `web/projects/admin/src/app/settings/company/`: profile, own values «خاص بالشركة دي», data mode, preview, and compare (PA-12), after T253
- [ ] T257 [P] [US1] Build screen 6 in `web/projects/admin/src/app/settings/close/`: what stops, «اقفل الاتنين», open work, reason and date (PA-13), after T252
- [ ] T258 [P] [US1] Build the page «الخدمة دي مش متاحة في حسابك» with a way back in `web/projects/shared/ui/unavailable/` (US1.3)

**Checkpoint**: together with 002 phase 4 (US3), stage 3 is done.

---

## Phase 8: User Story 5 - Add something new without a developer (P2) (stage 4)

**Goal**: the admin adds an item to any list, and every screen that uses the list shows it.

**Independent test**: add an item to the sample list, use it, then remove it. It is archived and still readable in old records.

### Tests

- [ ] T259 [P] [US5] Integration test in `tests/Configuration.IntegrationTests/OptionItemTests.cs`: an incomplete item cannot be turned on, the last active item of a needed list stays, a used item is archived, and a new item reaches a company that changed its own list (quickstart 13 and 14)

### Implementation

- [ ] T260 [US5] Build adding, editing, ordering, turning on and off, and archiving items in `src/Modules/Configuration/Configuration/Catalogue/Lists/` through the one change path (FR-060, FR-062, FR-063, C-07)
- [ ] T261 [P] [US5] Build markets in `src/Modules/Configuration/Configuration/Catalogue/Markets.cs`: a market turns on only when every amount has a value in its currency (ST-134, FR-062)
- [ ] T262 [P] [US5] Build a setting that the admin adds in `src/Modules/Configuration/Configuration/Catalogue/AdminSettings.cs`, with the note that it does not change other parts by itself (C-15), and `POST /api/admin/settings/custom`
- [ ] T263 [P] [US5] Build LabelOverride in `src/Modules/Configuration/Configuration/Catalogue/Labels.cs`: words for a business type or a company in Arabic and English, with one internal meaning for statuses (FR-064, ST-136)
- [ ] T264 [US5] Build the list editor and the words editor in `web/projects/admin/src/app/settings/lists/` (PA-08, PA-09). Custom fields, workflows and numbering open the editors of 002 from the same catalogue (FR-061), after T260 and T263

**Checkpoint**: quickstart 13 and 14 pass.

---

## Phase 9: User Story 6 - A company changes only what is open to it (P2) (stage 4)

**Goal**: the owner sees what they may change, and asks for the rest.

**Independent test**: as the owner of فولت, change an open setting, see a locked one with «بيتحكم فيها مدير المنصة», and send «اطلب تغيير».

### Tests

- [ ] T265 [P] [US6] Integration test in `tests/Configuration.IntegrationTests/CompanySettingsTests.cs`: who may change what, the range message, hidden settings, an implementer with and without a grant, and `needs_sandbox` in production (quickstart 15, S-03)
- [ ] T266 [P] [US6] E2E test in `tests/e2e/settings/company-settings.spec.ts`: change, locked setting, request, and the answer of the admin

### Implementation

- [ ] T267 [US6] Apply «الأدمن بس», «الأدمن والمنفّذ» and «الأدمن والحساب», the narrower range and hiding a setting, in `src/Modules/Configuration/Configuration/Access/ChangePolicy.cs` (FR-040, FR-041). An implementer who changes an «الأدمن والحساب» setting in production gets `needs_sandbox`
- [ ] T268 [US6] Build ChangeRequest in `src/Modules/Configuration/Configuration/Changes/Requests/` for «اطلب تغيير» and «اطلبها» (FR-042, FR-013). Accepting opens the normal change form. Constraints are in data-model.md: `ChangeRequest.Kind`, `ChangeRequest.WantedValue`, `ChangeRequest.State`, `ChangeRequest.AnsweredBy`, `ChangeRequest.AnswerNote`, `ChangeRequest.ChangeId`
- [ ] T269 [US6] Add `/api/app/settings`, `/api/app/setting-changes*`, `/api/app/change-requests` and `/api/admin/change-requests*` in `src/Modules/Configuration/Configuration/Api/`, after T267 and T268
- [ ] T270 [P] [US6] Build the settings hub of the company in `web/projects/dashboard/src/app/settings/` (SH-12): open settings, locked ones, range messages and «اطلب تغيير», after T269
- [ ] T271 [P] [US6] Build screen 8 in `web/projects/admin/src/app/settings/requests/` (PA-15), after T269

**Checkpoint**: quickstart 15 passes.

---

## Phase 10: Second approval (completes User Story 7) (stage 4)

**Goal**: fees and the data mode need another admin.

**Independent test**: change a fee. It waits, and the same admin cannot approve it.

**Needs**: 002 phase 6 (US5) (the approval engine).

### Tests

- [ ] T272 [P] [US7] Integration test in `tests/Configuration.IntegrationTests/SecondApprovalTests.cs`: a fee and a data mode wait for another admin (quickstart 16), a start date that passes while waiting, a refusal, and a repeated decision

### Implementation

- [ ] T273 [US7] Connect the change path to the approval engine in `src/Modules/Configuration/Configuration/Changes/SecondApproval.cs` for the groups of ST-119, inside the platform's own company (FR-054, C-13)
- [ ] T274 [US7] Show waiting changes in `web/projects/admin/src/app/settings/log/` and in the approval inbox of the admin app, after T273

**Checkpoint (stage 4)**: US7.4 passes.

---

## Phase 11: User Story 8 - Fit a new kind of business (P3) (stage 5)

**Goal**: the admin makes a business type from an existing one and starts companies from it.

**Independent test**: copy «متجر عام», change its services, fields and words, and start a company from it.

**Needs**: packages and templates from 002 phase 7 (US2).

### Tests

- [ ] T275 [P] [US8] Integration test in `tests/Configuration.IntegrationTests/BusinessTypeTests.cs`: a company from a type gets its services, words and lists, and an edited type changes an old company only when the admin applies it (US8.1 to US8.3)

### Implementation

- [ ] T276 [US8] Build business types in `src/Modules/Configuration/Configuration/SettingSets/BusinessTypes.cs`: copy, edit, publish, and the starter package through the package service of 002 (ST-135, C-05). Then apply that package in the company creation of 002 phase 3
- [ ] T277 [US8] Build screen 9 in `web/projects/admin/src/app/settings/business-types/` (PA-16, ER-12), after T276

**Checkpoint (stage 5)**: all stories of 010 work.

---

## Phase 12: Polish and checks

- [ ] T278 [P] Measure the targets of plan.md "Performance Goals" with 1,400 companies in `tests/Trials/Settings/`: 1 million reads, building one company, and the preview. Write the numbers in [plan.md](plan.md)
- [ ] T279 [P] Review the code of 002 and 010 against [checklists/configurability.md](checklists/configurability.md): numbers typed in rules, special code for one client, and FR-081 (FR-092, FR-093)
- [ ] T280 Test with people: SC-001, SC-002 with 5 people, and SC-009 with 10 owners. Write the results in `specs/010-configuration-engine/checklists/usability.md`
- [ ] T281 Run every row of [quickstart.md](quickstart.md) and correct the guide where the build differs. Rows 11 and 19 run again on real orders in the first slice

---

## Dependencies

```text
[002 phases 1, 2] ─> phases 1, 2 ─> US3 ─> US7 ─> US4 ─> US2 ─> [002 US1] ─> US1
                                                                              │
[002 US3, US4, US5] ─> US5, US6, second approval ─> [002 US2] ─> US8 <────────┘
```

- **US3** needs only the base. **US7** needs the change path and the screens of US3.
- **US4** needs only the base. It can run beside US3 and US7.
- **US2** needs US3. The company creation of 002 needs US2.
- **US1** needs a real company, so it waits for 002 US1.
- **US5** needs only the base and US3, so it can move earlier if there are people for it.
- **US6** needs people and roles (002 US3). **Second approval** needs the approval engine (002 US5).
- **US8** needs packages (002 US2).

## Parallel examples

| Phase | Together |
|---|---|
| 2 | T204, T205, T206 and T207; then T210, T211 and T212 |
| US3 | T230 and T231 |
| US4 | the whole phase beside US3 and US7 |
| US1 | T254, T256, T257 and T258 |
| US5 | T261, T262 and T263 |
| US6 | T270 and T271 |

## Strategy

- **First thing to show (MVP)**: phases 1 to 3. The admin finds a setting, changes it at any level, and sees where the value comes from.
- **Be slow in phase 2.** Every other feature stands on it. Do not start phase 3 before E1 to E10 and the random test pass.
- **Then** follow the order table in the 002 tasks.

## Not in these tasks

| What | Why | Comes with |
|---|---|---|
| FR-072, FR-073, FR-077: hand confirmation, «كشف», and the cancel alert | they need real orders | the first slice (001) |
| ST-012, ST-022, ST-141 | the same | the first slice (001) |
| ST-108 and ST-145 | taxes and agent cash do not exist yet | 006, 009 |
| Settings of modules that are not built | an admin must not see a switch that does nothing (C-01) | each module loads its own |
| Courier app closing and offline settings (FR-011, FR-056) | no app yet. The server rules are ready here | 009 |
