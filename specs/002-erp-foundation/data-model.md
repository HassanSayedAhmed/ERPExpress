# Data Model: ERP Foundation (002)

**Date**: 2026-12-22 | **Plan**: [plan.md](plan.md) | **Choices**: [research.md](research.md)

Settings, lists, profiles, business types, markets and features are in the [010 data model](../010-configuration-engine/data-model.md). They are not repeated here.

**Names**: `Tenant` = the client company («الشركة»). `LegalEntity` = «Company (legal entity)» in the spec («الكيان القانوني»).

## Rules for every table

These rules hold for 002, 010 and every later feature.

1. **Company first**: every table in the company store starts with `TenantId`, also in the key and in each index (T-05).
2. **Scope**: business records also carry `LegalEntityId` and `BranchId` (FR-001). They are empty only for things shared by the whole company, such as a role.
3. **Ids**: `Id` is a 64-bit number made by the app. `TenantId` is 32-bit (T-06).
4. **Time**: stored in UTC. Business dates (invoice date) are plain dates in the company's time zone.
5. **Money**: an amount with 4 decimals, always with its currency. Never a floating number.
6. **Same record, two people**: a row version. The second save is refused, with the name and time of the first.
7. **No delete** for used records: a state (archived, closed) instead.
8. **Links**: real foreign keys inside one module's tables. Between modules, only the id. Never between the platform store and the company store (T-04).
9. **Settings time**: every order and document has `ConfigAt` (C-09).
10. **Custom fields**: tables open to them have one JSON column, `Custom` (T-16).
11. **Personal fields** are marked in the model (T-14). Marked with 🔒 below.

`Created`, `Changed` (time and person) and the row version exist on every table and are not listed. The exception is a table whose rows are written once and never changed: AuditEntry, AuditSeal, RecordHistory and BusinessEvent. They have only their own time, and no `Changed` and no row version.

## Platform store (schema `plat`)

### Tenant

| Field | Notes |
|---|---|
| Id, Code | `Code` is the company code typed in the agent app; unique |
| NameAr, NameEn | |
| Kind | client · platform (exactly one, FR-004) |
| Environment, SandboxOfTenantId? | production · sandbox. At most one sandbox for each company |
| MarketCode, Country, BaseCurrency, OtherCurrencies | the base currency cannot change after the first money line |
| TimeZone, DefaultLanguage, TaxRegion, FiscalYearStart | FR-002. A legal entity can have its own fiscal calendar |
| Status, StatusReason, StatusBy | below |
| OwnerUserId, GoLiveOn? | |
| DataStoreId, SchemaVersion | which database holds it |
| ProvisioningStep | the last finished creation step (T-04) |

The profile and the business type are in `TenantSettingSet` (010). Open services are settings (ST-001), not a list here.

```text
preparing ──> active <──> paused_by_tenant
 لسه بيجهّز    شغال          متوقف مؤقتًا
                │  <──> under_review (platform, with a reason)
                │        قيد المراجعة
                └──> closed (last state)   from active, paused or under review
                     مقفولة بطلب الشركة
```

- `under_review` puts every storefront in «قيد المراجعة». Lifting it returns the status before it.
- `paused_by_tenant` shows «المتجر مقفول» on the storefronts. Orders already made are finished.
- `closed`: data is read only and can be exported. The wallet balance waits for L-01.
- «موقوف لعدم الرصيد» is the state of a module (`ModuleState`), not of the company.

**Creating a company**, in steps that can be repeated: record and profile → company store rows (first legal entity, branch, warehouse, one storefront if the store service is on, wallet, owner) → business type starter package → sandbox → invitation.

### DataStore

Id, Kind (shared · dedicated), connection name (the secret is outside the database), State (active · updating · failed; the Migrator writes it at each update), SizeLimit (read from the server), LastBackupAt. Used by 001 FR-054 and FR-055.

### StorefrontHost

Host, TenantId, StorefrontId, IsPrimary, State (pending · active · failed), LastCheckAt, LastError?.

It is in the platform store because a visit starts with only a host name, and the company's database is not known yet. The host is unique on the platform. Caddy asks this table before it makes a certificate (T-26).

### User, Session, SignInCode, Membership, Invitation, EmailMessage

