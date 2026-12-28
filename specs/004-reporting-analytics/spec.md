# Feature Specification: Reporting, Statistics & Charts (Dynamic)

**Feature Branch**: `004-reporting-analytics`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "A dynamic reporting, statistics and charts module."
**Constitution**: v2.1.0, Principles XV, XIII, XI, III, XVI

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Use ready reports and KPIs per module (Priority: P1)

A merchant opens «التقارير» and sees a library grouped by module. Each report has a plain-language description and opens with sensible default filters (this month, all branches the user may see).

**Why this priority**: Most users never build reports. They need trusted answers immediately.

**Independent Test**: Open "نسبة التأكيد حسب المحافظة". The numbers match the order list filtered the same way.

**Acceptance Scenarios**:
1. **Given** the KPI library, **When** the owner opens "صافي المبيعات", **Then** the definition is shown ("الطلبات المؤكَّدة بعد الخصم، من غير الشحن، ناقص المرتجعات") with the value, the comparison to the previous period, and a trend chart.
2. **Given** a branch-scoped user, **When** they open any report, **Then** only their branches' data appears. The scope banner reads "انت شايف فرع المعادي بس".
3. **Given** a report shows customer names, **When** an order is not confirmed yet, **Then** the fields that are hidden in the company's data mode are masked (Principle III, 010 FR-071).

### User Story 2 - Build a report without code (Priority: P1)

A sales manager builds "مبيعات كل مندوب حسب المنطقة لآخر 3 شهور":
- data source «المبيعات»;
- fields: agent, territory, net sales, orders;
- filter: date = last 3 months;
- group by agent, territory;
- calculated field: average order value = net sales ÷ orders;
- chart: bar;
- save and share with the role «مشرف مبيعات».

**Acceptance Scenarios**:
1. **Given** the builder, **When** the user drags fields, **Then** a live preview updates on a sample (first 1,000 rows by default, ST-159) with the row count shown.
2. **Given** a calculated field with a division by zero, **When** previewing, **Then** the cell shows "—" with a tooltip, not an error.
3. **Given** a saved report, **When** a viewer clicks a bar for "أحمد", **Then** it drills down to that agent's orders, keeping the filters.
4. **Given** a pivot (rows: governorate, columns: month, values: orders), **When** it is exported to Excel, **Then** the pivot layout and totals are kept.

### User Story 3 - Dashboards per role (Priority: P2)

**Acceptance Scenarios**:
1. **Given** the dashboard builder, **When** the owner adds widgets (KPI tile, line, bar, donut, table, map by governorate, funnel, target gauge) and sets a global date filter, **Then** every widget follows the global filter unless it is pinned to its own.
2. **Given** a dashboard is set as the role home for «مدير التوصيل», **When** a dispatcher signs in, **Then** it opens as their home.

### User Story 4 - Schedule and deliver (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a saved report, **When** the owner schedules it "كل يوم 9 الصبح · PDF · واتساب + إيميل" to 3 recipients, **Then** it is delivered on time with the tenant's logo. The run history shows each delivery.
2. **Given** a recipient has lost access to a branch, **When** the schedule runs, **Then** they receive only data in their current scope, never the sender's scope.

### User Story 5 - Accounting statements (Priority: P1, with 005)

Trial balance, P&L, balance sheet, cash flow, AR/AP aging, and customer, vendor, agent and carrier statements are available as governed reports with drill-down to journal lines and source documents.

### Edge Cases

- The query exceeds the limits (over 1M rows or 30 s) → the user is asked to add a filter, or to run it in the background and get notified when ready.
- A report uses a custom field later archived → the column shows "(حقل مؤرشف)" and keeps its historical values.
- Currencies are mixed → amounts are converted to base currency at the document rate by default. An option shows the transaction currency.
- Time zones → all dates follow the tenant's time zone; "today" means the tenant's today.
- Arabic and English labels in one chart → each label is shaped and ordered according to its own text direction, and numbers stay Western.
- A shared report is edited by its owner → viewers see the new version. "Save as copy" exists for personal changes.
- The user exports data they can see only partly (hidden fields) → hidden fields never appear in exports.

## Requirements *(mandatory)*

### Functional Requirements

**Data sources and metrics**
- **FR-001**: The system MUST expose governed data sources per module:
  - Sales/Orders
  - Confirmation
  - Fees & Wallet
  - Delivery & Agents
  - Carriers
  - Customers
  - Products & Inventory
  - Purchasing & Vendors
  - Accounting (journals, balances)
  - Invoices & Tax
  - Sales Agents
  - Integrations
- **FR-002**: A metric catalog MUST define each metric once (name AR/EN, formula in words, owner, filters it respects). Reports and dashboards reuse those definitions.
- **FR-003**: Custom fields (002) MUST be available in their entity's data source.

**Builder**
- **FR-010**: The report builder MUST support:
  - field selection
  - filters (equals, in, between, relative dates, is empty)
  - grouping (multi-level)
  - sorting
  - aggregations (sum, count, count distinct, avg, min, max)
  - calculated fields (arithmetic, if/else, date parts, percentage of total)
  - pivot
  - totals and subtotals
