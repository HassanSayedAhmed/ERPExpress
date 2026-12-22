# Design tasks: Claude Duet round 6

**Date:** 2026-12-21 · **Source:** specs 001–009 «Screens to design», [ux-information-architecture.md](../ux-information-architecture.md), [analysis-cross-feature.md](../analysis-cross-feature.md), founder decisions of 2026-12-21.

**Format** (Spec Kit tasks style): `Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace (spec · screen / finding) | Acceptance check`.
- `[P]` = can be drawn in parallel with the other `[P]` tasks of the same phase once its dependencies are done.
- File numbers: F1 Design system · F2 Storefront product/checkout · F3 Merchant orders/wallet · F6 Merchant overview/products/settings · F7 Platform admin · F8 App shell & navigation · F9 Delivery ops & courier app · F10 Accounting, invoices & tax · F11 Integrations & marketplaces · F12 Reports & dashboards · F13 Purchasing, inventory, sales & agents · F14 ERP setup & implementer console.
- A task is done when Duet's reply marks its ID «Done» AND the re-test confirms the acceptance check on the exported file.

## Phase 0 · Message 01: master change request (round 5)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T001 | | 01 · all master IDs | F1–F7 + spec · all IDs of [duet-master-message.md](../001-design-baseline/duet-master-message.md) | P1 | — | 001 C1–C20 | AC-01…AC-48 pass; 100 scenarios re-tested |

## Phase 1 · Message 01b: delta to the master message

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T002 |  | 01b · DL-01 | F3 Wallet phone + desktop · fee explainer popover | P1 | T001 | 001 FR fees · X-01 | 5 channels listed; channel column only when >1 channel |
| T003 |  | 01b · DL-02 | F3 Possible duplicate · «سيناريو: طلب يدوي بعد إلغاء» #10491 | P1 | T001 | 001 C3 · B-12 | fee 5 at save; re-entry badge; no digits |
| T004 |  | 01b · DL-03 | F3 Top up frames · payment-fee breakdown + min 200 | P1 | T001 | B-03 | «رسوم الدفع» + «هتدفع»; ledger stays +1,000 |
| T005 |  | 01b · DL-04 | F3 Wallet balance states · −250 / −500 | P1 | T001 | B-05 · X-13 · DL-16 | no new status; amounts and scope come from the admin setting (card, manual orders, both or off) |
| T006 |  | 01b · DL-05 | F2 Checkout · «سيناريو: متجر رصيده −500» | P2 | T001 | B-05 | card option absent; no balance text |
| T007 |  | 01b · DL-06 | F3 Reveal dialog · «سيناريو: الرصيد −40» | P1 | T001 | B-06 | button disabled; −55 shown |
| T008 |  | 01b · DL-07 | F3/F6 Block from confirmed order · blocked list · #10492 | P1 | T001 | B-14 | only on an order whose phone is visible (never in «مخفي» before confirmation); no digits on #10492 |
| T009 |  | 01b · DL-08 | F2 Checkout errors · 3-orders limit AR + EN | P1 | T001 | B-10 (001) | neutral voice |
| T010 |  | 01b · DL-09 | F7 Dashboard KPI · abuse signals · «حدود الحماية» | P1 | T001 | B-01 · B-13 | reason required on save |
| T011 |  | 01b · DL-10 | F7 Fee settings · «رسوم شحن المحفظة» | P2 | T001 | B-03 | per method + history |
| T012 |  | 01b · DL-11 | F7 Merchants · chip «الكارت متوقف (−500)» | P2 | T001 | B-05 | not a status tab |
| T013 |  | 01b · DL-12 | All files · vocabulary sweep | P1 | T001 | X-02 · X-05 · X-26 | 0 × «اشتراك», «رسوم المنصة» |
| T014 |  | 01b · DL-13 | F1 MaskedCustomer · scope text | P1 | T001 | X-03 · Constitution III v2.0.0 | text follows the company mode: مخفي (default), جزئي, ظاهر; AR + EN |
| T015 |  | 01b · DL-14 | F3/F6 · freeze old sidebar polish | P1 | T001 | E-01 | no new work on old shell |
| T016 |  | 01b · DL-15 | Spec · «قرارات 21 ديسمبر 2026» | P1 | T001 | all decisions | 9 decisions + frames listed |

