# Feature Specification: Integrations Hub (Dynamic Integrations)

**Feature Branch**: `003-integrations-hub`
**Created**: 2026-12-21
**Status**: Draft
**Input**: Founder: "I want dynamic integration screens."
**Clarified (2026-12-21)**: Marketplaces at launch are 5 open-source platforms (WooCommerce, Magento Open Source, PrestaShop, Bagisto, Odoo Community). Founder: "you pick 5 open-source marketplaces that are easy to integrate and that you can integrate without needing me." Amazon.eg, Noon and Jumia are phase 2.
**Constitution**: v2.1.0, Principles XIV, XI, VIII, III, XVI

Integrations exist at two levels:
- **Platform integrations**, run by the platform admin: the shared WhatsApp number, Paymob for wallet top-ups, the platform's email/SMS, and the e-invoice authority for platform invoices.
- **Tenant integrations**, run by the tenant or its implementer: its own payment gateways, carriers, ad pixels, marketplaces, accounting export, e-invoice authority and custom connectors.

Both use the same hub screens.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Connect a catalog connector in minutes (Priority: P1)

A tenant owner opens «الربط مع الخدمات», picks "Bosta", enters the API key, runs «اختبر الاتصال», maps its order statuses to ours, and switches to live.

**Why this priority**: Carriers and payment gateways are needed on day 1.

**Independent Test**: Connect Bosta in sandbox, create a test shipment, see it in the log, then switch to live.

**Acceptance Scenarios**:
1. **Given** the catalog, **When** the owner filters «شركات الشحن», **Then** cards appear for Bosta, J&T, Mylerz and Aramex. Each card shows the status (مربوط / مش مربوط / فيه مشكلة), what it does, and the countries it serves.
2. **Given** a wrong API key, **When** «اختبر الاتصال» runs, **Then** the result says "المفتاح مش صحيح (401) · اتأكد إنك نسخته من لوحة Bosta › API" and the connector stays not connected.
3. **Given** sandbox mode, **When** a test shipment is created, **Then** it is marked «تجريبي» everywhere and never posts to accounting.
4. **Given** the carrier statuses "Delivered", "Returned to shipper" and "Out for delivery", **When** the owner opens «ربط الحالات», **Then** each maps to our statuses (اتسلّم, رجع, مع المندوب). Unmapped statuses are flagged before going live.

### User Story 2 - Monitor health and fix failures (Priority: P1)

**Acceptance Scenarios**:
1. **Given** 14 Paymob webhooks failed with timeouts, **When** the admin opens «طابور إعادة المحاولة», **Then** each row shows the event, the tenant, the attempts (3 of 5), the next retry time and the last error, with «أعد المحاولة دلوقتي» and «اتجاهلها (بسبب)».
2. **Given** a connector's error rate is over 5% in 15 minutes, **When** the threshold is crossed, **Then** the connector shows «فيه مشكلة», the owner is notified, and the role home shows an alert.
3. **Given** a carrier rate limit (60 requests per minute), **When** bulk shipping sends 200 orders, **Then** the requests are queued and paced, and progress is shown ("اتبعت 120 من 200").

### User Story 3 - Build a custom REST connector without code (Priority: P2)

An implementer connects a local carrier that has no catalog connector:
- auth type (API key header, Basic, OAuth2 client credentials, bearer token);
- base URL;
- endpoints (create shipment, get status, cancel);
- request/response field mapping with transformations;
- a test call;
- publish as a tenant connector.

**Acceptance Scenarios**:
1. **Given** the connector builder, **When** the implementer maps «رقم الطلب» → `reference` and «الإجمالي» → `cod_amount` (transformation: number, 2 decimals), **Then** the test call shows the request sent, the response received, and the extracted fields.
2. **Given** a published connector v1, **When** the implementer edits the mapping, **Then** it saves as v2 (draft). v1 keeps running until v2 is activated, and rolling back is one click.

