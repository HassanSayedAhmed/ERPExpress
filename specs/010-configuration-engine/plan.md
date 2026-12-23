# Implementation Plan: Everything Is Configured

**Branch**: `010-configuration-engine` | **Date**: 2026-12-22 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/010-configuration-engine/spec.md` and [settings-catalog.md](settings-catalog.md)

**Planned together with**: [002 ERP foundation](../002-erp-foundation/plan.md). The two are one build. 002 holds the shared technical base, the folder structure, the build stages and the list of open questions. This plan holds only the settings engine.

## Summary

Every feature, rule, limit, list and number becomes a row in one catalogue. A value can be set at six main levels (platform, market, business type, contract, company, branch), and the most specific one wins unless a higher level locks it.

The technical approach in five lines:

1. Modules **declare** their settings, features and lists in a manifest. The code asks for a key and never holds a number (C-01, C-10).
2. Values are **added, never edited**, each with a start time. The value for any place and any date comes from one algorithm (C-04).
3. All values for a company are built once in memory and refreshed within 10 seconds of a change (C-08).
4. **One change path** for everything: preview the effect → reason → approval if needed → log. Values, lists, locks, profiles and restores all use it (C-12).
5. **One access check** decides what shows, and **one gate** decides when customer data shows (C-10, C-14).

## Technical Context

**Language/Version**: C# 14 on .NET 10 (LTS); TypeScript with Angular 22 (T-01, T-02)

**Primary Dependencies**: ASP.NET Core, EF Core 10, SignalR for the push to open screens, Hangfire for jobs. No new library is needed for 010 itself

**Storage**: SQL Server 2025 Express. Platform store (schema `plat`) and company store (schema `cfg`), see C-03 and T-04

**Testing**: xUnit, integration tests on a real SQL Server, Playwright, and the module test kit (on, off, on again)

**Target Platform**: one VPS; modern browsers. Platform admin and implementer screens are desktop only (002 Assumptions)

**Project Type**: modular monolith with web dashboards

**Performance Goals** (engineering targets of this plan, to be measured in the build; the 1 minute and 60 seconds come from the spec):

| What | Target |
|---|---|
| Read a value in memory | under 0.05 ms, no database call |
| Build all values of one company | under 150 ms |
| Preview a change that touches 1,400 companies | under 3 s |
| Search the catalogue | under 300 ms (supports SC-002, 60 s to find and change) |
| A change reaches open screens | within 1 minute (FR-056) |

**Constraints**: a promotion or a closing is all or nothing inside one company; no number typed in a business rule; the engine must answer from memory when the platform store is slow

**Scale/Scope**: 1,400 companies, 177 settings, 20 profiles at launch, and 10 times as many later. 9 admin screens and the company settings hub

**NEEDS CLARIFICATION**: none. Open legal points stay in their safe state (L-06: «جزئي» and «ظاهر» off; L-07: nothing is deleted)

## Constitution Check

*Checked before research and again after the design. Constitution v2.0.0.*

| Principle | Result | How this plan meets it |
|---|---|---|
| I Pay for confirmed orders | ✅ | Tiers are values; the rule "one fee per order" has no switch. Free contracts use a 0 amount and still write a line |
| II Wallet | ✅ | Limits (ST-041 to ST-044) are settings. This feature moves no money |
| III Customer data | ✅ | One gate, saved mode on each order, legal check R-02, checkout line by mode (FR-076) |
| IV, V WhatsApp and cards | ✅ | Times and texts are settings. Rule R-01 stops an order from getting stuck |
| VI Store status | ✅ | Closing the store module is not a store status. ST-141 warns first |
| VII Arabic first | ✅ | Every setting needs Arabic and English names and effect |
| VIII Accountability | ✅ | Reason on every change, second approver, log in the same transaction |
| IX One source of truth | ✅ | One catalogue, one change path, one access check |
| X Honest screens | ✅ | Locked, inherited, planned and waiting states are in the API |
| XI Configurable core | ✅ | Settings travel in the sandbox package of 002 |
| XII Accounting | ✅ | Closing Accounting never stops entries. Money work blocks a closing |
| XIII Self-explanatory | ✅ | Effect text on every setting; source of each value; one approval pattern |
| XIV Integration | ✅ | API routes and connections use the same access check and gate |
| XV Data and reporting | ✅ | Reports and data sources are tied to features and pass the gate |
| **XVI Everything is configured** | ✅ | This feature is the principle. Seven new settings from these plans are in the catalogue, ST-171 to ST-177 ([data-model.md](data-model.md#catalogue-rows-added-by-these-plans)) |
| Four fixed rules | ✅ | Shown with a lock, protected in `FeatureDefinition`, no API to change them |

**After the design**: passes, with no violation to justify.

## Project Structure

### Documentation (this feature)

```text
specs/010-configuration-engine/
├── plan.md
├── research.md                      # C-01 to C-16
├── data-model.md                    # tables, states, catalogue rows added
├── quickstart.md                    # how to prove it works
├── contracts/
│   ├── settings-resolution.md       # levels, algorithm, access, customer data gate
│   ├── module-manifest.md           # what modules 001–009 register
│   └── settings-api.yaml            # admin and company API
└── tasks.md                         # order table in the 002 tasks
```

### Source Code

The full tree is in the [002 plan](../002-erp-foundation/plan.md). The parts of 010 are:

```text
src/Modules/Configuration/
├── Configuration.Contracts/     # keys, values, access answers, manifest shapes
├── Configuration/
│   ├── Catalogue/               # definitions, manifests, lists
│   ├── Resolution/              # algorithm, snapshot, versions
│   ├── Changes/                 # preview, save, schedule, batch, restore, rules
│   ├── SettingSets/             # profiles and business types
│   ├── Access/                  # feature check, closing check
│   ├── CustomerData/            # the gate
│   └── Api/
tests/Kits/ModuleTestKit/        # on, off, on again for every feature
web/projects/admin/src/app/settings/         # screens 1–9
web/projects/dashboard/src/app/settings/     # company settings hub
web/projects/shared/config/                  # settings client, feature check, labels
```

**Structure Decision**: one module, `Configuration`, that depends on nothing except the kernel. The other modules depend on its contracts. It asks for approvals, counts and roles through interfaces that those modules supply, so there is no circle.

## What works with this build

177 rows are in the catalogue. 40 have 002 or 010 as their source. 35 of them work at the end of this build. The other five need a later feature: ST-012, ST-022 and ST-141 (the first slice), ST-108 (006), ST-145 (009). The rows of the other modules load when each module ships (C-01).

## Requirement coverage

| Requirements | Where |
|---|---|
| FR-001 to FR-003 | C-01, C-02; `SettingDefinition`; [module-manifest.md](contracts/module-manifest.md) |
| FR-004 | `GET /api/admin/settings`; settings are items in Ctrl+K (002 T-19) |
| FR-010, FR-011, FR-013 | C-10; [settings-resolution.md](contracts/settings-resolution.md) §4 |
| FR-012 | ST-003; the same section |
| FR-014 | closing check; "open work" question in the manifest; R-03 |
| FR-015 | C-09; ST-140 |
| FR-020, FR-021, FR-022, FR-023 | C-04; settings-resolution §1 and §2 |
| FR-024 | settings-resolution §4, lines 5 and 6 |
| FR-030, FR-031, FR-032, FR-033, FR-035 | C-05; `SettingSet`, `SettingSetVersion`, `TenantSettingSet` |
| FR-034 | a profile holds amounts only; charging stays in the wallet service of 002 and 001 |
| FR-040, FR-041 | `ChangeableBy`, `SettingPolicy` |
| FR-042 | `ChangeRequest` |
| FR-043 | permission for each settings group, in the roles of the platform's own company (002 T-12) |
| FR-050 | C-12 |
| FR-051, FR-052, FR-053, FR-055 | `SettingChange`, `ChangeBatch` |
| FR-054 | C-13 |
| FR-056 | C-08 |
| FR-057 | preview session; gate §5 line 1 |
| FR-060, FR-062, FR-063 | C-06, C-07; R-04, R-05 |
| FR-061 | catalogue kind `definition`; config items of 002 |
| FR-064 | `LabelOverride` |
| FR-070, FR-071, FR-074, FR-075 | C-14; gate §5; R-02 |
| FR-072, FR-073, FR-076, FR-077 | settings and gate are ready here; the order screens and the charge are in the first slice (001) |
| FR-078 | R-02 with ST-011 |
| FR-080, FR-081 | `IsProtected`; fixed rows in the list; sign-in limits are not settings |
| FR-090, FR-091, FR-092, FR-093 | C-16; module test kit; review checklist |

**Build stage**: the core of 010 is stage 2, profiles and closing are in stage 3, company screens and the second approval in stage 4, and business types in stage 5, in the [002 plan](../002-erp-foundation/plan.md#build-stages).

## Risks

| Risk | What we do |
|---|---|
| The most-used code of the product is here. A mistake shows everywhere | The examples E1 to E10 are tests. A random test compares the fast version with a slow, simple one |
| Two planned changes are wrong together | Rules run on every planned date (C-11) |
| An admin closes something by mistake for many companies | Preview with counts, a tick for each closing, one-step restore |
| The preview becomes slow with many companies | Count first, details on demand. Each module answers in 2 seconds or the save waits |
| Too many settings to understand | Search, effect text, defaults that fit most companies, advanced ones folded (Principle XIII) |

## Complexity Tracking

No constitution violation to justify.