## Phase 2 · Message 02: shell, navigation and components

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T017 | [P] | 02 · DSX-01 | F1 Design system · PageHeader | P1 | T016 | U-01 | AR + EN, light + dark, all states |
| T018 | [P] | 02 · DSX-02 | F1 Design system · HelpPopover «?» | P1 | T016 | U-12 | AR + EN, light + dark, all states |
| T019 | [P] | 02 · DSX-03 | F1 Design system · CalcBreakdown «إزاي اتحسبت» | P1 | T016 | U-03 · 002 FR-043 | AR + EN, light + dark, all states |
| T020 | [P] | 02 · DSX-04 | F1 Design system · StatusChip + الخطوة الجاية | P1 | T016 | U-02 | AR + EN, light + dark, all states |
| T021 | [P] | 02 · DSX-05 | F1 Design system · WhatNextCard | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T022 | [P] | 02 · DSX-06 | F1 Design system · SetupChecklist | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T023 | [P] | 02 · DSX-07 | F1 Design system · EmptyState (teaching + filtered) | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T024 | [P] | 02 · DSX-08 | F1 Design system · DataList | P1 | T016 | E-18 · ACC-60 | AR + EN, light + dark, all states |
| T025 | [P] | 02 · DSX-09 | F1 Design system · FiltersDrawer | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T026 | [P] | 02 · DSX-10 | F1 Design system · DocumentPage | P1 | T016 | E-06 · E-18 | AR + EN, light + dark, all states |
| T027 | [P] | 02 · DSX-11 | F1 Design system · LineItemsEditor | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T028 | [P] | 02 · DSX-12 | F1 Design system · ApprovalBar | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T029 | [P] | 02 · DSX-13 | F1 Design system · Timeline (generic) | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T030 | [P] | 02 · DSX-14 | F1 Design system · TreeView | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T031 | [P] | 02 · DSX-15 | F1 Design system · PermissionMatrix | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T032 | [P] | 02 · DSX-16 | F1 Design system · ConditionBuilder | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T033 | [P] | 02 · DSX-17 | F1 Design system · MappingTable | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T034 | [P] | 02 · DSX-18 | F1 Design system · FormBuilder field types | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T035 | [P] | 02 · DSX-19 | F1 Design system · ScanStation | P1 | T016 | E-18 · 009 FR-032 | AR + EN, light + dark, all states |
| T036 | [P] | 02 · DSX-20 | F1 Design system · MoneyMilestones | P1 | T016 | 009 FR-075 | AR + EN, light + dark, all states |
| T037 | [P] | 02 · DSX-21 | F1 Design system · KPI tile | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T038 | [P] | 02 · DSX-22 | F1 Design system · ChartCard + RTL rules | P1 | T016 | 004 FR · E-09 | AR + EN, light + dark, all states |
| T039 | [P] | 02 · DSX-23 | F1 Design system · PrintPreview A4/80 mm | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T040 | [P] | 02 · DSX-24 | F1 Design system · AmountInWords | P1 | T016 | X-25 | AR + EN, light + dark, all states |
| T041 | [P] | 02 · DSX-25 | F1 Design system · SandboxBadge + SupportMode | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T042 | [P] | 02 · DSX-26 | F1 Design system · ModuleState «موقوف لعدم الرصيد» | P1 | T016 | 002 FR-011b | AR + EN, light + dark, all states |
| T043 | [P] | 02 · DSX-27 | F1 Design system · GlossaryTerm | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T044 | [P] | 02 · DSX-28 | F1 Design system · TourStep | P1 | T016 | E-18 | AR + EN, light + dark, all states |
| T045 | [P] | 02 · SH-01 | F8 Desktop header (لمسة + فولت) | P1 | T017–T044 | IA §3 | search + wallet chip + مستنياك present |
| T046 | [P] | 02 · SH-02 | F8 Sidebar store-only (7) + redraw Overview desktop | P1 | T017–T044 | IA §4.1 · E-01 | exactly 7 items |
| T047 | [P] | 02 · SH-03 | F8 Sidebar ERP (7 groups) | P1 | T017–T044 | IA §4.2 · U-10 | money order; collapsible |
| T048 | [P] | 02 · SH-04 | F8 Sidebar by role (accountant, warehouse) | P1 | T017–T044 | IA §4.2 rules | role sees allowed groups only |
| T049 | [P] | 02 · SH-05 | F8 Phone shell + bottom bars + «المزيد» | P1 | T017–T044 | IA §3 · §5 | 5 items per role |
| T050 | [P] | 02 · SH-06 | F8 «+ جديد» quick-create | P1 | T017–T044 | IA §3 | role-filtered |
| T051 | [P] | 02 · SH-07 | F8 Command palette desktop + phone | P1 | T017–T044 | 002 #2 · IA §6 · E-02 | 5 groups; masking |
| T052 | [P] | 02 · SH-08 | F8 ScopeSwitcher + scope banner | P1 | T017–T044 | 002 #22 · E-03 | hidden with one branch |
| T053 | [P] | 02 · SH-09 | F8 «مستنياك» approvals inbox | P1 | T017–T044 | 002 #10 · E-08 | why it needs you; empty state |
| T054 | [P] | 02 · SH-10 | F8 Notifications panel | P1 | T017–T044 | IA §3 | grouped; links |
| T055 | [P] | 02 · SH-11 | F8 Role homes a–g | P1 | T017–T044 | 002 #1 · IA §5 · E-10 | task cards first; first-day state |
| T056 | [P] | 02 · SH-12 | F8 Settings hub (3 levels + search) | P1 | T017–T044 | IA §7 · E-04 · U-04 | effect line per setting |
| T057 | [P] | 02 · SH-13 | F8 Help system (menu, centre, كلّمنا, الجديد, tour) | P1 | T017–T044 | IA §8 · U-12 | no customer data in كلّمنا |
| T058 | [P] | 02 · SH-14 | F8 Implementer shell + console sidebar | P1 | T017–T044 | IA §4.3 | yellow badge |
| T059 | [P] | 02 · SH-15 | F7 Admin shell (7 groups) + Dashboard redraw | P1 | T017–T044 | IA §4.4 · E-05 · C14 | #102a43 + band |
| T060 | [P] | 02 · SH-16 | F8 Agent app shell (3 tab bars + login header) | P1 | T017–T044 | IA §4.5 · X-08 | one app, role tabs |
| T061 | [P] | 02 · SH-17 | F8 B2B portal shell | P1 | T017–T044 | IA §4.7 | 5 items |
| T062 | [P] | 02 · SH-18 | F8 Account + service states in shell | P1 | T017–T044 | X-06 · 002 FR-003/011b | read-only behaviour |
| T063 | [P] | 02 · SH-19 | F8 English LTR versions | P1 | T017–T044 | Principle VII | mirrors correctly |
| T064 | [P] | 02 · SH-20 | F8 «3-click check» annotated frame | P1 | T045–T063 | IA §10 | 11 rows ≤ 3 |

