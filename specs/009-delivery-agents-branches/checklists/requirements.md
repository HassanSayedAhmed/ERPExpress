# Specification Quality Checklist: Delivery Agents, Branches & Shipment Operations

**Purpose**: Validate specification completeness and quality before proceeding to planning
**Created**: 2026-12-21
**Feature**: [spec.md](../spec.md)

## Content Quality

- [x] No implementation details (languages, frameworks, APIs)
- [x] Focused on user value and business needs
- [x] Written for non-technical stakeholders
- [x] All mandatory sections completed

## Requirement Completeness

- [x] No [NEEDS CLARIFICATION] markers remain (open points are listed under Notes as founder decisions, not blockers)
- [x] Requirements are testable and unambiguous
- [x] Success criteria are measurable
- [x] Success criteria are technology-agnostic
- [x] All acceptance scenarios are defined (8 user stories, P1–P3)
- [x] Edge cases are identified (14)
- [x] Scope is clearly bounded (two modes; «شركة شحن» mode is P3; iOS courier app and proxy calls out of scope)
- [x] Dependencies and assumptions identified (001, 002, 003, 005, 006, 007, 008)

## Constitution Check (v1.2.0)

- [x] III: couriers receive only confirmed/revealed/card-paid orders; recipient data locked after close + 7 days; data views logged (FR-067)
- [x] IV: shopper messages and OTP go through the platform WhatsApp number in the store voice (FR-053, FR-065, FR-095)
- [x] VIII: manual status edits, back-dating, shortages and lost-phone recoveries need permission + reason and are audited
- [x] IX: one status dictionary with "what next" lines shared by merchant, ops and courier app (FR-040)
- [x] X/XIII: plain Arabic names, scan station by job, 4 visible filters, 44 px targets, empty/loading/offline states in every screen row
- [x] XI: statuses' secondary layer, reasons, proof rules, price lists, commissions, routing rules are configuration
- [x] XII: custody sub-ledger, clearance posting, shortage approval, commission accrual per 005
- [x] XIV: own couriers and carriers share one status contract (FR-080)
- [x] XV: delivery KPIs as governed metrics (FR-098); branch isolation (FR-001)
- [x] Privacy: no READ_CALL_LOG, no SMS permission, GPS only at events and during active runs (FR-056, FR-066)

## Feature Readiness

- [x] All functional requirements have clear acceptance criteria
- [x] User scenarios cover primary flows (dispatch, deliver, clearance, statuses, pickup/returns/transfers, pricing, payouts, support)
- [x] Traceability: ACC-01…ACC-60 (60/60) and CA-01…CA-20 (20/20) mapped
- [x] No implementation details leak into specification

## Notes (defaults decided 2026-12-21 as configurable settings; see spec Assumptions)

1. ✅ «شركة شحن» mode is P3, not needed at launch.
2. ✅ Recipient-data lock after shipment close: 7 days (configurable).
3. ✅ Maximum delivery attempts before forced return: 3 (configurable).
4. ✅ OTP required for COD ≥ 2,000 ج.م (per market, configurable).
5. ✅ Courier commission 10 ج.م per delivery / 5 per pickup are sample values in the Egypt template.
6. ✅ The shopper code works without network: 3 tries in total, checked again at sync (FR-069, decided 2026-12-22).