### User Story 4 - Webhooks and API keys for the tenant's own systems (Priority: P2)

**Acceptance Scenarios**:
1. **Given** «Webhooks», **When** the tenant adds `https://erp.client.com/hooks` for "order.confirmed" and "collection.settled", **Then** a signing secret is shown once, a test event can be sent, and deliveries appear in the log with the status code.
2. **Given** «مفاتيح API», **When** the owner creates a key scoped to "orders:read, products:write" with an expiry, **Then** the key is shown once and every call with it is logged.

### User Story 5 - Connect an open-source marketplace or store platform (Priority: P2)

**Decision (2026-12-21, founder)**: Launch with 5 open-source platforms. Each has a documented public API and can be self-hosted, so the team can build and test the connectors without any seller account, approval or founder action:
- WooCommerce
- Magento Open Source
- PrestaShop
- Bagisto
- Odoo Community

Closed marketplaces (Amazon.eg, Noon, Jumia) are phase 2 (see Assumptions).

A tenant that already sells on one of these platforms can do three things:
- run both with one stock;
- pull those orders into our single order list (008);
- if it uses Odoo, keep Odoo as its back office.

**Why this priority**: Many Egyptian merchants already run a WooCommerce or Odoo store. Connecting it, instead of replacing it, removes the main objection to switching. It is also the first proof of the ERP's integration-first principle (XIV).

**Independent Test**:
1. Run a sandbox WooCommerce from its Docker image.
2. Connect it and link 20 products by SKU.
3. Place an order on WooCommerce. It appears in «الطلبات» with the badge «ماركت بليس · WooCommerce».
4. Ship it from our system. The status and tracking number appear on WooCommerce.
5. Sell the last piece in our store. WooCommerce shows 0 stock within 5 minutes.

**Acceptance Scenarios**:
1. **Given** the catalog filtered to «متاجر وماركت بليس», **When** the owner opens it, **Then** 5 cards appear: WooCommerce, Magento, PrestaShop, Bagisto and Odoo. Each card says in one line what it syncs (e.g. Odoo: "منتجات · مخزون · طلبات · عملاء · فواتير ومدفوعات"). Amazon.eg, Noon and Jumia show as «قريبًا» cards with "محتاج حساب بائع".
2. **Given** the WooCommerce setup form, **When** the owner enters the store URL plus the consumer key and secret and runs «اختبر الاتصال», **Then** the result shows the store name, the WooCommerce version, the product count (e.g. 312) and the order count of the last 30 days. If the key has read-only permission, it says "المفتاح قراءة بس · محتاج Read/Write علشان نبعت المخزون وحالة الشحن".
3. **Given** the connection is tested, **When** the owner opens «مين المرجع لكل بيان» (field ownership), **Then** the defaults are pre-filled, and each row explains the effect in plain words ("المخزون: متجرك هنا هو المرجع، وبنبعته لـ WooCommerce كل ما يتغير"). The defaults are:
   - stock → our system;
   - product content and price → the side the owner chooses at the first sync;
   - orders and payment status → the marketplace;
   - fulfilment status and tracking → our system.
4. **Given** the first sync, **When** the owner runs «مراجعة قبل الربط» (dry run), **Then** a summary shows "312 منتج: 280 اتربطوا بالـ SKU · 25 مش موجودين عندنا · 7 SKU مكرر". Each group has actions: «اعمله عندنا», «ابعته هناك», «اربطه يدوي» and «سيبه». Nothing is written until «ابدأ الربط».
5. **Given** linked products, **When** a customer orders 3 pieces on WooCommerce, **Then**:
   - the order is imported within 1 minute (webhook) or 10 minutes (polling platforms);
   - it uses the WooCommerce order number as the source reference;
   - stock is reserved;
   - it follows the «ماركت بليس» channel rules in 008 (fee schedule, no WhatsApp confirmation by default).