- **FR-011**: Chart types MUST include:
  - KPI tile with comparison
  - line
  - area
  - bar/column (stacked, grouped)
  - donut (≤ 6 slices; others grouped)
  - table
  - pivot
  - funnel
  - map by governorate/region
  - gauge vs target
  - scatter
- **FR-012**: Drill-down MUST go from any aggregate to the underlying records and then to the source document.
- **FR-013**: Reports MUST be savable as private, shared with users/roles, or published to the module library (by permission).
- **FR-014**: Exports MUST support PDF (tenant logo, filters printed), Excel (keeping pivot and totals) and CSV (UTF-8 with BOM for Arabic).
- **FR-015**: Scheduling MUST support daily/weekly/monthly at a time, channels (email, WhatsApp, in-app), recipients and format, with run history and failure alerts.
- **FR-016**: Reporting MUST be one dynamic engine. A report is a saved definition, not code. The same definition feeds the table, the chart, the KPI, the dashboard widget, the schedule, the export and the API. The platform admin adds a ready report, a metric or a chart without a release. The sources stay the governed ones of FR-001: nobody types a query or connects to a database directly (Principle XV). *Founder decision 2026-12-28, in the way of the owner's earlier dynamic reporting project.* On top of FR-010 to FR-015 it has:
  - sorting by more than one column, in a chosen order;
  - values that the viewer is asked for when the report opens (a date, a branch, an agent);
  - the first N rows, with the rest in «الباقي»;
  - colors by rule (for example red under the target);
  - a new chart type without building the report again;
  - "save as copy" for any report the user can open.
- **FR-017**: A report MAY fill a template that the company uploads (Word) or builds (PDF). The user connects each empty place in it to a column or a fixed value (report name, date, user). A table row repeats for each record. A place with no value is listed before printing. Example: a monthly letter to each vendor with its balance. Invoices keep their own designer (006 FR-020).
- **FR-018**: Another program MAY read a saved report through an API key (003 FR-012, ST-133), with the rights of the key's owner. It gets the saved report only, never a free query.
- **FR-019**: A shared sheet (ST-197, off by default): several users open one Excel-like sheet inside the platform and edit it at the same time, starting from a report. It shows who is in it, keeps its versions, and never changes the company's records. It is the largest part, so it is planned last (P3).
- FR-017 to FR-019 follow FR-040: nobody sees in them what they cannot see on the screen. *Founder decision 2026-12-28.*

**Dashboards**
- **FR-020**: The dashboard builder MUST support a grid layout, widgets from saved reports or metrics, global filters (date, branch, channel), per-widget overrides, auto-refresh (default every 5 minutes, ST-128, for widgets that read the live data; the others say the time of the copy) and full-screen TV mode.
- **FR-021**: Dashboards MUST be assignable as a role home (002 FR-040).

**KPI library (initial)**
- **FR-030**: Sales & orders:
  - orders
  - confirmed orders = orders past their charge moment (Principle I), in any channel
  - confirmation rate = confirmed ÷ orders that could be confirmed, for orders sent for WhatsApp confirmation and orders paid by card. "Could be confirmed" = the message was delivered, or the order was paid by card, or it was revealed or confirmed by hand without a delivered message (010 FR-072, 001 C1). So the rate never passes 100%. Manual, agent, B2B and marketplace orders with no WhatsApp confirmation are left out
  - cancellation rate (by reason)
  - net sales
  - AOV
  - top products
  - sales by channel / governorate / branch
- **FR-031**: Confirmation:
  - time to confirm (median)
  - reveal count and fee
  - undeliverable messages
  - reminder effect
- **FR-032**: Fees & wallet:
  - fees charged by tier
  - wallet top-ups
  - balance
  - days of runway
  - stores in grace/stopped
  - These are platform-level for the admin.
- **FR-033**: Delivery:
  - shipments by status
  - first-attempt delivery rate
  - return rate = returned ÷ shipped
  - average delivery time
  - COD collected vs settled
  - COD outstanding per agent and carrier with aging
  - carrier performance comparison
- **FR-034**: Agents:
  - delivery agent productivity (deliveries per day, success rate, cash in custody)
  - sales agent sales vs target
  - visits
  - collections
  - commission earned
- **FR-035**: Inventory:
  - stock value
  - low stock
  - slow movers
  - stock days of cover
  - expiring batches
  - stock count variance
- **FR-036**: Purchasing:
  - spend by vendor/category
  - PO cycle time
  - vendor on-time rate
  - price variance
- **FR-037**: Accounting:
  - trial balance
  - P&L (by branch/cost center)
  - cost of goods sold = the total posted to the cost of goods sold account in the period (005 US1)
  - gross margin % = (net sales − cost of goods sold) ÷ net sales × 100
  - balance sheet
  - cash flow
  - AR/AP aging
  - customer/vendor/agent/carrier statements
  - VAT return summary
  - withholding tax summary
  - budget vs actual
