# Feature Specification: Accounting (Complete General Ledger, AR/AP, Cash & Bank, Tax, Statements)

**Feature Branch**: `005-accounting`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "A complete accounting module."
**Constitution**: v1.1.0, Principles XII (non-negotiable), VIII, XI, XV

Accounting is a module per tenant. The **platform itself is a tenant**: its fees, wallet liabilities, Paymob receipts and platform invoices post to the platform's books through the same engine.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Every operational event posts automatically (Priority: P1)

A merchant never types entries for orders, collections or settlements. Posting rules turn each event into a balanced journal with a link back to its source document.

**Why this priority**: It is the core value. Accounting must be a by-product of operations (Principle XII).

**Independent Test**: Run one COD order end-to-end:
- confirm;
- ship with the tenant's own agent;
- the agent collects 1,250 ج.م;
- the agent hands over the cash at the branch;
- issue the sales invoice.

The ledger shows the expected entries, AR and agent custody are zero after the hand-over, and the trial balance balances.

**Acceptance Scenarios** (default posting rules for the Egyptian template, all editable by the implementer):

1. **Order confirmed, fee charged to the merchant (tenant books)**
   - **Given** a confirmed order with a 15 ج.م fee, **When** the fee is deducted from the wallet, **Then** the tenant books post:
     - Dr «مصروف رسوم المنصة» 15 / Cr «رصيد المحفظة لدى المنصة (أصل مدفوع مقدمًا)» 15.
   - **And** the platform's books post:
     - Dr «التزامات المحفظة (أرصدة التجار)» 15 / Cr «إيراد رسوم الطلبات» 15.
     - When the platform charges VAT on fees, the platform's books also post the output VAT, and the tenant's books post the input VAT (see 006; legal item still open).
2. **Wallet top-up via Paymob**
   - **Given** the merchant tops up 500 ج.م, **When** Paymob confirms, **Then**:
     - Tenant: Dr «رصيد المحفظة» 500 / Cr «البنك/الكاش» 500.
     - Platform: Dr «مستحقات من Paymob» 500 / Cr «التزامات المحفظة» 500.
   - Later, on the Paymob settlement: Dr «البنك» net / Dr «عمولة بوابة الدفع» fee / Cr «مستحقات من Paymob».
3. **Sales invoice / delivery (COD)**
   - **Given** the order is delivered by the tenant's agent, **When** the invoice is issued, **Then**:
     - Dr «عهدة المندوب أحمد (COD)» 1,250 / Cr «المبيعات» net / Cr «ضريبة القيمة المضافة المستحقة» tax / Cr «إيراد الشحن» shipping.
     - Dr «تكلفة البضاعة المباعة» / Cr «المخزون» at cost.
4. **Agent hands over cash at the branch**
   - **Given** agent أحمد hands over 1,250, **When** the cashier confirms receipt, **Then**:
     - Dr «خزينة فرع المعادي» 1,250 / Cr «عهدة المندوب أحمد» 1,250.
     - A difference (short or over) posts to «فروقات تحصيل المناديب» after approval, with a reason.
5. **Carrier COD (Bosta etc.)**
   - **Given** Bosta delivers with COD 1,250 and a shipping charge of 60, **When** delivery is confirmed, **Then**:
     - Dr «مستحقات من Bosta» 1,250 / Cr sales/VAT/shipping income.
     - Dr «مصروف شحن» 60 / Cr «مستحقات لـ Bosta» 60.
   - **When** the carrier settlement statement arrives (net 1,190), **Then**:
     - Dr «البنك» 1,190 / Dr «مستحقات لـ Bosta» 60 / Cr «مستحقات من Bosta» 1,250.
     - Unmatched lines go to the reconciliation queue.