## Phase 3 · Message 03: delivery operations and courier app (009)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T065 | [P] | 03 · OP-01 | F9 Delivery home | P1 | T045–T064 | 009 W1 | stage tiles + cash card; first-day checklist |
| T066 | [P] | 03 · OP-02 | F9 Shipments list | P1 | T045–T064 | 009 W2 · FR-097 | 6 stage tabs; 4 filters; empty teaches |
| T067 | [P] | 03 · OP-03 | F9 Shipment page VLT-5530127 | P1 | T045–T064 | 009 W3 · FR-075/096 | 4 milestones; carrier variant; locked data |
| T068 | [P] | 03 · OP-04 | F9 Create shipment | P1 | T045–T064 | 009 W4 · FR-021/016 | live fee breakdown; duplicate warning |
| T069 | [P] | 03 · OP-05 | F9 Import shipments | P2 | T045–T064 | 009 W5 | row report; partial success |
| T070 | [P] | 03 · OP-06 | F9 Pickup requests | P2 | T045–T064 | 009 W6 · FR-020 | courier rejected state |
| T071 | [P] | 03 · OP-07 | F9 Scan station | P1 | T045–T064 | 009 W7 · FR-032 | wrong-route/duplicate/unexpected/offline |
| T072 | [P] | 03 · OP-08 | F9 Dispatch board | P1 | T045–T064 | 009 W8 · US1 | #3190 blocked (R1) |
| T073 | [P] | 03 · OP-09 | F9 Run sheet KD-MAD-2026-01842 | P1 | T045–T064 | 009 W9 | 18/9/1/8 live |
| T074 | [P] | 03 · OP-10 | F9 Live map (runs only) | P2 | T045–T064 | 009 W10 · FR-066 | empty explains privacy rule |
| T075 | [P] | 03 · OP-11 | F9 Undelivered & returns | P1 | T045–T064 | 009 W11 · FR-044 | max attempts state |
| T076 | [P] | 03 · OP-12 | F9 Branch transfer BT-2026-0071 | P2 | T045–T064 | 009 W12 · FR-034 | 58 of 60 + incident |
| T077 | [P] | 03 · OP-13 | F9 Stocktake | P2 | T045–T064 | 009 W13 · FR-035 | 47/46/1 |
| T078 | [P] | 03 · OP-14 | F9 Courier hand-over «تسليم الفلوس» | P1 | T045–T064 | 009 W14 · 005 #9 · FR-071 | 3 blocks; shortage approval; JV link |
| T079 | [P] | 03 · OP-15 | F9 Cash with couriers | P1 | T045–T064 | 009 W15 · 005 #9 · FR-074 | 15,080 = 11,870 + 3,210 |
| T080 | [P] | 03 · OP-16 | F9 Couriers list + page (agent role chip) | P1 | T045–T064 | 009 W16 · X-08 | deactivation blocked |
| T081 | [P] | 03 · OP-17 | F9 Routes & zones | P2 | T045–T064 | 009 W17 · FR-002/003 | overlap warning |
| T082 | [P] | 03 · OP-18 | F9 Delivery price lists | P2 | T045–T064 | 009 W18 · FR-010 | 90 ج.م example; R9 note |
| T083 | [P] | 03 · OP-19 | F9 Commission lists | P2 | T045–T064 | 009 W19 · FR-073 | preview on last month |
| T084 | [P] | 03 · OP-20 | F9 Delivery settings | P1 | T045–T064 | 009 W20 · FR-044/065/067 | delivery code and payment methods read-only, set by the platform admin; 3 attempts; 7-day lock |
| T085 | [P] | 03 · OP-21 | F9 Notification matrix (account-wide) | P1 | T045–T064 | 009 W21 · 002 #11 · X-14 | only matrix; WA templates locked |
| T086 | [P] | 03 · OP-22 | F9 (P3) Shipper statements & payouts | P3 | T045–T064 | 009 W22 · FR-076 | P3 caption |
| T087 | [P] | 03 · OP-23 | F9 (P3) Shipper portal | P3 | T045–T064 | 009 W23 · FR-090 | P3 caption |
| T088 | [P] | 03 · OP-24 | F9 (P3) Support desk | P3 | T045–T064 | 009 W24 · FR-091 · X-27 | SLA timer |
| T089 | [P] | 03 · AP-01 | F9 App · Login (company code) | P1 | T060 (SH-16) | 009 C1 · FR-050 | wrong code; disabled |
| T090 | [P] | 03 · AP-02 | F9 App · النهارده (home) | P1 | T060 (SH-16) | 009 C2 · FR-051 | 11,870 / 90 / 9-1-8 |
| T091 | [P] | 03 · AP-03 | F9 App · Accept run / pickup | P1 | T060 (SH-16) | 009 C3 | reject needs reason |
| T092 | [P] | 03 · AP-04 | F9 App · Pickups + PK-2026-0388 | P2 | T060 (SH-16) | 009 C4 · FR-052 | 38 of 40 explanation |
| T093 | [P] | 03 · AP-05 | F9 App · Deliveries list | P1 | T060 (SH-16) | 009 C5 · FR-053 | reorder; all-done state |
| T094 | [P] | 03 · AP-06 | F9 App · Shipment card | P1 | T060 (SH-16) | 009 C6 · FR-054/067 | locked after 7 days |
| T095 | [P] | 03 · AP-07 | F9 App · Deliver full/partial + proof | P1 | T060 (SH-16) | 009 C7 · FR-055/065 | code for 14,549; partial 448 |
| T096 | [P] | 03 · AP-08 | F9 App · Not delivered / refused | P1 | T060 (SH-16) | 009 C8 · FR-055 · D17 | reason → next step; 50 ج.م |
| T097 | [P] | 03 · AP-09 | F9 App · Returns | P2 | T060 (SH-16) | 009 C9 · FR-058 | piece counts |
| T098 | [P] | 03 · AP-10 | F9 App · Branch transfer | P2 | T060 (SH-16) | 009 C10 · FR-058 | mismatch |
| T099 | [P] | 03 · AP-11 | F9 App · فلوسي | P1 | T060 (SH-16) | 009 C11 · FR-059 | no accounting words; عليك 200 |
| T100 | [P] | 03 · AP-12 | F9 App · Notifications | P1 | T060 (SH-16) | 009 C12 · FR-060 | COD change must be acknowledged |
| T101 | [P] | 03 · AP-13 | F9 App · حسابي | P2 | T060 (SH-16) | 009 C13 | high-contrast; delete account |
| T102 | [P] | 03 · AP-14 | F9 App · Sync status | P1 | T060 (SH-16) | 009 C14 · FR-057 | queued with original time |

