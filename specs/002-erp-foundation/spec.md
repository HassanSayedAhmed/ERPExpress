# Feature Specification: ERP Foundation (Tenancy, Configuration, Implementer Console, Platform Admin)

**Feature Branch**: `002-erp-foundation`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "I want my system to become a customizable ERP: I can hire implementers or functional business people to set it up for clients. Put vendors, sales, stores and agents in the admin. UI/UX must be easy, simple and self-explanatory."
**Constitution**: v2.1.0, Principles XI, XIII, XV, XVI (plus I–X for e-commerce)

**Decisions (2026-12-21)**:
- Modules are per tenant, and the platform's own books are one tenant.
- Agents means delivery agents and sales agents.
- Delivery uses the tenant's own agents plus external carriers.
- There are two invoice families.

**Decisions (2026-12-22)**, approved by the founder:
- The storefront is its own record. A tenant has one or more (FR-005).
- An agent is one record with roles: delivery, sales or both, with one custody account (FR-006).
- The audit log never stores a customer's personal data, only a reference to it (FR-027).
- After 002 and 010, the first slice to build is the storefront, product, order and wallet (001, "First build slice").
- The monthly service charge on the 1st is for the month that ended (FR-011, S-05).
- The platform admin chooses if the days when a module is «موقوف لعدم الرصيد» are charged (ST-176, FR-011b, S-08).
- The implementer may prepare settings marked «الأدمن والحساب» in the sandbox only, and the owner approves them (FR-033, S-03).

**Decisions (2026-12-23)**, approved by the founder after `/speckit-analyze`:
- The company owner can export all the company's data (FR-007).
- A person who forgot the password gets a code (FR-008), as drawn in `6 Merchant - sign in, overview, products, shipping, settings.txt`.

---

## User Scenarios & Testing *(mandatory)*

Actors:
- **Platform owner / platform admin**
- **Implementer**: a partner or functional consultant.
- **Tenant owner**: the client company's admin.
- **Tenant users**: accountant, warehouse, dispatcher, sales manager.
- **Delivery agent**
- **Sales agent**

### User Story 1 - Platform admin creates a tenant and assigns modules (Priority: P1)

A platform admin creates a client company ("tenant"), picks its country and currency, assigns an implementer, and enables a module set (or a bundle), billed monthly from the tenant wallet. The tenant owner then receives an invitation.

**Why this priority**: Every other module depends on tenants, modules and scopes.

**Independent Test**: Create the tenant "لمسة للتجارة" with the services «المتجر الإلكتروني» and «الحسابات». The owner signs in and sees only those 2 services, plus the free ones, on their home page.