6. **Refund / return**: a credit note reverses sales, VAT and COGS (if restocked), and posts the refund through cash, bank or wallet.
7. **Card order via the merchant's gateway**: Dr «مستحقات من بوابة الدفع» / Cr sales and VAT; then settlement as in scenario 2.
8. **Purchases**: the GRN posts Dr «المخزون» / Cr «بضاعة مستلمة لم تصل فواتيرها». The vendor bill clears it: Cr «الموردين» + input VAT; any price difference goes to the variance account.
9. **Adjustments**: stock adjustment → Dr/Cr «فروقات جرد». A manual wallet adjustment by the admin is posted on the platform and tenant books with the reason (Principle VIII).
10. **Card on the courier's machine** (009): two events. The fee percentage is a setting; 2% is only an example.
   - **Given** the shopper pays 14,549 on the machine, **When** the delivery is recorded, **Then**: Dr «فلوس كارت لسه ما وصلتش البنك» 14,549 / Cr «المبيعات» net / Cr «ضريبة القيمة المضافة المستحقة» tax / Cr «إيراد الشحن» shipping, plus cost of goods as in scenario 3. The courier's cash custody does not change.
   - **When** the bank pays 14,258.02 and the match is approved, **Then**: Dr «البنك» 14,258.02 / Dr «مصاريف ماكينة الكارت» 290.98 / Cr «فلوس كارت لسه ما وصلتش البنك» 14,549.
11. **Payroll-ready hooks**: an "external payroll journal" import (Excel/API) posts salary accruals per cost center. There is no payroll calculation.

### User Story 2 - Accountant runs daily cash, bank and reconciliation (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a bank statement upload (Excel/CSV) or a bank feed, **When** auto-match runs on amount, date ±3 days and reference, **Then**:
   - matched lines are suggested with a confidence;
   - unmatched lines can be matched manually or turned into an entry (bank fees, interest);
   - reconciliation is finished when the difference is 0.
2. **Given** the agent settlement screen (with 009), **When** the accountant filters "عهد مفتوحة > يومين", **Then** each agent's custody balance, aging and last hand-over are listed, with «اطلب تسليم» via WhatsApp.
3. **Given** a card-machine payment of 14,549 with operation number 482913 and a bank line of 14,258.02 the next day, **When** auto-match runs, **Then** the pair is suggested with the fee calculation shown (14,549 × 2% = 290.98). If the bank pays 14,000 instead, the difference of 258.02 blocks the match until the accountant writes a reason and it is approved.

### User Story 3 - AR/AP, statements, receipts and payments (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a B2B customer with 3 open invoices, **When** a receipt of 10,000 is recorded, **Then** it is allocated to the oldest invoices first (editable). The customer statement shows the opening balance, invoices, receipts and closing balance, and can be sent by WhatsApp/PDF.
2. **Given** vendor bills due this week, **When** the accountant opens «مدفوعات مستحقة», **Then** they select bills, choose the bank or cash account, and create one payment (approval workflow if over the threshold). Withholding tax is deducted automatically when the vendor is subject to it.

### User Story 4 - Close the period and produce statements (Priority: P1)

**Acceptance Scenarios**:
1. **Given** month-end, **When** the accountant opens «إقفال الفترة», **Then** a checklist shows the reconciliation status:
   - bank (with card-machine payments not yet in the bank)
   - agents' custody
   - carriers
   - wallet
   - stock vs GL
   - unposted drafts
   - pending approvals
   - revaluation
2. **Given** every check passes or has an approved exception, **When** they close, **Then** the period rejects new postings. Reopening needs the permission «إعادة فتح فترة», a reason and an audit entry.
3. **Given** year-end, **When** the year is closed, **Then** P&L accounts close to retained earnings with a closing entry, and the opening balances carry forward.
4. **Given** any period, **When** the trial balance, P&L, balance sheet or cash flow (indirect) is opened, **Then** the statements balance, can compare to the previous period or budget, and drill to journal lines and source documents.

### User Story 5 - Manual journals with approval (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a manual journal draft, **When** debits ≠ credits, **Then** posting is blocked and the difference is shown.
2. **Given** a posted journal with a mistake, **When** the accountant clicks «اعكس القيد», **Then** a reversal entry is created on the chosen date, linked to the original. Neither entry can be edited or deleted.
3. **Given** recurring entries (rent), **When** a template is set as monthly, **Then** drafts are created on schedule for approval.