6. **Given** the imported order ships with Bosta, **When** the status becomes «مع المندوب» and then «اتسلّم», **Then** the mapped status and the tracking number are written back to WooCommerce, and the log shows each call.
7. **Given** a price changed on both sides since the last sync, **When** the sync runs, **Then** the field owner wins. The other side's value is kept in «تعارضات» with "السعر هنا 450 · في WooCommerce 470 · المرجع: هنا", and «خلّي اللي هنا» / «خلّي اللي هناك» buttons.
8. **Given** an Odoo connection in the mode «Odoo هو المرجع للمنتجات والمخزون», **When** a product's price list in Odoo has rules with minimum quantities 1 / 6 / 16, **Then** they import as quantity tiers (008) on the matching price list. Confirmed orders, invoices and payments from our system are pushed to Odoo as sale orders, invoices and payments, linked to the right customer (partner).
9. **Given** Magento tier prices per customer group, **When** products sync, **Then** they map both ways to our quantity tiers per price list (008). On WooCommerce, which has no tier prices in its core, tiers are not sent, and the mapping screen says so ("WooCommerce مفيهوش أسعار كميات من غير إضافة · هنبعت السعر الأساسي بس").

### User Story 6 - Ad pixels and accounting export (Priority: P3)

- Meta/TikTok/Snap/Google pixels: customer data is sent hashed, with Purchase only after confirmation (Principle III).
- Accounting export (Excel / external ERP). Odoo is covered by US5.
- Egypt ETA e-invoice and e-receipt submission (see 005/006).

### Edge Cases

- Credentials expire or are rotated → the connector shows «محتاج تحديث», non-critical calls pause, and the owner is notified.
- Sandbox and live are mixed up → a live switch needs a confirmation that names the effect ("الشحنات هتتعمل فعلًا وتتحاسب").
- A webhook endpoint is down for 24 h → after 5 attempts the events are parked in a dead-letter queue, kept 14 days (default, ST-150), and can be replayed.
- The same event arrives twice → idempotency by event id; processed once.
- A tenant disables a module → its connectors pause, and the configuration is kept.
- A connector is used by several branches → credentials per branch are optional (e.g. a separate Bosta account per branch).
- Several instances of one platform (e.g. two WooCommerce stores) → each is a separate connection with its own mapping. Stock is still one pool (007), pushed to all of them.
- Oversell race: the last piece sells on two channels within the same minute → the first order to arrive reserves the stock. The second order is imported with «مفيش مخزون كفاية», and the owner chooses «استنى توريد» or «إلغاء وإبلاغ القناة». A per-connection safety buffer (e.g. "اعرض المخزون ناقص 2") reduces this.
- A product is deleted on the marketplace → the link is broken, and the product here is kept and flagged «الربط اتقطع». Products are never deleted across systems automatically.
- A variant has no matching attribute (e.g. "مقاس" vs "Size") → the attribute mapping screen asks once, then remembers.
- A marketplace order has a payment method we don't know → it maps to «تاني (من القناة)» and is flagged for mapping. It never blocks the import.
- The marketplace API version changes, or an endpoint used by the connector is deprecated (e.g. old Odoo RPC endpoints) → the connector detects the server version at test time, uses the supported API, and warns «الإصدار ده هيتوقف دعمه» ahead of time.
- An imported order is edited on the marketplace after import (lines or address changed) → before shipping, the change is applied and logged. After shipping, it is flagged for manual review and never changes silently.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The catalog MUST list connectors by category:
  - payments
  - carriers
  - messaging (WhatsApp, SMS, email)
  - ad pixels
  - marketplaces
  - accounting/ERP export
  - government (e-invoice/e-receipt)
  - storage
  - custom
  
  Each connector shows its description, countries, required plan/module, status and documentation link.
- **FR-002**: Each connector MUST have a settings form generated from its definition (dynamic fields: text, secret, select, toggle, URL, file). Secrets are masked after saving and never shown again.
- **FR-003**: Every connector MUST support sandbox and live environments, «اختبر الاتصال» with a human-readable result, and the last-checked time.
- **FR-004**: Field and status mapping MUST be editable in the UI, with transformations:
  - map value
  - format number/date
  - concatenate / split
  - default value
  - lookup table
