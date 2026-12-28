# ERPExpress: store platform + configurable ERP

A multi-tenant store platform (Egypt first, then the Gulf) growing into a configurable ERP: an online store, wallet and WhatsApp confirmation, plus accounting, invoicing, purchasing and inventory, sales agents, delivery agents, integrations and reporting.

## For Claude Duet: what to read, in order

1. **Rules:** [.specify/memory/constitution.md](.specify/memory/constitution.md) (v2.0.0). Every design must follow it.
2. **Send order and how to check replies:** [specs/duet/00-README.md](specs/duet/00-README.md).
3. **Design messages, one at a time:**
   1. [specs/001-design-baseline/duet-master-message.md](specs/001-design-baseline/duet-master-message.md): round 5 fixes to the existing 187 screens.
   2. [specs/duet/01b-delta.md](specs/duet/01b-delta.md): changes from the 2026-12-21 decisions.
   3. [specs/duet/02-shell-ia-design-system.md](specs/duet/02-shell-ia-design-system.md): app shell, navigation, ERP components.
   4. [specs/duet/03-delivery-ops-courier-app.md](specs/duet/03-delivery-ops-courier-app.md): delivery operations and the courier app.
   5. [specs/duet/04-accounting-invoicing-tax.md](specs/duet/04-accounting-invoicing-tax.md): accounting, invoices, tax and service charges.
   6. [specs/duet/05-integrations-reporting.md](specs/duet/05-integrations-reporting.md): integrations, reports, dashboards and charts.
   7. [specs/duet/06-purchasing-inventory-sales-agents.md](specs/duet/06-purchasing-inventory-sales-agents.md): purchasing, inventory, sales channels and agents.
   8. [specs/duet/07-erp-foundation-implementer-admin.md](specs/duet/07-erp-foundation-implementer-admin.md): ERP setup, implementer console, platform admin.