- **User**: Id, name, email, phone, password hash, second factor, language, State (invited, no password yet · active · disabled), LockedUntil? (FR-008). One for a person across companies.
- **Session**: Id (stored as a hash), UserId, Kind (web · app · preview), TenantId?, DeviceId?, CreatedAt, LastSeenAt, ExpiresAt, EndedAt?, EndReason?.
- **SignInCode**: UserId, code hash, Channel (email · whatsapp), Tries, ExpiresAt, UsedAt?. For a forgotten password (FR-008). One row for a person, so a new code takes the place of the one before it.
- **Membership**: UserId, TenantId, State (invited · active · disabled). Tells which companies a person can open. The roles are in the company store.
- **Invitation**: TenantId, email, phone, role, code hash, ExpiresAt (ST-171), UsedAt?.
- **EmailMessage**: Id, Kind (such as `password_code`), Content? (address and text, encrypted by the app), State (waiting · sent · failed), Tries, NextTryAt, UseBefore?, SentAt?, Error? (the type only). It is saved in the transaction of its change, and the worker sends it. Content is deleted when the email is sent or given up, so no address and no code stays. An email with a `UseBefore` in the past is not sent.

### Partner, Implementer, AccessGrant

- **Partner**: name, contacts, State (active · stopped). **Implementer**: UserId, PartnerId?, certificates, State (active · stopped).
- **AccessGrant**: Id, UserId, TenantId, Kind (implementer · support), Area (sandbox · production), ReadOnly, Modules?, StartsAt, EndsAt (needed), Reason, GrantedBy, State (waiting_owner · active · ended), EndedAt?, EndedBy?.
  - Implementer grants on production need the owner's approval (Assumptions). They do not cover settings marked «الأدمن والحساب» (S-03).
  - Only an `active` grant opens a company. A new grant without a state is `waiting_owner`. `ended` and `EndedAt` are always set together, and the database checks it. A grant whose time has passed keeps its state, because `EndsAt` already closes it.
  - A grant that ends closes its sessions.

### ModuleDefinition

Code, names, purpose, modules inside, needs, checklist, sort order. Loaded from manifests. The eight services of FR-010 are the starting rows.

**Prices are not a table.** Monthly price for a service or an active user, bundles and dates are the value of ST-037, by market and profile. Limits are ST-004. The spec entity ModulePrice is this value.

### TenantOverview

A read copy for the admin screens (FR-060, US6), filled from events: company, status, services with state, storefronts, branches, active agents by role, vendors, orders and sales this month, cash outstanding, wallet balance, unpaid service months and their amount, open alerts, setup progress, last update. The screen shows the time of the last update.

### AuditEntry (platform)

Same columns as below, for actions that belong to no single company.

## Company store

### Structure (schema `org`)

| Table | Main fields | Rules |
|---|---|---|
| **LegalEntity** | names AR/EN, tax number, commercial registry, logo, address, currency, fiscal calendar, `Custom` | at least one; hidden in the UI when there is only one |
| **Branch** | LegalEntityId, code, names, type, **IsSalesPoint**, address, governorate, map point, manager, `Custom` | code unique in the company. A sales point is a branch that sells in person (008 FR-030), not a separate record. 008 adds its cash box and other settings |
| **Warehouse** | BranchId, code, names, address, manager | stock only. 007 adds bins and other places |
| **ExchangeRate** | from, to, date, rate, source (manual · connection) | one for each pair, date and source |
| **Storefront** | LegalEntityId, BranchId, StockWarehouseId? (empty = the rule in ST-166), names, Slug, voice, languages, look, Status, StatusReason | FR-005. The branch must belong to the legal entity. The number allowed is ST-004 |
| **StorefrontCounter** | StorefrontId, next order number | separate, so taking a number does not lock the storefront |

Storefront status follows Principle VI: preparing · open · grace · confirmations_paused · closed_by_merchant · under_review. `grace` and `confirmations_paused` are calculated from the wallet and are not stored.

### Agent (FR-006)

- **Agent**: UserId, BranchId, name, phone, Active, CustodyKey (given once, never changes; 005 opens the account on it), `Custom`.
- **AgentRole**: AgentId, Role (delivery · sales), Active. At least one while the agent is active.
- **AgentDevice**: AgentId, device id, app version, last sync, blocked.

One agent for each person in a company (unique `UserId`). 009 and 008 add their own tables with the same `AgentId`. Removing a role never touches the custody.