- **FR-005**: The hub MUST keep a request/response log per connector (default 90 days, ST-131; payloads with personal data are masked), searchable by reference and status.
- **FR-006**: A retry queue MUST retry failures with exponential backoff (default 5 attempts, ST-130), then send them to a dead-letter queue with manual replay and ignore-with-reason. All actions are audited.
- **FR-007**: Health per connector MUST show success rate, average latency, last error and an alert threshold (default 5% in 15 minutes, ST-149), with notifications to the configured recipients.
- **FR-008**: Rate limits per connector MUST be configurable and respected through queuing, with visible progress for bulk jobs.
- **FR-009**: Connector definitions MUST be versioned (draft → active → retired), with one-click rollback.
- **FR-010**: The custom REST connector builder MUST support:
  - auth types: API key, Basic, OAuth2 client credentials, Bearer;
  - endpoints with methods, headers, a body template, response extraction;
  - pagination;
  - a test call.
- **FR-011**: Outgoing webhooks MUST support event selection, signed payloads (HMAC), test send, a delivery log and replay.
- **FR-012**: API keys MUST be scoped (resources + actions), have an expiry, be revocable, and be logged per call.
- **FR-013**: Platform-level connectors MUST be managed only by platform admins: the shared WhatsApp number, Paymob for wallet top-up, platform email/SMS, and e-invoice for platform invoices. Tenants see them as read-only status where relevant. The two uses of Paymob have different names and screens: «شحن المحفظة» for the platform's account, and «استلام فلوس عملائك بالكارت» for the merchant's own gateway (Principle V).
- **FR-014**: Credentials MAY be set per branch for connectors that support it.
- **FR-015**: In every customer-data mode (010 FR-070), customer personal data MUST NOT be sent to any connector before confirmation, except the WhatsApp confirmation itself and the carrier/agent after the order is confirmed (Principle III).
- **FR-016**: The platform WhatsApp, SMS and email connectors MUST return a delivery status for each delivery code, so the next channel is tried when one fails (009 FR-065). The code is masked in logs.
- **FR-017**: Our public API MUST carry its version in the address (`/v1`), as Principle XIV asks. A new version never breaks the old one, and the end date of an old version is announced on the keys screen. Every key has a request limit (default 60 per minute, ST-156). Over the limit, the answer is 429 with the time to wait, and the keys screen shows it in plain words. *From the review of 2026-12-22 (D11-01).*
- **FR-018**: SMS providers MUST be a list that the platform admin manages (ST-190): add as many as needed, edit, order, turn on or off.
  - Each provider is given a scope: every company, a market, a company, one storefront, a carrier connection, or the couriers of a company. One provider can serve all of them. The narrowest scope wins.
  - If the first provider fails, the next one in the order is tried, before the next channel (FR-016, 009 FR-065).
  - A new provider is added with its settings form or with the custom connector (FR-002, FR-010), without a release.
  - *Founder decision 2026-12-28 (F-13).*