- **FR-038**: Merchant lifecycle (platform admin only): time from sign-up to first confirmed order, stores with no top-up for a chosen time (default 30 days, ST-151), stores with a falling confirmation rate, and stores that stopped, by sign-up month. *From finding B-25.*

**Security, performance, RTL**
- **FR-040**: Row-level security MUST apply tenant, company, branch, warehouse, agent and record scope from the user's role to every report, dashboard, export and schedule. Field visibility rules (002 FR-024) and the company's customer-data mode (Principle III, 010 FR-071) MUST also apply.
- **FR-041**: Interactive reports MUST return within 5 s for up to 1M source rows. Larger or slower queries (over 1M rows or 30 s by default, ST-160) run in the background with a notification. Heavy queries never slow down operational screens: reports read a separate copy of the data on the reporting database, made every night (ST-191). The admin can change its times or make it more often. The home page, its quick numbers (today's orders, the balance, the couriers' cash) and the accounting statements read the live data, with small queries only. *Founder decision 2026-12-28 (A-01).*
- **FR-042**: Arabic RTL chart rules:
  - the time axis runs right-to-left in Arabic UI;
  - legends sit at the top, aligned to the start side;
  - numbers use Western digits with tabular figures and thousands separators;
  - currency is shown as "1,250 ج.م";
  - labels are never mirrored character by character;
  - tooltips show the full label.
- **FR-043**: Chart colors MUST meet WCAG contrast. Every series also has a non-color cue (pattern, label or marker), and every chart has a "show as table" toggle.
- **FR-044**: Every report MUST show its data freshness ("البيانات لحد امبارح 11:59 م" on the nightly copy, "آخر تحديث من 3 دقايق" on live numbers) and the definitions of the metrics used.

### Key Entities

- **Data source**: module, entities, joins (pre-defined), available fields, security rules.
- **Metric**: key, name AR/EN, definition, formula, owner, version.
- **Report definition**: source, fields, filters, groups, calculations, visualization, owner, sharing, version.
- **Dashboard**: layout, widgets, global filters, assigned roles.
- **Schedule**: report, frequency, time, channels, recipients, format, last runs.
- **Export job**: report, format, requested by, status, file, expiry.

## Success Criteria *(mandatory)*

- **SC-001**: 80% of report needs in the pilot are met by the library plus builder, without developer work.
- **SC-002**: A business user builds and shares a grouped report with a chart in ≤ 10 minutes on the first try.
- **SC-003**: The same metric shows the same value on every report, dashboard and export (0 mismatches in reconciliation tests).
- **SC-004**: 0 data leaks across scope in security tests (branch users, agents, implementers).
- **SC-005**: 95% of interactive reports open in ≤ 5 s.

## Assumptions

- Real-time is not required for analytics: reports show the data of the last nightly copy (ST-191). Accounting statements and the home page numbers are live (FR-041).
- The launch database is SQL Server Express, which has no readable replica, so the copy is a database of its own (X-12, A-01). The 5-second target on 1M rows (FR-041, SC-005) is accepted only after a load test on the chosen server.
- Advanced data science and forecasting are out of scope. Simple period comparison and targets are in scope.

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Reports library | Find trusted reports | module groups, search, favourites, "ready-made" vs "mine" vs "shared" | empty "mine" (teach builder) | one-line description per report |
| 2 | Report viewer | Read and act | filter bar, scope banner, chart + table toggle, drill-down, export, schedule, freshness, definitions panel | loading skeleton, no data for filters, too large (run in background), no permission | "اضغط على أي عمود علشان تشوف التفاصيل" |
| 3 | Report builder | Build without code | source picker, field list (searchable, grouped), drop zones (rows, columns, values, filters), calculated field editor, chart picker, live preview | invalid formula, too many rows, unsaved | step hints 1-4; templates "ابدأ من تقرير جاهز" |
| 4 | Calculated field editor | Formulas in words | function list with AR examples, field picker, test value | error with fix hint | — |
| 5 | Pivot view | Cross-tab | rows/columns/values, totals, expand/collapse | — | — |
| 6 | Dashboard viewer | Overview | global filters, widgets grid, TV mode | widget error isolated, empty | KPI tiles with comparison text "أعلى من الشهر اللي فات 12%" |
| 7 | Dashboard builder | Compose | widget gallery, drag grid, widget settings, role assignment | — | suggested dashboards per role |
| 8 | KPI library | Governed metrics | metric cards: definition, owner, where used | — | "إزاي بنحسبها" text |
| 9 | Schedules | Deliveries | list, schedule sheet (frequency, time, channels, recipients, format), run history | failed run with cause | preview of the message |
| 10 | Export center | Background jobs | list of exports with status, download, expiry | running, ready, failed | — |
| 11 | Financial statements hub (with 005) | Statements | TB, P&L, BS, CF, aging, statements with period and comparison pickers, drill to journal | period not closed badge | "الأرقام دي من القيود المرحّلة بس" |