### User Story 6 - Multi-currency, cost centers, budgets (Priority: P2)

**Acceptance Scenarios**:
1. **Given** a USD vendor bill at 48.50 and a payment at 49.20, **When** paid, **Then** a realized FX loss posts automatically. Month-end revaluation of open USD balances posts unrealized gains/losses, reversed the next day.
2. **Given** cost centers (branches, channels, projects), **When** entries carry them, **Then** the P&L by cost center is available, and dimension rules can make a cost center mandatory for expense accounts.
3. **Given** an annual budget per account and cost center, **When** budget vs actual is opened, **Then** the variance and % are shown, with alerts at 90% consumed.

### User Story 7 - Egypt e-invoice / e-receipt readiness (Priority: P3)

Sales invoices and receipts can be submitted to the Egyptian Tax Authority through the Integrations Hub (003). Each document stores its submission status, UUID, QR and rejection reason, and rejected documents can be fixed and resubmitted with a credit note where required.

### Edge Cases

- A posting rule is missing for an event → the event is held in «أحداث مش متسجلة محاسبيًا», the accountant is notified, and the period cannot close until it is resolved.
- Back-dated documents fall into a closed period → they post to the first open period with a note, or need a reopen (tenant setting).
- An agent loses cash → the shortage is posted to a receivable from the agent (approval required) and recovered through future commissions or a deduction (hook).
- A carrier settles in bulk without references → the import is matched on tracking numbers. Unmatched lines stay in suspense, aged.
- The bank pays several card-machine payments in one amount → one bank line can match several payments; the total less fees must equal the line, or the difference rule in FR-032 applies.
- The bank has not paid a card-machine payment after 3 days → the payment is flagged with its operation number so the accountant can ask the bank.
- Rounding differences on tax → line-level vs document-level rounding is set in 006. Residual piastres post to «فروقات تقريب».
- Chart of accounts changes → accounts with postings cannot be deleted, only deactivated, and parent/child changes keep history.
- Negative wallet (grace −50) → the tenant's prepaid asset goes negative, shown as «مستحق للمنصة» in the statements.

## Requirements *(mandatory)*

### Functional Requirements

**Chart of accounts and journals**
- **FR-001**: The system MUST provide a hierarchical chart of accounts with types (asset, liability, equity, income, expense), a normal balance, control-account flags, currency, cost center rules and status.
- **FR-002**: An Egyptian chart template (IFRS-friendly, with Arabic and English names) MUST be available. It includes accounts for:
  - wallet prepaid / wallet liabilities (platform)
  - agent custody per agent (sub-ledger)
  - carrier receivables/payables per carrier
  - gateway clearing
  - card-machine payments not yet in the bank («فلوس كارت لسه ما وصلتش البنك») and card-machine fees («مصاريف ماكينة الكارت»)
  - VAT input/output
  - withholding tax
  - GRNI
  - FX gains/losses
  - rounding
- **FR-003**: Journals MUST be typed: general, sales, purchases, cash, bank, agent custody, carrier, wallet, adjustment, opening, closing, revaluation.
- **FR-004**: Every journal MUST be balanced, dated, numbered (002 series), linked to its source document, and immutable once posted. Corrections MUST be made by reversal.

**Posting engine**
- **FR-010**: Posting rules MUST map event types to debit/credit lines with account selection by condition (branch, channel, product category, payment method, carrier, agent), including tax and cost center derivation. Rules are versioned and editable by implementers.
- **FR-011**: The default rules MUST cover the events in User Story 1 (1–11), plus:
  - wallet manual adjustment
  - fee reversal on admin decision
  - reveal fee
  - gateway fees
  - shipping income
  - COD shortage/overage
  - stock transfers between branches (in transit)
