# Store Platform Constitution

Multi-tenant e-commerce SaaS (store builder) for Egypt first, then Saudi Arabia and the UAE. Merchants pay a fixed fee per confirmed order from a prepaid wallet. ERP modules are billed monthly from the same wallet on the same platform invoice. No separate subscription, no card on file.

## Core Principles

### I. Pay Only for Confirmed Orders (NON-NEGOTIABLE)

- The platform charges a fixed **order fee** ("رسوم الطلب") per order, picked from a cart-value tier table. The table is fully configurable by the platform admin per market, currency and channel: any number of tiers, any boundaries, any amounts, with effective dates. The default example is: under 500 = 5, 500 to 2,000 = 15, over 2,000 = 30 (EGP). Every number in specs and designs is an example of the tier system, never a fixed rule (founder, 2026-12-21). The same applies to product quantity-break prices (e.g. 1–5 pieces, 6–15 pieces …).
- The tier is computed on **products after discount, excluding shipping**. Every screen that shows a tier MUST show its base ("الشريحة محسوبة على 749 ج.م").
- The fee is charged **once per order**, at exactly one moment: the shopper confirms on WhatsApp, the merchant reveals a no-reply order, a card payment succeeds, the merchant confirms the order by hand in a company where the customer's phone is visible (Principle III), or the shopper turns an unpaid card order into cash on delivery, in a company where the admin set this to count as confirmation.
- The fee is kept on returned, refused and reveal-then-cancel orders. It is refunded only through an admin adjustment (for example a duplicate message). Cancelling before confirmation is free.
- **Charge moments by channel:**
  - **Storefront:** the moments above.
  - **Manual orders** (entered by the merchant or staff): the **same storefront tier table** by default, charged **at creation**. The platform admin may set another table. A storefront order cancelled before confirmation and re-entered (manually or in any channel) with the same phone hash within 7 days is auto-flagged to the merchant and the admin.
  - **Sales agent, B2B portal, marketplace import:** their own fee schedule and charge moment, configured by the platform admin per market and currency with effective dates (008 FR-040). Amounts are placeholders until the founder sets them.
  - **Any order of any channel that is sent for WhatsApp confirmation** uses the storefront moments.
- The fee base rule (products after discount, excluding shipping) and "never changes after charge" apply to every channel.
- **Channel arbitrage is prevented by rule:** a B2B order needs a registered business customer (tax ID or commercial registry); an optional channel minimum («أقل رسوم للقناة») can be switched on by the platform admin per market, as a percentage of the storefront fee for the same base, in warn or block mode; it is off by default; a marketplace connection may not point at the tenant's own storefront domain; the admin gets a detection report (channel share per store vs peers).
- **Fake orders never cost the merchant extra.** The platform protects itself with automatic limits only: checkout velocity limits per phone hash, IP and device; a per-store budget of unconfirmed WhatsApp messages; and the admin KPI «تكلفة واتساب لكل طلب مؤكد» with an alert per store.

### II. Prepaid Wallet

- Merchants top up through **one gateway (Paymob)**, which carries bank card, mobile wallet and Fawry reference code. Fawry and Vodafone Cash are never separate providers.
- One wallet per company and currency. All the storefronts of a company with the same currency share it. Money never moves between wallets by itself.
- Low-balance alert at 150. Grace limit −50.
- Below −50 the store enters **"التأكيد متوقف"**: orders are still received, but no WhatsApp message is sent and no timer runs until the merchant tops up. After a top-up, the waiting messages go out and the shopper still has to confirm.
- The grace limit is checked when a message is sent. Card-paid orders are charged even while confirmations are paused, so the balance may go below −50.
- **Debt floor** (admin setting per market, default ON) for orders charged without the grace check: warning at −250; at **−500** the floor blocks what the admin chose from: card payment, manual, sales-agent, B2B and marketplace orders (default: all of them). The admin can also turn the floor off, change both amounts, and override it per company with a logged reason. Blocked card payment means the card option is simply not offered at checkout (cash on delivery stays); blocked manual orders means the merchant cannot save a new manual order until a top-up brings the balance above the floor. Orders already paid or saved are never affected.
- **Reveal needs room:** a reveal is allowed only when balance − fee ≥ −50. Otherwise the action shows «اشحن عشان تكشف» with the exact amount needed.
- **Top-up fee:** the Paymob fee is paid by the merchant and shown as a «رسوم الدفع» line with the net amount credited before paying. Minimum top-up 200 ج.م (per market).
- **ERP module billing:** enabled modules and active users are charged monthly from the same wallet and listed on the platform invoice. If the balance cannot cover a module charge (after the grace limit), that module becomes **«موقوف لعدم الرصيد»**: read-only, all data kept and exportable, back to normal on top-up. Store orders and accounting postings already made are never blocked or lost.