## Phase 4 · Message 04: accounting, invoices, tax and charges (005 + 006)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T103 | [P] | 04 · FN-01 | F10 Accounting home «فلوسي فين» | P1 | T045–T064 · T078 (OP-14) | 005 #1 · U-08 | tiles add up |
| T104 | [P] | 04 · FN-02 | F10 Chart of accounts | P1 | T045–T064 · T078 (OP-14) | 005 #2 | used account: deactivate only |
| T105 | [P] | 04 · FN-03 | F10 Entries list | P1 | T045–T064 · T078 (OP-14) | 005 #3 | source links |
| T106 | [P] | 04 · FN-04 | F10 Entry page JV-2026-004812 | P1 | T045–T064 · T078 (OP-14) | 005 #4 · XII | balanced; reverse only |
| T107 | [P] | 04 · FN-05 | F10 Posting rules | P1 | T045–T064 · T078 (OP-14) | 005 #5 | test on event; plain preview |
| T108 | [P] | 04 · FN-06 | F10 Not-posted queue | P1 | T045–T064 · T078 (OP-14) | 005 #6 | 2 items; empty state |
| T109 | [P] | 04 · FN-07 | F10 Cash & bank | P1 | T045–T064 · T078 (OP-14) | 005 #7 | per-user access |
| T110 | [P] | 04 · FN-08 | F10 Bank matching | P1 | T045–T064 · T078 (OP-14) | 005 #8 | 84 of 90; finish blocked |
| T111 | [P] | 04 · FN-09 | F10 Carrier settlements BS-1127 | P2 | T045–T064 · T078 (OP-14) | 005 #10 · 009 FR-082 | 2 differences |
| T112 | [P] | 04 · FN-10 | F10 Customer & vendor balances | P1 | T045–T064 · T078 (OP-14) | 005 #11 | aging buckets |
| T113 | [P] | 04 · FN-11 | F10 Receipt / payment voucher | P1 | T045–T064 · T078 (OP-14) | 005 #12 | WHT 1,500; approval |
| T114 | [P] | 04 · FN-12 | F10 Month close | P1 | T045–T064 · T078 (OP-14) | 005 #13 | close disabled while open items |
| T115 | [P] | 04 · FN-13 | F10 Financial statements hub | P1 | T045–T064 · T078 (OP-14) | 005 #14 · 004 #11 | posted-only banner; drill-down |
| T116 | [P] | 04 · FN-14 | F10 Budgets | P3 | T045–T064 · T078 (OP-14) | 005 #15 | variance view |
| T117 | [P] | 04 · FN-15 | F10 Currencies & revaluation | P3 | T045–T064 · T078 (OP-14) | 005 #16 | preview |
| T118 | [P] | 04 · FN-16 | F10 Tax reports | P2 | T045–T064 · T078 (OP-14) | 005 #17 | 157,690 / 129,400 / 28,290 |
| T119 | [P] | 04 · FN-17 | F10 E-invoice submissions | P2 | T045–T064 · T078 (OP-14) | 005 #18 · 006 FR-030 | rejected + resubmit |
| T120 | [P] | 04 · IV-01 | F10/F7 Taxes & charges list (account, empty, platform) | P1 | T045–T064 | 006 #1 | 3 variants; example per row |
| T121 | [P] | 04 · IV-02 | F10 Rule editor | P1 | T045–T064 | 006 #2 · FR-001 | plain summary; scheduled state |
| T122 | [P] | 04 · IV-03 | F10 Calculation settings + issue moments | P1 | T045–T064 | 006 #3 · FR-007/011 · X-10 | order + rounding + R5 |
| T123 | [P] | 04 · IV-04 | F10 Exemptions | P2 | T045–T064 | 006 #4 · FR-006 | expiry alert |
| T124 | [P] | 04 · IV-05 | F10 Template designer (logo) | P1 | T045–T064 | 006 #5 · FR-020 | A4/80 mm/AR/EN side by side; locked fields |
| T125 | [P] | 04 · IV-06 | F10 Templates list | P2 | T045–T064 | 006 #6 · FR-021 | default per scope |
| T126 | [P] | 04 · IV-07 | F10 Invoice MAD-2026-00042 + January what-if | P1 | T045–T064 | 006 #7 | 22,857 / 25,565.64 |
| T127 | [P] | 04 · IV-08 | F10 Credit note CN-2026-0007 | P1 | T045–T064 | 006 #8 | 1,881 |
| T128 | [P] | 04 · IV-09 | F10 Invoices list | P1 | T045–T064 | 006 #9 | empty teaches issue moments |
| T129 | [P] | 04 · IV-10 | F7 Platform billing | P1 | T045–T064 | 006 #10 · US3 | platform logo; by channel |
| T130 | [P] | 04 · IV-11 | F3 «فواتير المنصة» (+ فولت variant in F10) | P1 | T045–T064 | 006 #11 · E-17 | top-up receipt with fee |
| T131 | [P] | 04 · IV-12 | F10 80 mm receipt + لمسة receipt | P1 | T045–T064 | 006 #12 · E-14 | شامل 1,786.72; no tax for لمسة |

