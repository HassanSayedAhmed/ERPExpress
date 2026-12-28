# Feature Specification: Invoicing, Tax & Service Charges

**Feature Branch**: `006-invoicing-tax-charges`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "A payment invoice with a customized logo, and a tax and service fee that can vary or not exist, set by the admin."
**Decision (2026-12-21)**: Both invoice families: (A) store → its customer, with the store's logo; (B) platform → merchant, with the platform's logo.
**Constitution**: v2.1.0, Principles XII, XI, VIII, XIII, XVI

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Admin configures tax and service charges as rules (Priority: P1)

The tax and charges screen is used at two levels:
- The **platform admin** sets the rules for platform → merchant invoices (fees, reveal fee) and the default rules offered to tenants per country.
- The **tenant admin** sets the rules for their own invoices to customers.

**Why this priority**: Every invoice total depends on it, and it must be right before the first invoice.

**Independent Test**: Create the service charge «خدمة 12%, exclusive, optional, branch Maadi only, from 2027-01-01». An invoice dated 2026-12-31 has no charge. An invoice dated 2027-01-02 at Maadi has 12% added and can be removed by the cashier. A Zamalek invoice has none.

**Acceptance Scenarios**:
1. **Given** the charge editor, **When** the admin creates a rule, **Then** they choose:
   - **Type**: tax (VAT, table tax, other) / service charge / fee / discount-like charge.
   - **Calculation**: percentage or fixed amount (per document or per line or per unit).
   - **Inclusion**: inclusive (the price includes it) or exclusive (added on top).
   - **Applicability**: mandatory / optional (the cashier or customer can remove it) / none.
   - **Scope**: country → branch → product category → channel (online, POS, sales agent) → customer type (B2C/B2B, exempt).
   - **Base**: the lines it applies to (products, shipping, other charges) and whether it is compounded on other charges.
   - **Effective dates**: from/to.
   - **Rounding**: per line or per document; to 0.01, 0.05, 0.25 or 1.
   - **Accounts**: which accounts it posts to (005).
   - **Wording**: the label on invoices, AR/EN ("ضريبة القيمة المضافة 14%", "خدمة 12%").
2. **Given** the rule "VAT 14% inclusive" for Egypt, **When** a product priced 114 ج.م is sold, **Then** the invoice shows net 100, VAT 14, total 114.
3. **Given** "no tax" is chosen for a tenant (not registered), **When** invoices are issued, **Then** no tax line appears, and the invoice title is «إيصال» rather than «فاتورة ضريبية» (configurable).
4. **Given** a rule edit that changes the rate from 12% to 10% from next month, **When** saved, **Then** it becomes a new version with a new effective date. Past invoices keep 12%.
5. **Given** two rules would apply to the same line, **When** a conflict exists, **Then** the editor warns before saving and shows the evaluation order (most specific scope wins; ties are resolved by priority).

### User Story 2 - Store invoice to its customer with the store's brand (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a confirmed and delivered order (or a POS sale / a sales-agent order), **When** the invoice is issued (automatically at a configured event: on confirmation, on delivery or manually), **Then** it uses the tenant's selected template (logo, colors, fields, AR/EN), its numbering series, and the computed taxes and charges.
2. **Given** the customer asks on WhatsApp, **When** the merchant clicks «ابعت الفاتورة», **Then** a PDF link is sent from the platform number (Principle IV) with the store's name and the store's voice.
3. **Given** a thermal printer at the branch, **When** «اطبع» is chosen, **Then** an 80 mm receipt layout prints with the logo (monochrome), the QR, totals and the return policy text.

### User Story 3 - Platform invoice to the merchant (Priority: P1)

**Acceptance Scenarios**:
1. **Given** the merchant's wallet fees for a period, **When** the platform's billing cycle runs (monthly by default, or per top-up, as the admin configures, ST-162), **Then** a platform invoice is issued with the platform's logo. It lists the charged orders grouped by channel and fee schedule (storefront tiers 5/15/30, and the sales-agent, B2B, marketplace and manual schedules per 008 FR-040), the reveal fees and the taxes per the platform's rules, and links to the wallet statement.
2. **Given** a fee reversed by an admin decision, **When** the invoice for the period exists, **Then** a credit note is issued, never an edited invoice.
3. **Given** a top-up receipt, **When** Paymob confirms, **Then** a receipt («إيصال شحن رصيد») is issued with the platform's branding.

### User Story 4 - Template designer (Priority: P2)