### III. Customer Data Visibility Is Set by the Admin

- The platform admin sets, **for each company**, what its team sees before an order is confirmed:
  - **مخفي** (the default for every new company): only products, total, governorate and city.
  - **جزئي**: the fields the admin opens, one by one: name, phone, district, street.
  - **ظاهر**: all customer data from the moment the order arrives.
- Only the platform admin changes the mode. The company sees it read-only. A change needs a reason and an effective date, is written to the audit log, and applies only to orders created after it.
- **Scope:** storefront shoppers and any order awaiting WhatsApp confirmation, whatever its channel. Known parties (B2B customers, sales agents' customers, marketplace orders confirmed at source, manual orders) follow role permissions (002 FR-024).
- **While a field is hidden**, nobody outside the shopper sees it: merchant, staff, platform admin, implementers, support, exports, notifications, shipments, APIs. Not even masked digits. The phone placeholder is "الرقم يظهر بعد التأكيد". The order is not linked to a customer profile and gets no "returning customer" badge while the phone is hidden.
- **While a field is open**, the team's role permissions still decide who sees it, and every view is logged.
- **The fee does not leak:** while the customer's phone is visible, the merchant may confirm an order by hand («أكّد الطلب»). This charges the order fee once. Cancelling and re-entering the same customer is still flagged (Principle I).
- **In every mode:** ad pixels, carriers and outside connectors receive nothing about an unconfirmed order, and no company sees another company's customers.
- **The shopper is told the truth:** the checkout privacy line follows the company's mode.
- **Legal gate:** a lawyer reviews «جزئي» and «ظاهر» for each market (Egypt PDPL, Saudi and UAE law) before the first live company uses them.
- **Blocklist:** a merchant may block a shopper from an order whose phone it can see. Future orders from that phone are matched without showing a hidden digit («طلب من رقم انت حاظره · مش هيتبعتله تأكيد»): no WhatsApp message, no fee. Sharing blocked shoppers across companies stays NEEDS CLARIFICATION.
- Platform admins view customer data only with a logged reason, for one order, for a limited time, and never a field that is still hidden for that company.

### IV. WhatsApp Confirmation From the Platform

- Cash-on-delivery orders are confirmed through ONE shared platform WhatsApp Business number. Every message starts with the store name. The platform keeps a standby number and uses it only when the shared number is stopped, limited or down.
- There is one canonical template set, gender-neutral, in Arabic and English. It is sent in the language the shopper used at checkout.
- The 6-hour no-reply timer starts when the message is **delivered**. Reminder after 2 hours. Auto-cancel after 3 days with no reply and no reveal. A cancelled order can be restored from WhatsApp within 30 minutes.
- After 6 hours without a reply, the merchant may **reveal** the customer's details and pay the fee ("كشف").
- Undeliverable message (number not on WhatsApp): see Clarification C1 in the spec. It MUST NOT leave an order stuck forever.
- An order held for review («محتاج مراجعة») ends by itself, with no fee, when nobody releases or cancels it in the auto-cancel time, counted from the order.

### V. Card Orders

- Card payments go to the merchant's OWN Paymob or Kashier account. The platform never collects shopper money at launch.
- A card-paid order skips WhatsApp confirmation, carries the badge "مدفوع بالكارت" and is charged the fee at payment.
- Installments appear only if the merchant's own gateway offers them.

### VI. Store Status Model

| Status | Set by | Storefront | WhatsApp confirmation | Card orders | Ends when |
|---|---|---|---|---|---|
| لسه بيجهّز | system (onboarding not finished) | hidden | none | none | merchant publishes |
| شغال | system | open | sent | accepted | – |
| في فترة السماح | system (balance 0 to −50) | open | sent | accepted | top-up |
| التأكيد متوقف | system (below −50) | open | NOT sent, orders wait | accepted | top-up |
| المتجر مقفول | ONLY the merchant | closed page | none for new orders. Orders already made go on, with their messages and timers | none for new orders | merchant reopens |
| قيد المراجعة | admin, required reason | open | NOT sent | accepted | admin lifts it |

The platform never closes a store through a status. Leaving the store module out of a contract is a setting (Principle XVI): orders already made are finished first. The debt floor (Principle II) blocks only what the admin chose; it is shown as a banner, not as a store status. A module «موقوف لعدم الرصيد» is a module state, not a store status.

### VII. Arabic-First, Conversion-First Storefront

- Arabic RTL first (Egyptian Arabic for Egypt, neutral Gulf Arabic for Saudi Arabia and the UAE). English LTR for every screen.
- Multi-currency from day one (EGP, SAR, AED).
- ONE smart theme generated from the merchant's brand, adapting to the store category (fashion, electronics, food and beauty, general store). No drag-and-drop builder, no theme marketplace.
- One-step checkout without an account, built for cash-on-delivery ad traffic.
- Each store picks one way of addressing shoppers (neutral, which is the default, feminine or masculine) and uses it across the whole funnel.

### VIII. Accountability for Every Money or Data Action

- Every admin action that affects a merchant opens a confirmation, requires a reason and is written to an immutable audit log. That covers review status, database moves, adjustments, fee changes and customer-data views.
- An adjustment needs an approver different from the requester.
- Merchant staff permissions separate: reveal (it spends wallet money), see customer data, cancel, export, see the wallet, and top up.

### IX. One Source of Truth for Words, Data and Components

- One glossary:
  - "رسوم الطلب" for the fee, "العميل" for the customer.
  - "اشحن المحفظة" (top up) versus "اعمل شحنة" (create a shipment).
  - Formats: "010 1234 5678", "12:24 م", "16 ديسمبر · 11:58 ص".
- One sample dataset across all designs and specs. Totals = products + zone shipping, and fees follow Principle I.
- One component library (design tokens, StatusBadge, ConfirmationTimeline, MaskedCustomer, ConfirmDialog). New screens reuse components; they never fork them.

### X. Honest, Accessible Interfaces

- WCAG 2.2 AA contrast. 44 × 44 px minimum tap targets on phones. No text below 13 px. Body text 16 px.
- Every list, table and page has empty, loading, error and offline states.
- No dark patterns: the shopper always sees the full total, including shipping, before placing an order. The merchant always sees the fee before spending it.
- Legal items stay open until reviewed by a lawyer or accountant: wallet balance refund when a merchant leaves, VAT on fees, merchant identity verification, retention of cancelled-order data.

### XI. Configurable ERP Core (NON-NEGOTIABLE)

- The product is a **multi-tenant, modular ERP**. E-commerce is one module.
- Each tenant (client company) enables only the modules it needs:
  - Store
  - Orders & Confirmation
  - Delivery & Agents
  - Sales & Sales Agents
  - Purchasing & Inventory
  - Accounting
  - Invoicing
  - Reporting
  - Integrations
  - Support & Complaints
- The platform's own books are one tenant running the same modules ("we use what we sell").
- Customers' variations are **configuration, never code**. That covers custom fields, forms and layouts, numbering series, workflows and approval rules, roles and permissions (module, action, field, record scope), document templates, notification rules, tax and charge rules, and report and dashboard definitions.
- Implementers and functional consultants configure tenants in an **Implementer Console**. It provides:
  - a setup wizard;
  - industry templates;
  - a sandbox copy of the tenant;
  - a configuration package that can be exported, imported, diffed and promoted from sandbox to production with an approval;
  - a full change history.
- A configuration change never breaks posted documents. Templates, workflows and rules are versioned, and each document keeps the version it was created with.

### XII. Accounting Integrity (NON-NEGOTIABLE)

- Double-entry for every money event. Debits equal credits on every journal.
- Every business event that moves money or a liability posts its journal automatically through a configurable **posting rule**. Examples: fee charged, wallet top-up, COD collected by an agent, agent hand-over, carrier settlement, refund, adjustment, vendor bill, sales invoice, payment.
- No manual re-keying of operational events into accounting.
- Posted entries are immutable. Corrections are **reversals plus new entries**, never edits or deletes.
- Fiscal years and periods: a closed period rejects postings. Re-opening needs a permission and a reason, and is audited.
- Multi-currency: every entry stores the transaction currency, the rate and the base currency. Revaluation is run, not typed.
- A **tax engine** computes taxes and charges from rules (Principle XII + feature 006). Amounts on documents are never hand-typed.
- The trial balance always balances. The sub-ledgers (AR, AP, wallet, agent custody, carrier receivable) reconcile to their control accounts, with zero difference as a release gate.

### XIII. Self-Explanatory UX (NON-NEGOTIABLE)

- **Navigation is organised by task, not by table.** Labels are verbs or outcomes ("استلم فلوس من مندوب"), not database names.
- **Every screen answers three questions in its header area:** what is this, what can I do here, and what is the next step (primary action + one-line help).
- **Global search / command palette** (Ctrl+K and a search button on phones) reaches any record, report, setting or action by name, in Arabic or English.
- **Progressive disclosure:** the defaults cover 80% of tenants, and advanced options live behind "إعدادات متقدمة".
- **Frequent actions take at most 2 clicks or taps from the role's home.** Each role (owner, accountant, warehouse, dispatcher, delivery agent, sales agent, implementer, platform admin) has its own home with its tasks and alerts.
- **Guidance:**
  - a guided setup checklist for each module;
  - inline help ("?") with examples;
  - empty states that teach the first action;
  - validation that says how to fix the problem;
  - an undo where possible, and a confirmation where it isn't.
- **One pattern for each job:** one list pattern (filters, saved views, bulk actions, export), one form pattern, one document pattern (header, lines, totals, status, timeline, attachments) and one approval pattern, all across every module.
- Every screen is checked with a non-technical user before it is frozen. A first-time user completes the module's top task without help.

### XIV. Integration-First

- Every external system connects through the **Integrations Hub**: a catalog of connectors with credentials, environment (sandbox/live), field mapping, health, logs, retry queue and rate limits.
- Public APIs are versioned (`/v1`, `/v2`) and tenant-scoped. Every business event is published as a webhook with signed payloads and retries.
- Adding a connector or changing a mapping is configuration (Principle XI), and is tested with a "test call" before going live.

### XV. Data & Reporting

- **Every entity is reportable** through governed data sources (sales, orders, fees, wallet, delivery, agents, inventory, purchasing, accounting).
- **Metrics have one definition each** ("confirmed order", "net sales", "COD outstanding") and are reused by every report, dashboard and API.
- **Row-level security:** a user sees only their tenant, and within it only the branches, warehouses, agents and records their role scope allows. Customer data follows the company's mode in Principle III.
- Reports and dashboards are configuration (Principle XI) and can be saved, shared, scheduled and exported. Heavy queries run on a reporting replica or snapshot, never blocking operations.

### XVI. Everything Is Configured (NON-NEGOTIABLE)

The product grows from a store builder into an ERP that fits any contract and any business. So nothing that a client could want differently is written in code.

- **Every feature, screen, step, field, rule, limit, method, reason, channel, message, list and number is a setting.** It can be turned on, turned off, added, edited, reordered or archived without code. A limit can also be removed completely.
- **Every number, list, provider and option in this constitution, the specs and the designs is a default value**, never a fixed rule. If another principle reads as fixed, this principle and the four fixed rules below decide.
- **Levels:** platform → market → business type → contract → company → branch. The most specific value wins. A higher level can lock a value so lower levels only read it. «Company» here is the client company (tenant); tax, invoice and numbering settings may also be set per legal entity.
- **Contract profile** («ملف التعاقد»): a named set of settings for one deal: modules, features, limits, fees, data visibility, dates. Putting a company on a profile sets everything at once, and one company can still have its own values.
- **Who may change it:** each setting says «الأدمن بس» (the default for anything new), «الأدمن والمنفّذ» or «الأدمن والحساب». A read-only setting shows «بيتحكم فيها مدير المنصة».
- **Turning something off is clean:** it disappears from menus, search, forms, reports and the API; its data is kept read-only; anything that depends on it is listed before saving.
- **Every change** shows its effect first, needs a reason, has an effective date, can be undone by restoring the earlier version, and is written to the audit log. Orders and documents already made keep the settings they were made with.
- A used option is archived, never deleted. A list that a flow needs always keeps at least one active option.
- **Definition of done:** a feature is not finished until its settings exist with a default, on/off, levels, who may change them, the effect text, and a test with the feature on and off. A number, list or rule fixed in code fails review.

**What is fixed** (the admin sets the values inside them, never the rule):

1. One order fee per confirmed order. Tiers, amounts and dates are editable.
2. Accounting entries are balanced and never deleted. Accounts and posting rules are editable.
3. The audit log records every change and cannot be turned off.
4. A client is customised by settings, never by client-specific code.

Company data isolation and sign-in security are how the platform is built, not options.

## Platform Constraints

- **Architecture:** .NET 10 modular monolith. Angular for the dashboards; Angular SSR for storefronts.
- **Data:** SQL Server with ONE shared database (TenantId on every row) plus dedicated databases for the largest stores, chosen through a per-tenant connection resolver.
- **Database limits at launch:** SQL Server Express, 10 GB per database (shared or dedicated), alert at 7 GB.
- **Hosting:** a VPS. Free subdomain plus custom domain with automatic SSL (on-demand TLS).
- **Shipping:** several carriers from day one behind one adapter layer.
- **Launch order:** Egypt first. The Gulf follows on the same codebase (market packs: currency, phone format, address model, voice).
- **Tenant model:** Platform → Tenant (client company) → Companies (legal entities) → Branches → Warehouses / sales points. Every record carries TenantId plus its company and branch scope.
- **Configuration storage:** metadata (custom fields, forms, workflows, rules, templates, report definitions) is stored as versioned configuration per tenant. Schema changes for one customer are never allowed.
- **Delivery:** the tenant's own delivery agents (Android courier app) plus external carriers. COD collection, agent custody and settlement are recorded in the system and posted to accounting.

## Design & Review Workflow

- Designs are produced in Claude Duet and reviewed against this constitution before any BRD or `/speckit-specify` run.
- A design round passes only when it has:
  - zero CRITICAL findings;
  - zero contradictions between files;
  - one sample dataset;
  - a spec that describes only what is drawn.
- Each module (storefront, orders and confirmation, wallet and fees, shipping, catalog, settings and team, platform admin) then gets its own Spec Kit feature: specify → clarify → plan → tasks → analyze → implement.
- ERP features:
  - 002 ERP foundation
  - 003 integrations hub
  - 004 reporting & analytics
  - 005 accounting
  - 006 invoicing, tax & charges
  - 007 purchasing, inventory & vendors
  - 008 sales channels & sales agents
  - 009 delivery agents & branches (from the Accurate research)
  - 010 configuration and feature control (Principle XVI; every other module registers its settings here)
- E-commerce features, built from 001:
  - 013 first slice (product → order → WhatsApp confirmation → fee)
  - 014 store launch, in three releases (A before the first real merchant, B a complete store, C more sales)

  Build order: 002 with 010 → 013 → release A of 014 → 005 → 006 → 003 → 004 → 007 → 008 → 009. Releases B and C of 014 run beside the ERP features. Real card payment waits for the gateway connection of 003.

## Governance

This constitution overrides designs, specs and plans. A conflict with a MUST is CRITICAL and is resolved by changing the artifact, not the principle. Changing a principle requires an explicit amendment: a version bump (MAJOR for removing or redefining a principle, MINOR for a new one, PATCH for wording), a sync-impact note, and an update of every dependent artifact.

Implementer rule: a tenant requirement is met by configuration first. If configuration cannot meet it, the product team decides whether it becomes a generic, configurable product feature for all tenants. It never becomes a one-off code branch.

**Compliance review:** every spec, plan, design round and code review checks Principle XVI first: is anything new written as fixed? If yes, it goes back.

### Amendment history

| Version | Date | What changed |
|---|---|---|
| 1.0.0 | 2026-12-17 | First version |
| 1.1.0 | 2026-12-21 | Principles XI–XV: configurable ERP core, accounting, UX, integrations, reporting |
| 1.1.1 | 2026-12-21 | Fee schedule per channel |
| 1.2.0 | 2026-12-21 | ERP modules billed from the wallet; manual-order fee; automatic limits on fake orders; top-up fee paid by the merchant |
| 1.2.1 | 2026-12-21 | All fee and quantity numbers are examples of a configurable tier system |
| 1.2.2 | 2026-12-21 | Debt floor became an admin setting |
| 1.3.0 | 2026-12-22 | Principle XVI: the admin controls the options; delivery-code channels and offline check; payment methods at the door |
| 2.0.0 | 2026-12-22 | Principle III redefined: hiding customer data is an admin setting per company. Principle XVI widened to «Everything Is Configured», with contract profiles, levels and four fixed rules |
| 2.1.0 | 2026-12-28 | One wallet per company and currency (II). A fifth fee moment, only where the admin turns it on (I). A standby WhatsApp number (IV). The debt floor can cover every channel, and does by default (II). The admin may give manual orders their own fee table (I). Wording: «the moments above» (I), and Support & Complaints in the module list (XI). Synced: 001 FR-012, FR-080, FR-060, FR-063, FR-069, FR-083 and A2, 008 FR-040, FR-042 and US6, 009 FR-067, ST-034, ST-044, ST-180, ST-181 |
| 2.2.0 | 2026-12-28 | A store closed by its merchant takes no new orders, and the orders already made keep their messages and timers (VI, F-27). An order held for review ends by itself (IV, F-26). The build order starts with 013 and release A of 014, before 005 (F-28). Synced: 001 FR-042, FR-066 and First build slice, 013 US3, FR-018 and its data model, 014 FR-055, plan and tasks |

**Version**: 2.2.0 | **Ratified**: 2026-12-17 | **Last Amended**: 2026-12-28