4. **Design task list (222 tasks, every screen traced to a spec):** [specs/duet/tasks.md](specs/duet/tasks.md).
5. **Round 6 retest and fixes (done):** [specs/duet/retest-round6.md](specs/duet/retest-round6.md) · fix messages [specs/duet/08-retest-fixes.md](specs/duet/08-retest-fixes.md).
6. **Second retest and remaining fixes (done):** [specs/duet/retest-round7.md](specs/duet/retest-round7.md) · fix messages [specs/duet/09-retest-fixes.md](specs/duet/09-retest-fixes.md).
7. **Corrections made directly in the exported files (22 December 2026):** [Round 7 retest and fixes.md](Round%207%20retest%20and%20fixes.md). They are already in files `1`–`14`.
8. **Round 7 export retest: accepted, and visual polish (done, merged):** [specs/duet/retest-round8.md](specs/duet/retest-round8.md) · message [specs/duet/10-visual-polish.md](specs/duet/10-visual-polish.md).
9. **The admin controls the options (done, merged):** [specs/duet/11-admin-options.md](specs/duet/11-admin-options.md).
10. **Everything is configured (done, merged):** [specs/duet/12-everything-configured.md](specs/duet/12-everything-configured.md) · [retest](specs/duet/retest-round10.md) · [fixes retest](specs/duet/retest-round10-fixes.md).
11. **Fixes from the full review (done, merged):** [specs/duet/13-review-fixes.md](specs/duet/13-review-fixes.md) · [retest and our fixes](specs/duet/retest-round11.md).
12. **Fixes from the completeness review (written, not sent yet):** [specs/duet/14-completeness-fixes.md](specs/duet/14-completeness-fixes.md). Until it is done, ER-01, IV-10 and IV-11 show the old monthly service charge. The rule is in 002 FR-011a.
13. **Fixes from the business review (written, send after round 13, the owner's decisions, is merged):** [specs/duet/16-business-fixes.md](specs/duet/16-business-fixes.md) · [100 scenarios scored again](specs/001-design-baseline/scenarios-retest-2026-12-28.md).
14. **Fixes from the unslop review (written, send last, it is looks only):** [specs/duet/17-unslop-fixes.md](specs/duet/17-unslop-fixes.md) · [report](specs/duet/review-unslop-design-2026-12-28.md).

«Done» in a Duet report means delivered. An item is accepted only after an independent retest.

## Specifications (Spec Kit)

| # | Feature | Spec |
|---|---|---|
| 001 | Store, checkout, WhatsApp confirmation, wallet, admin (design baseline) | [spec](specs/001-design-baseline/spec.md) · [analysis](specs/001-design-baseline/analysis.md) · [100 scenarios](specs/001-design-baseline/scenarios.md) |
| 002 | ERP foundation, implementer console | [spec](specs/002-erp-foundation/spec.md) |
| 003 | Integrations hub (5 open-source marketplaces) | [spec](specs/003-integrations-hub/spec.md) |
| 004 | Reporting, dashboards, charts | [spec](specs/004-reporting-analytics/spec.md) |
| 005 | Accounting | [spec](specs/005-accounting/spec.md) |
| 006 | Invoicing, tax and service charges | [spec](specs/006-invoicing-tax-charges/spec.md) |
| 007 | Purchasing, inventory, vendors | [spec](specs/007-purchasing-inventory-vendors/spec.md) |
| 008 | Sales channels, sales agents, quantity pricing | [spec](specs/008-sales-channels-agents/spec.md) |
| 009 | Delivery agents, branches, courier app | [spec](specs/009-delivery-agents-branches/spec.md) |
| 010 | Everything is configured: settings, contract profiles, opening and closing features | [spec](specs/010-configuration-engine/spec.md) · [settings catalogue](specs/010-configuration-engine/settings-catalog.md) |
| 013 | First build slice: product → order → WhatsApp confirmation → fee | [spec](specs/013-first-slice/spec.md) · [plan](specs/013-first-slice/plan.md) · [database design](specs/013-first-slice/data-model.md) · [tasks](specs/013-first-slice/tasks.md) |
| 014 | Store launch: merchant sign-up, sending orders, store tools and the platform admin | [spec](specs/014-store-launch/spec.md) · [plan](specs/014-store-launch/plan.md) · [database design](specs/014-store-launch/data-model.md) · [tasks](specs/014-store-launch/tasks.md) |

**Status on 28 December 2026:** 002 and 010 have a plan and tasks. The first build slice (013) has a spec, a plan, a database design and tasks. The store launch (014) has a spec, a plan, a database design and tasks. 003–009, 011 and 012 have a spec only. Stage 1 of the build: 44 of 46 tasks are done ([what is open](specs/002-erp-foundation/tasks.md#what-is-still-open-in-stage-1)). What is complete and what is missing: [completeness review](specs/analysis-cross-feature.md#17-completeness-review-of-specs-and-designs-2026-12-23).

Across features: [open decisions](specs/open-items.md) · [answer to the GLM review](specs/review-glm-2026-12-22.md) · [screen review with unslop](specs/review-unslop-2026-12-28.md) · [design review with unslop](specs/duet/review-unslop-design-2026-12-28.md) · [cross-feature analysis](specs/analysis-cross-feature.md) · [UX information architecture](specs/ux-information-architecture.md) · research: [courier app](specs/research/accurate-courier-app.md), [shipping web system](specs/research/accurate-web-system.md).

## Design exports

**In Figma:** [E-commerce platform design](https://www.figma.com/design/TYpXt38ED06BhvM17W3zJI/E-commerce-platform-design) has the same 468 screens as editable layers (copied on 28 December 2026; private, in Hassan's drafts). The files below stay the source of truth. To copy them again after a design round: [tools/figma-import](tools/figma-import/README.md).

Files `1`–`14` in the root are the Claude Duet HTML exports (round 11 with retest fixes, 22 December 2026; 468 screens), saved as `.txt`; rename to `.html` to open in a browser. Files `8`–`14` are new in round 6: 8 App shell and navigation, 9 Delivery ops and courier app, 10 Accounting, invoices and tax, 11 Integrations and marketplaces, 12 Reports and dashboards, 13 Purchasing, inventory, sales and agents, 14 ERP setup and implementer console. For files 5 and 6 the `.bin` and `.txt` copies are identical. What each round changed is in [Round 5 report.md](Round%205%20report.md), [Round 6 report.md](Round%206%20report.md), [Round 6 retest fixes.md](Round%206%20retest%20fixes.md), [Round 7 retest and fixes.md](Round%207%20retest%20and%20fixes.md) and [Round 10 fixes report.md](Round%2010%20fixes%20report.md), and the spec is in `E-commerce platform design spec.docx` / `.pdf`.