**Acceptance Scenarios**:
1. **Given** the designer, **When** the tenant uploads a logo and picks colors and fonts (brand fonts from the design system), **Then** a live preview shows A4 and 80 mm side by side, in AR and EN.
2. **Given** the field list, **When** the tenant toggles fields, **Then** the changes appear in the preview. Fields include tax number, commercial registry, branch address, customer address (follows the company's data mode before confirmation), payment method, agent name, QR, notes, terms, signature and stamp.
3. **Given** e-invoice (ETA) is enabled, **When** a document is submitted, **Then** the template shows the authority's QR and UUID automatically. Required fields cannot be hidden.

### User Story 5 - Credit notes, debit notes and corrections (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a return of 1 of 3 items, **When** a credit note is created from the invoice, **Then** quantities default to the returnable amounts, taxes and charges are reversed proportionally, numbering follows the credit-note series, and accounting reverses (005).
2. **Given** an invoice issued with a wrong customer name, **When** the user tries to edit it, **Then** the system offers «إلغاء بإشعار دائن وإصدار فاتورة جديدة» (when e-invoicing is enabled) or a correction allowed only for non-financial fields (tenant setting, off by default, ST-163), audited.

### Edge Cases

- Shipping taxable or not → this is decided by the rule's base selection, per country.
- A mixed basket (exempt + taxable lines) → per-line tax codes, and the summary groups by rate.
- A discount before tax vs after → the order of operations is configured per tenant. Default: discount → service charge → tax.
- Inclusive tax with a fixed service charge → the service charge is added on top. Tax on the service charge only if the rule's base includes charges.
- Currency of the invoice ≠ base currency → amounts are shown in the invoice currency, with the rate printed when required.
- Rounding residue → it goes to the rounding line ("فرق تقريب"), never hidden in a line amount.
- Quantity-tier pricing (008 US7) → the line unit price is the tier price, with a small tier label ("جملة · 50–199"). Taxes and charges are computed on it. A partial return credits at the invoiced unit price. If the tenant enables «استرجع فرق شريحة الكمية», the repricing of the kept quantity is a separate, labelled credit-note line, never a change to the original line.
- A template change after issue → issued invoices keep the template version used. Re-printing reproduces the original.
- An invoice requested before confirmation → it is not allowed in any data mode, because the order is not final (010 FR-074).
- Gulf launch → VAT 15% KSA / 5% UAE, plus the KSA e-invoice (ZATCA) as a future connector.

## Requirements *(mandatory)*

### Functional Requirements

**Tax and charge engine**
- **FR-001**: The system MUST store tax and charge rules with the attributes from US1 Scenario 1: type, calculation, inclusion, applicability, scope, base, compounding, effective dates, rounding, accounts, labels and priority.
- **FR-002**: Rules MUST exist at two levels: platform (for platform → merchant documents and country defaults) and tenant (for its documents). Only users with the permission «إعداد الضرائب والرسوم» can edit them, and every change is audited.
- **FR-003**: The engine MUST compute per line and per document, return a calculation breakdown shown on demand ("إزاي اتحسبت"), and be the only source of tax and charge amounts. Typed tax amounts are not allowed.
- **FR-004**: Rule changes MUST be versioned with effective dates. Documents keep the rule version used.
- **FR-005**: Optional charges MUST be removable per document by permitted roles, with the removal recorded.
- **FR-006**: Exemptions MUST be supported per customer (with certificate attachment and expiry) and per product category.
- **FR-007**: Discount/charge/tax order of operations and rounding mode MUST be configurable per tenant (ST-112; default order: discount → service charge → tax), with a live example in the settings.

**Documents**
- **FR-010**: Document types:
  - tax invoice
  - simplified invoice/receipt
  - credit note
  - debit note
  - pro-forma
  - payment receipt
  - wallet top-up receipt (platform)
  - platform fee invoice (platform)
- **FR-011**: Issue triggers MUST be configurable per channel: on confirmation, on delivery, on payment, or manual (ST-109). Defaults, as drawn in IV-03:
  - storefront, cash on delivery: when the shipment is delivered, so a refusal at the door needs no credit note;
  - storefront, card: at payment;
  - B2B portal and sales agents: when the order is confirmed;
  - manual orders: the same as the storefront, by payment method;
  - marketplace import: on delivery, unless the source platform already issued the invoice;
  - POS: at payment.

  Before that moment only «ملخص الطلب» is available, and it is not a tax document. An accountant reviews these defaults for each market before launch. *Resolves X-10.*
- **FR-012**: Numbering MUST use the series from 002 per document type, company and branch, with no reuse and gaps logged.
- **FR-013**: Issued documents MUST be immutable. Corrections MUST be made through credit/debit notes, and every document posts to accounting (005).
- **FR-014**: Customer data on documents MUST respect Principle III. No invoice with customer details exists before confirmation.

**Templates and delivery**
- **FR-020**: The template designer MUST support:
  - logo, colors, font from the brand set
  - field toggles and order
  - header/footer text AR/EN
  - terms
  - the total in words, in Arabic and English (X-25)
  - QR (store link or authority QR)
  - signature/stamp image
  - paper sizes A4, A5 and thermal 80 mm (58 mm optional)
  - versions
- **FR-021**: Each tenant MAY have multiple templates (per branch/channel/document type), one marked default per scope.
- **FR-022**: Delivery MUST support print, PDF download, WhatsApp link (from the platform number, using the store's voice), email (from the tenant's sender if connected) and the customer's order page (storefront).
- **FR-023**: Bilingual documents MUST render correctly in RTL and LTR, with Western numerals and tabular figures, and amounts aligned.

**E-invoicing**
- **FR-030**: When enabled, documents MUST be submitted through 003 to the authority (Egypt ETA; future: KSA ZATCA). The submission status, UUID, QR, errors and resubmission are tracked. Required fields are locked in templates.

### Key Entities

- **Tax/charge rule**: code, type, calculation, rate/amount, inclusion, applicability, scope (country, branch, category, channel, customer type), base, compounding, effective from/to, rounding, accounts, labels AR/EN, priority, version, level (platform/tenant).
- **Exemption**: party or category, certificate, validity.
- **Document**: type, series number, date, issuer (platform or tenant company/branch), recipient, lines, tax/charge breakdown, totals, currency, rate, template version, status, delivery log, e-invoice status.
- **Template**: name, scope, paper size, layout settings, fields, assets, version.

## Success Criteria *(mandatory)*

- **SC-001**: A tenant admin configures VAT + an optional service charge and issues a correct invoice in ≤ 10 minutes, without help.
- **SC-002**: 100% of invoice totals match the engine recomputation in tests (0 rounding mismatches beyond the configured rounding line).
- **SC-003**: The platform → merchant fee invoice reconciles to the wallet fees for the period with zero difference.
- **SC-004**: The 80 mm receipt and A4 invoice print legibly in AR and EN (text ≥ 13 px equivalent on A4; thermal minimum font per printer spec).

## Assumptions

- VAT on platform fees and the platform's tax registration remain a legal item (from 001). The engine supports either answer as configuration.
- Thermal printing uses the browser/OS print path or a supported print bridge. The device list is decided in the plan.

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Taxes & charges (tenant + platform variants) | Rules list | rules grouped by type, status (active/scheduled/expired), scope chips, effective dates, add rule | none ("مفيش ضرايب · الفواتير هتطلع إيصالات") | example calculation on each row |
| 2 | Rule editor | Create/edit rule | step form: type → calculation → inclusive/exclusive → mandatory/optional/none → scope → base → dates → rounding → accounts → labels; live example invoice | conflict warning, scheduled version | plain-language summary "هتتضاف 12% خدمة على فواتير فرع المعادي من 1 يناير، والكاشير يقدر يشيلها" |
| 3 | Calculation settings | Order and rounding | discount/charge/tax order, rounding mode, live example | — | — |
| 4 | Exemptions | Exempt customers and categories | list, certificate upload, expiry alerts | expired certificate | — |
| 5 | Template designer | Brand documents | logo, colors, fonts, field toggles, A4/80 mm/AR/EN preview side by side, versions | locked e-invoice fields | "غيّر هنا وشوف النتيجة على اليمين" |
| 6 | Templates list | Manage per scope | default per branch/channel/type | — | — |
| 7 | Invoice (document) | View/issue | header, lines, tax/charge breakdown (with "إزاي اتحسبت"), totals, status, e-invoice badge, timeline, actions (print, PDF, WhatsApp, email, credit note) | draft, issued, partially credited, credited, e-invoice rejected | — |
| 8 | Credit note | Reverse | lines from invoice with returnable quantities, reason | — | — |
| 9 | Invoices list | Find documents | filters (type, status, branch, channel, e-invoice status), bulk send/print | empty (teach issue trigger setting) | — |
| 10 | Platform billing (admin) | Platform → merchant invoices | billing cycle settings, run preview, issued invoices, credit notes, per-merchant statement | — | — |
| 11 | Merchant › My platform invoices | Merchant view | invoices and top-up receipts with download | — | — |
| 12 | 80 mm receipt preview | Thermal layout | logo mono, items, totals, QR, policy | — | — |