## Phase 5 · Message 05: integrations and reporting (003 + 004)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T132 | [P] | 05 · IN-01 | F11 Integrations catalog | P1 | T045–T064 | 003 #1 | Message 05 Q-01…Q-09 |
| T133 | [P] | 05 · IN-02 | F11 Connector setup (generated) | P1 | T045–T064 | 003 #2 | Message 05 Q-01…Q-09 |
| T134 | [P] | 05 · IN-03 | F11 Status & field mapping | P1 | T045–T064 | 003 #3 | Message 05 Q-01…Q-09 |
| T135 | [P] | 05 · IN-04 | F11 Connector health | P1 | T045–T064 | 003 #4 | Message 05 Q-01…Q-09 |
| T136 | [P] | 05 · IN-05 | F11 Logs | P2 | T045–T064 | 003 #5 | Message 05 Q-01…Q-09 |
| T137 | [P] | 05 · IN-06 | F11 Retry queue | P1 | T045–T064 | 003 #6 | Message 05 Q-01…Q-09 |
| T138 | [P] | 05 · IN-07 | F11 Custom connector builder | P2 | T045–T064 | 003 #7 | Message 05 Q-01…Q-09 |
| T139 | [P] | 05 · IN-08 | F11 Webhooks | P2 | T045–T064 | 003 #8 | Message 05 Q-01…Q-09 |
| T140 | [P] | 05 · IN-09 | F11 API keys | P2 | T045–T064 | 003 #9 | Message 05 Q-01…Q-09 |
| T141 | [P] | 05 · IN-10 | F7 Platform integrations + tenant health | P1 | T045–T064 | 003 #10 | Message 05 Q-01…Q-09 |
| T142 | [P] | 05 · IN-11 | F11 Live-switch confirmation | P1 | T045–T064 | 003 #11 | Message 05 Q-01…Q-09 |
| T143 | [P] | 05 · IN-12 | F11 «متاجر وماركت بليس» cards | P1 | T045–T064 | 003 #12 | Message 05 Q-01…Q-09 |
| T144 | [P] | 05 · IN-13 | F11 Marketplace connect wizard | P1 | T045–T064 | 003 #13 · X-04 | Message 05 Q-01…Q-09 |
| T145 | [P] | 05 · IN-14 | F11 Field ownership | P1 | T045–T064 | 003 #14 | Message 05 Q-01…Q-09 |
| T146 | [P] | 05 · IN-15 | F11 Product linking & dry run | P1 | T045–T064 | 003 #15 | Message 05 Q-01…Q-09 |
| T147 | [P] | 05 · IN-16 | F11 Mapping set | P1 | T045–T064 | 003 #16 · X-15 | Message 05 Q-01…Q-09 |
| T148 | [P] | 05 · IN-17 | F11 Sync dashboard & conflicts | P1 | T045–T064 | 003 #17 | Message 05 Q-01…Q-09 |
| T149 | [P] | 05 · IN-18 | F11 Imported order panel #3181 | P1 | T045–T064 | 003 #18 · X-01 | Message 05 Q-01…Q-09 |
| T150 | [P] | 05 · RP-01 | F12 Reports library | P1 | T045–T064 | 004 #1 | sums 25 / 1,284,000; RTL charts |
| T151 | [P] | 05 · RP-02 | F12 Report viewer «المرتجع حسب المحافظة» | P1 | T045–T064 | 004 #2 | sums 25 / 1,284,000; RTL charts |
| T152 | [P] | 05 · RP-03 | F12 Report builder | P2 | T045–T064 | 004 #3 | sums 25 / 1,284,000; RTL charts |
| T153 | [P] | 05 · RP-04 | F12 Calculated field editor | P2 | T045–T064 | 004 #4 | sums 25 / 1,284,000; RTL charts |
| T154 | [P] | 05 · RP-05 | F12 Pivot view | P2 | T045–T064 | 004 #5 | sums 25 / 1,284,000; RTL charts |
| T155 | [P] | 05 · RP-06 | F12/F6 Dashboard viewer (ملخص المتجر + فولت) | P1 | T045–T064 | 004 #6 · E-09 | sums 25 / 1,284,000; RTL charts |
| T156 | [P] | 05 · RP-07 | F12 Dashboard builder | P2 | T045–T064 | 004 #7 | sums 25 / 1,284,000; RTL charts |
| T157 | [P] | 05 · RP-08 | F12 KPI library | P1 | T045–T064 | 004 #8 · X-17 | sums 25 / 1,284,000; RTL charts |
| T158 | [P] | 05 · RP-09 | F12 Schedules | P2 | T045–T064 | 004 #9 | sums 25 / 1,284,000; RTL charts |
| T159 | [P] | 05 · RP-10 | F12 Export centre | P2 | T045–T064 | 004 #10 · B-18 | sums 25 / 1,284,000; RTL charts |

