# Specification Analysis Report: Platform Design Baseline (round 4)

**Date**: 2026-12-17 · **Artifacts**:
- `.specify/memory/constitution.md` v1.0.0
- [spec.md](spec.md)
- [scenarios.md](scenarios.md)
- 7 design files (187 screens) and the Claude Duet spec (docx/pdf)

**Method**: three parallel reviews:
- business and flows: [reports/round4_business.md](reports/round4_business.md)
- visual design and typography: [reports/design_audit.md](reports/design_audit.md)
- 100 scenarios traced to screens

Key quotes were then checked again against the source HTML. No `plan.md` or `tasks.md` exists yet (design phase), so task-coverage passes are skipped.

## Verdict

**Not ready for the BRD or `/speckit-plan` yet.**
- **What's ready:** the screen inventory is complete enough. All 100 scenarios have screens for their main path, and the visual design is strong (8/10). Colours pass WCAG AA, and the tokens are identical across all files.
- **What blocks it:**
  - 4 CRITICAL constitution conflicts;
  - the round-3 change requests barely applied (9 of 106 done);
  - sample data that contradicts itself;
  - an export bug that hides the brand fonts.

**Round 4 vs round 3:**
- Screen count unchanged (187).
- File 1 unchanged.
- The other files changed only 10–89 text lines each: glossary fixes, renumbered frame headers, unique top-up references, a COD switch on the old payments screen, a "customer voice" block, and 6 spec paragraphs.
- Count of round-3 items: Done 9 · Partial 15 · Missing 81 · Wrong 1.

## Findings

