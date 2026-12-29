# Feature Specification: Purchasing, Inventory & Vendors

**Feature Branch**: `007-purchasing-inventory-vendors`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "Put vendors in the admin… become an ERP."
**Constitution**: v2.2.0, Principles XI, XII, XIII, XV, XVI

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Know exactly what stock is where (Priority: P1)

**Why this priority**: Orders, storefront availability and agent loads depend on correct stock per warehouse and branch.

**Independent Test**:
- receive 100 units at Maadi;
- transfer 30 to Zamalek;
- sell 5 online from Maadi.

Stock shows Maadi 65, Zamalek 30 and in transit 0. The stock value matches the GL inventory account.

**Acceptance Scenarios**:
1. **Given** a product with variants (size × color), **When** the user opens «المخزون», **Then** they see quantity on hand, reserved (confirmed orders not shipped), available, incoming (open POs) and in transit, per warehouse and variant.
2. **Given** an order is confirmed, **When** stock is reserved from the order's fulfilling warehouse (rule in ST-166: nearest branch to the governorate by default, or a fixed warehouse per channel), **Then** the storefront availability updates.
3. **Given** available stock reaches the reorder point, **When** the daily check runs, **Then** a reorder suggestion appears with the quantity (reorder quantity or up to max) and the preferred vendor, and a one-click purchase request can be made.

### User Story 2 - Buy from vendors with control (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a purchase request from the warehouse, **When** the buyer converts it to a purchase order for vendor «مصنع النور» with prices from the vendor price list, **Then** approval rules apply (002) and the approved PO can be sent by WhatsApp/email as a PDF.
2. **Given** a partial delivery (60 of 100), **When** the warehouse records a GRN, **Then** the PO shows 60 received / 40 open, stock increases at cost, and accounting posts GRNI (005).
3. **Given** the vendor bill arrives with a different price, **When** it is matched to the PO and GRN (3-way match), **Then** price/quantity variances beyond the tolerance (default 0, ST-094; for example 2%) need approval.
4. **Given** a defective batch, **When** a purchase return is created from the GRN, **Then** stock decreases, a debit note to the vendor is created, and AP is reduced.

### User Story 3 - Landed cost (Priority: P2)

**Acceptance Scenario**:
1. **Given** an import shipment with freight 5,000 and customs 3,000, **When** landed cost is applied to GRNs by value, quantity or weight, **Then** item costs update and the cost of already-sold units is adjusted per policy (ST-167), with the posting shown before confirming.

### User Story 4 - Transfers, adjustments and counts (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a transfer Maadi → Zamalek of 30, **When** it is dispatched, **Then** stock moves to «في الطريق». When Zamalek receives 29, the difference of 1 goes to a transfer discrepancy for approval.
2. **Given** a stock count (full or cycle, by category or location), **When** counters enter quantities on phones (barcode scan supported), **Then** variances are shown with their value. An approved count posts adjustments (005), and stock stays frozen for the counted items during the count (optional).
3. **Given** an adjustment (damage, gift, sample), **When** it is saved with a reason code, **Then** it posts to the reason's account.

### User Story 5 - Batches/expiry and serials (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a food product tracked by batch, **When** goods are received, **Then** the batch number and expiry are required. Picking suggests FEFO (first-expiry-first-out), and expiring batches (≤ 30 days by default, ST-098) raise alerts and appear in reports.
2. **Given** an electronics product tracked by serial, **When** it is sold, **Then** the serial must be scanned or selected. The serial history (received, sold, returned, warranty) is searchable.

### User Story 6 - Vendors in one place (Priority: P1)

**Acceptance Scenarios**:
1. **Given** «الموردين», **When** a vendor is opened, **Then** one page shows:
   - contact
   - tax number
   - WHT category
   - payment terms
   - currency
   - price list
   - open POs
   - bills
   - balance and aging
   - performance (on-time %, quality returns %)
   - documents (contracts, certificates with expiry)
2. **Given** a platform admin, **When** they open the cross-tenant overview (002 FR-060), **Then** vendor counts and purchase volume per tenant are visible. Vendor details are not visible unless support mode is used.

### Edge Cases

- Negative stock → blocked by default. A tenant setting (ST-164) allows it for specific warehouses (e.g. made-to-order), with an alert.
- An order is confirmed after its stock ran out (the shopper may confirm up to 3 days later, ST-019, or restore a cancelled order) → the order is confirmed and marked «مفيش مخزون كفاية», nothing is reserved, and the merchant chooses «استنى توريد» or «إلغاء وإبلاغ العميل», as in 003 for imported orders. The fee follows Principle I. Stock that comes in goes to the oldest waiting order first.
- An order is cancelled after reservation → the reservation is released immediately.
- A return from a customer → the item is restocked to a "returns/inspection" location until inspected, then becomes available or is written off.
- Costing method → moving weighted average by default; FIFO optional per tenant (ST-165; chosen before the first transaction and locked after).
- Units of measure → purchase in cartons and sell in pieces, with conversion factors per product.
- Multiple storefront channels share stock → availability is per channel, using the channel's warehouse rule.
- A delivery agent's vehicle as a location (with 009) → stock loaded on the agent is tracked as its own location until delivered or returned.

## Requirements *(mandatory)*

### Functional Requirements

