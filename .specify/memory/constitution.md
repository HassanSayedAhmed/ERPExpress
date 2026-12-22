<!--
Sync Impact Report
- Version change: 1.2.2 → 1.3.0 (MINOR: new Principle XVI, no principle removed)
- 1.3.0 founder decisions (2026-12-22):
  1. New Principle XVI «الأدمن يتحكم»: the platform admin can add, edit, turn on or turn off any option, limit or method, per market, without code.
  2. The delivery code is sent by WhatsApp, SMS or email; the admin picks the channels and their order. The data that checks the code downloads with the run sheet, so the courier can check it with no network.
  3. Payment at the door is a list the admin configures (cash, card on the machine, Fawry, mobile wallet, InstaPay, or any method added later). Non-cash methods are matched to the bank.
  4. The delivery-code limit is set by the platform admin only: every order, from an amount, or off. Accounts no longer change it. This replaces the account part of 1.2.2.
- 1.3.0 dependent artifacts: specs/001 ✅ (D21), specs/002 ✅ (FR-062…FR-065), specs/003 ✅ (FR-016), specs/005 ✅ (FR-013, FR-032), specs/009 ✅ (FR-055, FR-057, FR-065, FR-065a, FR-070), specs/analysis-cross-feature.md ✅, specs/ux-information-architecture.md ✅, specs/duet/11-admin-options.md ✅. Designs (Claude Duet) ⚠ pending: message 11.
- Previous change: 1.2.1 → 1.2.2 (PATCH: clarification in Principle II, no principle added, removed or redefined)
- 1.2.2 (2026-12-21): founder answer: the debt floor is an admin setting per market (platform admin), default ON: warning at −250, block at −500, applied to «الكارت والطلبات اليدوية» (default), «الكارت بس», «الطلبات اليدوية بس», or turned off; the amounts are editable, and the admin can override it per company with a logged reason. The COD delivery-code threshold (2,000 ج.م) is a platform default per market that the admin can change or turn off, and each account can change it in its delivery settings. Dependent: specs/001 FR-069 ✅, specs/008 ✅, specs/009 FR-065 ✅, specs/analysis-cross-feature.md ✅, specs/duet/08-retest-fixes.md ✅.
- Previous change: 1.2.0 → 1.2.1 (PATCH: clarification in Principle I, no principle added, removed or redefined)
- 1.2.1 (2026-12-21): the founder clarified that all fee and quantity numbers are examples of a configurable tier system. Principle I now states that tier tables (count, boundaries, amounts) are admin-configured per market, currency and channel; the 50% channel minimum became an optional admin setting (off by default, warn or block). Dependent: specs/008 FR-047 ✅, specs/duet/00-README.md ✅, specs/duet/06 SL-16 ✅.
- Previous change: 1.1.1 → 1.2.0 (MINOR: Principles I, II, III and the preamble materially expanded; no principle removed)
- 1.2.0 founder decisions (2026-12-21):
  1. ERP modules are billed FROM THE SAME WALLET (monthly, per active user and/or per module), on the one platform invoice. No separate subscription. When the balance cannot cover a module charge the module becomes read-only («موقوف لعدم الرصيد»); data is never deleted. «منتهي الاشتراك» is retired everywhere.
  2. Manual orders use the storefront tier table (5/15/30) and are charged at creation (resolves 001 C3, analysis B-12). A storefront order cancelled before confirmation and re-entered with the same phone hash within 7 days is auto-flagged.
  3. Fake-order protection is automatic limits only (velocity limits per phone hash / IP / device, per-store budget of unconfirmed messages, admin KPI «تكلفة واتساب لكل طلب مؤكد» with alerts). No extra fee is ever charged to the merchant for unconfirmed orders.
  4. The Paymob top-up fee is paid by the merchant and shown as «رسوم الدفع» before paying. Minimum top-up 200 ج.م. Card-only debt floor: warning at −250, new card orders blocked at −500 until top-up (system rule, per market).