**Marketplace and store-platform connectors (US5)**
- **FR-020**: The catalog MUST include 5 launch connectors in the category «متاجر وماركت بليس», each with the capabilities below. "→ هنا" means into our system; "هنا →" means out to the platform.

  | Platform | Auth (as the owner sees it) | Change detection | Syncs |
  |---|---|---|---|
  | WooCommerce (REST API v3) | store URL + consumer key/secret (Read/Write) | webhooks (order created/updated, product updated) with signature check, plus a reconciliation poll every 30 min | products & variants ⇄, stock هنا →, base price ⇄ (no quantity tiers in core), orders → هنا, order status & tracking هنا →, customers → هنا (linked to orders) |
  | Magento Open Source (REST + GraphQL) | store URL + integration access token | polling by "updated since" every 5 min, plus bulk/async endpoints for large catalogs | products & configurable variants ⇄, stock هنا → (per source if multi-source), prices + tier prices per customer group ⇄, orders → هنا, shipments & tracking هنا →, customers → هنا |
  | PrestaShop (Webservice API) | shop URL + webservice key (permissions per resource) | polling by "date updated" every 5 min | products & combinations ⇄, stock هنا →, prices + quantity discounts (specific prices) ⇄, orders → هنا, order state & tracking هنا →, customers → هنا |
  | Bagisto (REST + GraphQL, multi-vendor, Arabic RTL) | store URL + admin API token | polling every 5 min (webhooks if the store has an event extension) | products & variants ⇄, stock هنا →, prices + customer-group quantity prices ⇄ where the store supports them, orders → هنا, status & tracking هنا →, customers → هنا; vendor (seller) of each marketplace line kept as a reference |
  | Odoo Community (external JSON-RPC/XML-RPC; newer JSON API where the server offers it) | server URL + database + user + API key | polling by "last modified" every 5 min; optional Odoo automation-rule webhook | two modes: (a) «Odoo هو المرجع»: products, variants, stock, price lists with minimum quantities → هنا; orders, invoices, payments, customers هنا → Odoo. (b) «إحنا المرجع»: products, stock, prices هنا → Odoo; confirmed orders, invoices, credit notes, payments, customers هنا → Odoo |

- **FR-021**: Field ownership («مين المرجع») MUST be set per connection and per field group: content, price, quantity tiers, stock, orders, payment status, fulfilment status, customers. Defaults follow US5 scenario 3. The owner side always wins. The other side's changes go to the conflicts list, never applied silently.
- **FR-022**: Stock MUST be one pool across channels (007). Every stock change is pushed to every linked connection with a per-connection safety buffer (default 0, ST-132) and a target lag of ≤ 5 minutes. Stock 0 is pushed first, ahead of other queued updates. **Exception:** in the mode «Odoo هو المرجع» Odoo owns the stock. Its quantities come in and replace ours, our orders only reserve against them, and stock is not changed here by hand. If Odoo also keeps the books, 005 works in the "outside books" mode (002 FR-010).
- **FR-023**: Product linking MUST match by SKU, then barcode, then manual linking. It MUST provide a dry run with counts and per-group actions (create here, create there, link, skip) before any write. Category, attribute/variant, payment method, shipping method, tax class, order status and warehouse/location mappings are edited on mapping screens (FR-004), with "remember this" for repeats.
- **FR-024**: Imported orders MUST:
  - enter the single order pipeline (008) with channel «ماركت بليس», the platform name and the source order number;
  - be idempotent by source order id;
  - reserve stock on import;
  - follow the «ماركت بليس» fee schedule (008 FR-040).

  WhatsApp confirmation is off by default for imported orders, because the order is already confirmed at its source. It is a per-connection option for COD orders (ST-158); when enabled, the normal 001 flow applies.
- **FR-025**: Status and tracking write-back MUST use the status mapping. Any unmapped status blocks going live (US1 scenario 4).
- **FR-026**: Quantity tiers (008) MUST map to Magento tier prices, PrestaShop quantity discounts, Bagisto customer-group prices and Odoo price-list minimum-quantity rules. Where a platform has no native tiers (WooCommerce core), the mapping screen says so, and only the base price syncs.
- **FR-027**: Rate limits MUST be respected per platform (FR-008). Self-hosted platforms have no fixed published limit, so the default pacing is 2 requests per second per connection (ST-157). Bulk first syncs show progress and can be paused and resumed.
- **FR-028**: Connector health (FR-007) for marketplaces MUST also show:
  - sync lag per entity («آخر مزامنة للمخزون: من دقيقتين»);
  - out-of-sync counts (unlinked products, open conflicts, failed write-backs);
  - the detected platform version.
