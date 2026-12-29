# Data Model: Everything Is Configured (010)

**Date**: 2026-12-22 | **Plan**: [plan.md](plan.md) | **Choices**: [research.md](research.md)

Common rules (ids, tenant column, times, money, history) are in [002 data-model.md](../002-erp-foundation/data-model.md), section "Rules for every table".

**Names**: in code, `Tenant` is the client company («الشركة») and `LegalEntity` is the legal entity inside it («الكيان القانوني»). This follows the glossary in the cross-feature analysis.

## Overview

```text
PLATFORM STORE (schema plat)                        COMPANY STORE (schema cfg)
SettingDefinition ─┬─ SettingValue (platform,       SettingValue (company, legal entity, branch)
                   │    market)                     RecordSettingValue (product, customer, …)
                   ├─ SettingPolicy                 OptionItem / OptionState (company)
                   └─ OptionList ─ OptionItem       LabelOverride (company)
SettingSet ─ SettingSetVersion ─ SettingSetValue    SettingChange
TenantSettingSet (company → version)                ConfigVersion
SettingChange · ChangeBatch · ChangeRequest
ConfigVersion · Market · FeatureDefinition
```

`SettingValue`, `OptionItem`, `OptionState`, `SettingChange` and `ConfigVersion` have the same columns in both stores (C-03). Company rows also carry `TenantId`.

## Platform store

### SettingDefinition

One key in the catalogue. Loaded from module manifests (C-01), or added by the admin (C-15).

| Field | Notes |
|---|---|
| Key | primary key, for example `wallet.debt_floor`. Never changes |
| CatalogueId | the ST number. Several keys may share one |
| Module, Group, SortOrder | the group headings of the catalogue |
| NameAr, NameEn, EffectAr, EffectEn, ExampleAr, ExampleEn | all needed (FR-002). The effect answers «لو قفلتها: …» |
| Kind | switch · limit · number · amount · choice · multi_choice · list · text · schedule · object · definition |
| ValueSchema | the shape of the value: choices, object fields, unit |
| DefaultValue | needed. A key without one cannot be published |
| Range | lowest, highest, step, or allowed choices |
| MostGeneralLevel, MostSpecificLevel | the levels between them are allowed too |
| RecordTypes | record kinds that can replace the company value: product, warehouse, storefront, connection, customer, channel |
| ChangeRule | none · increase_only (ST-121) |
| ChangeableBy | admin (default) · admin_implementer · admin_account. With admin_account, the implementer can change it in the sandbox only (S-03) |
| ClosedStyle | for a feature switch: hidden (default) or shown_locked. Its value comes from ST-002 |
| NeedsApproval | not stored. It comes from ST-119 by group |
| DependsOn | keys this one needs |
| Origin | module · admin |
| Status | draft · published · archived |
| AllowsLegalEntity | the legal entity may have its own value. Only for tax, invoices and numbering |
| ForScreens | the value is sent to the screens of the company. Without it, a setting stays on the server |

`ClosedStyle` is stored for a feature that needs its own style later. Today ST-002 decides for all.

### SettingPolicy

Changes who may change a setting, its range, or whether companies see it (FR-040, FR-041), for the platform, a market, a profile or one company.

Fields: Key, Level, ScopeId, ChangeableBy?, VisibleToCompany?, Range?, EffectiveFrom, CancelledAt, ChangeId. An empty field inherits. A market or a profile may only narrow a range set above it.

### SettingValue

| Field | Notes |
|---|---|
| Id, Key | |
| Level, ScopeId | here: platform, or market + market code. In the company store: company, legal_entity, branch + id |
| Value | checked against `ValueSchema` and the range. Stored as JSON text, because the json type of SQL Server does not take a single number or word |
| IsInherit | true = «ارجع للموروث». The level has no value from this time |
| IsLocked | lower levels only read |
| IsRangeException | the admin kept a value outside a newer range |
| EffectiveFrom | never in the past when saved |
| CancelledAt | the only field that can be set later, and only before `EffectiveFrom` |
| ChangeId | who, why and approval |

Rows are never edited or deleted. The value of a level at a time is the row with the latest `EffectiveFrom` that is not later than that time and not cancelled. For the same time, the higher `Id` wins.
Index: (Key, Level, ScopeId, EffectiveFrom, Id). In the company store `TenantId` comes first.

### OptionList, OptionItem, OptionState

- **OptionList**: Key (same as its SettingDefinition), ItemSchema (behaviour fields, C-07, and which are needed), MustHaveActive (yes/no), AllowsAdding.
- **OptionItem**: Id, ListKey, Level, ScopeId, Code, NameAr, NameEn, Fields, IsBuiltIn, CreatedByChangeId. The id is unique across databases, so records can point to it.
- **OptionState**: Id, ItemId, Level, ScopeId, State? (on · off · archived), SortOrder?, NameAr?, NameEn?, IsLocked, EffectiveFrom, CancelledAt, ChangeId. An empty field inherits from the level above. Same "never edited" rule as SettingValue.

Rules: an item cannot be `on` while a needed field is empty (FR-062). `archived` is allowed for a used item, and there is no delete (FR-063). An archived item keeps its name for old records.

```text
draft ──(complete)──> on <──> off
                       └──────┴──> archived ──(restore)──> on
```

### SettingSet, SettingSetVersion, SettingSetValue