- 1.2.0 adopted analysis recommendations: X-01 (Principle I charge moments per channel), X-03 (Principle III scope), B-06 (reveal needs balance − fee ≥ −50), B-13 (channel arbitrage rules), B-14 (blocklist by phone hash from confirmed/revealed orders only).
- 1.2.0 dependent artifacts: specs/001 ✅ (C3 resolved, FR-063…FR-075), specs/002 ✅ (wallet billing of modules, status rename), specs/008 ✅ (manual orders, B2B/channel rules), specs/009 ✅ (defaults marked decided-configurable), specs/analysis-cross-feature.md ✅, specs/001-design-baseline/analysis.md ✅. Designs (Claude Duet) ⚠ pending: top-up fee line, card-floor banner, reveal-blocked state, blocklist action, module read-only state.
- Still open: cross-store sharing of blocked shoppers (PDPL), wallet refund on exit, VAT on fees, KYC, data-retention periods (lawyer).
- Previous change: 1.1.0 → 1.1.1 (PATCH: clarification in Principle I, no principle added, removed or redefined)
- 1.1.1 change (2026-12-21): Principle I now states that non-storefront channels (manual, sales agent, B2B portal, marketplace import) use their own configurable fee schedule (founder answer 2026-12-21; see 008 US6, FR-040…FR-045). Storefront tiers unchanged.
- 1.1.1 dependent artifacts: specs/008 ✅ (already written to this rule), specs/002 ✅ (admin nav lists fee schedules per channel), specs/006 ✅ (platform invoice groups fees by channel), specs/009-delivery-agents-branches ✅ created against v1.1.1
- Previous change: 1.0.0 → 1.1.0 (MINOR: new principles, no principle removed or redefined)
- Principles added: XI Configurable ERP Core, XII Accounting Integrity, XIII Self-Explanatory UX, XIV Integration-First, XV Data & Reporting
- Sections changed: Platform Constraints (multi-tenant ERP scope, tenant model), Design & Review Workflow (module features 002–009), Governance (implementer configuration rule)
- Founder decisions recorded (2026-12-21):
  - ERP modules are per tenant, and the platform's own books are one tenant.
  - "Agents" means delivery agents AND sales agents.
  - Delivery is done by the tenant's own agents on our app plus external carriers.
  - Two invoice families (store → customer, platform → merchant), with tax and service charges set by the admin.
- Dependent artifacts:
  - specs/001-design-baseline ✅ (still valid; e-commerce is one module)
  - specs/002–008 created against v1.1.0
  - delivery-agents/branches module (009) written 2026-12-21 from the Accurate research
- Templates checked: spec-template.md ✅, plan-template.md ✅ (Constitution Check must now include XI–XV), tasks-template.md ✅
- Deferred TODOs:
  - legal items (wallet refund on exit, VAT on fees, merchant KYC, data retention)
  - Egypt ETA e-invoice/e-receipt onboarding
  - payroll (hooks only)
-->

# Store Platform Constitution

Multi-tenant e-commerce SaaS (store builder) for Egypt first, then Saudi Arabia and the UAE. Merchants pay a fixed fee per confirmed order from a prepaid wallet. ERP modules are billed monthly from the same wallet on the same platform invoice. No separate subscription, no card on file.

## Core Principles

### I. Pay Only for Confirmed Orders (NON-NEGOTIABLE)