## Phase 6 · Message 06: purchasing, inventory, sales and agents (007 + 008)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T160 | [P] | 06 · PI-01 | F13 Inventory home | P1 | T045–T064 | 007 #1 | stock 23/4/19/40 · 9/1/8 · 2 |
| T161 | [P] | 06 · PI-02 | F13 Stock by product | P1 | T045–T064 | 007 #2 | stock 23/4/19/40 · 9/1/8 · 2 |
| T162 | [P] | 06 · PI-03 | F13 Stock movements | P2 | T045–T064 | 007 #3 | stock 23/4/19/40 · 9/1/8 · 2 |
| T163 | [P] | 06 · PI-04 | F13 Product form › inventory tab | P1 | T045–T064 | 007 #4 · E-13 | stock 23/4/19/40 · 9/1/8 · 2 |
| T164 | [P] | 06 · PI-05 | F13 Purchase requests | P2 | T045–T064 | 007 #5 | stock 23/4/19/40 · 9/1/8 · 2 |
| T165 | [P] | 06 · PI-06 | F13 Purchase order PO-2026-0117 | P1 | T045–T064 | 007 #6 | stock 23/4/19/40 · 9/1/8 · 2 |
| T166 | [P] | 06 · PI-07 | F13 Goods receipt GRN-2026-0098 (phone) | P1 | T045–T064 | 007 #7 | stock 23/4/19/40 · 9/1/8 · 2 |
| T167 | [P] | 06 · PI-08 | F13 Vendor bill + 3-way match | P1 | T045–T064 | 007 #8 | stock 23/4/19/40 · 9/1/8 · 2 |
| T168 | [P] | 06 · PI-09 | F13 Landed cost | P3 | T045–T064 | 007 #9 | stock 23/4/19/40 · 9/1/8 · 2 |
| T169 | [P] | 06 · PI-10 | F13 Transfers TR-2026-0044 | P1 | T045–T064 | 007 #10 | stock 23/4/19/40 · 9/1/8 · 2 |
| T170 | [P] | 06 · PI-11 | F13 Stock count (phone) | P2 | T045–T064 | 007 #11 | stock 23/4/19/40 · 9/1/8 · 2 |
| T171 | [P] | 06 · PI-12 | F13 Adjustments | P2 | T045–T064 | 007 #12 | stock 23/4/19/40 · 9/1/8 · 2 |
| T172 | [P] | 06 · PI-13 | F13 Reorder suggestions | P2 | T045–T064 | 007 #13 | stock 23/4/19/40 · 9/1/8 · 2 |
| T173 | [P] | 06 · PI-14 | F13 Batches & serials | P3 | T045–T064 | 007 #14 | stock 23/4/19/40 · 9/1/8 · 2 |
| T174 | [P] | 06 · PI-15 | F13 Vendors list + vendor page | P1 | T045–T064 | 007 #15 | stock 23/4/19/40 · 9/1/8 · 2 |
| T175 | [P] | 06 · SL-01 | F13 Sales home | P1 | T045–T064 | 008 #1 | tier math; fee hidden from agents/customers |
| T176 | [P] | 06 · SL-02 | F13 Orders all channels | P1 | T045–T064 | 008 #2 | tier math; fee hidden from agents/customers |
| T177 | [P] | 06 · SL-03 | F13/F3 Manual order form (فولت + لمسة #10491) | P1 | T045–T064 | 008 #3 · 001 C3 · B-12 | tier math; fee hidden from agents/customers |
| T178 | [P] | 06 · SL-04 | F13 Quotation QT-2026-0231 | P1 | T045–T064 | 008 #4 | tier math; fee hidden from agents/customers |
| T179 | [P] | 06 · SL-05 | F13 Customers + customer page | P1 | T045–T064 | 008 #5 | tier math; fee hidden from agents/customers |
| T180 | [P] | 06 · SL-06 | F13 Price lists | P1 | T045–T064 | 008 #6 | tier math; fee hidden from agents/customers |
| T181 | [P] | 06 · SL-07 | F13 Sales agents list + page | P1 | T045–T064 | 008 #7 | tier math; fee hidden from agents/customers |
| T182 | [P] | 06 · SL-08 | F13 Territories | P2 | T045–T064 | 008 #8 | tier math; fee hidden from agents/customers |
| T183 | [P] | 06 · SL-09 | F13 Targets & commission plans | P2 | T045–T064 | 008 #9 | tier math; fee hidden from agents/customers |
| T184 | [P] | 06 · SL-10 | F13 App · sales home | P1 | T045–T064 · T060 | 008 #10 | tier math; fee hidden from agents/customers |
| T185 | [P] | 06 · SL-11 | F13 App · new order/quotation | P1 | T045–T064 · T060 | 008 #11 | tier math; fee hidden from agents/customers |
| T186 | [P] | 06 · SL-12 | F13 App · visit check-in | P2 | T045–T064 · T060 | 008 #12 | tier math; fee hidden from agents/customers |
| T187 | [P] | 06 · SL-13 | F13 App · collection + receipt | P1 | T045–T064 · T060 | 008 #13 | tier math; fee hidden from agents/customers |
| T188 | [P] | 06 · SL-14 | F13 App · my commission | P2 | T045–T064 · T060 | 008 #14 | tier math; fee hidden from agents/customers |
| T189 | [P] | 06 · SL-15 | F13 Branches as sales points | P2 | T045–T064 | 008 #15 | tier math; fee hidden from agents/customers |
| T190 | [P] | 06 · SL-16 | F7 Fee schedules by channel | P1 | T045–T064 | 008 #16 · X-01 · B-13 | tier math; fee hidden from agents/customers |
| T191 | [P] | 06 · SL-17 | F7 Fee schedule version + confirm | P1 | T045–T064 | 008 #17 · X-01 · B-13 | tier math; fee hidden from agents/customers |
| T192 | [P] | 06 · SL-18 | F6 Product editor › أسعار الكميات | P1 | T045–T064 | 008 #18 | tier math; fee hidden from agents/customers |
| T193 | [P] | 06 · SL-19 | F13 Price list line › tiers | P1 | T045–T064 | 008 #19 | tier math; fee hidden from agents/customers |
| T194 | [P] | 06 · SL-20 | F2 Storefront tier table + cart | P1 | T045–T064 | 008 #20 | tier math; fee hidden from agents/customers |
| T195 | [P] | 06 · SL-21 | F13 App/portal catalog & cart with tiers | P1 | T045–T064 · T060 | 008 #21 | tier math; fee hidden from agents/customers |
| T196 | [P] | 06 · SL-22 | F13/F3 Order page fee panel | P1 | T045–T064 | 008 #22 | tier math; fee hidden from agents/customers |
| T197 | [P] | 06 · BP-01 | F13 Portal · طلباتي + طلب جديد | P2 | T061 (SH-17) | IA §4.7 · 008 FR-016 | credit 100,000 / 65,257 / 34,743; no fee |
| T198 | [P] | 06 · BP-02 | F13 Portal · فواتيري وكشف الحساب | P2 | T061 (SH-17) | IA §4.7 · 008 FR-016 | credit 100,000 / 65,257 / 34,743; no fee |
| T199 | [P] | 06 · BP-03 | F13 Portal · مدفوعاتي + حسابي | P2 | T061 (SH-17) | IA §4.7 · 008 FR-016 | credit 100,000 / 65,257 / 34,743; no fee |

## Phase 7 · Message 07: ERP setup, implementer console, platform admin (002)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T200 | [P] | 07 · ER-01 | F14 Services catalog «الخدمات اللي شغالة عندك» | P1 | T045–T064 | 002 #3 · FR-010/011/011a/011b · X-02 | Message 07 Q-01…Q-09 |
| T201 | [P] | 07 · ER-02 | F14 Company, branches, warehouses | P1 | T045–T064 | 002 #4 · FR-001 | Message 07 Q-01…Q-09 |
| T202 | [P] | 07 · ER-03 | F14 Users and roles | P1 | T045–T064 | 002 #5 · FR-024 · B-23 | Message 07 Q-01…Q-09 |
| T203 | [P] | 07 · ER-04 | F14 Custom fields | P1 | T045–T064 | 002 #6 · FR-020 | Message 07 Q-01…Q-09 |
| T204 | [P] | 07 · ER-05 | F14 Form layout editor | P2 | T045–T064 | 002 #7 · FR-021 | Message 07 Q-01…Q-09 |
| T205 | [P] | 07 · ER-06 | F14 Numbering series | P1 | T045–T064 | 002 #8 · FR-022 · X-23 | Message 07 Q-01…Q-09 |
| T206 | [P] | 07 · ER-07 | F14 Workflow & approval builder | P1 | T045–T064 | 002 #9 · FR-023 | Message 07 Q-01…Q-09 |
| T207 | [P] | 07 · ER-08 | F14 Audit trail | P1 | T045–T064 | 002 #12 · FR-027 · X-18 | Message 07 Q-01…Q-09 |
| T208 | [P] | 07 · ER-09 | F14 Import centre | P1 | T045–T064 | 002 #13 · FR-034 | Message 07 Q-01…Q-09 |
| T209 | [P] | 07 · ER-10 | F14 Implementer home | P2 | T045–T064 | 002 #14 · FR-030 | Message 07 Q-01…Q-09 |
| T210 | [P] | 07 · ER-11 | F14 Setup wizard | P2 | T045–T064 | 002 #15 · FR-031 | Message 07 Q-01…Q-09 |
| T211 | [P] | 07 · ER-12 | F14 Industry templates | P2 | T045–T064 | 002 #16 · FR-032 | Message 07 Q-01…Q-09 |
| T212 | [P] | 07 · ER-13 | F14 Sandbox diff & promote | P2 | T045–T064 | 002 #17 · FR-033 · X-22 | Message 07 Q-01…Q-09 |
| T213 | [P] | 07 · PA-01 | F7 Admin home «المنصة سليمة؟» | P1 | T059 (SH-15) | IA §5 (platform admin) | reason + audit on every action |
| T214 | [P] | 07 · PA-02 | F7 الشركات (tenants) | P1 | T059 (SH-15) | 002 #18 · X-05 · X-06 | reason + audit on every action |
| T215 | [P] | 07 · PA-03 | F7 الخدمات والأسعار | P1 | T059 (SH-15) | 002 #19 · FR-011 | reason + audit on every action |
| T216 | [P] | 07 · PA-04 | F7 الشركاء والمنفّذين | P2 | T059 (SH-15) | 002 #20 | reason + audit on every action |
| T217 | [P] | 07 · PA-05 | F7 التشغيل (operations overview) | P2 | T059 (SH-15) | 002 #21 | reason + audit on every action |
| T218 | [P] | 07 · PA-06 | F7 فلوس المنصة | P2 | T059 (SH-15) | IA §4.4 · 002 FR-004 | reason + audit on every action |

## Phase 8 · Verification (after each message and at the end)

| Task | [P] | Message · ID | File · frame | Priority | Depends on | Trace | Acceptance check |
|---|---|---|---|---|---|---|---|
| T219 | | — · RE-TEST-01 | Export all files after each message and send them back for a re-test | P1 | each phase | — | the message's Q-checks re-checked on the export |
| T220 | | — · RE-TEST-02 | Re-run the 100 scenarios of 001 (scenarios.md) on files 1–7 | P1 | T001–T016 | 001 SC-001…SC-100 | all 100 executable |
| T221 | | — · RE-TEST-03 | 3-click table (40 tasks) on the final designs | P1 | T002–T218 | IA §10 | every row ≤ 3 clicks |
| T222 | | — · RE-TEST-04 | Glossary and masking sweep across files 1–14 | P1 | T218 | analysis-cross-feature §4 · Principle III | 0 forbidden words; before confirmation only the fields open in the company's mode are visible, and all لمسة frames stay «مخفي» |

## Phase 9 · Later rounds

The IDs of these rounds are tracked in their own message and report. This table is the index. «Delivered» is what Duet reports. A round counts as done only after an independent retest.

| Round | IDs | Message | Delivered | Retest |
|---|---|---|---|---|
| 7 | R7-01…R7-37 | [09-retest-fixes.md](09-retest-fixes.md) | yes, merged into `main` | accepted, [retest-round8.md](retest-round8.md) |
| 8 | R8-01…R8-04 | [10-visual-polish.md](10-visual-polish.md) | yes, merged into `main` | accepted after 16 fixes, [retest-round10-fixes.md](retest-round10-fixes.md) |
| 9 | R9-01…R9-15 | [11-admin-options.md](11-admin-options.md) | yes, merged into `main` | accepted after 16 fixes, [retest-round10-fixes.md](retest-round10-fixes.md) |
| 10 | R10-01…R10-29 | [12-everything-configured.md](12-everything-configured.md) | yes, merged into `main`; R10-27 Partly (settings screens of files 4, 10, 11, 12, 13 not reviewed) | accepted after 16 fixes, [retest-round10-fixes.md](retest-round10-fixes.md). R10-27 and the small leftovers moved to R11-12 and R11-19 |
| 11 | R11-01…R11-19 | [13-review-fixes.md](13-review-fixes.md) | yes, merged into `main` | accepted, [retest-round11.md](retest-round11.md): 12 items as delivered, 7 completed by us in the design files |

Checks T005, T008, T014, T084 and T222 were rewritten on 2026-12-22 to match constitution 2.0.0.

## Coverage summary

Every screen listed in the «Screens to design» sections of specs 002–009 is traced to exactly one task, and therefore to exactly one message. Shared screens are drawn once and traced to both specs.

| Spec | Screens in spec | Covered by tasks | Missing | Message(s) |
|---|---|---|---|---|
| 002 | 22 | 22 | — | 02, 03 (#11), 07 |
| 003 | 18 | 18 | — | 05 |
| 004 | 11 | 11 | — | 05, 04 (#11) |
| 005 | 18 | 18 | — | 04, 03 (#9) |
| 006 | 12 | 12 | — | 04 |
| 007 | 15 | 15 | — | 06 |
| 008 | 22 | 22 | — | 06 |
| 009 | 38 | 38 | — | 03 |
| **Total** | **156** | **156** | | |

**Shared screens drawn once:**
- 002 #11 (notification rules) and 009 W21 → OP-21.
- 004 #11 and 005 #14 (financial statements) → FN-13.
- 005 #9 (agent custody & hand-over) and 009 W14/W15 → OP-14 and OP-15.
- 009 W16 (couriers) and 008 #7 (sales agents) are two views of one agent list (X-08): OP-16 and SL-07.

**IA and design-system tasks with no spec screen number:** DSX-01…DSX-28, SH-01…SH-06, SH-10, SH-12…SH-20, BP-01…BP-03, PA-01, PA-06, plus the 01b delta tasks DL-01…DL-15.

| Message | Tasks |
|---|---|
| 01 (master) | 1 (wraps every ID of the master message) |
| 01b | 15 |
| 02 | 48 |
| 03 | 38 |
| 04 | 29 |
| 05 | 28 |
| 06 | 40 |
| 07 | 19 |
| Verification | 4 |
| **Total** | **222** |