**Items and locations**
- **FR-001**: Products MUST support variants, barcodes, units of measure with conversions, tracking type (none/batch/serial), costing, reorder point/quantity/max per warehouse, preferred vendor, and custom fields (002). The first build slice (001) creates this product model, and this feature completes it.
- **FR-002**: Locations MUST be: warehouse (per branch), optional bins, returns/inspection, in transit, and agent vehicle (009). Goods that leave with a courier stay in the company's stock, in the location «مع المندوب» under the courier's name, until they are delivered. If they come back, they move to the returns location, then to the warehouse. *Founder decision 2026-12-28 (A-04).* Parcels of another company are shipments, never stock.
- **FR-003**: Stock quantities MUST be tracked as on hand, reserved, available, incoming and in transit, per location, variant and batch/serial. A company with the store and without this service has on hand, reserved and available in one warehouse (002 FR-010, ST-178).

**Purchasing**
- **FR-010**: The purchase flow MUST be: purchase request → purchase order → goods receipt (GRN) → vendor bill → payment (005), with partial receipts, partial billing and cancellation of open quantities.
- **FR-011**: Approval workflows (002) MUST apply to requests, POs, bills with variance, and returns.
- **FR-012**: 3-way match MUST compare PO, GRN and bill with configurable tolerance.
- **FR-013**: Landed cost MUST allocate additional costs to receipts by value, quantity or weight, with an accounting preview.
- **FR-014**: Purchase returns MUST create a debit note and reduce stock and AP.
- **FR-015**: Vendor price lists MUST support currency, validity dates and quantity breaks. Quantity breaks use the shared quantity-tier model and editor (008 FR-013). The last purchase price is shown on POs.

**Inventory operations**
- **FR-020**: Transfers MUST support dispatch → in transit → receive, discrepancy handling and approvals.
- **FR-021**: Adjustments MUST require reason codes mapped to accounts.
- **FR-022**: Stock counts MUST support full and cycle counts, a mobile count with barcode scan, blind count (expected quantity hidden), variance review and approval → adjustments.
- **FR-023**: Reorder suggestions MUST run daily and can be converted to purchase requests in bulk.
- **FR-024**: Batches MUST carry expiry and manufacture dates, with FEFO suggestions and expiry alerts. Serials MUST be unique per product and have a full history.
- **FR-025**: Every stock movement MUST post to accounting through posting rules (005) at cost, and the stock valuation MUST reconcile to the GL.

**Vendors**
- **FR-030**: Vendor records MUST include legal and tax data, WHT category, payment terms, currency, bank details (masked), contacts, documents with expiry alerts, price lists and performance metrics.
- **FR-031**: The vendor statement and AP aging MUST be available (005).

### Key Entities

- **Product / Variant / UoM conversion / Reorder setting**
- **Location**: warehouse, bin, transit, returns, agent vehicle.
- **Stock balance**: location, variant, batch/serial, quantities.
- **Stock movement**: type, source document, quantities, cost, date, user.
- **Purchase request / Purchase order / GRN / Vendor bill / Purchase return / Debit note**
- **Landed cost voucher**: costs, allocation basis, receipts.
- **Transfer**: from, to, lines, dispatched/received quantities, discrepancy.
- **Stock count**: scope, lines, counted vs expected, variance, approval.
- **Batch / Serial**: number, dates, status, history.
- **Vendor**: legal data, tax, WHT, terms, currency, price lists, documents, metrics.

## Success Criteria *(mandatory)*

- **SC-001**: Stock valuation equals the GL inventory balance at every month-end (0 difference).
- **SC-002**: Storefront availability reflects a reservation or release within 1 minute.
- **SC-003**: A warehouse user records a partial GRN with batches in ≤ 2 minutes on a phone.
- **SC-004**: Count variance on cycle counts trends below 1% of value after 3 months in the pilot.

## Assumptions

- Manufacturing (BOM, work orders) is out of scope. Kits/bundles are sold from components (simple BOM) in phase 2.
- Bins are optional and off by default.

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Inventory home | Stock health | tiles: stock value, low stock, expiring, in transit, pending counts; tasks | first-time (import stock) | — |
| 2 | Stock by product | Where is it | product → variants × warehouses grid with on hand/reserved/available/incoming | — | column explanations |
| 3 | Stock movements ledger | History | filters, movement types, source links | — | — |
| 4 | Product form (inventory tab) | Item setup | tracking type, UoM, reorder per warehouse, preferred vendor | locked costing method note | — |
| 5 | Purchase requests | Needs | list, create from reorder suggestions, convert to PO | — | — |
| 6 | Purchase order (document) | Buy | vendor, lines with last price, approvals, send PDF/WhatsApp, receipt status | draft, pending approval, approved, partially received, closed | — |
| 7 | Goods receipt (mobile-first) | Receive | scan, quantities, batch/expiry/serial capture, photos | over-receipt warning | big tap targets |
| 8 | Vendor bill + 3-way match | Bill | match panel PO/GRN/bill with variances | variance needs approval | — |
| 9 | Landed cost | Allocate | costs, basis, receipts, preview postings | — | — |
| 10 | Transfers | Move stock | create, dispatch, receive, discrepancies | in transit | — |
| 11 | Stock count (mobile) | Count | scope, scan, counted quantities, blind mode, review variances | — | — |
| 12 | Adjustments | Fix stock | reason codes, value impact | approval | — |
| 13 | Reorder suggestions | Replenish | suggestions with quantities, vendor, bulk create PR | none | "ليه بنقترح كده" |
| 14 | Batches & serials | Trace | search batch/serial, history, expiry list | — | — |
| 15 | Vendors list + vendor page | Vendor 360 | profile, terms, price lists, POs, bills, balance, performance, documents | expiring document alert | — |