One mechanism for contract profiles and business types (C-05).

- **SettingSet**: Id, Kind (profile · business_type), NameAr, NameEn, MarketCode?, Status (active · archived), CopiedFromId?.
- **SettingSetVersion**: Id, SetId, VersionNo, Status (draft · pending_approval · published), StartsOn?, EndsOn?, EndAction (renew · default_profile · read_only), SupportLevel, StarterPackageId? (business types), PublishedAt, ChangeId.
- **SettingSetValue**: VersionId, Key, Value, IsLocked. Also OptionState and LabelOverride rows can point to a version.

Rules: a published version never changes. A set in use cannot be archived. The default profile of a market is the value of ST-138, and it must be published.

### TenantSettingSet

Which profile and business type a company is on.

Fields: Id, TenantId, Kind, VersionId, EffectiveFrom, ContractStart?, ContractEnd?, EndAction?, IsFirst, CancelledAt?, ChangeId.

Rules: a company gets one row of each kind when it is created, so it always has exactly one profile (FR-032). The row in force is found the same way as a value. The first row cannot be cancelled.

### SettingChange and ChangeBatch

The change record (FR-052). One change can hold several items that must start together.

| Field | Notes |
|---|---|
| Id, BatchId?, TenantId? | |
| ActorId, ActorKind | admin, implementer, account, system |
| Reason | needed (FR-051) |
| EffectiveFrom | now or later |
| Items | for each: key or option, level, scope, old value, new value |
| Effect | the preview the person saw: companies, open orders, users |
| State | see below |
| ApprovalRequestId?, ApprovedBy? | the approver is never the actor |
| RestoresChangeId?, RestoresDate? | FR-053 |

```text
              ┌──> rejected
pending_approval ──> scheduled ──> applied
      new ────┴─────────┘  └──> cancelled        failed (with the reason, nothing applied)
```

`applied` is reached at once when the change starts now. `scheduled → applied` only marks the record and sends notices. The value itself starts by its time (C-04).

**ChangeBatch**: one setting for many companies (FR-055), or a new profile version for many. It has one line for each company (table `ChangeBatchLine`), with State (waiting · done · failed, with the reason). It can continue after a stop, and a line runs only once.

### ChangeRequest

A company asks for a change (FR-042) or for a locked feature (FR-013).

Fields: Id, TenantId, Kind (change_setting · open_feature), Key, CurrentValue, WantedValue?, Note, RequestedBy, State (waiting · accepted · refused · withdrawn), AnsweredBy?, AnswerNote?, ChangeId?.
Accepting opens the normal change form with the value filled in. It does not skip the preview, the reason or the approval.

### FeatureDefinition

Loaded from manifests (C-10). Fields: Key, ParentKey?, Module, Level (module · feature · screen · step · field), SwitchKey (its SettingDefinition), Needs (feature keys), IsProtected.
`IsProtected` marks the settings screens for the platform admin and the four fixed rules. They have no switch.

### Market

Fields: Code, NameAr, NameEn, CountryCode, Currency, PhoneFormat, AddressModel, TimeZone, Languages, Status (draft · on · off).
A market turns on only when every amount setting has a value in its currency (C-02).

### ConfigVersion

One row for the platform and one for each company: Scope, Version, ChangedAt. Raised in the same transaction as the change (C-08).

## Company store (schema cfg)

- **SettingValue, OptionItem, OptionState, SettingChange, ConfigVersion**: as above, with `TenantId`.
- **RecordSettingValue**: Id, TenantId, Key, RecordType, RecordId, Value, IsInherit, EffectiveFrom, CancelledAt, ChangeId. It is ignored when a level above is locked. It is read in groups of records, not one by one.
- **LabelOverride**: TenantId, TermKey, Language, Text, EffectiveFrom, ChangeId. The business type can hold the same rows on its version (FR-064). A label changes what people read. The internal meaning, the four fixed rules and the statuses used in reports stay the same.

## What records keep (C-09)

| Record | Keeps |
|---|---|
| Any order or document | `ConfigAt` |
| Order (001) | data mode and open fields; fee tier, base, amount |
| Approval request (002) | workflow version |
| Printed document (006) | template version, option names as printed |
| Courier run (009) | the settings it left with |

## Built in memory, not stored

- **SettingsSnapshot**: every value for one company, its legal entities and branches, with the source level of each, the option lists, labels and open features. It has `PlatformVersion`, `TenantVersion`, `AsOf` (the time it is right for) and `ValidUntil` (the next planned change). It is never edited. A new one replaces it.

## Catalogue rows added by these plans

FR-090 needs a row for each number that a client could want differently. The owner approved six on 22 December 2026, and they are in [settings-catalog.md](settings-catalog.md): ST-171 to ST-175 in the group «الفريق والموافقات», and ST-176 in «الرسوم والمحفظة». On 23 December 2026 the data export (002 FR-007) added ST-177. On 27 December 2026 the decision on stock without the stock service (F-11) added ST-178 in «المتجر». Its code comes with the first build slice. On 28 December 2026 the other owner decisions added ST-179 to ST-197, and the design of the first slice (013) added ST-198 to ST-204. The design of the store launch (014) added ST-205 to ST-237. Each one is built with the feature named in its source.

Sign-in limits (tries, session length) are not in the list. FR-081 says sign-in security is not a setting. Technical numbers such as the 10-second check are server configuration.