- **FR-012**: Unposted or failed events MUST be visible in a queue with the cause and a "retry after fixing the rule" action.

**Sub-ledgers and parties**
- **FR-020**: AR and AP MUST be kept per customer/vendor with invoices, credit notes, receipts/payments, allocations, aging (0–30/31–60/61–90/90+) and statements (PDF/WhatsApp/email).
- **FR-021**: Agent custody (delivery agents and sales agents with collections) MUST be a sub-ledger with a balance, aging and hand-over history, reconciled to its control account.
- **FR-022**: Carrier accounts MUST track COD receivable, shipping payable, settlements and differences per carrier.
- **FR-023**: Wallet sub-ledgers MUST reconcile the platform's liability to the sum of merchant wallet balances, with zero difference as a daily check.

**Cash and bank**
- **FR-030**: Cash boxes (per branch) and bank accounts MUST support receipts, payments, transfers and cash counts.
- **FR-031**: Bank reconciliation MUST support statement import (Excel/CSV, bank feed via 003), auto-match rules, manual match, create-from-line and reconciliation reports.
- **FR-032**: Payments on the courier's card machine MUST be matched in bank reconciliation. *Founder decision 2026-12-22.*
  - Until matched, they sit in «فلوس كارت لسه ما وصلتش البنك», never in courier custody or in the bank balance.
  - Suggestions MUST use the operation number, the amount less the machine fee, and the date (±3 days).
  - The fee percentage MUST be a tenant setting. The fee posts to «مصاريف ماكينة الكارت» on matching.
  - Any difference beyond the fee needs a reason and an approval before the match can finish.

**Periods, closing, approvals**
- **FR-040**: Fiscal years and periods MUST be configurable (calendar or custom). Periods can be open, soft-closed (only accountants post) or closed.
- **FR-041**: The period-close checklist MUST include every reconciliation listed in User Story 4. Year-end closing MUST post closing and opening entries.
- **FR-042**: Manual journals, payments above a threshold, write-offs and period reopening MUST go through the workflow engine (002).

**Dimensions, currency, budgets, assets**
- **FR-050**: Cost centers and projects MUST be dimensions on journal lines, with mandatory rules per account.
- **FR-051**: Multi-currency MUST store the transaction amount, rate and base amount, with realized FX on settlement and unrealized revaluation at period end (auto-reversed).
- **FR-052**: Budgets MUST be set per account, cost center and period, with budget vs actual and alerts.
- **FR-053**: Fixed assets (register, depreciation schedules, disposal) are **phase 2**, but the chart of accounts and posting engine MUST already accept asset events.

**Tax**
- **FR-060**: VAT MUST be computed by the tax engine (006) and posted to input/output VAT accounts. The VAT return summary groups by rate and type.
- **FR-061**: Withholding tax (Egypt, by category and rate) MUST be deducted on vendor payments when applicable, with a certificate/report per vendor and period.
- **FR-062**: ETA e-invoice/e-receipt readiness: documents carry the required fields, codes (product/service code mapping) and submission status through 003.

**Statements and audit**
- **FR-070**: The system MUST provide:
  - trial balance (with opening/movement/closing)
  - general ledger
  - P&L
  - balance sheet
  - cash flow (indirect)
  - AR/AP aging
  - party statements
  - VAT and WHT summaries
  - budget vs actual
  
  Each can compare periods and drill down to the source (via 004).
- **FR-071**: Every accounting action MUST be audited (002 FR-027). Posted data cannot be deleted by any role, including the platform admin.

### Key Entities

- **Account**: code, name AR/EN, type, parent, normal balance, control flag, currency, dimension rules, status.
- **Journal entry / line**: number, date, period, type, source document link, status (draft/posted/reversed), lines (account, debit, credit, currency, rate, base amount, cost center, project, party, agent, carrier).
- **Posting rule**: event type, conditions, line templates, version.
- **Fiscal year / period**: dates, status, closed by/at.
- **Party balance**: customer, vendor, agent, carrier, wallet; open items and allocations.
- **Cash box / bank account / bank statement line / match**.
- **Budget**: account, cost center, period, amount.
- **Tax code**: rate, type (VAT/WHT), accounts. Defined in 006.
- **E-document submission**: document, authority status, UUID, errors.

