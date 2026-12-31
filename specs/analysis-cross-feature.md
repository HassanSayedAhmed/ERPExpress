# Cross-Feature Analysis: Features 001–010

> **Updated 2026-12-23: full review of specs and drawings against each other, in [§17](#17-completeness-review-of-specs-and-designs-2026-12-23).** The answer to "is everything complete?" is no. 6 drawings contradict the rules, 6 states are not drawn, and 9 rules, contents or choices are missing. All are now in [open-items.md](open-items.md) or in [Duet message 14](duet/14-completeness-fixes.md).

> **Updated 2026-12-22: all ten specs were analysed again, and the fixes were applied the same day.** 30 new findings: 27 fixed in the specs, 3 waiting for the owner or the accountant. **0 CRITICAL open.** The owner also decided A-02, A-03, A-05 and G-08, so **002 with 010 is ready for `/speckit-plan`.** Start with the verdict in [§16](#16-verdict).
>
> §§1–9 are the first analysis of 2026-12-21, kept as history. Current status of its findings: [§10a](#10a-status-of-the-previous-findings).

**Date:** 2026-12-21 · **Type:** Spec Kit analysis (`/speckit-analyze` style), non-destructive. No spec was edited by this report.

**Artifacts read:**
- `.specify/memory/constitution.md` v1.1.0
- 001-design-baseline (spec, analysis, scenarios, reports)
- 002-erp-foundation · 003-integrations-hub · 004-reporting-analytics · 005-accounting · 006-invoicing-tax-charges · 007-purchasing-inventory-vendors · 008-sales-channels-agents (spec + checklist each)
- 009-delivery-agents-branches: **in progress**. It is referenced by name only, and its expected scope is taken from the Accurate research.
- research/accurate-web-system.md, research/accurate-courier-app.md

**Companions:**
- [001-design-baseline/analysis.md § Round 5](001-design-baseline/analysis.md): business findings B-xx, ERP-readiness E-xx, UX U-xx.
- [ux-information-architecture.md](ux-information-architecture.md)

## 1. Verdict of 2026-12-21 (history; the current one is §16, with the additions of §17)

> **Update 2026-12-21 (after founder decisions):** constitution **v1.2.0** applied. X-01, X-02, X-03 (all 3 CRITICAL), X-04, X-13 and X-26 are resolved; see §3a. Remaining blockers for `/speckit-plan` are the HIGH shared-concept findings (X-05…X-12) and 009 re-analysis. Count on 2026-12-22: **0 CRITICAL**, 5 HIGH open (X-07, X-08, X-09, X-11, X-12), 9 MEDIUM, 1 LOW (X-25).

The module set is complete and coherent in intent. **It is not ready for `/speckit-plan`.**

- **3 CRITICAL conflicts** concern the constitution itself:
  1. fee charge moments;
  2. ERP pricing vs "No subscription";
  3. the reach of Principle III beyond storefront shoppers.
- **9 HIGH findings** concern shared concepts that several specs define differently: customer, store, agent, status, numbering, stock with agents, invoice timing, VAT on fees, the reporting database.
- All of them are resolved by **one constitution amendment (v1.2.0)** plus a shared glossary and entity map (§4, §5). No spec needs to be rewritten. Each needs targeted edits.

## 2. Metrics

| Feature | User stories | FRs | Success criteria | Screens listed | Open clarifications |
|---|---|---|---|---|---|
| 001 design baseline | 11 | 54 | 9 | 435 drawn (all files, on `main`) | 3 (C4, C5, C6) |
| 002 ERP foundation | 7 | 39 | 6 | 22 | 0 |
| 003 integrations hub | 6 | 28 | 7 | 18 | 0 |
| 004 reporting & analytics | 5 | 25 | 5 | 11 | 0 |
| 005 accounting | 7 | 28 | 5 | 18 | 0 |
| 006 invoicing, tax & charges | 5 | 17 | 4 | 12 | 0 (VAT on fees is C5) |
| 007 purchasing, inventory & vendors | 6 | 17 | 4 | 15 | 0 |
| 008 sales channels & agents | 7 | 30 | 7 | 22 | 0 |
| 009 delivery agents & branches | 8 | 67 | 8 | 38 | 0 |
| 010 configuration engine | 8 | 53 | 9 | 9 | 0 (2 legal checks) |
| **Total** | **70** | **358** | **64** | | |

*Counted again on 2026-12-22. Findings in §3 were written before 009 and 010 were finished. The re-analysis of all ten is in §§10–16. The counts were checked again there: 001 FR-078, 002 FR-005 and FR-006, and 005 FR-014 are new.*

**Coverage:**
- Accurate must-haves ACC-01…ACC-60: 59 are mapped to a spec (34 of them to 009), and 1 is NEW (ACC-37, support desk).
- Courier app requirements CA-01…CA-20 all go to 009.
- Constitution principles: every principle has at least one owning feature (§6).
- **Gaps that had no owner** (owners set 2026-12-22):
  - support desk and tickets (ACC-37): 009 FR-091, as the «الدعم والشكاوى» service in the 002 catalogue;
  - returns in one place (X-16): 009 owns the screen (OP-11 «متسلمتش ومرتجعات»), 006 the documents, 007 the stock, 001 FR-076 card refunds;
  - the merchant lifecycle and churn KPIs (B-25): 004 FR-038;
  - help centre content and tours (U-12): 002, by the rules in [ux-information-architecture.md](ux-information-architecture.md) §8; the content is not written;
  - abuse and risk rules (B-10 to B-18): limits in 001 FR-064 to FR-068, the rest open;
  - data-retention jobs (B-24): 002, waiting for the lawyer.

  What is still open is in [open-items.md](open-items.md).

## 3. Findings (severity-ranked)

| ID | Severity | Category | Location(s) | Summary | Recommendation |
|---|---|---|---|---|---|
| X-01 | CRITICAL ✅ RESOLVED 2026-12-21 | Constitution conflict | Constitution I; 008 FR-040/042; 003 FR-024 | Principle I says the fee is charged at "exactly one of three moments". 008 adds new moments: agent/B2B order confirmed, marketplace import accepted, manual still open. 003 lets an imported COD order turn WhatsApp confirmation on, but then the fee moment is undefined (import acceptance or shopper confirmation?). | Amend Principle I: "Storefront orders: three moments. Other channels: the moment set by their channel fee schedule (008). When WhatsApp confirmation is enabled for an order of any channel, the storefront moments apply." Decide C3 (recommendation B-12: manual orders use storefront tiers, charged at creation). |
| X-02 | CRITICAL ✅ RESOLVED 2026-12-21 | Business model | Constitution preamble ("No subscription"); 002 FR-003 «منتهي الاشتراك»; 002 FR-011 plans/limits | ERP modules imply subscriptions, which the constitution forbids. | Founder decision (B-26). Recommended: ERP modules are billed from the same wallet (per active user and module per month), with one platform invoice. Amend the preamble. Replace «منتهي الاشتراك» with «موقوف لعدم الرصيد» (read-only). |
| X-03 | CRITICAL ✅ RESOLVED 2026-12-21 | Constitution scope | Constitution III; 003 FR-024 (imports arrive with customer data); 008 US3/US4 (B2B customers, agents' customers); 002 FR-030 (implementers) | Principle III is written for "everyone outside the shopper… before confirmation". Taken literally, it forbids B2B and agent channels from showing the customer's details. It also leaves undefined how imported orders that come "already confirmed at source" are treated. | Amend Principle III: it applies to **storefront shoppers and to any order waiting for WhatsApp confirmation**. Known parties (B2B customers, agents' customers, imported orders confirmed at source) follow role-based visibility (002 FR-024). Implementers and support follow the same rule. Sandbox copies mask shopper data (X-22). |
| X-04 | HIGH ✅ RESOLVED 2026-12-21 | Revenue leakage | 008 FR-040; 003 FR-020/024 | Channel arbitrage: storefront demand can be routed into a cheaper channel (B-13). | B2B requires a registered business customer. A marketplace connection must not point at the tenant's own storefront domain. Admin detection report. Floor rule. |
| X-05 | HIGH ✅ RESOLVED 2026-12-22 (002 uses «الشركات») | Terminology | Constitution IX («العميل» = shopper); 002 IA platform admin «العملاء (Tenants)»; 008 customers (B2B); Accurate «العملاء» = merchants | One word for 3 concepts. | Glossary §4: tenant = «شركة» in the admin, shopper/customer = «العميل», B2B = «عميل جملة», merchant user = «التاجر». Edit 002 IA. |
| X-06 | HIGH ✅ RESOLVED 2026-12-22 (002 FR-003) | Status models | Constitution VI (store statuses); 002 FR-003 (tenant statuses) | Two overlapping status machines. Wording differs: «لسه بيجهّز» vs «لسه بيتجهّز», «المتجر مقفول» vs «متوقف مؤقتًا». No rule says which one wins. | Keep both, named clearly: **storefront status** (Principle VI, per storefront) and **account status** (002, per tenant: لسه بيجهّز / شغال / قيد المراجعة / موقوف لعدم الرصيد / مقفول بطلب العميل). Account «قيد المراجعة» forces every storefront to «قيد المراجعة». Fix the spelling to «لسه بيجهّز». |
| X-07 | HIGH | Entity model | 001 (merchant = store); 002 FR-001 (branch / sales point); 008 FR-030 (branch as sales point); wallet | "Store" is not an entity in 002. It is undefined whether a storefront is a channel, a branch or a tenant, and who owns the wallet (B-08, B-22). | Add the **Storefront** entity to 002: tenant 1→n storefronts, each linked to a company, a selling branch and a stock source. Wallet = tenant × currency. Store status per storefront. |
| X-08 | HIGH (one app is drawn; one Agent party in 002 still to write) | Party model | 008 sales agents (custody, FR-024); 009 delivery agents; 005 FR-021 (agent custody for both); 002 IA (two apps) | Agent is defined twice; two apps. In Egyptian SMEs the same person often sells and delivers. | One **Agent** party with roles (delivery, sales, both). One custody sub-ledger, and one hand-over document (owned by 009, reused by 008 FR-024). **One agent app** with role-based tabs (decision; see UX IA §8). |
| X-09 | HIGH | Inventory vs delivery | 007 FR-002 (agent vehicle location); 009 (manifests); 005 (COGS) | Undefined: when tenant-owned goods leave stock, how a third-party parcel (when the tenant is itself a courier company) differs from stock, and how failed deliveries move back. | Rule set for 009 and 007: own goods move warehouse → agent location when the dispatch manifest is approved; COGS and revenue post at delivery; a return manifest moves them back. Third-party parcels are shipments, never stock. One "scan station" serves both. |
| X-10 | HIGH ✅ RESOLVED 2026-12-22 (006 FR-011) | Invoice timing | 006 FR-011 (trigger per channel); 001 refusal flow (D17); 005 US1 refund | For storefront COD, issuing the invoice at confirmation means a credit note for every refusal at the door (8% return rate in the sample), and ETA submissions and cancellations for each. | Defaults: storefront COD → e-receipt at delivery; card → at payment; B2B → invoice at confirmation or delivery per tenant. A pro-forma «ملخص الطلب» before delivery is not a tax document. |
| X-11 | HIGH | Tax | 006 Assumptions; Constitution I/II; 005 wallet postings | VAT on platform fees is undefined: are the fees VAT-inclusive, and is the tax point at wallet top-up (prepayment) or at fee charge? This changes the wallet deduction and the platform invoice cycle (006 US3 "monthly or per top-up"). | Lawyer/accountant decision (001 C5). The engine supports both. The design must show the fee "شامل الضريبة" or "+ ضريبة". Monthly platform invoice is recommended. |
| X-12 | HIGH | Platform constraint | Constitution XV ("reporting replica or snapshot"); 004 FR-041 (5 s on 1M rows); Platform Constraints (SQL Server Express) | Express has no readable replicas or Always On, a ~1.4 GB buffer pool and a 4-core cap. The reporting promise cannot be met on Express alone. | Plan-time options: a nightly or hourly snapshot into a separate reporting database (an ETL job, still Express-compatible within 10 GB per database), or Standard edition for the reporting node. Record it as a known limit in 004. |
| X-13 | HIGH ✅ RESOLVED 2026-12-21 | Wallet | Constitution II; 005 FR-023 | There is no floor for card-only stores (B-05), and reveal while paused is undefined (B-06). | Constitution PATCH plus 001 spec edits. |
| X-14 | MEDIUM | Duplication | 002 FR-025; 001 WhatsApp messages screen; 003 channels; Accurate ACC-39 | Notification rules are defined in 3 places. | 002 owns the matrix. The 001 confirmation templates are locked system rules shown read-only in it. 003 only provides channels. |
| X-15 | MEDIUM | Duplication | 007 FR-015 (vendor quantity breaks); 008 FR-013 (sales quantity tiers) | Two tier models. | One QuantityTier value object and one editor component, used by both. |
| X-16 | MEDIUM ✅ RESOLVED 2026-12-22 (owners set, §2) | Returns scattered | D17 (refusal setting); Accurate return types (ACC-07, 6 options); 008 FR-018; 006 credit notes; 005 refunds; 007 restock | No single returns flow. | 009 owns the physical return (reasons, who pays, manifest); 006 owns the documents; 007 owns restock and inspection. A «المرتجعات» hub screen in the delivery module. |
| X-17 | MEDIUM ✅ RESOLVED 2026-12-22 (004 FR-030, FR-033) | Metrics | 001 Reports («نسبة التأكيد 78% = 322 من 412»); 004 FR-002 metric catalog | Confirmation rate is computed differently in different places (over registered, delivered-message or eligible orders). | Define it in the 004 catalog: confirmed ÷ (orders whose confirmation message was delivered + card-paid). The same goes for «نسبة المرتجع» and «فلوس عند المناديب». |
| X-18 | MEDIUM | Privacy | 002 FR-027 audit (before/after values); 003 FR-005 logs; 004 exports | Audit "before → after" can store shopper personal data in clear text. | Principle III fields are masked in audit diffs and logs, and the audit stores a reference instead. |
| X-19 | MEDIUM | Offline sync | 008 FR-022 (agent app offline); 009 CA (offline queue) | Conflict rules are undefined: a status changed offline after the order was cancelled online, or a price tier changed while offline. | Server wins on cancellation. Offline actions carry idempotency ids and device time. Prices are locked at quote or order time. A «حصل تعارض» inbox for the dispatcher. |
| X-20 | MEDIUM | Disambiguation | 003 FR-013 (platform Paymob for wallet); Constitution V (merchant's own Paymob/Kashier for card orders) | The same brand name appears in two roles, which will confuse merchants. | UI labels: «شحن المحفظة» (platform) vs «استلام فلوس عملائك بالكارت» (your account). Different screens and icons. |
| X-21 | MEDIUM | External accounting | 003 FR-020 Odoo "Odoo is master" mode; 005 (our GL) | If Odoo keeps the books, our posting must be off, and that mode is undefined. | 002 module catalog: Accounting "internal" or "external (connector)". With external, posting rules produce export documents instead of journals. |
| X-22 | MEDIUM | Sandbox | 002 FR-033 (sandbox per tenant); Platform Constraints (10 GB Express per database, dedicated databases) | Sandbox copies double storage and copy personal data. | The sandbox holds configuration plus masked sample data by default. A full-copy refresh is opt-in, masked, and inside storage budgets. |
| X-23 | MEDIUM | Numbering | 002 FR-022 (yearly reset); 006 FR-012; 005 FR-004; 001 order numbers (#10489, no prefix) | Order numbers shown to shoppers are short store-level sequences, while ERP documents use series. | Keep the shopper-facing order number per storefront (short). Documents (invoice, receipt, journal) use 002 series with branch code and year (ETA-compatible). An order shows both: «طلب 10489 · فاتورة MAD-2026-00042». |
| X-25 | LOW | Document rendering | 006 templates; Accurate ACC-45 | Amount in words in Arabic (with dual/plural and gender agreement) is missing from 006. | Add AmountInWords to 006 FR-020 and the design system. |
| X-26 | LOW ✅ RESOLVED 2026-12-21 | Spelling | 002 FR-003 | «لسه بيتجهّز» | «لسه بيجهّز» (constitution). |
| X-27 | LOW ✅ RESOLVED (009 FR-091) | Missing owner | ACC-37 support desk | Ticketing is NEW and has no feature. | Add it to 002 as the «الدعم» sub-module, or as feature 010. |

**Totals:** CRITICAL 3 · HIGH 10 · MEDIUM 10 · LOW 3. There is no X-24: it was merged into X-03 and X-22.

## 3a. Resolution log (2026-12-21)

| Finding | Decision (founder, 2026-12-21) | Where applied |
|---|---|---|
| X-01 fee charge moments | Storefront: 3 moments. Manual: storefront tiers at creation. Sales agent / B2B / marketplace: their schedule's moment. Any WhatsApp-confirmed order: storefront moments. | Constitution I; 001 FR-060, FR-063, FR-064; 008 US1, FR-042 |
| X-02 ERP pricing vs "No subscription" | ERP modules billed monthly from the same wallet (per module and/or active user), one platform invoice; unpaid module → «موقوف لعدم الرصيد» (read-only). «منتهي الاشتراك» retired. | Constitution preamble, II; 001 FR-072; 002 FR-003, FR-011, FR-011a, FR-011b, entities, screens 18–19 |
| X-03 Principle III scope | (Widened 2026-12-22: the mode is a setting per company, see below.) Applies to storefront shoppers and any order awaiting WhatsApp confirmation; known parties follow role-based visibility; blocklist by phone hash only from confirmed/revealed orders. | Constitution III; 001 FR-073, FR-074; C6 (cross-store sharing) open |
| X-04 channel arbitrage | B2B needs a registered business customer; optional channel minimum (admin setting, off by default, updated 2026-12-21); marketplace cannot point at own storefront domain; admin detection report; re-entry flag within 7 days. | Constitution I; 008 FR-046–FR-049; 001 FR-064 |
| X-13 wallet floor / reveal | Floor is an admin setting per market: on/off, warning −250, block −500, scope card + manual (default) / card only / manual only, per-company override with reason. Reveal needs balance − fee ≥ −50. Merchant pays Paymob top-up fee, shown as «رسوم الدفع»; minimum top-up 200. | Constitution II; 001 FR-069, FR-070, FR-071. B-08 (one wallet per tenant per currency) still open |
| Fake orders (B-01) | Automatic limits only (velocity per phone hash/IP/device, per-store unconfirmed-message budget, admin KPI «تكلفة واتساب لكل طلب مؤكد»); no extra merchant fee. | Constitution I; 001 FR-065–FR-068 |
| X-26 spelling | «لسه بيجهّز» everywhere. | 002 FR-003 |
| 009 defaults | «شركة شحن» P3; data lock 7 days; max 3 attempts; delivery code for COD ≥ 2,000 ج.م (set or turned off by the platform admin only, 2026-12-22); commission 10/5 samples. All configurable. | 009 Assumptions, FR-065, FR-067 |
| Delivery code offline and channels (2026-12-22) | Check data downloads with the run sheet as a salted hash. WhatsApp, SMS or email, in the admin's order. After 3 wrong attempts: signature + photo + «محتاج مراجعة». | 009 FR-065, FR-065a; 003 FR-016 |
| Payment at the door (2026-12-22) | A list the platform admin configures. Cash raises custody; other methods wait in a clearing account until matched to the bank. | 009 FR-069; 005 FR-013, FR-032 |
| Everything is configured (2026-12-22) | Every feature, rule, limit, field and number can be opened, closed, added or edited. Four fixed rules: one fee per confirmed order, balanced entries, audit log, customisation by settings only. Replaces the first list of fixed rules written the same day. | Constitution XVI (v2.0.0); 010; 002 FR-062–FR-066 |
| Customer data before confirmation (2026-12-22) | «مخفي» (default), «جزئي» or «ظاهر», set by the platform admin for each company. The merchant can confirm by hand while the phone is visible, with one fee. Legal review per market comes first. | Constitution III; 010 FR-070–FR-078; 001 FR-013 |
| Closing the store module | A contract setting, not a store status. Orders already made are finished first. | Constitution VI; 010 FR-014 |

## 4. Glossary: one term per concept

Plain Egyptian Arabic in the UI, with neutral Gulf variants in the Gulf market pack. The English is canonical in specs and code.

| Concept (EN, canonical) | UI Arabic (Egypt) | Do NOT use | Notes |
|---|---|---|---|
| Platform | المنصة | — | Us. |
| Tenant (client company account) | الشركة (in platform admin) · حسابك (inside the product) | العملاء (for tenants), المتجر (for tenant) | X-05. |
| Legal entity inside a tenant | الكيان القانوني | الشركة (inside the tenant) | Hidden when there is only one; implementer-level. |
| Branch | الفرع | — | |
| Warehouse | المخزن | المستودع (Gulf pack only) | |
| Storefront | المتجر | الموقع | X-07: n per tenant. |
| Merchant user (tenant staff) | التاجر / فريقك | — | |
| Shopper (storefront buyer) | العميل | المشتري، الزبون | The company's data mode applies (Principle III). |
| B2B customer | عميل جملة | تاجر (confuses with merchant) | |
| Vendor / supplier | المورد | — | |
| Delivery agent | المندوب (مندوب توصيل) | الكابتن، السائق | |
| Sales agent | مندوب مبيعات | — | |
| Carrier (external courier company) | شركة الشحن | — | |
| Order | الطلب | — | |
| Shipment / parcel | الشحنة | — | |
| Waybill | البوليصة | — | |
| Manifest (batch movement document) | كشف (كشف توزيع، كشف استلام…) | مانيفست، قائمة | The type is shown by job (U-09). |
| Hand-over of collected cash | تسليم الفلوس | تسوية (accountant term only) | |
| Agent custody balance | فلوس مع المندوب (عهدة in accountant view) | — | |
| Platform fee | رسوم الطلب | عمولة | Principle IX. |
| Wallet | المحفظة | الرصيد (for the wallet itself) | |
| Top up | اشحن المحفظة | اعمل شحنة | Principle IX. |
| Create a shipment | اعمل شحنة | — | |
| Reveal customer details | اكشف البيانات | — | First use shows an explainer (U-02). |
| Confirmation (WhatsApp) | التأكيد | — | |
| Invoice (B2B or tax) | فاتورة | — | |
| Receipt (B2C) | إيصال | — | |
| Credit note | إشعار دائن (accountant) · مرتجع فاتورة (owner view) | — | |
| Journal entry | قيد | — | Accountant view only. |
| Service charge | رسوم خدمة | بقشيش | Configured by admin (006). |
| Tax | الضريبة | — | |
| Quantity tiers | أسعار الكميات | شرايح (reserved for fee tiers) | Storefront: «اشتري أكتر ووفّر». |
| Fee tier | شريحة الرسوم | — | |
| Implementer | المنفّذ | الاستشاري | |
| Approval | موافقة | اعتماد (accountant only) | |
| Module | موديول (internal) · خدمة (UI) | — | UI: «الخدمات اللي شغالة عندك». |

**Formats (unchanged):** «010 1234 5678», «12:24 م», «16 ديسمبر · 11:58 ص», amounts «1,240 ج.م». Western numerals with tabular figures in tables.

## 5. Shared entity map (who owns what)

| Entity | Owner feature | Used by |
|---|---|---|
| Tenant, Company, Branch, Warehouse, Storefront (new) | 002 | all |
| Role, Permission, Scope, Custom field, Series, Workflow, Notification rule, Audit | 002 | all |
| Party: Customer (shopper / B2B), Vendor, Agent (delivery/sales), Carrier | 002 (base) + 008 / 007 / 009 / 003 (extensions) | 005, 006 |
| Order (all channels) | 008 (pipeline) + 001 (storefront flow) | 009, 006, 005 |
| Fee schedule, Wallet | 001 / 008 (rules), 005 (ledger) | 004, 006 |
| Shipment, Manifest, Route, Zone, Price list (delivery) | 009 | 001, 005, 006, 004 |
| Product, Stock, Location, Movement | 007 | 001, 008, 009 |
| QuantityTier | shared value object (007 + 008) | 003 |
| Tax/Charge rule, Document template, Invoice, Receipt, Credit note | 006 | 005, 001 |
| Journal, Posting rule, Account, Period | 005 | all money events |
| Connector, Mapping, Log | 003 | all |
| Metric, Report, Dashboard | 004 | all |

## 6. Constitution alignment (principles × features)

✅ = covered in that feature · ⚠️ = conflict or gap (see finding) · — = not applicable

| Principle | 001 | 002 | 003 | 004 | 005 | 006 | 007 | 008 | 009 (expected) |
|---|---|---|---|---|---|---|---|---|---|
| I Pay for confirmed | ⚠️ B-12 | — | ⚠️ X-01 | ✅ | ✅ | ✅ | — | ⚠️ X-01, X-04 | — |
| II Prepaid wallet | ⚠️ B-05, B-06 | ⚠️ X-02 | ✅ | ✅ | ✅ | ⚠️ X-11 | — | ✅ | — |
| III Data hidden | ⚠️ C1 | ⚠️ X-18 | ⚠️ X-03 | ✅ | — | ✅ | — | ⚠️ X-03 | must apply until confirmation (agents see data only after it) |
| IV WhatsApp | ⚠️ C2 | ✅ | ✅ | ✅ | — | ✅ | — | ⚠️ X-01 | shopper notices (B-17) |
| V Card orders | ⚠️ B-19 | — | ⚠️ X-20 | ✅ | ✅ | ✅ | — | ✅ | — |
| VI Store status | ⚠️ C3 | ⚠️ X-06 | — | — | — | — | — | — | — |
| VII Arabic-first storefront | ✅ | ✅ | — | ✅ | — | ✅ | — | ✅ | ✅ |
| VIII Accountability | ⚠️ C10 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| IX One truth | ⚠️ C6 | ⚠️ X-05 | ✅ | ⚠️ X-17 | ✅ | ✅ | ⚠️ X-15 | ⚠️ X-08 | ⚠️ X-08 |
| X Accessible | ⚠️ C8, C9, C12 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| XI Configurable ERP | ⚠️ E-01 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| XII Accounting integrity | — | ✅ | ✅ | ✅ | ✅ | ⚠️ X-10 | ⚠️ X-09 | ✅ | ⚠️ X-09 |
| XIII Self-explanatory UX | ⚠️ E-02, U-01 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ (U-09) |
| XIV Integration-first | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| XV Data & reporting | ⚠️ X-17 | ✅ | ✅ | ⚠️ X-12 | ✅ | ✅ | ✅ | ✅ | ✅ |

## 7. Proposed constitution v1.2.0 (MINOR): content for the amendment

**Applied 2026-12-21 as v1.2.0** for items 1, 2 (floor and reveal), 3 and 5. Still to apply in a later amendment: II one wallet per tenant per currency (B-08) and promotional credit bucket (B-09); VI storefront vs account status (X-06); IX glossary (§4).

1. **I:** charge moments per channel (X-01). Manual orders follow the storefront tiers, charged at creation (B-12, pending the founder).
2. **II:** a hard floor for card charges (B-05). Reveal needs balance − fee ≥ −50 (B-06). One wallet per tenant per currency (B-08). Promotional credit is a separate bucket (B-09).
3. **III:** scope = storefront shoppers and any order waiting for WhatsApp confirmation (X-03). System-side blocklist matching without display (B-14).
4. **VI:** storefront status vs account status (X-06).
5. **Preamble:** the ERP pricing model (X-02, B-26).
6. **IX:** the glossary in §4 becomes the canonical source.

## 8. Recommended build and design order

**Design order (Claude Duet):**
1. **Fix the round-4 store designs** (C1–C20). Store revenue depends on them.
2. **Shell and system:** navigation shell, command palette, scope switcher, role homes, DocumentPage, DataList and the other E-18 components (E-01, E-02, E-18).
3. **Accounting home and the money views** (005): «فلوسي فين», posting queue, cash/bank, statements. Every later module posts here.
4. **Invoicing, tax and charges** (006): rule editor, template designer, store and platform invoices.
5. **Delivery agents and branches** (009) and the courier app: highest operational value for COD in Egypt.
6. **Sales channels and agents** (008): fee schedules per channel, quantity tiers, sales agent app (merged with 5 if one app is chosen).
7. **Purchasing and inventory** (007).
8. **Integrations hub** (003) and **reporting** (004): builder screens last, but the ready KPIs and charts are drawn with each module.
9. **Implementer console and platform admin** (002): admin early (it is needed for fee schedules and tenants), the console last.

**Build order (engineering, unchanged from the constitution, with notes):** 002 → 005 → 006 → 003 → 004 → 007 → 008 → 009.
- Build 009's custody and hand-over documents with 005, because COD money flows from day one.
- Build the 004 metric catalog with 002, so every module registers its metrics as it ships.

## 9. Next actions

1. ~~Founder decides X-01, X-02, X-03 (and B-12, B-26). Then run `/speckit-constitution` → v1.2.0.~~ Done 2026-12-21.
2. Targeted spec edits:
   - 002: Storefront entity, Agent party, ~~glossary, account statuses~~ (done), help and risk sub-modules;
   - 006: ~~invoice defaults per channel~~ (done), AmountInWords;
   - 007 and 009: stock-with-agent rules;
   - 004: metric definitions and the reporting database;
   - ~~008: arbitrage rules.~~ Done 2026-12-21 (FR-046–FR-049).
3. ~~Finish 009.~~ Done. ~~Re-run this analysis with 009 and 010 included.~~ Done 2026-12-22 (§§10–16).
4. `/speckit-clarify` per feature, then `/speckit-plan` starting with 002. The conditions are in §16.

## 10. Re-analysis of all ten specs (2026-12-22)

**Read for this run:** constitution v2.0.0, specs 001–010, the settings catalogue (156 rows), [open-items.md](open-items.md), [review-glm-2026-12-22.md](review-glm-2026-12-22.md) and §§1–9 above. Base commit `6825943`, plus the GLM fixes listed in §15.

**How it was checked:** requirement and setting IDs were checked by script: no duplicate FR or SC number, no reference to an FR that does not exist, and no setting used in a spec but missing from the catalogue. Rules, defaults and owners were compared by reading. Every finding below was checked again in the text of both sides.

**Not repeated here:** decisions already in open-items.md (L, F, A, G). §13 says which of them block planning.

### 10a. Status of the previous findings

| Status | Findings |
|---|---|
| Closed | X-01, X-02, X-03, X-04, X-05, X-06, X-10, X-13, X-16, X-17, X-26, X-27, and since the fixes of 2026-12-22: X-07, X-08, X-14, X-15, X-18, X-19, X-20, X-21, X-22, X-23 |
| Waiting for a decision | X-09 (A-04) · X-11 (L-02) · X-12 (A-01) · X-25 (G-06) |

X-16 is closed because every part now has an owner: 009 the screen, 006 the documents, 007 the stock, 001 FR-076 card refunds. X-17 is closed for the formula, but a new gap was found in it (Y-15).

X-07, X-08 and X-18 were closed by the owner's decisions (§13). What was missing in the other seven, now written in the specs (✅):

| ID | Severity | Still missing | Proposed text |
|---|---|---|---|
| X-14 ✅ | MEDIUM | 002 FR-025 and 009 FR-095 both define the notification rules | 009 FR-095: "registers its events and default recipients in the 002 FR-025 matrix". 002 FR-025: "confirmation templates (001) are shown read-only" |
| X-15 ✅ | MEDIUM | 007 FR-015 and 008 FR-013 do not say they share one tier model | Add to both: "uses the shared QuantityTier model and editor" |
| X-19 ✅ | MEDIUM | 008 FR-017 covers prices, and 009 covers repeated sync. No rule for an order cancelled online while the courier delivered it offline | 009 Edge Cases: "delivered offline after a cancellation → the delivery is kept, marked «حصل تعارض», and the dispatcher closes it" |
| X-20 ✅ | MEDIUM | The two Paymob roles are clear in the design, but not named in 003 | 003 FR-013: use «شحن المحفظة» for the platform and «استلام فلوس عملائك بالكارت» for the merchant |
| X-21 ✅ | MEDIUM | See Y-19 | See Y-19 |
| X-22 ✅ | MEDIUM | 002 FR-033 does not say what data the sandbox holds | 002 FR-033: "configuration plus masked sample data; a full copy is masked and only on request" |
| X-23 ✅ | MEDIUM | 001 has a per-store order number, and 002 FR-022 has document series. No text links them | 002 FR-022: "the shopper order number is per storefront and is not a document series" |

## 11. New findings

Severity: **CRITICAL** = breaks a constitution MUST. **HIGH** = two teams would build different things, or money/stock would be wrong. **MEDIUM** = unclear, needs a line of text. **LOW** = wording.

The evidence column shows the text **before** the fix. ✅ = fixed in the specs on 2026-12-22, after the owner approved. ⏳ = not changed, waits for a decision in [open-items.md](open-items.md).

### 11a. CRITICAL

| ID | Evidence | Problem | Proposed fix |
|---|---|---|---|
| Y-01 ✅ | 001 Edge Cases ("The merchant edits a confirmed order and crosses a tier → the fee difference is shown before saving") ↔ Constitution I ("never changes after charge"), 001 A1 (approved 2026-12-17), 008 FR-042 | An old line charges a tier difference after confirmation. Principle I forbids it, and the accepted design says the fee does not change | 001 edge case: "→ the order total changes, the fee stays as charged, and the form says so (A1)". Correct SC-066 in 001 scenarios.md the same way |

### 11b. HIGH

| ID | Evidence | Problem | Proposed fix |
|---|---|---|---|
| Y-02 ✅ | 002 FR-012 ("stop its posting rules") ↔ 010 Edge Cases ("the entries still post in the background") | Closing Accounting either stops the entries or keeps them. The books are complete or broken, depending on which one is built | Keep the 010 rule. 002 FR-012: "stops its own screens and rules; accounting entries continue in the background (010)" |
| Y-03 ✅ | 002 US1 scenario 2 (search offers «الموديول ده مش متفعّل · اطلب تفعيله») ↔ 010 FR-011, FR-013, Constitution XVI (disappears from search by default) | Opposite defaults for the same search | 002 US1.2: show the offer only when the feature is set to «تبان ومقفولة». Otherwise search shows nothing about it |
| Y-04 ✅ (constitution wording: F-08) | Constitution XI (9 modules, with Orders & Confirmation and Invoicing, no Support) ↔ ST-001 (8 services, with الدعم, without those two) ↔ 002 FR-010 (no list; "Invoicing needs Accounting") ↔ 009 FR-091 | There is no single module list. Pricing, dependencies and switches all depend on it | Put the full list, with dependencies, in 002 FR-010. ST-001 copies it. Say where Orders and Invoicing sit. Adding Support to Principle XI needs a constitution PATCH |
| Y-05 ✅ | 002 FR-033 (package promoted after the **tenant owner's** approval) ↔ 010 FR-054 and the catalogue (admin-only settings, second approval for fees and data mode) | A package could carry an admin-only setting to production with only the owner's approval | 002 FR-033: "a package holds only settings its author may change; admin-only settings are left out and listed". Also: ST-007 lets the sandbox be off, but FR-033 says every tenant has one. Write "on by default" |
| Y-06 ✅ | 001 FR-031 (order states) ↔ 008 FR-002 (7 pipeline steps) ↔ 009 FR-040 (19 shipment statuses, 6 stages) | Three state lists with no mapping and no owner. Example: is «partially delivered» a pipeline step? | 008 FR-002 owns the order state. Add one mapping table: order state ↔ 001 label ↔ 009 stage, and who moves it |
| Y-07 ✅ F-06, **decided 2026-12-28** as suggested | Constitution II, 001 FR-069, ST-044 (floor scope: card and manual only) ↔ 008 US6 scenario 5 and FR-042 (agent, B2B and marketplace orders are charged too) | 008 applies the grace limit to B2B, but does not say what happens below −50. Marketplace imports have no limit at all, so that debt can grow freely | Owner decision (new, see §13). Suggested: ST-044 scope lists every channel. At the limit, agent and B2B orders wait for a top-up, and imports are accepted but held |
| Y-08 ✅ | 005 US1 scenario 2 (top-up 500: Dr wallet 500 / Cr bank 500; platform books the gateway fee as its own expense) ↔ Constitution II, 001 FR-071, ST-040 (the merchant pays the fee; the design shows 513 paid, 500 added) | The entry misses the 13 paid by the merchant. The tenant's bank will not match, and the platform shows a cost it did not carry | 005 US1.2, tenant: Dr wallet 500, Dr payment fees 13 / Cr bank 513. Platform: receivable 513 / wallet liability 500 + gateway fee recovery 13. Follow ST-040 when the platform pays |
| Y-09 ⏳ accountant, L-08 | 006 FR-011 (card: invoice at payment; B2B and agents: at confirmation) ↔ 005 US1 scenario 3 (sales and cost of goods posted together) ↔ 007 FR-025 (stock posts when it moves) | For card and B2B orders the invoice comes days before delivery. No rule says if sales wait for delivery, or if cost posts before the goods leave | 005 US1.3: "cost posts when goods are delivered. An invoice issued earlier posts to deferred sales until then". The accountant confirms it with A-04 and G-09 |
| Y-10 ✅ | 001 FR-030 ("only confirmed or revealed orders, and only through connected carriers") ↔ 009 FR-067 (card-paid, manual, hand-confirmed, agent, B2B, marketplace) and FR-080 («مندوبينا») | Read literally, 001 blocks card orders and the company's own couriers | 001 FR-030: "only orders past their charge moment (009 FR-067), through a connected carrier or «مندوبينا» (009 FR-080)" |
| Y-11 ✅ | ST-016 (WhatsApp confirmation can be off) with data mode «مخفي» ↔ 001 FR-012, 010 FR-072 (hand confirm needs a visible phone), Constitution IV ("MUST NOT leave an order stuck") | With both set, a cash order has no way to be confirmed, revealed or charged | 010 FR-072 or Edge Cases: turning ST-016 off needs «جزئي» or «ظاهر», or the save is blocked with the reason. Test this pair |
| Y-12 ✅ | Constitution workflow (each store module gets its own feature) ↔ 001 (a design baseline from round 4) and the build order (products in 007, order pipeline in 008, near the end) | 001 runs "from the start", but the product and order models it needs are planned last. There is no feature to plan for wallet, orders or storefront | Before the first plan: agree on a small first slice (storefront, product, order, wallet) and which feature owns each. Split 001 into its module features when each is planned |

### 11c. MEDIUM

| ID | Evidence | Problem | Proposed fix |
|---|---|---|---|
| Y-13 ✅ | 005 US1 scenario 4 (difference → «فروقات تحصيل المناديب») ↔ 005 Edge Cases, 009 US3 scenario 3, 009 FR-071 (shortage → receivable from the courier; overage → suspense) | Two accounts for one shortage, inside 005 itself | 005 US1.4: use the 009 FR-071 rule |
| Y-14 ✅ | 005 FR-011 ↔ 002 FR-011 (monthly service charge), 009 US3 scenario 2 (delivery commission), 008 US4 scenario 4 (sales commission) | Events with money but no line in the list of default rules | Add the three to 005 FR-011 |
| Y-15 ✅ | 004 FR-030 (confirmed ÷ (messages delivered + card)) ↔ 010 FR-072 (hand confirm "counts as a confirmed order in every report"), 001 C1 (reveal after an undeliverable message) | Those orders are in the top number but not in the bottom one, so the rate can pass 100%. «Confirmed orders» itself has no definition | 004 FR-030: define confirmed order = past its charge moment. Rate = confirmed ÷ all orders that could be confirmed, manual orders left out |
| Y-16 ✅ (constitution wording: F-08) | Constitution I (four charge moments, then "the three moments above") ↔ 008 FR-042 ("the three moments of Principle I"), 001 FR-012 (four) | The hand-confirm moment was added, the count was not | Say "the moments above" in both. Constitution PATCH |
| Y-17 ✅ F-07, **decided 2026-12-28** as suggested | 008 US6 scenario 1 (manual schedule «مش قابل للتعديل») ↔ Constitution XVI, ST-034 (every channel's fee is editable by the admin) | A founder decision from 21 Dec reads as fixed after Principle XVI | Owner decision (new, see §13). Suggested: default «زي المتجر», and the admin may change it |
| Y-18 ✅ | 007 US1 scenario 2 (stock reserved at confirmation) ↔ 001 FR-011, FR-015 (confirmation can come up to 3 days later) | No rule when the shopper confirms and the stock is gone. 003 has one for imports only | 007 Edge Cases: "confirmed with no stock → the order is confirmed and marked «مفيش مخزون كفاية», and the merchant chooses to wait or cancel". Whether the fee is kept follows Principle I |
| Y-19 ✅ | 003 US5 scenario 8, FR-020 («Odoo هو المرجع») ↔ 003 FR-022 (one stock pool here); 005 and 002 FR-010 do not mention it; the design asks «مين ماسك الحسابات» | If Odoo holds the stock or the books, our stock pool and posting rules have no stated behaviour (this is X-21) | 002 FR-010: Accounting is "ours" or "outside (connected)". 003 FR-022: except when the stock owner is Odoo. 005: with outside books, entries are exported, not posted |
| Y-20 ✅ | 010 US2 scenario 4 (contract ends → "read-only") ↔ 002 FR-003 (no such account status) | It is not clear what happens to the storefront, waiting orders and the wallet | 010: "read-only" closes modules one by one (FR-012, FR-014), and the account stays «شغال». Say the same for «متوقف مؤقتًا» |
| Y-21 ✅ | 010 FR-020, FR-032 (business type, market, one profile per company) ↔ 002 Tenant entity and US1 (none of the three) | The company record and the create flow miss the fields that decide every setting | Add market, business type and profile to the 002 entity and to US1 scenario 1 |
| Y-22 ✅ | Constitution XVI and 010 FR-003 (every rule is in the catalogue) ↔ settings named in specs with no row: see the list in §12 | They will be written in code | Add the rows, from ST-157 |
| Y-23 ✅ | 010 Edge Cases ("a setting without a default cannot be published") ↔ ST-075, ST-084, ST-098, ST-099, ST-103, ST-106, ST-120 | Their default is text like "set by company", not a value | Give each a real starting value, or «من غير حد» |
| Y-24 ✅ | ST-054 "store setting" ↔ 001 C2 (default «مش بيدفع حاجة») · ST-088 no length ↔ 008 US2 (7 days) · ST-094 = 0 ↔ 007 US2 (example 2%) · ST-109 leaves out manual, marketplace and POS ↔ 006 FR-011 · ST-112 "market rule" ↔ 006 FR-007 | The catalogue says less than the spec, or something else | Copy the spec value into the row. For ST-094, choose 0 or 2% and use it in both |
| Y-25 ✅ | 010 FR-020 (levels) ↔ ST-099 (level "warehouse"), ST-082 and ST-092 (level "product"), ST-132 (per connection, but the row says company) | Levels that are not in the model | Say in 010 FR-020 that some values live on a record (product, warehouse, connection), or move them out of the catalogue |

### 11d. LOW

| ID | Evidence | Proposed fix |
|---|---|---|
| Y-26 ✅ | 008 FR-046 asks for a registered business on sales-agent orders too. Constitution I asks for it on B2B only. It also says «عميل تجاري», and §4 says «عميل جملة» | Say in 008 that the wider rule is on purpose, or limit it to B2B. Use one term |
| Y-27 ✅ | 001 Customer entity ("created only on confirmation or reveal") ↔ 010 FR-070, FR-072 (visible modes, hand confirm) and card orders | "created when the order passes its charge moment" |
| Y-28 ✅ | Specs 002–009 name constitution v1.1.0 or v1.1.1. It is now v2.0.0 | Update the headers and add Principle XVI |
| Y-29 ✅ | 009 calls «شركة شحن» an industry template. 002 FR-032 does not list it | Add it to 002 FR-032 as P3 |
| Y-30 ✅ | ST-053 (reviews) has only "001" as source, and 001 has no requirement for reviews. ST-042 names a principle, not a requirement | Add the FR, or fix the source |

**Totals:** 1 CRITICAL · 11 HIGH · 13 MEDIUM · 5 LOW = 30 new. **After the fixes:** 27 closed, 3 waiting (Y-07, Y-09, Y-17). Open from before: 4, all waiting for a decision.

## 12. Settings named in the specs with no catalogue row (Y-22)

| Spec | Settings |
|---|---|
| 003 | speed of calls to a self-hosted platform (default 2 per second, FR-027); WhatsApp confirmation for imported cash orders, per connection (FR-024) |
| 004 | rows in the builder preview (1,000); the row limit before a report moves to the background (FR-041) |
| 005 | a back-dated document in a closed period: next open period, or reopen |
| 006 | platform billing cycle (monthly or per top-up); correction of non-financial fields |
| 007 | negative stock per warehouse; costing method; which warehouse fulfils an order; policy for sold units after landed cost |
| 009 | «موافقة المندوب على التوصيل» (US1); «فصل الفروع» (FR-001); forced update and kill switch (FR-050) |
| 002 | how long cancelled-order data and delivery photos are kept (waits for L-04) |

**Done 2026-12-22:** 14 rows added, ST-157 to ST-170. Each has a default, a level, who may change it and its source. The catalogue now has 170 rows. Only the retention times still have no row, because they wait for L-04.

Rows with no value in any spec or design got a sample value, marked «sample» in the catalogue where it is money or time. The owner can change them at any time: ST-075 (5,000 cm³ per kg), ST-084 (no credit until it is set for the customer), ST-099 (off until set), ST-103 (50,000 ج.م), ST-106 (3 days), ST-120 (8 hours for support, 90 days for an implementer), ST-167 (the difference goes to cost of goods sold).

## 13. Decisions that block `/speckit-plan`

IDs are from [open-items.md](open-items.md). They belong to the project owner and are not decided here.

**Decided by the owner on 2026-12-22:**

| Decision | Answer | Written in |
|---|---|---|
| A-02 (X-07) | The storefront is its own record. A company has one or more, each linked to a legal entity, a branch and a stock source | 002 FR-005; 001 and 008 entities; 010 FR-020 |
| A-03 (X-08) | One agent record with roles, one custody account, one app | 002 FR-006; 005 FR-021; 008 FR-020, FR-022, FR-024; 009 FR-050, FR-070, FR-071, SC-004 |
| G-08 (X-18) | The audit log stores a reference, never the personal data | 002 FR-027, SC-006 |
| A-05 (Y-12) | First slice: storefront, product, order and wallet, after 002 with 010 | 001 "First build slice" |

**Still open:**

| Decision | Blocks the plan of | Why |
|---|---|---|
| A-04 goods with the courier (**decided 2026-12-28**: 007 FR-002) | 005, 007, 009 | Stock and cost entries |
| G-09 deposits and early-payment discount (**decided 2026-12-28**: 005 FR-024) | 005 | Only if they are in the first version |
| A-01 reporting database (**decided 2026-12-28**: a nightly copy, 004 FR-041) | 004 | The 5-second promise |
| F-01 one wallet per currency (**decided 2026-12-28**) | 005 | The wallet key. Cheap to support from the start |

The others do not block planning. L-01 to L-07 block launch or a market. F-02 to F-05 and G-01 to G-06 block a feature or a promise to a client.

**New questions**, added to open-items.md on 2026-12-22:

| ID | Question | Blocks the plan of |
|---|---|---|
| F-06 (Y-07), **decided 2026-12-28** | Does the debt limit cover sales-agent, B2B and marketplace orders? | 008 |
| F-07 (Y-17), **decided 2026-12-28** | May the admin change the manual-order fee, or does it always follow the store? | 008 |
| L-08 (Y-09) | An invoice issued before delivery: when do sales and cost post? | 005, 006 |
| F-08 (Y-04, Y-16) | A wording PATCH to the constitution: "three moments" → "the moments above", and Support added to the module list. **Done in v2.1.0, 2026-12-28** | nothing |
| F-09, **decided 2026-12-28** | An agent with both roles: is the monthly price counted in one service or in both? | 008 |

## 14. Constitution check with 010 included

After the fixes of 2026-12-22.

| Principle | Result | Still open |
|---|---|---|
| I | ✅ (was ❌, Y-01) | F-08 wording |
| II | ✅ | F-06 was decided |
| III, IV, V, VI, VII, VIII, IX, X, XIII, XIV | ✅ | — |
| XI | ✅ | F-08 wording |
| XII | ⚠️ | L-08 (A-04 was decided) |
| XV | ✅ | A-01 was decided |
| XVI | ✅ | F-07 was decided |

## 15. Spec edits made

**First, the valid GLM comments** (asked for by the owner):

- **004 FR-037:** cost of goods sold and gross margin % added (D12-01).
- **005 FR-011:** courier change money (FL-03) and exchange price difference (FL-05) added.
- **009 SC-004:** custody now counts change money and approved shortages (FL-03).
- **001, 002, 003, 004, 006, 008, 009, 010:** numbers in the requirements now name their setting. No default changed. Specs now name 54 settings, up from 23.
- **008:** the fee requirements (FR-040 to FR-049) moved after FR-030, so the order follows the numbers. No ID or meaning changed (DR-05).

**Then, the fixes of §11 that need no decision** (approved by the owner on 2026-12-22):

| Spec | What changed |
|---|---|
| 001 | Edit after confirmation keeps the fee; shipping rule; customer record; FR-078 reviews (new); SC-066 in scenarios.md |
| 002 | One list of services with what each needs (FR-010); closed services in search; accounting entries continue; sandbox data and packages; company fields; paused account; «شركة شحن» template |
| 003 | Two names for the two Paymob uses; Odoo as owner of the stock |
| 004 | Confirmed order and confirmation rate defined |
| 005 | Top-up entry with the payment fee; shortage and extra cash; 3 more events; FR-014 outside books (new) |
| 006, 007 | Setting references; an order confirmed with no stock |
| 008 | One order-state table for 001, 008 and 009 (FR-002); «عميل جملة» |
| 009 | One notification matrix; delivered offline after a cancellation |
| 010 | The blocked settings pair; contract end; record-level values; 14 new catalogue rows and 18 corrected |

**Last, the four decisions of §13.** They add 002 FR-005 and FR-006, and the section "First build slice" in 001.

Requirements are now 358 (new: 001 FR-078, 002 FR-005 and FR-006, 005 FR-014). The constitution was not changed.

## 16. Verdict

**002 with 010 is ready for `/speckit-plan`.**

- No CRITICAL finding is open.
- The four decisions that blocked it are made and written in the specs (§13).
- The only known contradiction left between specs is Y-09. It waits for the accountant (L-08) and does not touch 002 or 010. Y-07 and Y-17 were decided on 2026-12-28.

**Order of planning:** 002 with 010 → the first slice (001) → 005 → 006 → 003 → 004 → 007 → 008 → 009.

The first slice needs no more decisions. Its order table uses the store and manual channels only, so F-06 does not block it. F-07 changes only a setting of the manual channel. F-01 does not block it either, because the wallet record carries its currency.

**Before each later plan:**

| Plan | Decide first |
|---|---|
| 005 | L-08 (the others were decided on 2026-12-28) |
| 006 | L-08 |
| 003 | — |
| 004 | nothing (A-01 was decided on 2026-12-28) |
| 007 | nothing (A-04 was decided on 2026-12-28) |
| 008 | nothing (F-06, F-07 and F-09 were decided on 2026-12-28) |
| 009 | nothing (A-04 was decided on 2026-12-28) |

**For the next design round** (the specs are right, the drawings need a small change):

- RP-08: the cost of goods sold formula, and the confirmation-rate note.
- SH-07: the state «الخدمة دي مش شغالة عندك» shows only for a service set to «تبان ومقفولة».
- New states to draw: an order confirmed with no stock, «حصل تعارض» for a late offline delivery, and the blocked save for ST-016.
- The storefront list and picker for a company with more than one store (002 FR-005), and the line «بيانات عميل · اتغيّرت» in the audit trail (002 FR-027). Check first if either is already drawn.

## 17. Completeness review of specs and designs (2026-12-23)

**Question from the owner:** is everything in business and design complete, checked and reviewed?

**Answer: no.** The screen set is almost complete, and 002 with 010 is ready to build. The gaps below remain. None of them changes a constitution rule.

**Base:** commit `dac31fd`. The numbers in §17a are from that commit. The spec branch of 2026-12-23 was merged later the same day (§17e). It added 002 FR-007, FR-008 and ST-177, so the catalogue now has 177 settings.

### 17a. What was checked, and how

| Check | Result | How |
|---|---|---|
| Requirement and setting IDs | 358 requirements, 176 settings. No duplicate, no broken reference | Script |
| Tasks of 002 and 010 | Every requirement has a task. No task mentions these success criteria: 002 SC-002 and SC-006, 010 SC-003, SC-005, SC-006 and SC-007 | Script |
| Screens listed in specs 002–009 | 156 of 156 have a drawing | Script and reading |
| All 468 screens | No «اشتراك», no text under 13 px set inline, no image without alt text, no automatic dark theme | Script on the text and HTML |
| The 9 blocked scenarios of round 4 | All 9 are drawn now: SC-044, 061, 072, 079, 086, 089, 094, 095, 096 | Text evidence |
| Drawings against the current rules | 6 contradictions (§17b) | Reading |

**Not checked:**

- About 6 screens were viewed by eye in this review. The other screens were checked by their text and HTML only. The browser measurement of all 468 is the one in [retest-round11.md](duet/retest-round11.md) and was not repeated.
- The 72 partial scenarios in [scenarios.md](001-design-baseline/scenarios.md) were not scored again.
- The stage 1 code on `claude/angry-golick-95c318` was not reviewed or run.

### 17b. Drawings that contradict the rules

The specs are right in all six. The fix is in [Duet message 14](duet/14-completeness-fixes.md).

| ID | Severity | Screen | Drawn | Rule | Fix |
|---|---|---|---|---|---|
| Z-01 | HIGH | ER-01 (file 14), IV-10 (file 7), IV-11 (file 10) | 103.23 leaves the wallet when the service is turned on. The services of December (1,140) were taken on 1 December | The charge on the 1st is for the month that ended. Nothing is taken when a service is turned on (002 FR-011a, S-05) | R12-01 to R12-03 |
| Z-02 | MEDIUM | "WhatsApp messages" and "Mobile A" (file 6) | The 6 hours are fixed for all stores and never change | It is a setting that the platform admin controls (ST-018) | R12-04 |
| Z-03 | MEDIUM | SL-16 (file 7) | The type of the storefront schedule can be changed. The charge text has three moments | The type is always tiered fixed fee (008 FR-040). There are four moments (001 FR-012) | R12-05 |
| Z-04 | MEDIUM | RP-08 (file 12) | Cost of goods = opening stock + purchases − closing stock. The confirmation rate leaves out orders revealed or confirmed by hand | 004 FR-037 and FR-030 | R12-06 |
| Z-05 | LOW | PA-07 (file 7) | The 12 groups add up to 140 settings | The catalogue has 197 since 2026-12-28 (176 at the time of the check) | R12-07 |
| Z-06 | LOW | FN-01, FN-14 (file 10), RP-03 (file 12) | The numbers on the chart axis are cut | They must be readable | R12-08 |

**Z-01 comes first.** The tasks of 002 tell the developer to build the services screen from ER-01. ER-01 was fixed with round 12, in `main` since 30 December. The rule is 002 FR-011a.

### 17c. States with no drawing

| ID | State | Rule | Fix |
|---|---|---|---|
| Z-07 | An order is confirmed after its stock ran out: «مفيش مخزون كفاية» | 007 Edge Cases, 003 Edge Cases | R12-09 |
| Z-08 | «حصل تعارض»: delivered offline after the order was cancelled | 009 Edge Cases | R12-10 |
| Z-09 | The save is blocked: WhatsApp confirmation off while customer data is «مخفي» | 010 Edge Cases, ST-016 | R12-11 |
| Z-10 | More than one storefront: the owner's list, adding one, the picker and the filter | 002 FR-005 | R12-12 |
| Z-11 | The setting for days in «موقوف لعدم الرصيد» | ST-176 | R12-13 |
| Z-12 | The owner exports all the company's data | 002 FR-007, ST-177 | R12-14 |

SH-07 also shows a closed service in the search results. This was already known (§16) and is R12-15.

### 17d. Rules, contents and choices missing from the specs

They wait for an answer in [open-items.md](open-items.md). Where the business is not clear, the suggestion is a setting that the platform admin controls. No setting was added to the catalogue yet, because a new row needs the owner's answer first.

| ID | Severity | Missing | Where it shows | Open item |
|---|---|---|---|---|
| Z-13 | HIGH | Deleting a shopper's data. The store's privacy page promises it within 30 days through WhatsApp, and no requirement, screen or setting does it | File 5, privacy page | G-10, **decided on 2026-12-27**: 001 FR-081, ST-183 |
| Z-14 | HIGH | A shopper asks for a return or an exchange: how it arrives, until when, who approves, how the money goes back. 009 FR-022 has only the shipment | File 5, «اطلب استبدال على واتساب» | G-11, **decided 2026-12-28**: 001 FR-084, ST-186 to ST-189 |
| Z-15 | HIGH | The shared WhatsApp number is limited, blocked or down. Confirmation stops for every store | 001 Assumptions, 003 FR-013 | G-12, **decided on 2026-12-27**: 001 FR-080, ST-181, ST-182 |
| Z-16 | HIGH | The text of the terms of use, and the list of goods that may not be sold | Sign-up asks for consent to «شروط الاستخدام» | L-10 |
| Z-17 | MEDIUM | How stock and reservation work in a store without the service «المخزون والمشتريات» | 002 FR-010 | F-11, **decided on 2026-12-27**: quantities work in the store, with the switch ST-178 |
| Z-18 | MEDIUM | An unpaid card order that becomes cash on delivery: does confirmation start, and when is the fee taken? Known as B-21, but it was in no open list | 001 A2, ST-142 | F-10, **decided on 2026-12-27**: the admin chooses, ST-180 |
| Z-19 | MEDIUM | The real prices. All fees and prices in the specs are samples | ST-037 and the fee tiers | F-12 |
| Z-20 | MEDIUM | An accountant has to confirm the withholding tax rates and the default time of each invoice | 005 FR-061, 006 FR-011 | L-09 |
| Z-21 | LOW | Which SMS provider | 003, "one Egyptian provider" | F-13, **decided 2026-12-28**: many providers, 003 FR-018 |

### 17e. State of the work on 2026-12-23

| ID | Finding | What to do |
|---|---|---|
| Z-22 | The spec fixes for 002 and 010 and the stage 1 code are both in `main` since 2026-12-23. The task files use the new numbers | **Checked on 2026-12-24, updated on 2026-12-28**: 44 of 46 stage 1 tasks are done and ticked, and 2 wait for the server. The list is in [002 tasks](002-erp-foundation/tasks.md#what-is-still-open-in-stage-1) |
| Z-23 | Only 002 and 010 have a plan and tasks. 003–009 have a spec only. The first slice got its plan on 2026-12-28 ([013](013-first-slice/plan.md)) | Follow the order in §16 |
| Z-24 | The 100 scenarios were last scored on round 4 (187 screens) | Score them again after message 14 is accepted |
| Z-25 | Old status texts: 001 `spec.md` header, `scenarios.md`, `checklists/design-quality.md`, README, and the design spec `.docx` / `.pdf` (457 screens) | README, `scenarios.md` and the checklist now carry a note. The `.docx` / `.pdf` is R12-16 |

`origin/claude/fervent-sagan-2ux7df` is also not merged, and it does not need to be. Its two topics, the delivery code with no network and card payments at the door, are already in `main` in a newer form (009 FR-065a, 005 FR-032).

### 17f. Change to §16

- 002 with 010 has its plan and tasks. The next step is building, not `/speckit-plan`.
- The first slice needed one answer: F-11. The owner agreed to the suggested one on 2026-12-27. It adds one switch to the slice, ST-178.
- F-10 was needed before card payment is planned. It was decided on 2026-12-27 (ST-180). The slice does not have card payment.
- 009 needed G-11 as well, for the exchange and the return that a shopper asks for. It was decided on 2026-12-28 (001 FR-084).
- Before the first real merchant: L-09, L-10 and F-12, with the items already listed as «أول تاجر حقيقي».

## 18. Completeness review (2026-12-28)

**Question from the owner:** is all the business written, and are the UI/UX and database designs done?

**Answer: no.** Every feature has a spec. The screens are drawn, but fixes are still open. The database is designed for 3 of the 13 features.

**Base:** `main` at `b182898`. The drawings are from `origin/duet/round-12-fixes` (`14af5e0`), which is not merged.

### 18a. What was checked

| Check | Result | How |
|---|---|---|
| Requirements and settings | 441 requirements in 13 specs, 204 settings. No duplicate ID. No broken reference of the form "NNN FR-xxx" | Script |
| Plans, tasks and data models | 002, 010 and 013 only (120 of the 441 requirements) | Script |
| Tables of the first slice | 33 trial tables. Every column is in the written models. 39 of 39 rules pass, and 100 of 100 pieces are sold in the race | Run on a new LocalDB instance |
| All 474 boards | 1 is cut (R12G-02). No icon button without a name, no image without alt text | Measured in Chromium |
| Text contrast on the boards | One button cannot be seen (V-04). The blue links in file 1 are already in R15-11 | Measured, text on plain colours only |

**Not checked:** the 100 scenarios were not scored again, the messages 15 to 17 were not compared with the drawings item by item, and the contrast of text on pictures was not measured.

### 18b. New findings

| ID | Severity | Finding | What to do |
|---|---|---|---|
| V-01 | HIGH | The rest of 001 has no plan and no tasks. After the slice, the build order goes to 005. No task names 001 FR-004, FR-032, FR-033, FR-042, FR-044, FR-050, FR-052, FR-056, FR-073, FR-076, FR-078, FR-081, FR-084, FR-085 or FR-086. FR-080 has only a part, T351. FR-032, FR-073, FR-080 and FR-081 are needed before the first real merchant | Make a feature for "the rest of the store and the platform admin", and put it in the build order before the first real merchant. **Spec and [plan](014-store-launch/plan.md) and [tasks](014-store-launch/tasks.md) written the same day (014).** The build is still missing |
| V-02 | HIGH | A merchant who signs up alone: 001 User Story 6 has the eight steps, and file 4 has the screens. There is no numbered requirement and no task. In 002 a company is created by the admin | Write the requirements, with a setting that opens and closes self sign-up. Then add it to the feature of V-01. **Written: 014 FR-001 to FR-014** |
| V-03 | MEDIUM | ST-198 to ST-204 were added with 013. They are in no Duet message. R12-07 and message 15 still say 197, and the total is 204: confirmation 27, fees 21, store 20 | Add them to message 15 before it is sent. **Written in message 18 instead (R16-30), with ST-205 to ST-244. The total is 244** |
| V-04 | MEDIUM | IN-06 (file 11): in the bar of the selected rows, «تجاهل» is black on black. It is in no message | Add it to message 17 |
| V-05 | MEDIUM | «الدعم والشكاوى» can be turned on for 200 ج.م a month in ER-01, as customer complaints for a store. Its only requirement (009 FR-091) and its only screen (OP-24) are P3 and for a shipping company | Keep it closed until it is built. Decide if a store needs it, and write that requirement |
| V-06 | MEDIUM | Round 12 was delivered and retested, but the reports are not committed: two worktrees have a different `retest-round12.md`. `main` still says that message 14 was not sent | Keep the newer one (`reverent-kepler-97d410`), fix R12G-01 to R12G-04, and merge. **Done: merged on 30 December, and the report is [retest-round12.md](duet/retest-round12.md)** |
| V-07 | LOW | README and the plans of 002 and 010 name constitution v2.0.0. It is v2.1.0. `design-quality.md` still has the failures of round 4 | The version was updated with v2.2.0. `design-quality.md` is still open |

## 19. Analysis of the store launch, 014 (2026-12-28)

`/speckit-analyze` on [014](014-store-launch/spec.md), at `f03b23e`. 64 requirements and 139 tasks. Every requirement had a task, and 23 findings came out: 2 critical, 7 high, 10 medium, 4 low. 20 were fixed the same day. The owner decided the other three on 28 December, and took each suggestion.

| ID | Severity | Finding | State |
|---|---|---|---|
| D1 | CRITICAL | Numbers of the business with no setting | Fixed: ST-238 to ST-242 |
| D2 | CRITICAL | FR-055 keeps the messages of a closed store. Principle VI says none | **Decided** (F-27): constitution v2.2.0, 001 FR-042 |
| D3 | HIGH | An order over the limits can stay forever, and the plan marked Principle IV as passed | **Decided** (F-26): 013 US3.8, FR-018 and T350 |
| I1 | HIGH | The deletion of a blocked shopper could never end | Fixed: launch-flows §6 |
| I2 | HIGH | Cleaning one cancelled order by the phone would empty the other orders of the shopper | Fixed: an eraser works for a shopper or for one order |
| I3 | HIGH | The plan said that all screens are drawn. 13 are missing, and no task waited for them | Fixed: plan, and a table in the tasks |
| U1 | HIGH | A person with an account could not open a company | Fixed: `/api/me/companies`, `User.CompanyLimit` |
| U2 | HIGH | The merchant could edit the list of tracking sites that protects shoppers | Fixed: ST-219 |
| E1 | HIGH | 10 fields added to older tables were in no task | Fixed: T414, T424, T489, T502, T517 |
| D4 | MEDIUM | The build order differs from the constitution | **Decided** (F-28): constitution v2.2.0 |
| I4 | MEDIUM | Release A used ST-234 before it was loaded | Fixed: T462 |
| I5 | MEDIUM | The 80 trial cases had no place in most stories | Fixed: a rule in the tasks, and T538 |
| I6 | MEDIUM | SC-004 did not agree with ST-045 | Fixed: SC-004 |
| U3 | MEDIUM | A late card payment, when the code has no use left | Fixed: ST-244 |
| U4 | MEDIUM | What stops while a document is missing | Fixed: ST-243, launch-flows §2 |
| E2 | MEDIUM | Changing the country had no flow | Fixed: launch-flows §2, T437 |
| E3 | MEDIUM | The warning on a manual order was tested and never built | Fixed: T451 |
| E4 | MEDIUM | No test for a new version of the terms, documents, forbidden goods and export limits | Fixed: scenarios 68, 71, 72, 78, and their tests |
| A1 | MEDIUM | The number at its limit for the day | Fixed: ST-240, launch-flows §7 |
| I7 | LOW | FR-053 named the wrong setting | Fixed: ST-228 |
| I8 | LOW | The wording of 008 waited for F-24 with no reason | Fixed: T539, T481 |
| U5 | LOW | Nobody told the people who left a phone for a closed market | Fixed: T432 |
| U6 | LOW | The list of new permissions was not complete | Fixed: FR-111 |