### Team (schema `acc`)

- **Member**: UserId, name, ManagerMemberId?, State, LastSignInAt.
- **MemberSignInMonth**: MemberId, month. The base for active users (FR-011).
- **RoleAssignment**: MemberId, RoleKey, Scope (own · branch · company · all), LegalEntityIds?, BranchIds?.
- **Delegation**: FromMemberId, ToMemberId, StartsAt, EndsAt, Reason.

A role itself is a config item: permissions (module, action), field rules (hidden · read only), default scope. The last person with the owner role cannot be removed.

### Config items (schema `cfg`, T-15)

- **ConfigItem**: Id, Type, Key, State (active · archived), CurrentVersionId. Unique: company + type + key.
- **ConfigItemVersion**: Id, ItemId, VersionNo, State (draft · published), Body, BodyHash, EffectiveFrom, PublishedAt, Author, Reason, PackageId?.

```text
draft ──(publish)──> published ──(a newer version starts)──> kept for old records
```

| Type | Body, in short | From |
|---|---|---|
| custom_field | record kind, key, names, type (10 types), required, unique, default, help AR/EN, roles, personal 🔒, filter | FR-020 |
| form_layout | sections and fields in order, hidden fields, help. Needed system fields cannot be hidden | FR-021 |
| number_series | document type, scope, pattern, padding, reset | FR-022 |
| workflow | document type, condition, steps, approvers, escalation, needed reasons | FR-023 |
| role | above | FR-024 |
| notification_rule, notification_template | event, channel, receivers; texts AR/EN | FR-025 |
| role_home | cards, alerts, shortcuts, KPIs in order | FR-040 |
| later: posting_rule (005), tax_rule and document_template (006), report and dashboard (004) | | |

- **CustomFieldIndex**: FieldKey, RecordKind, RecordId, TextValue?, NumberValue?, DateValue?. A unique index covers fields marked unique.
- An archived custom field stays readable on old records. Its key is never used again.

### Numbering

- **NumberCounter**: SeriesKey, LegalEntityId, BranchId?, Period, NextNumber.
- **NumberGap**: SeriesKey, Period, Number, Reason, At.

Example: `INV-{YYYY}-{#####}` gives `INV-2026-00042`. A new year or a full series starts a new period. A number is never used twice.

### Packages, templates and setup

- **ConfigPackage**: Id, Source (sandbox · file · template), Name, State, Content, ContentHash, BaseTakenAt, SubmittedBy, DecidedBy?, DecisionNote?, AppliedAt?, FailedChange?.
- **PackageChange**: PackageId, item type and key, Kind (added · changed · removed), Before, After, Author, At, Conflict (none · choose · chosen), LeftOutReason? («محتاجة الأدمن»).
- **SetupTask**: Module, Code, State (todo · done · skipped), DoneBy, DoneAt. The setup percentage comes from it.
- **ImportRun**: Kind, file, column map, State (uploaded · mapped · checked · running · done · failed), counts. **ImportRowError**: row, column, message.

```text
draft ──> submitted ──> approved ──> applied
             │  └──> rejected   └──> failed (nothing changed)
             └── content changed ──> draft
```

### Approvals (schema `wf`)

- **ApprovalRequest**: Id, SubjectKind, SubjectId, WorkflowVersionId, Amount?, RequestedBy, State, CurrentStep, ClosedAt?.
- **ApprovalStep**: RequestId, StepNo, Mode (one · all), approvers found at that time, DueAt?, EscalatedAt?, State.
- **ApprovalDecision**: StepId, DecidedBy, OnBehalfOf?, Decision (approve · reject), Reason (needed to reject), At.

```text
waiting ──> approved
   ├──> rejected ──(edit and send again)──> a new request
   └──> withdrawn
```

The subject is locked while the request waits. If a role has no person in it, the request goes to the owner, with a note.

### Audit (schema `aud`)

| Field of **AuditEntry** | Notes |
|---|---|
| Id, At | |
| ActorId, ActorKind, OnBehalfOf?, AccessGrantId? | user, implementer, support, system |
| Action | create, change, approve, reject, post, export, view_personal, delete_attempt, sign_in … |
| RecordKind, RecordId, RecordLabel | the label is a document number or a setting key, never a customer's name |
| Changes | for each field: before and after. For a 🔒 field: only its name and the `RecordHistory` id |
| Reason?, Ip, RequestId, LegalEntityId?, BranchId? | |

