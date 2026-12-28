# Feature Specification: Sales Channels, Customers & Sales Agents

**Feature Branch**: `008-sales-channels-agents`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "Put vendors, sales, stores and agents in the admin."
**Decision (2026-12-21)**: "Agents" means delivery agents (feature 009) AND sales agents (this feature), who take orders and earn commission.
**Decision (2026-12-21, founder)**: Sales-agent and B2B orders have a different platform price from storefront orders. Some products have quantity price segments. Founder's example: "from 1 to 5 pieces the unit price is X, from 5 to 15 it is Y, and so on". This becomes:
- a platform fee schedule per channel (US6);
- quantity-break pricing per product/variant and per price list (US7).
**Constitution**: v2.1.0, Principles I–III (for the online channel), XI, XII, XIII, XV, XVI

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - One order pipeline for all channels (Priority: P1)

Orders from the online store, manual entry, sales agents and (later) POS all land in one «الطلبات» list with a channel badge, and follow the same fulfilment, invoicing and accounting.

**Why this priority**: The merchant must manage every sale in one place, and reports need one source.

**Independent Test**: Create one order in each channel (online, manual, sales agent). All appear in one list, filterable by channel, and each posts correctly.

**Acceptance Scenarios**:
1. **Given** an online order, **When** it arrives, **Then** it follows the confirmation flow from 001 (hidden data, WhatsApp confirmation, fee on confirmation).
2. **Given** a manual order entered by the merchant (phone or Instagram DM), **When** it is saved, **Then** the fee is taken from the storefront tier table at creation (e.g. products 749 ج.م after discount → 15 ج.م, wallet line «رسوم طلب #10470 · يدوي · 15 ج.م · الشريحة محسوبة على 749 ج.م»), and no WhatsApp message is sent unless the merchant ticked «ابعت تأكيد واتساب», in which case the storefront moments apply instead (001 FR-060, C3 resolved 2026-12-21).
3. **Given** a sales-agent order for a B2B customer, **When** it is submitted, **Then** it uses that customer's price list and credit limit. It needs approval if it is over the credit limit or the discount exceeds the agent's allowance. The platform fee comes from the «مندوب مبيعات» channel's fee schedule, not the storefront tiers (US6; resolved 2026-12-21).
4. **Given** the channel «نقطة بيع» (POS-ready), **When** enabled later, **Then** it uses the same customers, price lists, taxes (006) and stock (007) without a model change.

### User Story 2 - Quotation → order → invoice (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a B2B customer requests prices, **When** a quotation is created with validity of 7 days, **Then** it can be sent as a PDF/WhatsApp link with the store's template (006), and accepted online or by the agent.
2. **Given** an accepted quotation, **When** it is converted, **Then** an order is created with the same lines and prices. Partial deliveries create partial invoices, and the quotation shows «اتحوّل لطلب #…».
3. **Given** an expired quotation, **When** the customer accepts late, **Then** the agent can renew it at current prices with one click.

### User Story 3 - Customers and price lists (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a customer page, **When** it opens, **Then** one page shows:
   - contact (by role, and by the company's data mode for online shoppers before confirmation)
   - type (B2C/B2B)
   - territory
   - assigned sales agent
   - price list
   - credit limit and terms
   - balance and aging (005)
   - orders
   - invoices
   - returns
   - notes
   - visit history
2. **Given** the price lists «جملة» and «قطاعي», **When** a price list has quantity breaks and validity dates, **Then** orders pick the correct price automatically and show "سعر الجملة · كمية 12+". Quantity breaks are detailed in US7.
3. **Given** a customer over the credit limit, **When** an agent places an order, **Then** it is held «مستني موافقة ائتمان» with the overdue amount shown.

### User Story 4 - Sales agents: territories, targets, commissions, collections (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a sales manager, **When** they create agent «محمود» with territory «الجيزة – الهرم وفيصل», customers assigned, a monthly target of 300,000 ج.م and the commission plan «3% على المحصَّل + 1% bonus فوق 100% من التارجت», **Then** the agent sees their customers, target progress and earned commission in the agent app/portal.
2. **Given** the agent visits a customer, **When** they check in (GPS + time) and record the visit outcome (order, collection, no sale + reason), **Then** the manager sees visits on a map and in a list.
3. **Given** the agent collects 15,000 ج.م cash from a customer, **When** they record the collection with a receipt (printed or WhatsApp), **Then** the customer balance decreases, and the amount moves to the agent's custody (005) until it is handed over at the branch.
4. **Given** the month ends, **When** the commission is calculated (on invoiced or collected sales per the plan, minus returns), **Then** it needs the manager's approval and posts a commission accrual (005), with an export for payroll.

### User Story 5 - Stores/branches as sales points (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a branch is marked as a sales point, **When** orders are created there, **Then** they use the branch's warehouse, cash box, numbering series, templates and tax rules (006), and reports group by branch.
2. **Given** the platform admin overview (002 FR-060), **When** it is opened, **Then** stores, branches, sales agents and sales are shown per tenant.

### User Story 6 - Platform fee schedule per channel (Priority: P1)

The platform admin sets a separate fee schedule for each channel: storefront (online store), manual, sales agent, B2B portal and marketplace import. Each schedule is set per market and currency, with effective dates.

The storefront schedule is constitution Principle I: 5 / 15 / 30 EGP on <500 / 500–2,000 / >2,000. The other channels get their own schedules, because B2B baskets are larger and are not confirmed on WhatsApp.

**Why this priority**: Without it, a 20,000 EGP wholesale order would pay the same 30 EGP as a 2,001 EGP storefront order, or pay nothing. The founder decided that these channels are priced differently.

**Independent Test**:
1. Set the B2B schedule.
2. Place one storefront order and one sales-agent order with the same basket value.
3. Each wallet line shows a different fee, with its schedule name and base.

**Acceptance Scenarios** (all amounts are placeholders per market):
1. **Given** the admin opens «الإعدادات › رسوم الطلب حسب القناة», **When** the page loads, **Then** it shows one card per channel with its current schedule and the date it took effect:
   - Storefront: 5 / 15 / 30 on <500 / 500–2,000 / >2,000.
   - Sales agent and B2B portal: 10 / 40 / 75 on <5,000 / 5,000–25,000 / >25,000.
   - Marketplace import: 5 / 15 / 30, same as storefront.
   - Manual: the storefront schedule by default (5 / 15 / 30), charged at creation. The card shows «زي المتجر», and the admin can give it its own schedule (founder decision 2026-12-28).
2. **Given** a sales-agent order of 120 pieces at 165 EGP = 19,800 EGP products after discount, plus 250 EGP shipping, **When** the manager approves it and it becomes «مؤكد», **Then**:
   - the fee is 40 EGP from the «مندوب مبيعات» schedule;
   - it is charged from the merchant's wallet once;
   - the wallet line reads "رسوم طلب #10452 · مندوب مبيعات · 40 ج.م · الشريحة محسوبة على 19,800 ج.م (من غير الشحن)".
3. **Given** a schedule change, **When** the admin creates version 2 (e.g. B2B middle tier 40 → 35) with an effective date of 2027-02-01 and a reason, **Then**:
   - orders confirmed before that date keep 40;
   - orders confirmed from that date pay 35;
   - merchants see a notice 7 days ahead («رسوم الجملة هتبقى 35 من 1 فبراير»);
   - the change is in the audit log (constitution: fee changes need a reason).
4. **Given** a schedule of type «نسبة مع حد أدنى وأقصى» (e.g. 0.25%, min 10, max 100), **When** a 19,800 EGP order is confirmed, **Then** the fee is 49.50 EGP. The base and the rule are shown the same way as tiers.
5. **Given** the merchant's wallet is below the fee, **When** a B2B order is approved, **Then** the same wallet, grace (−50) and alert rules as the storefront apply. Approval is never blocked silently: the approver sees "الرصيد مش كفاية · اشحن أو الطلب هيتأكد في فترة السماح".
6. **Given** a sales agent creates an order, **When** they view the summary in the agent app, **Then** the platform fee is not shown to the agent or the customer. It is shown to the merchant's users who have the «المحفظة» permission, on the order page and the approval screen («رسوم المنصة: 40 ج.م»). The merchant always sees the fee before spending it (constitution: no dark patterns).

### User Story 7 - Quantity-break (segment) pricing (Priority: P1)

A product or variant can have quantity tiers. Example: «تيشيرت قطن أساسي – M»:
- 1–5 pieces = 250 EGP each;
- 6–15 = 225 EGP each;
- 16+ = 200 EGP each.

Tiers can be set:
- on the product itself (the default, also shown on the storefront);
- per price list or customer group (e.g. «جملة»: 1–49 = 180, 50–199 = 165, 200+ = 150).

**Why this priority**: The founder named this explicitly. Wholesale buyers and sales agents price by quantity, and it also raises storefront basket size.

**Independent Test**:
1. Add 3 tiers to one variant.
2. Add 12 to a storefront cart, then 120 through an agent order on the «جملة» list.
3. Each line uses the right tier, and the invoice line shows the tier label.

**Acceptance Scenarios**:
1. **Given** the product editor › «أسعار الكميات», **When** the merchant adds rows 1–5 = 250, 6–15 = 225 and 16+ = 200, **Then** a preview shows "لو اشترى 12: 12 × 225 = 2,700 ج.م · وفّر 300". Saving is blocked on gaps or overlaps ("فيه فجوة بين 5 و 7"). A warning (not a block) shows when a higher tier is not cheaper, or a tier price is below cost (007).
2. **Given** tiers enabled on the storefront for that product, **When** a shopper opens the product page, **Then** a «اشتري أكتر ووفّر» table shows each range, unit price and saving %. The cart line updates live: "سعر الكمية · 6+ · وفّرت 300 ج.م". A nudge shows near the next tier: "زوّد 4 كمان وتوصل لسعر 200".
3. **Given** a B2B customer on the «جملة» list, **When** the agent adds 120 pieces in the agent app or the B2B portal, **Then** the unit price is 165 from the list's own tiers, not the product's default tiers. The line shows "جملة · 50–199". The customer's discount allowance is then checked against 165.
4. **Given** «احسب الكمية على كل المقاسات» (mix and match) is on for the product, **When** the cart has 4 M + 3 L, **Then** the 7 pieces count together, and both lines get the 6–15 price.
5. **Given** a quotation, **When** it is sent, **Then** each line shows the tier used, and optionally the full tier table ("لو زوّدت لـ 200 قطعة السعر 150"). Converting the quotation keeps its prices until its validity ends.
6. **Given** an invoice (006), **When** it is issued, **Then** the line unit price is the tier price, with a small tier label. Taxes and charges are computed on it, and the platform fee base (US6) uses the tiered amounts after discounts.

### Edge Cases

- **Tier change mid-cart**:
  - Storefront: the cart reprices live on every quantity change. If the merchant edits the tiers while an item is in a cart, checkout shows "السعر اتغير من 225 لـ 210" before payment and never charges a different price silently.
  - Quotations: prices are locked until validity ends.
  - Offline agent orders: priced at the cached list. On sync, a difference is flagged «السعر اتغير», and the manager chooses «التزم بالسعر القديم» or «طبّق الجديد».
- **Partial return of a tiered order** (bought 12 at 225, returns 4): the credit note refunds at the invoiced unit price of 225 by default. Remaining quantity is not repriced. A tenant setting «استرجع فرق شريحة الكمية» may reprice the 8 kept pieces to 250 and deduct the 200 difference, shown clearly on the credit note. The platform fee is kept (constitution A1, Principle I).
- **Discounts on top of tiers**: the tier price is the base. Line discounts, order discounts and coupons apply after it, in the order set in 006. A coupon may be marked «مش بيتجمع مع أسعار الكميات». The fee base and the commission base (FR-021) use the amount after all discounts, excluding shipping.
- **Several sources match** (product tiers, customer-group list, customer's own list) → the most specific wins: customer's list → customer group/segment list → channel list → product default tiers → base price. The order line shows which one was used.
- **Minimum order quantity** on a B2B list (e.g. 50) → a smaller line shows "أقل كمية للجملة 50" and cannot be submitted on that list.
- **Manual orders' fee** (001 C3, resolved 2026-12-21) → the «يدوي» card is locked to the storefront schedule and charged at creation. If WhatsApp confirmation is ticked, the storefront moments apply.
- **Cancel-then-re-enter** → a storefront order cancelled before confirmation and re-entered in any channel (manual, sales agent, B2B) with the same phone hash within 7 days is charged normally for its channel and flagged «اتلغى واتدخّل تاني» (001 FR-064).
- **Retail order keyed as B2B** → refused: a B2B order needs a customer marked «عميل جملة» with a tax ID or commercial registry (FR-046).
- **Schedule below the channel minimum** (only when the optional minimum is on) → in warn mode the editor highlights the failing band and saves; in block mode it cannot save until the band is fixed (FR-047).
- **A marketplace-imported order** (003 US5) → charged once on import acceptance from the «ماركت بليس» schedule. No WhatsApp confirmation unless the connection enables it.
- **A channel with schedule «مجاني»** → the fee is 0, and the wallet still records a 0 line for the audit trail.
- An agent works offline (no signal) → orders and collections are saved on the phone, synced later with conflict checks (price changed, credit exceeded). They are marked "مستني مزامنة".
- An agent leaves the company → customers are reassigned in bulk, open custody must be settled before deactivation, and commission is closed.
- Two agents claim the same customer → a customer has one owner agent. A territory overlap warning is shown, and the manager decides.
- Discount above the agent's allowance → approval through the workflow (002).
- A returned invoice after commission was paid → a commission clawback in the next period (plan setting).
- Customer data visibility → sales agents see only their customers' details. The online shopper's data follows the company's data mode until confirmation (Principle III).

## Requirements *(mandatory)*

### Functional Requirements

**Channels and orders**
- **FR-001**: Channels MUST include the online store (001), manual orders, the sales agent app, the B2B portal, marketplace import (003 US5), and POS-ready (phase 2). Each order stores its channel, storefront (online orders, 002 FR-005), branch, agent (if any) and source.
- **FR-002**: One order pipeline MUST cover all channels:
  - draft
  - pending approval (if rules apply)
  - confirmed
  - preparing
  - shipped/with agent
  - delivered
  - returned/cancelled
  
  Channel-specific steps (WhatsApp confirmation) apply only where the constitution requires them.

  The first build slice (001) creates this pipeline for the store and manual channels, and this feature completes it.

  This is the only order state. The labels in 001 and the shipment statuses in 009 are read from this table:

  | Order state | Label on the order (001 FR-031) | Shipment status (009 FR-040) | Moved by |
  |---|---|---|---|
  | draft | not shown to the shopper | — | the person entering the order |
  | waiting for confirmation (only orders sent for WhatsApp confirmation) | waiting, no reply, paused | — | the shopper, the timer, the wallet |
  | pending approval | مستني موافقة | — | the approver (002) |
  | confirmed | confirmed, confirmed by the merchant, revealed, card-paid | — | the charge moment (FR-042) |
  | preparing | confirmed + the shipment stage | 1–3 and 5–8, before the parcel leaves the store | creating the shipment |
  | shipped/with agent | shipped | from the first 4 or 9, then 5–10, 12–14, 18, 19 | the shipment |
  | delivered | delivered, or partially delivered with the quantities | 11 | the shipment |
  | returned | returned | 15–17 | the shipment |
  | cancelled | cancelled before confirmation, cancelled after confirmation | — | the merchant, the shopper, the timer |

  - After an order is shipped it does not go back to «preparing», even if the parcel enters a warehouse again.
  - «Money returned to the customer» (001 FR-076) is a payment label shown beside the state. It is not a state.
  - Carrier statuses are first mapped to the 19 statuses (009 FR-080).
- **FR-003**: Quotations MUST support validity, versions, PDF/WhatsApp send, online acceptance and conversion to an order (full or partial). Default validity: 7 days (ST-088).
- **FR-004**: Invoices are generated from orders per 006 triggers, with partial invoicing for partial deliveries.

**Customers and pricing**
- **FR-010**: Customers MUST have type, territory, owner agent, price list, credit limit and terms, tax data/exemption (006), addresses, and custom fields (002).
- **FR-011**: Price lists MUST support currency, validity, quantity breaks (FR-013…FR-019), customer/segment assignment, channel assignment and a minimum order quantity. Agent discount allowances are set per role/agent.
- **FR-012**: Credit control MUST hold orders above the credit limit or with overdue balance beyond N days, routing them for approval.
- **FR-013**: Quantity tiers MUST be definable on a product or variant (default tiers) and on any price list line, with the rules below. Sales and purchase prices (007 FR-015) share one quantity-tier model and one editor.
  - ranges are contiguous from 1, or from the list's minimum order quantity;
  - no gaps or overlaps;
  - the last range is open-ended ("16+");
  - unit price > 0;
  - currency follows the price list.

  Saving is blocked on gaps or overlaps. Warnings, which do not block, show when a higher tier is not cheaper or a tier price is below current cost (007).
- **FR-014**: Price resolution MUST follow: customer's own list → customer group/segment list → channel list → product default tiers → base price. Only lists within their validity dates and assigned to the order's channel count. The order line stores the source used and the tier label.
- **FR-015**: Tier quantity MUST count per line by default. A per-product option «احسب الكمية على كل المقاسات» counts all variants of the product in the same order together.
- **FR-016**: Tiers MUST be shown:
  - on the storefront product page (table «اشتري أكتر ووفّر», when enabled per product) and the cart line, with the next-tier nudge;
  - in the agent app and the B2B portal catalog and cart;
  - on quotations (optionally the full table) and on invoices/credit notes (the tier label per line).
- **FR-017**: Repricing MUST be explicit:
  - carts reprice live on quantity change, and show any merchant-side price change before checkout;
  - quotations lock prices until validity ends;
  - offline agent orders flag price changes on sync for manager decision.
- **FR-018**: Returns of tiered lines MUST credit at the invoiced unit price by default. The tenant setting «استرجع فرق شريحة الكمية» may reprice the kept quantity, and the difference is shown as a separate credit-note line (006).
- **FR-019**: Discounts and coupons MUST apply after the tier price, in the 006 order of operations. Coupons may be flagged as not combinable with quantity tiers.

**Sales agents**
- **FR-020**: A sales agent is the agent record of 002 FR-006 with the sales role. Sales agents MUST have territories (governorate/city/area lists or a drawn map area), assigned customers, targets (amount/quantity/visits per period), commission plans, discount allowances and the agent's one custody account (005).
- **FR-021**: Commission plans MUST support percentage or fixed per unit, basis (invoiced, collected, margin), tiers, a bonus over target, clawback on returns, approval and posting/export.
- **FR-022**: The sales tabs of the one agent app (002 FR-006, 009 FR-050), and the portal, MUST be mobile-first, Arabic-first and offline-capable, and MUST provide:
  - my customers
  - new order/quotation (with price list and stock availability)
  - visits with check-in
  - collections with a receipt
  - my custody
  - target and commission progress
  - notifications
- **FR-023**: Managers MUST see agents' performance: sales vs target, visits, collections, custody, commission, plus a map of today's visits.
- **FR-024**: Collections by sales agents MUST post to the agent custody sub-ledger and be handed over at a branch (005 US2) in the same document as delivery cash (009 FR-071).

**Stores and branches**
- **FR-030**: A sales point is a branch that sells in person. It is not a storefront (002 FR-005). Any branch MAY be marked as a sales point with its own warehouse, cash box, series, templates, tax rules and staff.

**Platform fee by channel**
- **FR-040**: The platform admin MUST manage a fee schedule per channel: storefront, manual, sales agent, B2B portal, marketplace import, and POS (phase 2). Each schedule is per market and currency, with versions and effective dates. Schedule types are:
  - tiered fixed fee: bands on the base;
  - percentage with a minimum and maximum;
  - free.

  The storefront schedule MUST follow constitution Principle I: it stays a tiered fixed fee, and its type cannot be changed. The number of tiers, their limits, amounts and dates are all editable by the platform admin (ST-033).
- **FR-041**: The fee base for every channel MUST be products after all discounts (tier prices included), excluding shipping and taxes. This is the same base rule as Principle I. Each channel's own schedule supplies the bands. Every screen that shows the fee shows its schedule name and base.
- **FR-042**: The charge moment MUST be:
  - storefront: the moments of Principle I (001 FR-012);
  - sales agent and B2B portal: the order reaching «مؤكد» after all approvals;
  - marketplace import: import acceptance;
  - manual: at creation, using the storefront tier table unless the admin set another one (001 FR-060). If the merchant enables WhatsApp confirmation for that order, the storefront moments apply;
  - **any order of any channel sent for WhatsApp confirmation**: the storefront moments (constitution v1.2.0, Principle I).

  Every channel is subject to the debt floor (001 FR-069) when the admin's scope includes it (default: all). At the block amount (default −500), until a top-up: a new manual order can't be saved, a sales-agent or B2B order is saved and waits before «مؤكد» with the reason shown to the approver, and a marketplace order is imported and held. The admin chooses the channels, or turns the floor off. *Founder decision 2026-12-28 (F-06).*

  The fee is charged once per order and never recalculated after charging (A1). It is kept on returns and refusals, and is refunded only through an admin adjustment (Principle I). Cancelling before the charge moment is free.
- **FR-043**: The schedule in effect at the charge moment applies. A new version needs a reason, is audited, and is announced to affected merchants at least 7 days before its effective date (default, ST-036). Past orders are never repriced.
- **FR-044**: The fee MUST be visible to merchant users with the wallet permission, on the order, the approval screen and the wallet line. It is never shown to sales agents, B2B customers or shoppers.
- **FR-045**: Platform invoices (006 US3) MUST group fees by channel and schedule, and fee postings (005) carry the channel for reporting (004).
- **FR-046**: Channel arbitrage guard (analysis B-13): a B2B-portal or sales-agent order MUST belong to a customer marked «عميل جملة» with a tax ID or commercial-registry number and a credit term (ST-087). Sales-agent orders follow the B2B rule of Principle I on purpose, because both channels use the same cheaper schedule. Marking a customer «عميل جملة» needs the permission «إدارة عملاء الجملة» and is audited.
- **FR-047**: The platform admin MAY switch on an optional channel minimum per market («أقل رسوم للقناة», ST-035): a percentage of the storefront fee for the same base, in **warn** or **block** mode. It is **off by default**. When on, the check runs on every band when the admin saves a version (marketplace import and POS included). All tier tables (number of tiers, boundaries, amounts) are fully editable; every amount in this spec is an example of the tier system (founder, 2026-12-21).
- **FR-048**: A marketplace connection (003) MUST be refused when its shop URL or domain matches one of the tenant's own storefront domains.
- **FR-049**: Platform admin MUST have the report «توزيع الطلبات على القنوات» per store compared with peers of the same category and size, flagging stores whose share of cheaper channels jumps by more than 20 points in 30 days (defaults, ST-090), and listing «اتلغى واتدخّل تاني» flags.

### Key Entities

- **Channel**: type, settings, branch, warehouse rule.
- **Order / Order line**: channel, storefront, customer, agent, branch, prices, discounts, taxes, status, links (quotation, invoices, shipments).
- **Quotation**: validity, version, status (draft/sent/accepted/expired/converted).
- **Customer**: type, territory, owner agent, price list, credit, terms, addresses, balance.
- **Price list / Price list line**: currency, validity, channels, assigned customers/groups, minimum order quantity; lines per product/variant with a base unit price and optional quantity tiers.
- **Quantity tier**: owner (product/variant default tiers or price list line), from quantity, to quantity (empty = open-ended), unit price, label; per-product mix-and-match flag.
- **Customer group (segment)**: name, assigned price list, customers.
- **Fee schedule**: channel, market, currency, type (tiered fixed / percentage with min-max / free), version, effective from/to, reason, created by; bands (from, to, fee) or rate with min/max.
- **Fee charge**: order, channel, schedule version, base amount, fee amount, charge moment, wallet transaction, adjustment link.
- **Sales agent**: the sales part of the agent record (002 FR-006): territories, customers, targets, commission plan, allowance.
- **Territory**: name, areas.
- **Target**: agent, period, measure, value.
- **Commission plan / Commission statement**: rules, period, base, amount, status.
- **Visit**: agent, customer, check-in time/location, outcome, notes, photos.
- **Collection**: agent, customer, amount, method, receipt, hand-over status.

## Success Criteria *(mandatory)*

- **SC-001**: A sales agent creates an order for an existing customer in ≤ 60 seconds on a phone, including offline.
- **SC-002**: 100% of agent collections appear in the agent's custody within 1 minute of sync and are settled or aged visibly.
- **SC-003**: Commission statements match the plan recalculation with 0 differences in tests.
- **SC-004**: The merchant sees all channels' orders in one list, and channel totals equal the sales report totals (0 mismatches).
- **SC-005**: 100% of charged fees match a recalculation from the channel's schedule version, using the stored base (0 differences in tests). Every fee line shows its channel, schedule and base.
- **SC-006**: In a test set of 50 tiered price scenarios (tier boundaries, mix and match, list precedence, discounts, partial returns), the resolved unit price and totals match the expected values with 0 differences.
- **SC-007**: A merchant defines 3 quantity tiers for a product in ≤ 1 minute without help. A shopper understands the saving from the «اشتري أكتر ووفّر» table on the first try (usability test, ≥ 4 of 5).

## Assumptions

- POS is designed for but delivered in phase 2.
- GPS check-in needs the agent's consent and is used only during working hours.
- Fee schedule amounts for the non-storefront channels (10 / 40 / 75 on <5,000 / 5,000–25,000 / >25,000; 0.25% min 10 max 100) are placeholders. The founder sets the real values per market before launch.
- Constitution Principle I governs all channels: storefront moments for the storefront and for any WhatsApp-confirmed order, storefront tiers at creation for manual orders, and per-channel schedules for sales agent, B2B portal and marketplace import (with the optional channel minimum and arbitrage rules FR-046–FR-049).

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Sales home (manager) | Today's sales | channel tiles, targets progress, approvals (credit, discount), agents on map | — | — |
| 2 | Orders (all channels) | One list | channel badge, status filters, saved views, bulk actions | empty per channel with teach | channel legend |
| 3 | Manual order form | Enter order | customer search/create, lines with price list, taxes preview, delivery choice, fee line «رسوم الطلب 15 ج.م · الشريحة محسوبة على 749 ج.م», toggle «ابعت تأكيد واتساب» | credit hold, debt floor reached (blocked with «اشحن المحفظة»), re-entry flag «اتلغى واتدخّل تاني» | the fee is shown before saving |
| 4 | Quotation (document) | Offer prices | lines, validity, send, accept, convert | expired (renew) | — |
| 5 | Customers list + customer 360 | Know the customer | profile, price list, credit, balance, orders, visits, notes | masked fields banner | — |
| 6 | Price lists | Pricing | lists, lines with breaks, assignments, validity | overlapping lists warning | example price calc |
| 7 | Sales agents list + agent page | Manage agents | profile, territories, customers, targets, commission plan, custody, performance | deactivation blocked by custody | — |
| 8 | Territories | Areas | list + map drawing, overlap warnings | — | — |
| 9 | Targets & commission plans | Incentives | plan editor with tiers, preview on sample month, statements, approvals | — | plain-language summary of the plan |
| 10 | Agent app: home | Agent's day | today's visits, target progress, custody, new order button | offline banner, sync pending | big buttons, Arabic labels |
| 11 | Agent app: new order/quotation | Sell | customer picker, catalog with stock, cart, discount (within allowance), submit | offline queued, approval needed | — |
| 12 | Agent app: visit check-in | Record visit | check-in, outcome picker, notes/photos | location off | — |
| 13 | Agent app: collection + receipt | Collect cash | invoices to allocate, amount, method, receipt (print/WhatsApp) | — | — |
| 14 | Agent app: my commission | Motivation | earned, pending, rules explained | — | — |
| 15 | Branches as sales points | Configure | branch settings: warehouse, cash box, series, templates, taxes | — | — |
| 16 | Platform admin › Fee schedules by channel | Price each channel | one card per channel (storefront locked to Principle I), schedule type picker, bands editor, effective date, reason, version history, "جرّب على طلب" calculator | scheduled version pending, free channel | each card says when the fee is charged for that channel |
| 17 | Fee schedule version sheet + confirm | Change safely | new version form, merchants affected count, notice preview, ConfirmDialog with reason | effective date in the past (blocked) | "الطلبات القديمة مش هتتغير" |
| 18 | Product editor › «أسعار الكميات» | Define tiers | rows (from–to, unit price, saving % auto), add row, open-ended last row, mix-and-match toggle, show-on-storefront toggle, live example | gap/overlap error, price-not-decreasing warning, below-cost warning | "لو اشترى 12 هيدفع…" preview |
| 19 | Price list line › tiers | Per-list tiers | same editor inside the price list line, min order quantity, source precedence note | inherits product tiers (shown greyed) | "العميل ده هياخد السعر ده لأن…" |
| 20 | Storefront › product page tier table + cart line | Sell more | «اشتري أكتر ووفّر» table, selected-tier highlight, next-tier nudge, cart line tier label and saving | price changed banner at checkout | — |
| 21 | Agent app / B2B portal › catalog & cart with tiers | Sell by quantity | tier chips on the product card, line tier label, next-tier hint, allowance check vs tier price | offline price-changed flag after sync | — |
| 22 | Order page › fee panel (merchant only) | Transparency | channel, schedule name and version, base, fee, wallet line link | not yet charged ("هتتخصم لما الطلب يتأكد") | — |