| ID | Category | Severity | Location(s) | Summary | Recommendation |
|----|----------|----------|-------------|---------|----------------|
| C1 | Constitution III | CRITICAL | F7 "Integration settings and customer data"; F7 "Abuse cases" | Unconfirmed #10489 shows «م●●●● ع●●●» and «010 ●●●● 1234»; an abuse case shows «011 ●●●● 0042» | Show «مخفي» + governorate · city only (R1-1) |
| C2 | Constitution IV | CRITICAL | F2 "Order placed · fix number…"; F3 (no state); F5 tracking | Undeliverable message: no timer, the merchant can't see the number, so the order gets stuck. Shopper is told «المتجر هيكلمك» | Apply D16 everywhere (R1-2) |
| C3 | Constitution VI | CRITICAL | F1 StatusBadge note; F3/F4/F6; spec | «لسه بيجهّز» missing; F1 says the platform can close a store; no merchant «قيد المراجعة» banner | Status table (R1-3) |
| C4 | Constitution I | CRITICAL | F7 ledger, audit log, approvals (#20931); F3 ledger | Fee refunded on a returned order; #10488 charged 15 on 498 (should be 5); fee bases 860/1,120 wrong | R1-5, R5-2 sheet |
| C5 | Inconsistency | HIGH | F5 "Shipping and returns" vs terms, tracking, WhatsApp | Refusal at the door: «مش هتدفع غير الشحن» vs «مش بيتحصّل منك أي مبلغ» | D17 setting (R1-4) |
| C6 | Inconsistency | HIGH | all files | Sample data: owner هالة vs كريم; staff = customer (مصطفى عادل, 012 1100 2299); 3 prices per product; #10484 = 949/999/1,120; free shipping 1,500 vs #10461 paying shipping; «≈ 45» should be ≈ 50 | One sheet (R5-2) |
| C7 | Export defect | HIGH | F2, F4, F5 storefront frames (132 attributes) | `--font-display:Alexandria,"IBM Plex Sans Arabic"` inside `style="…"` breaks the attribute: brand fonts and radius never show | R3-1, then re-review the brand look |
| C8 | Constitution X | HIGH | 6 shared classes + 417 inline usages | Text at 11–12 px (bottom nav, consent line, WhatsApp time, chart labels) | 13 px floor (R3-2) |
| C9 | Constitution X | HIGH | `.btn-sm` | 44 px only when an inline `width:390px` is present → 36 px on real phones | R3-3 |
| C10 | Constitution VIII | HIGH | F7 "Fee save and simulation"; F7 "Abuse cases" | Fee change has no reason; closing a case has no reason dialog; no multi-store/device signal | R6-2, R6-3 |
| C11 | Inconsistency | HIGH | F6 old screens | Old payment, team matrix, desktop products (8) and editor still sit next to the new ones | Remove (R5-1) |
| C12 | Accessibility | MEDIUM | sidebars, toast, bulk bar, error inputs | Focus ring invisible (1.0:1); `all:unset` removes focus | Two-tone ring (R3-4) |
| C13 | Platform constraint | MEDIUM | F7 System health, merchants list, move dialog | «410 من 1,000» connections; no database filter; no 10 GB warning for dedicated databases; store "read only" during a move | R6-1 |
| C14 | Visual | MEDIUM | F7 vs F3/F6 | Admin chrome #16181d vs merchant #1a1815 (1.00:1): the two look the same | R3-6 |
| C15 | Performance | MEDIUM | all pages | 6 font families / 18 weights through `<link>` + `@import` | R3-7 |
| C16 | Design-system drift | MEDIUM | all files | 0 uses of spacing tokens; 15 px used about 1,150× off-scale; 8/12 px radius off-scale; 2 Switch components | R3-8 |
| C17 | Coverage | MEDIUM | F2/F5 | Missing: cart coupons, desktop city search, English pages, Saudi order placed, filtered-empty, search results, tracking texts for cancel, auto-cancel, paused and undelivered | R4-x |
| C18 | Terminology | LOW | F1, F3, F5 | «بانتظار/مستني», «بلا رد/من غير رد»; masculine forms on a neutral store; «امسح الفلاتر» listed as neutral | R3-11, R5-2 |
| C19 | Data/time | LOW | F1, F5, F7 | «الخميس 18 ديسمبر» (it's a Friday); 24-hour times in WhatsApp; events after "now" | R5-2 |
| C20 | Spec drift | MEDIUM | spec | 163 screens / nine admin screens / C1–C8; 4 statuses; 9 templates instead of 18; "connections" | R5-7 |

## Coverage summary (requirements → screens)

| Area | FRs | Fully drawn and consistent | Drawn with gaps | Missing |
|---|---|---|---|---|
| Storefront and checkout | FR-001–008 | FR-001, FR-002, FR-005 | FR-003, FR-004, FR-006, FR-007, FR-008 | – |
| Confirmation and fees | FR-010–016 | FR-011, FR-014, FR-015 | FR-010, FR-012, FR-013 | FR-016 (D16) |
| Wallet | FR-020–023 | FR-020, FR-021 | FR-022, FR-023 | – |
| Orders and shipping | FR-030–033 | FR-031, FR-033 | FR-030, FR-032 | – |
| Settings and team | FR-040–044 | FR-040, FR-044 | FR-041, FR-042, FR-043 | – |
| Platform admin | FR-050–056 | FR-051 | FR-050, FR-052, FR-053, FR-054, FR-055, FR-056 | – |

Success criteria at risk on the current designs:
- SC-003 (zero data exposure): fails on C1.
- SC-004 (one fee, ledger reconciles): fails on C4 and C6.
- SC-008 (accessibility): fails on C8, C9 and C12.
- SC-009 (zero contradictions): fails on C6 and C11.

## Metrics

- Screens: 187.
- Scenarios: 100. ✅ 19 · ⚠️ 72 · ❌ 9.
- Round-3 change items: 106. Done 9 · Partial 15 · Missing 81 · Wrong 1.
- Findings: CRITICAL 4 · HIGH 7 · MEDIUM 7 · LOW 2.
- Open clarifications: C1 (D16) and C2 (D17), defaults proposed. C3–C5 open (manual orders, legal). *Update 2026-12-21: C1, C2 approved 2026-12-17; C3 resolved 2026-12-21 (storefront tiers at creation); C4, C5 and new C6 (cross-store blocklist sharing) stay open for legal review.*
- New assumptions introduced in the round-5 prompts (founder to confirm):
  - **A1:** after confirmation the fee never changes, even if an edit moves the order to another tier.
  - **A2:** an unpaid card order expires after 30 minutes and is offered as COD.
  - **A3:** WhatsApp messages follow the store's voice setting.

## Next actions

1. Founder confirms D16, D17 and A1–A3.
2. Send [duet-prompts.md](duet-prompts.md) R5-1 → R5-7, one message each, and check every reply's ID table.
3. Re-export and re-run this analysis. Gate: 0 CRITICAL, 0 HIGH, all 100 scenarios ✅.
4. Then write the BRD from spec.md + final designs, run `/speckit-clarify`, and split into module features: storefront, confirmation and fees, wallet, shipping, catalog, settings and team, admin.

---

# Round 5 deep analysis: 2026-12-21

**Scope:** what deeper business thinking finds beyond the round-4 findings above (C1–C20, which all stay open until the next export). This round is not a re-check of the screens.

**Inputs:**
- constitution **v1.1.0** (principles XI–XV added);
- the new module specs 002–008, with 009-delivery-agents-branches in progress;
- the Accurate research ([../research/accurate-web-system.md](../research/accurate-web-system.md) and [../research/accurate-courier-app.md](../research/accurate-courier-app.md));
- the round-4 design text (187 screens).

**Companion documents:**
- [../analysis-cross-feature.md](../analysis-cross-feature.md): conflicts between specs 001–009 and the glossary;
- [../ux-information-architecture.md](../ux-information-architecture.md): the one navigation for the whole product.

**ID scheme:**
- **B-xx**: business gaps;
- **E-xx**: ERP-readiness gaps in the current designs;
- **U-xx**: UX simplicity (Principle XIII).

## R5.1 Business gaps (thinking one level deeper)

### Unit economics: fee vs WhatsApp cost

**Data source:** the admin dashboard design (F7 "Dashboard") shows sample numbers:
- 11,960 orders registered, 9,330 confirmed (78%);
- fee revenue 128,940 ج.م, an average of 13.8 ج.م per confirmed order;
- WhatsApp cost 10,113 ج.م, which is 1.08 ج.م per confirmed order and about 0.85 ج.م per registered order.

These are design samples, not market prices. Real Meta per-message prices for Egypt must replace them at plan time.

**Cost model per confirmed order.** Let *c* be the cost of one paid utility message and *r* the confirmation rate.
- Before confirmation, each registered order costs about 1.4 paid messages: the request, plus a reminder for about 40% of orders. Replies inside the open 24-hour window cost nothing.
- After confirmation, each order costs about 2 paid messages: "shipped" and "delivered" are sent days later, outside the window.
- So messages per confirmed order ≈ 1.4 / *r* + 2.

With *c* ≈ 0.28 ج.م (back-solved from the sample):

| Confirmation rate *r* | Paid messages per confirmed order | WhatsApp cost | Share of a 5 ج.م fee | Share of a 15 ج.م fee |
|---|---|---|---|---|
| 78% (sample) | 3.8 | 1.07 ج.م | 21% | 7% |
| 50% | 4.8 | 1.34 ج.م | 27% | 9% |
| 30% (fake-order flood) | 6.7 | 1.87 ج.م | 37% | 12% |
| 0% (attack, per 1,000 fake orders) | 1,400 messages | ≈ 392 ج.م lost per day | no revenue | — |

**Findings:**

| ID | Severity | Finding | Recommendation |
|---|---|---|---|
| B-01 | HIGH ✅ RESOLVED 2026-12-21 | The platform pays for every confirmation message, but earns only on confirmed orders. Fake orders or a weak store (confirmation below 40%) cost the platform money, and the merchant pays nothing. Nothing in 001 or 002 limits this. | Per-store message budget for unconfirmed orders, with checkout velocity limits per phone hash, IP and device. Admin KPI «تكلفة واتساب لكل طلب مؤكد» per store, with an alert when it is above 25% of that store's average fee. A founder policy question: a "cost-recovery" fee when a store's confirmation rate stays below X% for 30 days? |
| B-02 | MEDIUM | Meta bills in USD while fees are in EGP. A devaluation silently cuts the margin. | Admin KPI for cost per message in EGP over time. Fee schedules are already versioned (008 FR-043), so a repricing is a configuration change with 7 days' notice. |
| B-03 | MEDIUM ✅ RESOLVED 2026-12-21 | Who pays the Paymob top-up fee is undefined, and the top-up screen shows no fee line. A 100 ج.م card top-up can lose several percent to fixed plus percentage fees. Principle X says the merchant sees every fee first. | Decide: platform absorbs, or merchant pays. Show «رسوم الدفع» on the top-up screen if the merchant pays. Set a minimum top-up (proposed 200 ج.م). |
| B-04 | LOW | Tier 1 (5 ج.م) carries the highest cost share, and its fee base is under 500. | Keep tier 1, and watch the tier mix in the admin «الرسوم» report (004 FR-032). |

### Wallet edge cases

| ID | Severity | Finding | Recommendation |
|---|---|---|---|
| B-05 | HIGH ✅ RESOLVED 2026-12-21 | **No lower limit for card-only merchants.** Principle II charges card orders even while confirmations are paused. A store that sells only by card never needs to top up, so its debt can grow without limit. | Add a hard floor, proposed −500 (configurable per market). Below it the store gets an in-app «لازم تشحن» block on new card orders, after a warning at −250. This is a system rule, not «قيد المراجعة» (Principle VI says only an admin sets that), so it needs a constitution PATCH. |
| B-06 | HIGH ✅ RESOLVED 2026-12-21 | **Reveal while paused is undefined.** Can a merchant pay to reveal when the balance is below −50? Is the reveal fee checked against the grace limit? | Proposal: reveal needs balance − fee ≥ −50; otherwise «اشحن عشان تكشف». Add the state to the order detail and the reveal ConfirmDialog. |
| B-07 | HIGH | **Top-up reversal and chargeback.** A merchant's bank can reverse a card top-up after the balance is spent. Paymob callbacks can also arrive twice or late, and a Fawry code can be paid after it expires. | Idempotent top-up by gateway reference. A «مستني تأكيد البنك» state. Reversal posts a negative wallet line plus a receivable (005), and a repeat offender goes to admin review. The design shows paid, failed and expired only. |
| B-08 | MEDIUM | **One wallet for what?** It is undefined whether the wallet belongs to the tenant, to each storefront, or to each currency. A tenant with an EGP store and a SAR store needs two balances. | One wallet per tenant per currency, shared by all its storefronts in that currency. Add this to 002 key entities and the constitution PATCH. |
| B-09 | MEDIUM | **Promotional or starter credit.** Any free credit (onboarding, referral, apology) mixes with cash and breaks the 005 FR-023 liability reconciliation. | Promo credit is a separate wallet bucket, spent first and never refundable, with its own posting rule. Detect starter-credit farming (B-15). |
| B-09a | MEDIUM | **Exit and dormancy** (still open as 001 C4). A negative balance at exit is a receivable that needs a write-off rule. A positive balance needs a refund decision, plus «إغلاق الحساب» and data export. | Founder and lawyer decision. Until then the spec states both outcomes as configuration. |

### Fraud and abuse

| ID | Severity | Finding | Recommendation |
|---|---|---|---|
| B-10 | HIGH | **Fake-order floods** by competitors or bots cost the platform (B-01). They also bury real orders in the merchant's list. The admin «حماية التاجر» case type only detects them after the fact. | At checkout: a honeypot field, per-phone-hash and per-IP velocity limits (for example 3 unconfirmed orders per phone per store per day), and a «الرقم ده عنده طلب مستني» message. On D16, an undeliverable number stops further messages to that number. |
| B-11 | HIGH | **Off-platform conversion.** The admin abuse screen already detects a WhatsApp number in product descriptions, and "23 waybills in Bosta with no order on the platform". The merchant side has no prevention. | Block phone numbers and links in product and page text at save time («مش مسموح بأرقام تليفون في الوصف»). Carrier reconciliation: when a carrier adapter reports a waybill with no matching order, it raises an abuse signal. |
| B-12 | CRITICAL ✅ RESOLVED 2026-12-21 | **Cancel-then-re-enter as a manual order.** Cancelling before confirmation is free (Principle I). If manual orders are free or cheaper (001 C3 is still open, 008 FR-042 says "per C3"), the merchant can cancel the storefront order and re-key it manually. This bypasses the whole business model. | Decide C3 now. Recommendation: manual orders use the storefront tier table and are charged at creation. A storefront order cancelled and re-entered within 7 days with the same phone hash is flagged automatically. |
| B-13 | HIGH ✅ RESOLVED 2026-12-21 | **Channel arbitrage.** Agent, B2B and marketplace schedules may be cheaper than the storefront (008 FR-040). A merchant can route retail orders through a self-hosted WooCommerce connector (003 FR-020) or record them as "B2B". | Rules: B2B orders need a registered business customer (tax ID or commercial registry) with credit terms. A marketplace connection needs a domain the tenant does not own as a storefront. Admin detection: share of orders per channel per store compared with peers. Floor proposal: no channel below 50% of the storefront tier for the same base. |
| B-14 | HIGH ✅ RESOLVED 2026-12-21 | **Shopper blocklist vs Principle III.** Merchants need to block serial refusers, but Principle III forbids linking an unconfirmed order to an existing customer profile. | Proposal (needs a constitution PATCH): the merchant blocks only from a confirmed or revealed order. Future orders from that phone hash are matched by the system without showing any digits: «طلب من رقم انت حاظره · مش هيتبعتله تأكيد», with no message sent and no fee. Cross-store sharing of serial refusers stays **NEEDS CLARIFICATION**: it is personal data shared across tenants (PDPL). |
| B-15 | MEDIUM | **Multi-account farming:** a new tenant to escape «قيد المراجعة», or to collect starter credit again. | Link signals at onboarding (owner phone, payment instrument fingerprint from Paymob, device, domain), shown in admin abuse cases (C10 already asks for a "multi-store/device signal"). |
| B-16 | MEDIUM | **Reveal as data harvesting.** Revealing and then cancelling is paid, so it is not fee abuse. It is still a privacy event for the shopper. | The checkout consent line says the store may contact the shopper if they don't reply within 6 hours. Admin signal: reveal-then-cancel rate per store (the «كشف قبل التأكيد 41%» signal already exists; rename it «كشف وبعدين إلغاء»). |
| B-17 | HIGH | **Delivery-agent fraud:** an agent marks «العميل مش بيرد» without calling, or collects cash and marks «رفض». Accurate proves calls by reading the call log, which we rejected (CA-01). | 009 must define the replacement: an in-app call button (logged attempt plus duration through a masked bridge where available), GPS at the attempt, and a WhatsApp message to the shopper, «المندوب حاول يوصلك 2:14 م», with a «محدش جالي» button that opens a case. The shopper's OTP code is required for «اتسلّم» on COD orders above a threshold. |
| B-18 | MEDIUM | **Staff data exfiltration** through exports and reveals. | Export permission, a row limit per export, a watermark (user and time) on exported files, a daily export digest to the owner, and audit (Principle VIII). |

### Card orders: refunds and chargebacks

| ID | Severity | Finding | Recommendation |
|---|---|---|---|
| B-19 | HIGH | No refund state exists. The money sits in the merchant's own gateway (Principle V), so refunds happen there, but our order, the invoice (006) and stock (007) must follow. | Gateway webhook → order «اترجّع فلوسه» (full or partial). An automatic credit note (006). Stock goes back only after the physical return. The fee is kept (Principle I) unless an admin adjusts it. |
| B-20 | MEDIUM | The chargeback policy is undefined: a stolen card leads to a chargeback, and the merchant asks for the fee back. | Written policy: the fee is kept; an admin adjustment is allowed with evidence of a fraud chargeback. Show it in help «الرسوم بترجع إمتى؟». |
| B-21 | MEDIUM | A2 conversion (an unpaid card order becomes COD after 30 minutes): it is undefined whether the converted order starts WhatsApp confirmation and which fee moment applies. | Converted order = a normal COD order: confirmation message, timer and fee on confirmation. Add this to the tracking texts. |

### Multi-store, team permissions, retention, churn

| ID | Severity | Finding | Recommendation |
|---|---|---|---|
| B-22 | HIGH | **Multi-store per merchant.** The designs assume one merchant = one store. With 002 tenants, a second brand is either a new tenant or a second storefront, and the specs don't say which. | A Storefront entity under the tenant (n per tenant), each with its own domain, theme, voice and WhatsApp display name, linked to a company or branch. Store status (Principle VI) is per storefront; tenant status (002 FR-003) is per tenant. The wallet is per tenant per currency (B-08). |
| B-23 | MEDIUM | The team matrix in F6 has 6 permissions × 3 roles. Principle VIII lists separate permissions for reveal, see customer data, cancel, export, see wallet and top up. **Cancel and see-wallet are missing**, and see-data is merged with reveal. | Use the 002 role engine with role templates. Add the 2 missing permissions to the matrix, plus «اتفرّج كأنك…» (preview as role). |
| B-24 | HIGH | **Data retention is undefined** (001 C5): unconfirmed shopper data that is never revealed, WhatsApp logs, reveal logs, agent GPS (CA-10), delivery photos and signatures. Accounting documents also have a legal minimum retention. | Proposal for a lawyer to confirm (Egypt PDPL 151/2020; KSA PDPL): unconfirmed or cancelled shopper data is anonymised after 90 days; GPS after 30 days; proof-of-delivery media after 1 year; accounting documents for the statutory period. Personal fields on posted invoices stay; personal fields in logs are masked. |
| B-25 | MEDIUM | **Merchant churn.** With no subscription, the only lock-in is the wallet balance. Nothing measures activation or churn. | Admin KPIs (004): time to first confirmed order, stores with no top-up in 30 days, stores with a falling confirmation rate, a weekly churn cohort. Exit flow: export my data, close the store, wallet refund (C4), release the domain. |
| B-26 | MEDIUM ✅ RESOLVED 2026-12-21 | **The ERP pricing model contradicts "No subscription".** 002 FR-011 adds plans with limits and an «منتهي الاشتراك» status, while the constitution preamble says "No subscription". | Founder decision. Options: (a) ERP modules billed from the same wallet (per user, per module, per month); (b) subscription for the ERP and pay-per-order for the store; (c) bundled into per-order fees. Recommendation: (a), so there is one wallet and one invoice. Requires a constitution amendment (see cross-feature X-02). |

## R5.2 ERP-readiness gaps in the current 187 screens

The designs are an excellent **store module**, but the shell around them is store-shaped. Before Duet draws any ERP module, these frames must change:

| ID | Severity | Where (file › screen) | Gap | Change needed |
|---|---|---|---|---|
| E-01 | CRITICAL | F6 "Overview, desktop" and all merchant desktop frames | Flat 10-item sidebar (الرئيسية، الطلبات، الشحنات، المنتجات، العملاء، الخصومات، المحفظة، التقارير، تصميم المتجر، الإعدادات); phone bottom bar with 5 items | Module-grouped shell from [ux-information-architecture.md](../ux-information-architecture.md): at most 7 groups per role, collapsible, with disabled modules hidden. The store is one module («المتجر الإلكتروني»). |
| E-02 | CRITICAL | all merchant and admin frames | **No global search or command palette.** 0 occurrences across the 7 files. Principle XIII requires it. | A header search on every frame. Ctrl+K palette screen with grouped results, plus a phone search screen. |
| E-03 | HIGH | all merchant frames | No company/branch/warehouse context, and no scope banner. | Header ScopeSwitcher, hidden when the tenant has one branch, and the «انت شايف فرع المعادي بس» banner. |
| E-04 | HIGH | F6 "Settings and team" | Settings are a single store list of 8 cards. | 3 levels: account settings (company, users and roles, taxes, numbering, templates, integrations, notifications), module settings (inside each module), and implementer-only «إعدادات متقدمة». Search inside settings. |
| E-05 | HIGH | F7 all frames | The admin sidebar has 11 flat, store-centric items. Missing: tenants vs storefronts, modules and plans, partners and implementers, channel fee schedules, the platform's own books («فلوس المنصة»), tax rules, a cross-tenant operations overview of vendors, sales, stores and agents. Its chrome is identical to the merchant chrome (C14). | Admin IA from the UX document. Distinct admin chrome (#102a43). |
| E-06 | HIGH | F3 "Order detail · desktop" | The order is the only "document". ERP needs one document pattern for invoices, POs, bills, journals, manifests, collections and quotations. | Generalise the order detail into DocumentPage: header, status, «الخطوة الجاية», lines, totals, timeline, attachments, approvals bar, related documents. Redraw the order with it. |
| E-07 | HIGH | F3 "Orders · desktop, filters and bulk actions" | Missing from the list pattern: saved views, column chooser, totals row, export, density toggle (Accurate ACC-60). | One DataList pattern in file 1, then applied to orders, products, customers and shipments. |
| E-08 | HIGH | — | No approvals inbox on the tenant side (only admin adjustment approvals exist). | «مستنياك» inbox screen and an approval bar on documents. |
| E-09 | HIGH | F6 "Reports" | One fixed report page. | Report library, report viewer with «اعرض كجدول», builder and dashboards (004). The current page becomes the «ملخص المتجر» dashboard. |
| E-10 | HIGH | F6 "Overview" frames | Owner-only home. | Role homes for owner, orders staff, warehouse, accountant, dispatcher and sales manager, reusing the excellent «محتاجة منك» card pattern. |
| E-11 | HIGH | F6 "Shipments", "Shipping settings" | Carriers only. No own agents, manifests, COD custody, branches, routes, pickup requests or returns centre. | 009 screens. The shipments page becomes «التوصيل» with tabs for carriers and my agents. |
| E-12 | HIGH | F6 "Customers" | A store customers list only. | One party model: shoppers (masked by Principle III), B2B customers (credit, price list, owner agent), vendors and agents. Customer 360. |
| E-13 | HIGH | F6 "Product editor" | No cost, barcode, unit, warehouse stock, quantity tiers, tax category or preferred vendor. | Product editor with progressive sections: «أساسي» stays as today; «مخزون وتكلفة», «أسعار الكميات», «ضرايب» and «مورد» appear only when their module is enabled. |
| E-14 | HIGH | F2/F5 checkout, F3 order | No invoice or receipt anywhere (only 4 word hits). No tax or service-charge line in the checkout or cart (1 hit). | Store invoice/receipt (006) with the store logo; checkout totals that show tax and service lines when the admin rules apply; platform invoices in the wallet. |
| E-15 | MEDIUM | F4 onboarding (8 steps) | Store-only. | Keep the 8 steps for store-only tenants. ERP tenants get the module setup checklist (002 FR-012) and the implementer wizard (002 FR-031). |
| E-16 | MEDIUM | F6 "Notifications" | Per-store toggles. | Event × channel × recipient matrix (002 FR-025, Accurate ACC-39). WhatsApp confirmation templates stay locked system rules. |
| E-17 | MEDIUM | F3 "Wallet" frames | Store-level. | Tenant-level wallet per currency, with platform invoices and a fee breakdown by channel (008 FR-045). |
| E-18 | HIGH | F1 design system | Missing ERP components. | Add: CommandPalette, ScopeSwitcher, ModuleCard, DataList/DataGrid (frozen columns, totals, column chooser), DocumentPage, LineItemsEditor, ApprovalBar, generic Timeline (generalise ConfirmationTimeline), TreeView (chart of accounts), PermissionMatrix, ConditionBuilder (workflow, tax), MappingTable (integrations), ScanStation, ChartCard with «اعرض كجدول», PrintPreview (A4/80 mm), AmountInWords, HelpPopover, WhatNextCard, SetupChecklist. |

## R5.3 UX simplicity findings (Principle XIII), per area

**What works and should become the pattern for every module:**
- The «محتاجة منك» cards on Overview: each card states the problem and gives a one-verb button.
- «يكفي حوالي 80 طلب» on the wallet: money translated into the merchant's own unit.
- The 6-hour countdown on the order.
- «في أسيوط نسبة المرتجع عالية…» on Reports: an insight in plain words.
- The fee simulation in admin.
- The help search with 4 real questions in «المزيد والمساعدة».

| ID | Area | What is confusing or missing | Fix |
|---|---|---|---|
| U-01 | All screens | There is no "what is this / what can I do / what next" header pattern. Many screens have a title only. | PageHeader with a title, one-line purpose and a «?» help link, plus one primary action. Required on all 187 frames and every new frame. |
| U-02 | Orders | Many statuses with no "what happens next" line; «كشف» is unexplained on first use. | StatusBadge gets a hint line («مستني رد العميل على واتساب · لو ما ردش لحد 6:12 م تقدر تكشف»). A first-time coach mark on «كشف». |
| U-03 | Wallet | The tier rule is shown as numbers only. | «إزاي اتحسبت» popover: base, tier and channel. |
| U-04 | Settings | No help text says what changes when a setting is on or off (002 FR-044). No settings search. | Each setting: label, one-line effect, example. Search box at the top. |
| U-05 | Onboarding | The store-is-live screen ends the guidance. | «خطواتك الجاية» checklist on home: connect a carrier, add 5 products, place a test order, top up, invite a teammate. It disappears when done. |
| U-06 | Empty states | Only some lists have a teaching empty state. | Every list: what this list is, the first action, and a sample-data link where safe. |
| U-07 | Admin abuse | The score (92, 81…) has no explanation. | «الدرجة دي جت منين» breakdown, and the peer comparison already drawn, shown inline. |
| U-08 | Accounting (new) | Owners don't speak «مدين/دائن/ترحيل». | Business language first («فلوس دخلت / فلوس خرجت», «فلوسي فين», «كسبت كام»), with the accounting view one click away for accountants (005 SC-004). |
| U-09 | Delivery (new) | Accurate shows 10 internal manifest types side by side. | Job-based entries («استلم من التاجر», «وزّع على المناديب», «مرتجعات», «تحويل بين الفروع») and one scan station that infers the manifest type. |
| U-10 | Navigation | Flat lists will reach 40+ items once modules arrive. | The IA in the UX document plus the «3-click test» table as an acceptance gate. |
| U-11 | Language | Mixed formality and voices; the WhatsApp settings note «رسايل واتساب بتفضل محايدة دايمًا» contradicts approved **A3** (WhatsApp follows the store voice). | Fix the text in F6 "Settings and team". Glossary in the cross-feature analysis. |
| U-12 | Help | No in-context help, tours or changelog. | Help system in the UX document: inline «?», 60-second tours per module, «الجديد» panel, and «كلّمنا» with the screen context attached. |

## R5.4 Updated metrics and gate

**Round 5 findings:** CRITICAL 3 (B-12, E-01, E-02) · HIGH 28 · MEDIUM 25 · LOW 1.

| Group | CRITICAL | HIGH | MEDIUM | LOW |
|---|---|---|---|---|
| Business (B) | B-12 | B-01, B-05, B-06, B-07, B-10, B-11, B-13, B-14, B-17, B-19, B-22, B-24 | B-02, B-03, B-08, B-09, B-09a, B-15, B-16, B-18, B-20, B-21, B-23, B-25, B-26 | B-04 |
| ERP readiness (E) | E-01, E-02 | E-03 to E-14 and E-18 | E-15, E-16, E-17 | — |
| UX (U) | — | U-01, U-10, U-11 | U-02 to U-09, U-12 | — |

The U findings are graded by impact: U-01, U-10 and U-11 are HIGH, the others MEDIUM.

**Founder decisions 2026-12-21 (constitution v1.2.0):**

| Finding | Decision | Applied in |
|---|---|---|
| B-12 manual orders | Storefront tiers (5/15/30), charged at creation; re-entry with same phone hash within 7 days auto-flagged | Constitution I; spec FR-060, FR-063, FR-064; 008 |
| B-01 fake orders / WhatsApp cost | Automatic limits only (velocity per phone hash/IP/device, per-store unconfirmed-message budget, KPI «تكلفة واتساب لكل طلب مؤكد»); no cost-recovery fee | Constitution I; FR-065–FR-068 |
| B-03 top-up fee | Merchant pays the Paymob fee, shown as «رسوم الدفع» before paying; minimum top-up 200 ج.م | Constitution II; FR-071 |
| B-05 card-only floor | Admin setting per market: on/off, warning −250, block −500, scope card + manual (default) / card only / manual only, per-company override with reason; a banner, not a store status | Constitution II, VI; FR-069 |
| B-06 reveal while paused | Reveal needs balance − fee ≥ −50, else «اشحن عشان تكشف» with the amount | Constitution II; FR-070 |
| B-13 channel arbitrage | B2B needs «عميل تجاري»; 50% floor; no marketplace link to own storefront; admin detection report | Constitution I; 008 FR-046–FR-049 |
| B-14 blocklist | Only from confirmed/revealed orders; matched by phone hash, no digits; cross-store sharing = C6 open | Constitution III; FR-073, FR-075 |
| B-26 ERP pricing | Monthly from the same wallet; «موقوف لعدم الرصيد» (read-only) replaces «منتهي الاشتراك» | Constitution preamble, II; FR-072; 002 FR-011 |

Still open from the founder list: **B-24 retention** (lawyer), B-07 top-up reversals, B-08 wallet scope per tenant and currency.
After these decisions: CRITICAL left = E-01, E-02 (design). Business HIGH open: B-07, B-10, B-11, B-17, B-19, B-22, B-24.

**Gate before BRD/plan (updated):**
1. Round-4 C1–C20 closed.
2. ~~B-12, B-26 and X-01 to X-03 decided by the founder, and the constitution amended to v1.2.0.~~ ✅ Done 2026-12-21.
3. E-01, E-02 and E-18 drawn (shell, search, components) before any ERP module design.
4. 100 scenarios ✅, plus the new ERP scenario set per module (to be written per feature).

**New decisions requested from the founder** (✅ = decided 2026-12-21): ✅ B-01 cost-recovery policy, ✅ B-03 top-up fee, ✅ B-05 card-only floor, ✅ B-06 reveal while paused, ✅ B-12 manual-order fee, ✅ B-13 channel floor, ✅ B-14 blocklist, B-24 retention (open), ✅ B-26 ERP pricing.