- **FR-029**: Each launch connector MUST have a sandbox test plan that runs against a self-hosted instance (see Assumptions). A connector cannot be marked «متاح» in the catalog until its contract tests pass against the supported platform versions.
- **FR-030**: Closed marketplaces (Amazon.eg SP-API, Noon, Jumia) MUST appear as «قريبًا» cards. Their connectors are built in phase 2 on the same framework (definitions, mapping, ownership, health), once seller accounts and API approval exist.

### Key Entities

- **Connector definition**: code, category, version, settings schema, endpoints, mappings, rate limit, countries.
- **Connection (per tenant/branch)**: connector, environment, credentials (secret), status, last check, health stats.
- **Mapping**: source field/status → target, transformation, version.
- **Integration event / log entry**: direction, endpoint, reference, status code, duration, masked payload, attempt.
- **Retry item / dead letter**: event, attempts, next attempt, last error, decision.
- **Webhook subscription**: URL, events, secret, status, deliveries.
- **API key**: name, scopes, created by, expiry, last used.
- **Marketplace connection**: platform, instance URL, mode (Odoo: who is master), detected version, safety buffer, pacing, enabled entities.
- **Field ownership rule**: connection, field group, owner side.
- **Listing link**: our product/variant ↔ remote id, match method (SKU/barcode/manual), status (linked / broken / skipped), last synced.
- **Sync run**: connection, entity, direction, started/finished, counts (created/updated/failed/skipped), dry-run flag.
- **Sync conflict**: record, field, value here, value there, owner, decision, decided by.

## Success Criteria *(mandatory)*

- **SC-001**: A tenant connects a catalog carrier and creates a sandbox shipment in ≤ 10 minutes, without help.
- **SC-002**: ≥ 99% of webhook events are delivered within 5 minutes. 0 events are lost: every failure is in the retry or dead-letter queue.
- **SC-003**: An implementer builds and tests a custom REST connector in ≤ 1 hour.
- **SC-004**: 0 secrets are visible after saving. 100% of credential changes are audited.
- **SC-005**: A tenant with 300 products on WooCommerce completes the connection, the dry run and the first sync in ≤ 30 minutes, without help.
- **SC-006**: Stock changes reach every linked platform within 5 minutes in ≥ 99% of cases. 0 oversells occur in the sandbox stress test with the safety buffer at 0 and 2 channels.
- **SC-007**: Each of the 5 launch connectors passes its contract tests against a self-hosted sandbox instance before release, and 0 imported orders are duplicated (idempotency).

## Assumptions

- Initial catalog:
  - Paymob, Kashier
  - Bosta, J&T, Mylerz, Aramex
  - WhatsApp Business (platform), SMS (any number of providers, FR-018; the first one is chosen in the plan of this feature), email
  - Meta, TikTok, Snap and Google pixels
  - Excel accounting export
  - ETA e-invoice/e-receipt
  - Generic REST
  - Store platforms and marketplaces (decision 2026-12-21): WooCommerce, Magento Open Source, PrestaShop, Bagisto and Odoo Community.
- **Docker sandbox**: every launch connector is developed and tested against a self-hosted instance in Docker, so no seller account, partner approval or founder action is needed:
  - the official image where the project publishes one (WordPress + WooCommerce, PrestaShop, Odoo);
  - otherwise the project's documented docker-compose development setup (Magento Open Source, Bagisto).

  Each sandbox is seeded with the shared sample dataset (constitution: one dataset), and supported platform versions are pinned at plan time. The sandboxes are an engineering asset, not a tenant feature. Tenants use sandbox mode (FR-003) against their own test store.
- **Phase 2, needs founder action**: Amazon.eg (Selling Partner API: developer registration plus a seller account), Noon (seller partner API access on request) and Jumia (seller center API). Each needs a seller account and API approval in the founder's or a pilot merchant's name. These connectors reuse the US5 framework.
- API details named in FR-020 (auth types, endpoints, webhook vs polling) reflect each platform's public documentation as of 2026-12. They are verified against the pinned versions during planning (`/speckit-plan`).