**Acceptance Scenarios**:
1. **Given** the platform admin is on «الشركات», **When** they create a tenant with country مصر, currency EGP, a business type, a contract profile (the market's default is already chosen, ST-138) and the services «المتجر الإلكتروني» and «الحسابات», **Then** the tenant is created with status «لسه بيجهّز», a sandbox copy is created, and the owner gets a WhatsApp + email invitation.
2. **Given** a tenant without Purchasing, **When** its users search "أمر شراء", **Then** the normal empty result shows, because a closed service disappears from search (010 FR-011). If the admin set Purchasing to «تبان ومقفولة» (ST-002), the search shows «الخدمة دي مش شغالة عندك · اطلبها».
3. **Given** a module is disabled after use, **When** the admin disables it, **Then** its data stays read-only, its screens close, accounting entries continue in the background (FR-012), and a confirmation lists what stops working.

### User Story 2 - Implementer configures a tenant without code (Priority: P1)

An implementer opens the Implementer Console for an assigned tenant and:
- runs the setup wizard with an industry template;
- adds custom fields;
- sets numbering series, approval workflows and roles;
- tests everything in the sandbox;
- promotes the configuration package to production with the tenant owner's approval.

**Why this priority**: It is the core of "customizable ERP" and the implementer business model.

**Independent Test**: In the sandbox, add the custom field "رقم السجل التجاري" to Vendor, add an approval for purchase orders over 50,000 ج.م, and promote. Production shows both, and the promotion is in the audit log.

**Acceptance Scenarios**:
1. **Given** the template «تجارة ملابس أونلاين», **When** the implementer applies it in the sandbox, **Then** these are pre-filled:
   - chart of accounts
   - tax rules
   - numbering series
   - roles
   - dashboards
   - product attributes (size, color)
2. **Given** the sandbox has 12 changes, **When** the implementer opens «قارن مع الإنتاج», **Then** a diff lists each change (added, changed, removed) with its owner and time.
3. **Given** the package is ready, **When** the implementer clicks «اطلب النقل للإنتاج», **Then** the tenant owner approves or rejects it with a comment, and the promotion applies all changes in one step or none of them.
4. **Given** a promoted workflow change, **When** a purchase order created before the change is approved, **Then** it follows the workflow version it was created with.

### User Story 3 - Tenant owner manages companies, branches, warehouses and users (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a tenant with one company, **When** the owner adds the branch «فرع المعادي» with the warehouse «مخزن المعادي», **Then** the branch appears in every branch picker, report filter and agent assignment.
2. **Given** the role «محاسب الفرع» is scoped to «فرع المعادي», **When** that user opens journal entries, **Then** they see only that branch's entries and cannot post to other branches.
3. **Given** the field «تكلفة المنتج» is hidden for the role «كاشير», **When** a cashier opens a product, **Then** the field is not shown in forms, lists, exports or reports.
4. **Given** a company with one storefront, **When** the owner adds a second one linked to «فرع الإسكندرية», **Then** it gets its own link, status and order numbers, its orders reserve stock from its own source, its fees come from the same wallet, and a storefront picker appears in orders and reports.
5. **Given** «تامر» is a sales agent, **When** the owner adds the delivery role, **Then** the record, the app sign-in and the custody account stay the same, and the delivery tabs appear in the app.

### User Story 4 - Anyone finds anything in two steps (Priority: P1)

**Acceptance Scenarios**:
1. **Given** any screen, **When** the user presses Ctrl+K (or taps search on a phone) and types "مندوب أحمد", **Then** results are grouped by type (agent, orders, collections, reports, actions), and "استلم فلوس من المندوب أحمد" is offered as an action.
2. **Given** a new accountant, **When** they open their home for the first time, **Then** they see a role home showing:
   - today's tasks (entries to approve, unreconciled bank lines, agents to settle);
   - shortcuts;
   - a setup checklist with progress.
3. **Given** an empty list (no vendors), **When** it opens, **Then** the empty state explains what vendors are for, offers «أضف أول مورد», and offers «استورد من Excel».

### User Story 5 - Approvals and notifications work the same everywhere (Priority: P2)

**Acceptance Scenarios**:
1. **Given** the rule "purchase order > 50,000 ج.م needs the finance manager", **When** a buyer submits a 72,000 ج.م PO, **Then** its status becomes «مستني موافقة», the finance manager gets an in-app, WhatsApp and email notification, and the PO is locked for editing.
2. **Given** the approver rejects with the reason "السعر أعلى من آخر مرة", **When** the buyer opens the PO, **Then** they see the reason in the timeline, can edit, and can resubmit.
3. **Given** an approver is on leave, **When** a delegation is set for 5 days, **Then** approvals go to the delegate and the timeline says «بالنيابة عن».

### User Story 6 - Platform admin oversees vendors, sales, stores and agents across tenants (Priority: P2)

**Acceptance Scenarios**:
1. **Given** the platform admin opens «التشغيل», **When** they filter by module, **Then** they see per tenant:
   - number of stores and branches;
   - active delivery agents and sales agents;
   - vendors;
   - this month's orders and sales;
   - outstanding COD;
   - open alerts.
2. **Given** a tenant's agent has had COD outstanding for longer than the admin alert limit (default 3 days, ST-145), **When** the admin opens the tenant, **Then** the alert links to the tenant's agent settlement screen in read-only support mode (the access is logged with a reason).

### User Story 7 - Implementer and partner management (Priority: P3)

The platform admin registers implementation partners, assigns them to tenants, sets their access scope and duration, and tracks implementation progress per tenant (setup checklist %, go-live date).

### Edge Cases

- Two implementers edit the same sandbox setting → the last save is blocked, with "اتعدّل من «سارة» من دقيقتين · اعرض الفرق".
- A promotion fails halfway → nothing applies (atomic), and the error report lists the change that failed.
- A custom field is deleted while documents use it → it is archived, not deleted; the values stay visible on old documents.
- A numbering series reaches its end, or the fiscal year changes → a new series starts from the rule (e.g. `INV-{YYYY}-{#####}`). Numbers are never reused, and gaps are logged.
- A user is in two branches → the branch switcher is in the header, and each record shows its branch.
- The wallet cannot cover a module's monthly charge (after the −50 grace limit) → that module becomes «موقوف لعدم الرصيد»: read-only with export allowed, back to normal on top-up. Never delete data. Storefront orders, WhatsApp confirmation and automatic postings keep running (constitution, Principle II; 001 FR-072).
- Implementer access expires → sessions end and the console disappears. The audit log keeps every action.
- RTL/LTR switch → layouts mirror, and numbers stay Western with tabular figures.

## Requirements *(mandatory)*

### Functional Requirements

**Tenancy and structure**
- **FR-001**: The system MUST support Platform → Tenant → Company (legal entity) → Branch → Warehouse / sales point. Every record carries the tenant, company and branch scope.
- **FR-002**: Each tenant MUST have a country, base currency, additional currencies, time zone, language default (AR/EN), fiscal calendar and tax region.
- **FR-003**: Tenant status MUST follow: لسه بيجهّز → شغال → (متوقف مؤقتًا by the tenant | قيد المراجعة by the platform with a reason) → مقفولة بطلب الشركة. The last one is the end state when a company leaves: its data is read-only and can still be exported, its storefronts show the closed page, and what happens to the wallet balance waits for 001 C4. In «متوقف مؤقتًا» the storefronts show «المتجر مقفول» (the company chose it, Principle VI), and orders already made are finished first. This is the **account status**. It is separate from the **storefront status** (Principle VI): an account in «قيد المراجعة» puts all its storefronts in «قيد المراجعة». A module whose monthly charge cannot be paid shows the **module state** «موقوف لعدم الرصيد» (read-only); this is not a tenant status. «منتهي الاشتراك» is retired (founder decision 2026-12-21).
- **FR-004**: The platform's own operations (fees, wallet, platform invoices) MUST run as a tenant using the same Accounts service (accounting and invoicing).
- **FR-005**: The storefront («المتجر») MUST be its own record. A tenant with the store service has one or more.
  - Each storefront is linked to one legal entity, one selling branch and one stock source (a warehouse, or the rule in ST-166). A storefront sells from a branch; it is not a branch.
  - It has its own name, links and domains, look, languages, storefront status (Principle VI) and order numbers.
  - Every online order stores its storefront. Reports and lists can filter by it.
  - The wallet and the customer-data mode belong to the tenant, and all its storefronts share them. There is one wallet for each currency (001 FR-083).
  - A new company starts with one storefront. With only one, the storefront picker is hidden. The number allowed is a limit (ST-004). *Founder decision 2026-12-22 (X-07, B-22).*
- **FR-006**: An agent MUST be one record per person in a tenant, with one role or more: delivery, sales or both («الاتنين»).
  - The record holds: user, branch, phone, devices, active, and one custody account (005 FR-021).
  - 009 adds the delivery part (route, commission list) and 008 adds the sales part (territory, customers, targets, commission plan). Adding or removing a role never makes a second record.
  - All the cash the person holds, from deliveries and from sales collections, is in the one custody account and is handed over in one document (009 FR-071).
  - There is one agent app, and its tabs follow the roles. *Founder decision 2026-12-22 (X-08).*
- **FR-007**: The company owner MUST be able to export all the company's data: one Excel file for each kind of record, in one download. A kind with too many rows for Excel is a CSV file.
  - It works in every account status, also «مقفولة بطلب الشركة», and while a service is «موقوف لعدم الرصيد».
  - The data of a closed service follows ST-003: «للقراية بس» is in the export, «مخفية» is not.
  - Hidden customer data stays hidden (010 FR-071). Every export and every download is in the audit log. The file is removed after a time (ST-177).
  - An implementer or a support person cannot ask for it. *Founder decision 2026-12-23.*
- **FR-008**: A person who forgot the password MUST be able to set a new one with a code sent to them. The code comes on WhatsApp. Until WhatsApp sending ships (T-24), it comes by email.
  - The code works once, for 10 minutes. After 5 wrong passwords, sign-in is locked for 15 minutes, and a new password opens it. These numbers are sign-in security, so they are not settings (010 FR-081).
  - The answer is the same whether the account exists or not. A new password ends all open sessions. The second factor is still asked. *Founder decision 2026-12-23.*

**Modules and pricing (billed from the wallet)**
- **FR-010**: A module catalog MUST define each module, its dependencies, its settings and its default roles. This is the one list of services (ST-001), as drawn in ER-01:

  | Service | Modules inside (Principle XI) | Needs |
  |---|---|---|
  | المتجر الإلكتروني | Store, Orders & Confirmation | — |
  | الحسابات | Accounting, Invoicing | — |
  | المخزون والمشتريات | Purchasing & Inventory | — |
  | التوصيل ومناديبي | Delivery & Agents | المخزون والمشتريات |
  | المبيعات والمناديب | Sales & Sales Agents | المخزون والمشتريات |
  | التقارير | Reporting | — |
  | الربط | Integrations | — |
  | الدعم والشكاوى (P3) | support desk (009 FR-091) | المتجر الإلكتروني |

  The order pipeline (008 FR-002) is shared: it works when the store, sales or delivery service is on. Accounting works in one of two modes: our books, or outside books in a connected system (003 US5). With outside books, the money events are exported to that system and are not posted here.

  Stock quantities work in the store without the service «المخزون والمشتريات»: on hand, reserved and available, in one warehouse. That service adds purchasing, transfers, counts and more warehouses. The platform admin can turn the quantities off for a company that has only the store (ST-178). Then a product stays available until the merchant hides it, and nothing is reserved. While «المخزون والمشتريات» is on, quantities are always tracked. *Founder decision 2026-12-27 (F-11).*
- **FR-011**: Module pricing MUST be configured by the platform admin per market and currency with effective dates: a monthly price per enabled module and/or per active user (a user who signed in during the month), optional bundles («باقة» = a named set of modules with a combined monthly price, no contract), and limits per module (branches, agents, warehouses). There is **no separate subscription and no card on file**: charges are taken monthly **from the same prepaid wallet** and listed on the one platform invoice (006). *Founder decision 2026-12-21.* The charge is for the month that ended: the days each module was on, and the users who signed in during that month. *Founder decision 2026-12-22.* An agent with both roles (FR-006) is counted in both services, because each service has its own price. *Founder decision 2026-12-28 (F-09).*
- **FR-011a**: Before enabling a module, the tenant owner and the implementer MUST see its monthly price, the expected charge for the current month (pro-rated by day, from the day it is enabled) and the current wallet balance. The charge for a month is taken on the 1st of the next month (default, ST-038), and the screen shows that date.
- **FR-011b**: 7 days and 1 day (defaults, ST-143) before the monthly charge, if the balance will not cover it, the owner MUST get «رصيدك مش هيكفي رسوم الموديولات يوم 1» with the exact amount. If unpaid after the grace limit, each unpaid module enters «موقوف لعدم الرصيد» (read-only, export allowed) until a top-up; the charge is retried automatically on top-up. Order fees always have priority over module charges. The platform admin chooses if the days a module is «موقوف لعدم الرصيد» are charged (ST-176): «متتحسبش» (default) charges only the days it was open, and «تتحسب» charges them like any other day. Each day uses the value that was in force on that day. *Founder decision 2026-12-22.* A module that the admin turned off is different: its days off are never charged (FR-011).
- **FR-012**: Enabling a module MUST start its guided setup checklist. Disabling it MUST keep its data (read-only by default, ST-003) and close its screens. Accounting entries continue in the background, so the books stay complete (010 Edge Cases).

**Configuration (metadata)**
- **FR-020**: Custom fields MUST be addable to every major entity, with:
  - Types: text, number, money, date, dropdown, multi-select, yes/no, file, link to another record, calculated.
  - Required / unique / default value.
  - Help text in AR + EN.
  - Visibility per role.
- **FR-021**: The form layout editor MUST allow reordering sections and fields, hiding optional fields, and adding help text. Mandatory system fields cannot be hidden.
- **FR-022**: Numbering series MUST be configurable per document type, company and branch, with prefixes, date tokens, padding and a yearly reset. Gaps are logged. The order number a shopper sees is a short number per storefront (001). It is not a document series; invoices, receipts and entries use these series.
- **FR-023**: The workflow/approval engine MUST support:
  - conditions (amount, branch, category, custom field);
  - sequential or parallel approvers (person, role, manager of the requester);
  - escalation after N hours;
  - delegation;
  - required reasons on rejection;
  - versioned definitions.
- **FR-024**: Roles MUST combine module access, actions (view, create, edit, approve, post, export, delete, print), field visibility and editability, and record scope (own / branch / company / all).
- **FR-025**: Notification rules MUST be configurable per event, channel (in-app, WhatsApp, email, SMS) and recipient (role, person, record owner), with AR/EN templates. This is the only notification matrix: other features register their events and default recipients in it (009 FR-095). The WhatsApp confirmation templates (001) show in it as read-only.
- **FR-026**: Document attachments MUST be supported on every document (images, PDF, up to 10 MB each by default, ST-127), with preview.
- **FR-027**: Every create, change, approve, post, export and delete-attempt MUST be written to an immutable audit trail (who, when, before → after, IP, reason where required). The trail MUST NOT hold a customer's personal data (name, phone, address). For these fields it stores which field changed and a reference to the record, and it shows «بيانات عميل · اتغيّرت». The old and new values stay in the record's own history, under the same permission, data mode (010 FR-070) and retention time as the record. Opening them from the trail is itself logged. Once they are deleted, the trail keeps its line and shows «البيانات اتمسحت». *Founder decision 2026-12-22 (X-18).*

**Implementer console**
- **FR-030**: Implementers MUST access only the tenants assigned to them, for a set period. Every action is audited, and the tenant owner can revoke access at any time.
- **FR-031**: The setup wizard MUST cover:
  - company data
  - branches and warehouses
  - modules
  - chart of accounts template
  - taxes and charges
  - numbering
  - roles and users
  - opening balances (import)
  - integrations
  - go-live checklist
- **FR-032**: Industry templates MUST pre-configure the tenant. There are six at launch, and a seventh comes with 009:
  - تجارة ملابس أونلاين
  - إلكترونيات
  - أغذية وتجميل
  - متجر عام
  - توزيع وجملة (sales agents)
  - شركة توصيل داخلي (own delivery agents)
  - With 009 (P3), not at launch: شركة شحن (delivers for other shippers)
- **FR-033**: Every tenant MUST have a sandbox by default (ST-007). It holds the configuration and masked sample data. A full copy of the company's data is made only on request, and is masked too. Configuration packages can be exported (file), imported, diffed against production, and promoted atomically after the tenant owner's approval. A package holds only settings its author may change. The implementer may prepare settings marked «الأدمن والحساب» (010 FR-040) in the sandbox only, and they reach production only with the owner's approval. *Founder decision 2026-12-22.* If the sandbox is off for a company (ST-007), the implementer cannot prepare these settings, and the company owner changes them. Admin-only settings are left out and listed as «محتاجة الأدمن», and the admin changes them by the rules in 010 (FR-050 to FR-054).
- **FR-034**: Data import MUST support Excel/CSV templates for these entities, with column mapping, validation per row, a dry run and a result report:
  - products
  - customers
  - vendors
  - opening balances
  - chart of accounts
  - stock
  - agents
  - price lists

**Self-explanatory UX**
- **FR-040**: Every role MUST have a role home: today's tasks, alerts, shortcuts and KPIs. The home is configurable by the implementer.
- **FR-041**: Global search / command palette MUST search records, reports, settings and actions in AR/EN, with recent items and keyboard navigation.
- **FR-042**: Every list MUST share one pattern:
  - filters and saved views
  - column chooser
  - bulk actions
  - export
  - empty, loading and error states
- **FR-043**: Every document (order, invoice, PO, bill, journal, collection) MUST share one pattern:
  - header with status
  - lines
  - totals
  - timeline (who did what and when)
  - attachments
  - related documents
  - primary action
- **FR-044**: Every screen MUST show a title, a one-line purpose and a "?" help link with examples. Every setting MUST have help text saying what changes if it is turned on or off.
- **FR-045**: Destructive or financial actions MUST use one ConfirmDialog pattern stating the effect, the amounts and whether it can be undone.

**Localization**
- **FR-050**: All UI, documents, notifications and templates MUST exist in Arabic (RTL) and English (LTR), and the user can switch at any time.
- **FR-051**: Currencies, exchange rates (manual or from an integration), number and date formats, and fiscal calendars MUST be configurable per tenant.

**Platform admin additions**
- **FR-060**: The platform admin MUST have: tenants, modules and plans, implementers and partners, a cross-tenant overview of stores, branches, vendors, sales and delivery agents, and module health.
- **FR-061**: Support access to tenant data MUST require a reason and a time limit, be read-only by default, and be audited (Principle VIII).
- **FR-062**: The platform admin MUST have one screen, «الاختيارات والحدود», that lists every option, limit, method, reason and channel in the product, by group and by market, with search (Principle XVI). *Founder decision 2026-12-22.*
- **FR-063**: Each option MUST allow: add, edit, reorder, turn on, turn off and archive. A limit MUST also allow «من غير حد». A used option is archived, not deleted. Turning off the last active option of a needed list is blocked with the reason.
- **FR-064**: Each option MUST store who may change it («الأدمن بس» by default, «الأدمن والمنفّذ» or «الأدمن والحساب»), its levels, its effective date and any company value. Accounts see admin-only options as read-only.
- **FR-065**: Saving a change MUST show the effect first («هيأثر على كام شركة»), require a reason, and write the old and new value to the audit log. The four fixed rules in Principle XVI show a lock and a one-line explanation.
- **FR-066**: The full rules for settings, levels, contract profiles and opening or closing features are in feature 010, which is built together with this one.

### Key Entities

- **Tenant**: name, market (country), base currency, business type, contract profile (one, 010 FR-032), enabled modules (each with its module state: شغال / موقوف لعدم الرصيد), status, implementer(s), sandbox link, go-live date, wallet.
- **Company**: legal name AR/EN, tax registration number, commercial registry, logo, address, fiscal calendar.
- **Storefront**: tenant, company (legal entity), selling branch, stock source, name, links and domains, look, voice, languages, status, next order number.
- **Agent**: user, branch, phone, devices, roles (delivery, sales), custody account, active. Extended by 009 (delivery) and 008 (sales).
- **Branch / Warehouse / Sales point**: code, name, type, address, governorate, manager, linked company.
- **Module / ModulePrice / ModuleCharge**: module code, dependencies, limits; price per month and/or per active user per market and currency with effective dates; optional bundle; monthly charge lines (tenant, module, period, users counted, amount, wallet transaction, platform invoice line, status paid / unpaid).
- **Role / Permission / Scope**: actions per module, field rules, record scope.
- **Custom field definition**: entity, key, label AR/EN, type, rules, visibility, version.
- **Numbering series**: document type, scope, pattern, next number, reset rule.
- **Workflow definition / Approval request**: conditions, steps, approvers, escalation, version; request status and decisions.
- **Configuration package**: tenant, source (sandbox), changes, diff, approvals, promoted at.
- **Implementer / Partner**: company, people, certifications, assigned tenants, access window.
- **Audit entry**: actor, action, record, before/after (for customer personal data: the field name and a reference only), reason, IP, time.
- **Notification rule / template**: event, channel, recipients, AR/EN text.

## Information Architecture (navigation designed for simplicity)

Rules:
- At most 7 top-level items per role.
- Labels are outcomes.
- Every item has an icon and a one-line description in the "more" menu.
- Search is always visible.

**Tenant (merchant / client company) — desktop sidebar, phone bottom bar + "المزيد":**
1. الرئيسية: role home, tasks, alerts.
2. المبيعات:
   - الطلبات
   - عروض الأسعار
   - فواتير البيع
   - العملاء
   - مناديب المبيعات
   - قوائم الأسعار
3. التوصيل:
   - شحنات النهارده
   - المناديب
   - التحصيل والتسوية
   - شركات الشحن
   - المناطق
4. المخزون والمشتريات:
   - المنتجات
   - المخازن
   - التحويلات
   - الجرد
   - الموردين
   - أوامر الشراء
   - فواتير الموردين
5. الحسابات:
   - القيود
   - الخزينة والبنوك
   - المقبوضات والمدفوعات
   - العملاء والموردين (أرصدة)
   - التقارير المالية
   - إقفال الفترة
6. المتجر الإلكتروني:
   - تصميم المتجر
   - الصفحات
   - الخصومات
   - المحفظة
   - رسايل واتساب
7. التقارير: reports, dashboards, scheduled.
- Footer: الإعدادات (company, branches, users and roles, taxes and charges, numbering, templates, integrations, notifications).

**Platform admin:**
1. الرئيسية
2. الشركات (tenants)
3. الخدمات والأسعار
4. الشركاء والمنفّذين
5. التشغيل: the cross-tenant overview of stores, vendors, sales, agents and COD, plus abuse and health.
6. فلوس المنصة: the platform tenant's accounting, fees, wallet and invoices.
7. الإعدادات: «الاختيارات والحدود» (every option and limit, FR-062), fee schedules per channel (رسوم الطلب حسب القناة: storefront, manual, sales agent, B2B portal, marketplace import; per market, currency and effective date; see 008 FR-040), tax and charge defaults, integrations, audit log, admin team.

**Implementer console:**
1. عملائي (assigned tenants with progress)
2. معالج الإعداد
3. القوالب
4. الحقول والنماذج
5. سير العمل والموافقات
6. الأدوار والصلاحيات
7. الاستيراد
8. النقل للإنتاج (packages, diff, approvals)

**Delivery agent app (Android):** النهارده · استلامات · توصيلات · فلوسي · حسابي (bottom tabs; same names as 009 Information Architecture). Detailed in feature 009.

**Sales agent app/portal:** عملائي · طلب جديد · زياراتي · تحصيلاتي · هدفي وعمولتي. Detailed in feature 008.

## Success Criteria *(mandatory)*

- **SC-001**: An implementer sets up a new tenant from an industry template to go-live in ≤ 2 working days, without developer involvement.
- **SC-002**: 100% of tenant-specific requirements in the pilot are met by configuration, with 0 code branches.
- **SC-003**: A first-time user completes their role's top task without help in ≤ 3 minutes, in moderated tests with 5 users per role.
- **SC-004**: 95% of frequent actions are reachable in ≤ 2 clicks or taps from the role home or Ctrl+K.
- **SC-005**: Sandbox → production promotion is atomic: 0 partial promotions in testing.
- **SC-006**: 100% of create, change, approve, post and export actions appear in the audit trail, and 0 customer names, phones or addresses are stored in it.

## Assumptions

- Payroll and HR are out of scope (hooks only). Fixed assets come later (005).
- The implementer console and platform admin are desktop only. On a phone they show «افتحها من الكمبيوتر» with a link to copy.
- One sandbox per tenant (data reset on demand). Implementers work in the sandbox only, unless the owner grants production access. That access does not cover settings marked «الأدمن والحساب»: they always go through the sandbox and the owner's approval (FR-033).
- The Gulf launch adds market packs (VAT 15% KSA / 5% UAE, address model). The structure doesn't change.

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Role home (tenant) | Start of the day per role | task cards with counts, alerts, shortcuts, KPI tiles, setup checklist | first day (checklist only), normal, no permission tiles hidden | each card says what happens on click; "إيه المطلوب منك النهارده" headline |
| 2 | Command palette (Ctrl+K / phone search) | Reach anything | grouped results (records, actions, reports, settings), recent, AR/EN | no results ("جرّب «فاتورة» أو «مندوب»"), a «تبان ومقفولة» service (lock + «اطلبها») | example queries under the box |
| 3 | Module catalog (tenant settings) | See and request modules | the services open to the company, plus those set to «تبان ومقفولة»: module cards (what it does, status, dependency) | enabled, disabled, pending request | "بيعمل إيه" + "محتاج إيه قبله" |
| 4 | Company, branches and warehouses | Structure | tree + form, map pin, manager | empty (teach), error (duplicate code) | diagram of company → branch → warehouse |
| 5 | Users and roles | Access | role list, permission matrix (module × action), field rules, record scope, user invite sheet | role in use (can't delete), self-lockout warning, people from outside (implementer, support) with «إنهاء الدخول» (FR-030) | preview "الدور ده هيشوف إيه" |
| 6 | Custom fields | Extend entities | entity picker, field list, field editor (type, rules, help, visibility) | archived field, used field warning | live form preview |
| 7 | Form layout editor | Arrange forms | drag sections and fields, required lock icons | unsaved bar | "اسحب لترتيب الحقول" |
| 8 | Numbering series | Document numbers | pattern builder with tokens, next number preview | series exhausted, gap log | example "INV-2026-00042" |
| 9 | Workflow and approval builder | Approval rules | condition builder, steps, approvers, escalation, versions | draft, active, retired version | plain-language summary "أي أمر شراء فوق 50,000 بيروح لمدير المالية" |
| 10 | Approval inbox | Act on requests | list, document preview, approve/reject with reason, delegate | empty ("مفيش حاجة مستنياك"), overdue | each item shows why it needs you |
| 11 | Notification rules | Who gets what | event × channel × recipient grid, template editor AR/EN | channel not connected (link to Integrations) | sample message preview |
| 12 | Audit trail | Who did what | filters (user, module, action, record, date), before → after, export | read-only note | "السجل ده محدش يقدر يعدّله" |
| 13 | Import center | Bring data in | template download, upload, column mapping, dry run, row errors, result | partial errors, success | step indicator 1–5 |
| 14 | Implementer console home | Implementer's tenants | tenant cards with setup %, go-live date, sandbox/production badge | access expired | next recommended step per tenant |
| 15 | Setup wizard | Guided configuration | 10 steps (FR-031), progress, skip/later | saved and resumable | each step: why it matters + default chosen |
| 16 | Industry templates | Start fast | template cards with what's included | applied, conflicts | "هيتضاف إيه" list before applying |
| 17 | Sandbox diff and promote | Move config to production | change list with diff, comment, request approval, owner approval view, result | conflict, failed (rolled back), promoted | colour + icon per change type |
| 18 | Platform admin › Tenants | Manage clients | list (status, modules with module state, wallet balance, implementer, go-live), tenant create wizard, tenant detail tabs | under review, module «موقوف لعدم الرصيد» | status legend |
| 19 | Platform admin › Modules and pricing | Catalog and wallet pricing | modules, dependencies, monthly price per module / per active user per market, bundles, limits, effective dates, simulation «هيأثر على كام شركة» | price change scheduled | dependency graph; «الرسوم بتتخصم من المحفظة يوم 1 في الشهر» |
| 20 | Platform admin › Partners and implementers | Partner network | partner list, people, assigned tenants, access windows, performance | access expiring | — |
| 21 | Platform admin › Operations overview | Vendors, sales, stores and agents across tenants | KPI tiles + table per tenant, drill to tenant (support mode with reason) | no data, support mode banner | definitions of each metric (Principle XV) |
| 22 | Branch switcher + record scope banner | Context clarity | header switcher, "انت شايف فرع المعادي بس" | single branch (hidden) | — |