- The platform charges a fixed **order fee** ("رسوم الطلب") per order, picked from a cart-value tier table. The table is fully configurable by the platform admin per market, currency and channel: any number of tiers, any boundaries, any amounts, with effective dates. The default example is: under 500 = 5, 500 to 2,000 = 15, over 2,000 = 30 (EGP). Every number in specs and designs is an example of the tier system, never a fixed rule (founder, 2026-12-21). The same applies to product quantity-break prices (e.g. 1–5 pieces, 6–15 pieces …).
- The tier is computed on **products after discount, excluding shipping**. Every screen that shows a tier MUST show its base ("الشريحة محسوبة على 749 ج.م").
- The fee is charged at exactly one of three moments: the shopper confirms on WhatsApp, the merchant reveals a no-reply order, or a card payment succeeds.
- The fee is kept on returned, refused and reveal-then-cancel orders. It is refunded only through an admin adjustment (for example a duplicate message). Cancelling before confirmation is free.
- **Charge moments by channel:**
  - **Storefront:** the three moments above.
  - **Manual orders** (entered by the merchant or staff): the **same storefront tier table**, charged **at creation** (founder decision 2026-12-21). A storefront order cancelled before confirmation and re-entered (manually or in any channel) with the same phone hash within 7 days is auto-flagged to the merchant and the admin.
  - **Sales agent, B2B portal, marketplace import:** their own fee schedule and charge moment, configured by the platform admin per market and currency with effective dates (008 FR-040). Amounts are placeholders until the founder sets them.
  - **Any order of any channel that is sent for WhatsApp confirmation** uses the storefront moments.
- The fee base rule (products after discount, excluding shipping) and "never changes after charge" apply to every channel.
- **Channel arbitrage is prevented by rule:** a B2B order needs a registered business customer (tax ID or commercial registry); an optional channel minimum («أقل رسوم للقناة») can be switched on by the platform admin per market, as a percentage of the storefront fee for the same base, in warn or block mode; it is off by default; a marketplace connection may not point at the tenant's own storefront domain; the admin gets a detection report (channel share per store vs peers).
- **Fake orders never cost the merchant extra.** The platform protects itself with automatic limits only: checkout velocity limits per phone hash, IP and device; a per-store budget of unconfirmed WhatsApp messages; and the admin KPI «تكلفة واتساب لكل طلب مؤكد» with an alert per store.

### II. Prepaid Wallet

- Merchants top up through **one gateway (Paymob)**, which carries bank card, mobile wallet and Fawry reference code. Fawry and Vodafone Cash are never separate providers.
- Low-balance alert at 150. Grace limit −50.
- Below −50 the store enters **"التأكيد متوقف"**: orders are still received, but no WhatsApp message is sent and no timer runs until the merchant tops up. After a top-up, the waiting messages go out and the shopper still has to confirm.
- The grace limit is checked when a message is sent. Card-paid orders are charged even while confirmations are paused, so the balance may go below −50.
- **Debt floor** (admin setting per market, default ON) for orders charged without the grace check: warning at −250; at **−500** the floor blocks what the admin chose: card payment and manual orders (default), card payment only, or manual orders only. The admin can also turn the floor off, change both amounts, and override it per company with a logged reason. Blocked card payment means the card option is simply not offered at checkout (cash on delivery stays); blocked manual orders means the merchant cannot save a new manual order until a top-up brings the balance above the floor. Orders already paid or saved are never affected.
- **Reveal needs room:** a reveal is allowed only when balance − fee ≥ −50. Otherwise the action shows «اشحن عشان تكشف» with the exact amount needed.
- **Top-up fee:** the Paymob fee is paid by the merchant and shown as a «رسوم الدفع» line with the net amount credited before paying. Minimum top-up 200 ج.م (per market).
- **ERP module billing:** enabled modules and active users are charged monthly from the same wallet and listed on the platform invoice. If the balance cannot cover a module charge (after the grace limit), that module becomes **«موقوف لعدم الرصيد»**: read-only, all data kept and exportable, back to normal on top-up. Store orders and accounting postings already made are never blocked or lost.

### III. Customer Data Hidden Before Confirmation (NON-NEGOTIABLE)