## Success Criteria *(mandatory)*

- **SC-001**: 100% of money events in the pilot post automatically. There are 0 manual entries for operational events.
- **SC-002**: The trial balance balances at every moment, and the sub-ledgers (AR, AP, agent custody, carriers, wallet) reconcile with zero difference before each close.
- **SC-003**: An accountant closes a month for a tenant with 2 branches, 10 agents and 3 carriers in ≤ 1 working day.
- **SC-004**: A non-accountant owner can read "كسبت كام الشهر ده" (P&L summary) and "فلوسي فين" (cash, bank, agents, carriers, wallet) in ≤ 2 clicks.
- **SC-005**: 0 posted entries edited or deleted in audit tests. Every correction is a reversal.

## Assumptions

- Egyptian VAT 14% standard; WHT rates per current law are configured as data and reviewed by an accountant before launch.
- Payroll calculation is out of scope (import hook only). Fixed assets come in phase 2.
- ETA integration requires the tenant's own ETA registration. The platform provides the connector.

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Accounting home (owner/accountant) | "فلوسي فين" | cash, bank, agents' custody, card payments not yet in the bank, carriers due, wallet, AR, AP tiles; tasks (unposted events, reconciliations, approvals); P&L this month | first-time (setup checklist) | each tile explains what it includes |
| 2 | Chart of accounts | Manage accounts | tree + table, search, account sheet, template import | account in use (deactivate only) | account type explanations |
| 3 | Journal entries list | Find entries | filters (date, journal, source, status, account), saved views | empty | source icon links to document |
| 4 | Journal entry (document) | View/create | header, lines grid with live balance indicator, dimensions, attachments, timeline, reverse action | draft, posted (locked), reversed | "القيد ده متوازن ✓" / difference shown |
| 5 | Posting rules | Configure automation | event list, rule editor (conditions → lines), test with sample event, versions | missing rule warning | plain-language preview "لما المندوب يسلّم فلوس…" |
| 6 | Unposted events queue | Fix gaps | event, cause, fix link, retry | empty ("كل حاجة متسجلة") | — |
| 7 | Cash & bank accounts | Treasury | accounts list with balances, receipt/payment/transfer actions, cash count | — | — |
| 8 | Bank reconciliation | Match | statement lines vs ledger lines side-by-side, auto-match suggestions, create entry from line, card-machine match with fee calculation, difference meter | difference ≠ 0 blocks finish, card amount differs, card payment late from the bank | progress "اتطابق 84 من 90" |
| 9 | Agent custody & hand-over | COD control | agents list (custody, aging, last hand-over), receive cash sheet (expected vs counted), shortage flow | shortage needs approval | colour by aging |
| 10 | Carrier settlements | Carrier COD | settlement import, matching by tracking number, differences, post | unmatched lines | — |
| 11 | Customers & vendors balances | AR/AP | aging buckets, statement, receipt/payment with allocation | — | — |
| 12 | Receipt / payment voucher | Money in/out | party, account, amount, allocation, WHT, attachments, print | approval pending | — |
| 13 | Period close | Close safely | checklist with status per item, exceptions with approvals, close/reopen | blocked items | each item links to its fix screen |
| 14 | Financial statements | TB, P&L, BS, CF | period/comparison pickers, cost center filter, drill-down, export | period open badge | glossary per line |
| 15 | Budgets | Plan vs actual | grid by account × month, import, variance view | — | — |
| 16 | Currencies & revaluation | FX | rates table, revaluation run with preview | — | — |
| 17 | Tax reports | VAT/WHT | VAT summary by rate, WHT by vendor, export | — | — |
| 18 | E-invoice submissions (with 003/006) | ETA status | list with status, errors, resubmit | rejected with reason | — |