- **RecordHistory**: RecordKind, RecordId, AuditEntryId, field 🔒, old value 🔒, new value 🔒. It is deleted with the record's personal data. The log then shows «البيانات اتمسحت».
- **AuditSeal**: Day, line count, hash, copied at.

### Events (schema `evt`)

- **BusinessEvent**: Id, Type, Version, RecordKind, RecordId, At, ActorId, LegalEntityId, BranchId, StorefrontId?, IsMoney, Data, ConfigAt.
- **EventDelivery**: EventId, Listener, State (waiting · done · failed), Tries, NextTryAt, Error.
- **IdempotentCall**: Key, request hash, status, answer. The same `Idempotency-Key` gives the saved answer again, and the same key with other data is refused. Unique: company + key. A row is deleted after 3 days. The answer holds ids, amounts and codes, never 🔒 values.

Events with `IsMoney` are kept for good. `Data` never holds 🔒 values.

### Wallet and service charges (schema `bil`)

| Table | Fields | Rules |
|---|---|---|
| **Wallet** | Id, TenantId, **Currency**, Balance, State (active · frozen, for a closed company until L-01) | unique: company + currency (T-28, F-01) |
| **WalletEntry** | WalletId, Type (top_up · order_fee · module_charge · adjustment · refund), Amount, BalanceAfter, **ChargeKey**, RefKind, RefId, StorefrontId?, Base?, Method?, ActorId?, IsAutomatic, At | never changed or deleted. `ChargeKey` unique in the wallet. Each line writes one money event |
| **ModuleState** | Module, State (ok · unpaid), Since | unpaid = «موقوف لعدم الرصيد», while any `ModuleCharge` of the module is unpaid |
| **ModuleCharge** | Module, Period (the month that ended), Days, UsersCounted, UnitPrices, Amount, Currency, WalletEntryId?, State (unpaid · paid), InvoiceLineRef? | unique: company + module + period. The price used is copied here. `Days` counts the days in `unpaid` only if ST-176 was «تتحسب» on that day. With no days there is no line |

The columns of `WalletEntry` cover 001 FR-022, so the first slice adds types and rules. It also adds four columns, for the gift balance, the linked line and the label ([013](../013-first-slice/data-model.md#wallet-module-wallet-schema-bil)). A gift balance is separate from paid money (001 FR-082, decided 2026-12-28). It comes with the wallet rules of 001, as a second balance.

### Shared records

- **Attachment** (schema `doc`): RecordKind, RecordId, name, type, size, storage key, State (active · archived).
- **Notification** and **NotificationDelivery** (schema `msg`): event, member, texts, read at; channel, State (waiting · sent · failed), tries, error.
- **DataExport** (schema `doc`): RequestedBy, Kinds, State (waiting · running · ready · failed · expired), StorageKey?, FailReason?, ReadyAt?, ExpiresAt? (ST-177). FR-007.
- **SearchEntry** (schema `srch`): RecordKind, RecordId, title, cleaned text (a word that starts with «ال» is saved with it and without it, T-19), BranchId, OwnerId, updated at. No hidden customer data.
- **SavedView** (schema `ui`): OwnerId (the user, because Member comes in stage 3), shared or not, name (once for each owner and list), list key, filters, columns, order. The owner can delete it.

The timeline of a document (FR-043) is read from the audit log, approvals and events. It has no table of its own.

## Spec entities and where they are

| Spec entity | Here |
|---|---|
| Tenant · Company · Storefront · Agent · Branch / Warehouse / Sales point | `Tenant` · `LegalEntity` · `Storefront` · `Agent` · `Branch`, `Warehouse`; a sales point is `Branch.IsSalesPoint` |
| Module / ModulePrice / ModuleCharge | `ModuleDefinition`, `ModuleState` / ST-037 / `ModuleCharge` |
| Role / Permission / Scope | config item `role`, `RoleAssignment` |
| Custom field · Numbering series · Workflow · Notification rule | config items, with `CustomFieldIndex`, `NumberCounter`, `ApprovalRequest`, `NotificationDelivery` |
| Configuration package · Implementer / Partner · Audit entry | `ConfigPackage` · `Implementer`, `Partner`, `AccessGrant` · `AuditEntry` |
