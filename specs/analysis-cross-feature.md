# Cross-Feature Analysis: Features 001–009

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

## 1. Verdict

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
| 001 design baseline | 11 | 53 | 9 | 435 drawn (all files, on `main`) | 3 (C4, C5, C6) |
| 002 ERP foundation | 7 | 37 | 6 | 22 | 0 |
| 003 integrations hub | 6 | 28 | 7 | 18 | 0 |
| 004 reporting & analytics | 5 | 25 | 5 | 11 | 0 |
| 005 accounting | 7 | 27 | 5 | 18 | 0 |
| 006 invoicing, tax & charges | 5 | 17 | 4 | 12 | 0 (VAT on fees is C5) |
| 007 purchasing, inventory & vendors | 6 | 17 | 4 | 15 | 0 |
| 008 sales channels & agents | 7 | 30 | 7 | 22 | 0 |
| 009 delivery agents & branches | 8 | 67 | 8 | 38 | 0 |
| 010 configuration engine | 8 | 53 | 9 | 9 | 0 (2 legal checks) |
| **Total** | **70** | **354** | **64** | | |

*Counted again on 2026-12-22. Findings in §3 were written before 009 and 010 were finished; run `/speckit-analyze` again on all ten features before `/speckit-plan`.*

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
| X-16 | MEDIUM | Returns scattered | D17 (refusal setting); Accurate return types (ACC-07, 6 options); 008 FR-018; 006 credit notes; 005 refunds; 007 restock | No single returns flow. | 009 owns the physical return (reasons, who pays, manifest); 006 owns the documents; 007 owns restock and inspection. A «المرتجعات» hub screen in the delivery module. |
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
3. ~~Finish 009.~~ Done. Re-run this analysis with 009 and 010 included.
4. `/speckit-clarify` per feature, then `/speckit-plan` starting with 002.