- **Scope:** this principle protects **storefront shoppers and any order awaiting WhatsApp confirmation**, whatever its channel. Known parties (B2B customers, sales agents' customers, marketplace orders confirmed at source, manual orders entered by the merchant) follow role-based visibility (002 FR-024). Implementers and support follow the same rule; sandbox copies mask shopper data.
- Before confirmation or a paid reveal, everyone outside the shopper sees ONLY: products, total, governorate and city. That means merchant, staff, platform admin, exports, notifications, shipments, ad pixels and APIs.
- No name, no phone digits (not even masked digits), no district, no street. The phone placeholder is "الرقم يظهر بعد التأكيد".
- An unconfirmed order is never linked to an existing customer profile, and never gets a "returning customer" badge.
- **Blocklist without exposure:** a merchant may block a shopper only from a confirmed or revealed order. Future orders from that phone hash are matched by the system without showing any digit («طلب من رقم انت حاظره · مش هيتبعتله تأكيد»): no WhatsApp message, no fee. Sharing blocked shoppers across stores stays NEEDS CLARIFICATION (personal data across tenants, PDPL).
- Platform admins may view customer data of a confirmed order only with a logged reason, for one order, for a limited time. Never for an unconfirmed order.

### IV. WhatsApp Confirmation From the Platform

- Cash-on-delivery orders are confirmed through ONE shared platform WhatsApp Business number. Every message starts with the store name.
- There is one canonical template set, gender-neutral, in Arabic and English. It is sent in the language the shopper used at checkout.
- The 6-hour no-reply timer starts when the message is **delivered**. Reminder after 2 hours. Auto-cancel after 3 days with no reply and no reveal. A cancelled order can be restored from WhatsApp within 30 minutes.
- After 6 hours without a reply, the merchant may **reveal** the customer's details and pay the fee ("كشف").
- Undeliverable message (number not on WhatsApp): see Clarification C1 in the spec. It MUST NOT leave an order stuck forever.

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
| المتجر مقفول | ONLY the merchant | closed page | none | none | merchant reopens |
| قيد المراجعة | admin, required reason | open | NOT sent | accepted | admin lifts it |

The platform never closes a store. The card-only debt floor (Principle II) blocks only new card orders; it is shown as a banner, not as a store status. A module «موقوف لعدم الرصيد» is a module state, not a store status.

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
- **Row-level security:** a user sees only their tenant, and within it only the branches, warehouses, agents and records their role scope allows. Customer data is still masked under Principle III.
- Reports and dashboards are configuration (Principle XI) and can be saved, shared, scheduled and exported. Heavy queries run on a reporting replica or snapshot, never blocking operations.

### XVI. The Admin Controls the Options

- Every option, limit, method, reason, channel and list the product offers is **data the platform admin manages**, per market, without code. The admin can add, edit, reorder, turn on, turn off or archive it. Examples: payment methods at the door, delivery-code channels and limit, debt floor, top-up methods and fees, failure reasons, attempt limits, fee tiers.
- A limit can be **removed completely**, not only changed.
- Each option says **who may change it**: «الأدمن بس» (the default for anything new) or «الأدمن والحساب». An account sees an admin-only option as read-only, with «بيتحكم فيها مدير المنصة».
- The admin may override an option for one company, with a required reason.
- Every change shows its effect before saving, needs a reason, has an effective date and is written to the audit log (Principle VIII). Orders and documents already made keep the option they were made with (Principle XI).
- An option that was used is archived, never deleted. A list that a flow needs always keeps at least one active option.
- **What cannot be turned off:** the principles marked NON-NEGOTIABLE (one fee per confirmed order, customer data hidden before confirmation, configuration never code, balanced and immutable books, self-explanatory screens) and the audit log. The admin sets the values inside them, not the rule itself.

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
  
  Build order: 002 → 005 → 006 → 003 → 004 → 007 → 008 → 009. E-commerce (001) runs on top of 002 from the start.

## Governance

This constitution overrides designs, specs and plans. A conflict with a MUST is CRITICAL and is resolved by changing the artifact, not the principle. Changing a principle requires an explicit amendment: a version bump (MAJOR for removing or redefining a principle, MINOR for a new one, PATCH for wording), a sync-impact note, and an update of every dependent artifact.

Implementer rule: a tenant requirement is met by configuration first. If configuration cannot meet it, the product team decides whether it becomes a generic, configurable product feature for all tenants. It never becomes a one-off code branch.

**Version**: 1.3.0 | **Ratified**: 2026-12-17 | **Last Amended**: 2026-12-22