## Screens to design

| # | Screen | Purpose | Key components | States | Self-explanatory hints |
|---|---|---|---|---|---|
| 1 | Integrations catalog | Find and connect services | category tabs, search, connector cards (logo, what it does, status, countries) | none connected (teach), plan-locked card | "بيعمل إيه لمتجرك" line per card |
| 2 | Connector setup (dynamic form) | Enter credentials | generated fields, sandbox/live switch, «اختبر الاتصال», help per field with "تلاقيه فين" | testing, connected, failed (cause + fix), needs update | screenshot hint for where to find the key |
| 3 | Status and field mapping | Align statuses and fields | two-column mapping, unmapped warnings, transformation picker | incomplete mapping blocks live | sample payload preview |
| 4 | Connector detail › Health | Monitor | success rate, latency, last errors, alert threshold | healthy, degraded, down | "يعني إيه" for each metric |
| 5 | Logs | Investigate | filter by reference/status/date, request/response viewer (masked) | empty, retention note | — |
| 6 | Retry queue and dead letters | Fix failures | rows with attempts and next retry, retry now, ignore with reason, bulk | empty ("مفيش حاجة واقفة") | explanation of automatic retries |
| 7 | Custom connector builder | No-code connector | auth, endpoints, body template, extraction, pagination, test call panel, versions | draft, active, retired, test failed | step indicator; sample templates (carrier, SMS) |
| 8 | Webhooks | Push events out | subscriptions list, add sheet (URL, events), secret shown once, test send, deliveries | failing endpoint | event catalog with sample payloads |
| 9 | API keys | Programmatic access | keys list, create sheet (scopes, expiry), shown-once dialog, usage | expired, revoked | scope descriptions in plain words |
| 10 | Platform admin › Integrations | Platform-level connectors + cross-tenant health | WhatsApp number, Paymob, email/SMS, ETA; per-tenant connector health table | — | — |
| 11 | Live switch confirmation | Prevent mistakes | ConfirmDialog with effect | — | names real money/shipments impact |
| 12 | Catalog › «متاجر وماركت بليس» | Pick a platform | 5 platform cards with "بيزامن إيه" chips (منتجات/مخزون/أسعار كميات/طلبات/عملاء/فواتير), 3 «قريبًا» cards (Amazon.eg, Noon, Jumia) | connected (instance URL shown), several instances | "محتاج حساب بائع" on phase-2 cards |
| 13 | Marketplace connect wizard | Connect in steps | 1 بيانات الاتصال → 2 اختبار (store name, version, counts) → 3 مين المرجع → 4 مراجعة قبل الربط → 5 ابدأ الربط; Odoo adds a mode step | read-only key, version unsupported, test failed (cause + fix) | step indicator; where to find the key per platform, with a screenshot |
| 14 | Field ownership («مين المرجع») | Decide the source of truth | rows per field group with a two-option switch (هنا / هناك) and a plain-language effect line | locked rows (stock always هنا) | "يعني إيه" per row |
| 15 | Product linking & dry run | Match catalogs safely | counts by group (linked by SKU, missing here, missing there, duplicate SKU), per-row actions, bulk actions, «ابدأ الربط» | nothing to link, large catalog (progress, pause/resume) | nothing is written before confirmation |
| 16 | Mapping set (marketplace) | Align categories, attributes, payments, shipping, taxes, statuses, locations | tabbed two-column mappers with "remember this"; quantity-tier note per platform | unmapped items block live | sample record preview |
| 17 | Sync dashboard & conflicts | Keep channels aligned | last sync per entity, lag, queue, failed write-backs, conflicts list (here vs there, owner, keep here/keep there), broken links | all in sync ("كله متزامن"), degraded | explanation of the owner rule |
| 18 | Imported order badge & source panel | Context on orders | in the order page: channel «ماركت بليس · WooCommerce», source number, link to the source, write-back status | write-back failed (retry) | — |
