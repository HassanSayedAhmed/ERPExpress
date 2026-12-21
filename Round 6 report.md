# Round 6 report

## Message 01b · delta on files 1, 2, 3, 6, 7

| ID | State | File · frame |
|---|---|---|
| DL-01 | Done | File 3 · R6Wallet "الرسوم بتتخصم إمتى؟" phone + desktop (channel column note) |
| DL-02 | Done | File 3 · R6Orders "سيناريو: طلب يدوي بعد إلغاء" #10491 |
| DL-03 | Done | File 3 · Top up (breakdown, minimum 200), R6Wallet mobile wallet / card / Fawry, paid TP-2026-118163, English top-up |
| DL-04 | Done | File 3 · Wallet states "سيناريو: الرصيد −250" and "−500"; file 1 states.md B-10 footnote |
| DL-05 | Done | File 2 · R6Checkout "سيناريو: متجر رصيده −500" |
| DL-06 | Done | File 3 · R6Orders "سيناريو: الرصيد −40" reveal; file 1 ConfirmDialog rule |
| DL-07 | Done | File 3 · R6Orders block menu, dialog, #10492; file 6 · R6Blocked customer, dialog, settings list, unblock |
| DL-08 | Done | File 2 · R6Checkout 3-waiting-orders error AR + EN |
| DL-09 | Done | File 7 · R6Protection WhatsApp cost tile, protection limits card, 2 abuse signals; file 3 · "سيناريو: طلبات كتير مرة واحدة" |
| DL-10 | Done | File 7 · R6Protection top-up fees table with reason and history |
| DL-11 | Done | File 7 · Merchants filter chip "الكارت متوقف (−500) 3" |
| DL-12 | Done | Spelling check "لسه بيجهّز" |
| DL-13 | Done | File 1 · MaskedCustomer rule line AR + EN |
| DL-14 | Done | No nav polish, as asked |
| DL-15 | Done | Spec section "قرارات 21 ديسمبر 2026" (written with the final spec update) |

Q-01 … Q-11: all Pass. Q-10: only the Voice card's «مش بنكتب» column in file 1 lists "رسوم المنصة", as the word not to use.

Screens: file 2 29 · file 3 32 · file 6 41 · file 7 20 (total across files 1–7: 214).
Choices: retired "مفيش اشتراك" in file 4 onboarding and file 6 sign-up changed to "رسوم شهرية" wording.

## Message 02 · app shell, navigation and ERP components (files 1, 7 and new file 8)

| ID | State | File · frame |
|---|---|---|
| DSX-01 … DSX-28 | Done | File 1 · group "ERP": ERPPageHeader, ERPHelpPopover, ERPCalcBreakdown, ERPStatusChip, ERPWhatNextCard, ERPSetupChecklist, ERPTeachingEmpty, ERPDataList, ERPFiltersDrawer, ERPDocumentPage, ERPLineItemsEditor, ERPApprovalBar, ERPTimeline, ERPTreeView, ERPPermissionMatrix, ERPConditionBuilder, ERPMappingTable, ERPFormBuilderFields, ERPScanStation, ERPMoneyMilestones, ERPKpiTile, ERPChartCard, ERPPrintPreview, ERPAmountInWords, ERPSandboxAndSupport, ERPModuleState, ERPGlossaryTerm, ERPTourStep. Each shows AR + EN, light + dark |
| SH-01 | Done | File 8 · SH-01 Desktop header (لمسة, فولت, menus open) |
| SH-02 | Done | File 8 · SH-02 Sidebar store-only, with Overview redrawn inside the shell |
| SH-03 | Done | File 8 · SH-03 Sidebar ERP (collapsed + 4 groups open) |
| SH-04 | Done | File 8 · SH-04 Sidebar by role (نهى، رامي، إسلام، هشام، مصطفى) |
| SH-05 | Done | File 8 · SH-05 Phone shell (5 roles + «المزيد») |
| SH-06 | Done | File 8 · SH-06 «+ جديد» (owner, accountant, warehouse) |
| SH-07 | Done | File 8 · SH-07 Palette desktop (3), shortcuts and states (4), phone (3) |
| SH-08 | Done | File 8 · SH-08 Scope switcher, scope banner, one-branch لمسة |
| SH-09 | Done | File 8 · SH-09 «مستنياك» list + preview, reject with reason, empty |
| SH-10 | Done | File 8 · SH-10 Notifications |
| SH-11 | Done | File 8 · SH-11 a) to g) homes + first day |
| SH-12 | Done | File 8 · SH-12 Settings levels 1, 2, 3 |
| SH-13 | Done | File 8 · SH-13 Help menu, help centre, كلّمنا, الجديد, tour on الحسابات |
| SH-14 | Done | File 8 · SH-14 Implementer console + client sandbox |
| SH-15 | Done | File 8 · SH-15 Admin shell with Dashboard; same frame added to file 7 "Dashboard · new admin shell (Round 6)" |
| SH-16 | Done | File 8 · SH-16 Agent app: 3 tab bars + company-code login |
| SH-17 | Done | File 8 · SH-17 B2B portal shell |
| SH-18 | Done | File 8 · SH-18 Under review, الحسابات paused (read only), services teaser |
| SH-19 | Done | File 8 · SH-19 English header, sidebar, home b), palette |
| SH-20 | Done | File 8 · SH-20 3-click check |

Q-01 Pass · Q-02 Pass · Q-03 Pass · Q-04 Pass · Q-05 Pass · Q-06 Pass · Q-07 Pass · Q-08 Pass · Q-09 Pass · Q-10 Pass.

Screens: file 1 51 components (28 new) · file 8 30 · file 7 21.

Choices:
- لمسة's "المحفظة" moved from the sidebar to the header chip; "الخصومات" and "تصميم المتجر" sit inside "المتجر", so the 7 items match SH-02.
- Dispatcher sidebar is الرئيسية · التوصيل · التقارير; sales manager is الرئيسية · المبيعات · التقارير (the prompt did not list them).
- Sidebar-only frames in SH-03/SH-04 and the login frame in SH-16 are component crops, so they carry no page header or search box; every page frame has both.
- File 7's other admin pages keep their old sidebar until message 07.
- The ScanStation keeps its Arabic hint inside the English preview (the scan field is shared); the English job chips are listed in message 03.

## Message 03 · delivery operations and the courier app (new file 9)

| ID | State | Frames |
|---|---|---|
| OP-01 | Done | Delivery home · today, first day, loading per tile |
| OP-02 | Done | Shipments list (6 stages), status dictionary (19), list states |
| OP-03 | Done | Shipment VLT-5530127, بوسطة shipment, closed «البيانات اتقفلت» |
| OP-04 | Done | Create shipment · simple and advanced, duplicate warning, 90 ج.م breakdown |
| OP-05 | Done | Import · upload, row report 182 / 3, partial success |
| OP-06 | Done | Pickups list, courier rejected, list states |
| OP-07 | Done | Scan station · 12 of 18, wrong route, duplicate, unexpected, scanner offline |
| OP-08 | Done | Dispatch board · routes, suggested courier, #3190 blocked, outside-route بوسطة |
| OP-09 | Done | Run sheet KD-MAD-2026-01842 · live, courier not accepted |
| OP-10 | Done | Live map · during runs, empty state |
| OP-11 | Done | Undelivered and returns · bulk, max attempts, list states |
| OP-12 | Done | Branch transfer BT-2026-0071 · 58 of 60, INC-2026-0019 |
| OP-13 | Done | Stocktake · 47 / 46 / 1 |
| OP-14 | Done | Hand-over · سيد today, TS-MAD-2026-0611 yesterday, difference states |
| OP-15 | Done | Cash with couriers · 15,080, all handed over, list states |
| OP-16 | Done | Couriers list, حسن page with blocked deactivation, list states |
| OP-17 | Done | Routes and zones · tree, map, overlap warning |
| OP-18 | Done | Delivery price lists · R9 note, «?» columns, 90 ج.م calculator |
| OP-19 | Done | Commission lists · preview 4,870 ج.م |
| OP-20 | Done | Delivery settings · mode, proof, attempts, reasons, advanced |
| OP-21 | Done | Notification matrix · events × recipients × channels, template editor, locked WhatsApp confirmation |
| OP-22 | Done | (P3 · وضع شركة شحن) shipper statement and payout |
| OP-23 | Done | (P3 · وضع شركة شحن) shipper portal, registration pending |
| OP-24 | Done | (P3 · وضع شركة شحن) support desk |
| AP-01 … AP-14 | Done | Courier app: login (4), today (4 incl. offline and high contrast), accept (2), pickups (2), deliveries (2), shipment card (2), deliver (4), not delivered (3), returns, transfer (2), فلوسي (AR, EN, high contrast), notifications, account, sync (2) |

Q-01 … Q-10: all Pass.

Screens: file 9 38.

Choices:
- Courier tabs follow spec 009 (النهارده · استلامات · توصيلات · فلوسي · حسابي); file 8's agent shell was updated to match. Scanning is a big button inside each tab.
- R3's privacy rule is written once, on the web delivery settings page; the app itself never mentions call logs or SMS.
- The P3 frames are drawn in a separate account «سريع للتوصيل» so they never appear in فولت's sidebar.
- List states (empty, loading, error, offline) are drawn next to each list as a states frame.

## Message 04 · accounting, invoices, tax and service charges (new file 10, files 3 and 7)

| ID | State | File · frames |
|---|---|---|
| FN-01 | Done | 10 · «فلوسي فين» owner, accountant, first time |
| FN-02 | Done | 10 · Chart of accounts (tree + sheet, "عليه حركات"), list states |
| FN-03 | Done | 10 · Entries list, list states |
| FN-04 | Done | 10 · JV-2026-004812 posted / unbalanced draft "فيه فرق 200" / reversed; JV-2026-004813 |
| FN-05 | Done | 10 · Posting rules with test on TS-MAD-2026-0611 and missing-rule warning |
| FN-06 | Done | 10 · Not-posted queue (2) and empty |
| FN-07 | Done | 10 · Cash and bank |
| FN-08 | Done | 10 · Bank matching 84 of 90, finish disabled |
| FN-09 | Done | 10 · Carrier settlement BS-1127 |
| FN-10 | Done | 10 · Balances with aging, statement for سنتر الهدى, list states |
| FN-11 | Done | 10 · RC-2026-1180 and PV-2026-0412 (withholding 1,500, approval) |
| FN-12 | Done | 10 · Month close (button disabled), reopen with reason |
| FN-13 | Done | 10 · Statements hub (accountant) and «كسبت كام» (owner) |
| FN-14 | Done | 10 · Budgets with variance chart |
| FN-15 | Done | 10 · Currencies and revaluation |
| FN-16 | Done | 10 · VAT 157,690 / 129,400 / 28,290 and withholding |
| FN-17 | Done | 10 · E-invoice list and resend dialog |
| IV-01 | Done | 10 · (a) فولت rules, (b) لمسة empty; 7 · (c) platform rules |
| IV-02 | Done | 10 · Rule editor, scheduled service charge with example 25,565.64 |
| IV-03 | Done | 10 · Order, rounding, issue moments, live example 22,857 |
| IV-04 | Done | 10 · Exemptions with expiry alert |
| IV-05 | Done | 10 · Template designer (A4 AR, 80 mm, A4 EN), locked e-invoice fields |
| IV-06 | Done | 10 · Templates by document, branch and channel |
| IV-07 | Done | 10 · MAD-2026-00042 issued / partly credited / states; سيناريو: فاتورة 2 يناير 2027 |
| IV-08 | Done | 10 · CN-2026-0007 (1,881) |
| IV-09 | Done | 10 · Invoices list, teaching empty state, list states |
| IV-10 | Done | 7 · Platform billing, PF-2026-11-0418, PF-2026-11-0419 |
| IV-11 | Done | 3 · فواتير المنصة (desktop + phone); 10 · فولت variant |
| IV-12 | Done | 10 · 80 mm MAD-R-2026-00517, لمسة receipt phone + A4 |

Q-01 … Q-10: all Pass.

Screens: file 10 30 · file 7 23 · file 3 33.

Choices:
- File 8 numbers (accountant home, help tour, owner home, B2B portal) were aligned to these sample figures.
- Owner invoice pages link to "في الحسابات" instead of the entry number, so owners never see the word قيد.
- The design-system DocumentPage preview now shows the real MAD-2026-00042 lines (120 × 165).

## Message 05 · integrations, marketplaces, reports and dashboards (new files 11, 12; files 6, 7)

| ID | State | File · frames |
|---|---|---|
| IN-01 | Done | 11 · Catalog (payment for customers, carriers, first time + locked card) |
| IN-02 | Done | 11 · بوسطة setup, test states |
| IN-03 | Done | 11 · بوسطة statuses ↔ 19 statuses, unmapped blocks live, masked sample |
| IN-04 | Done | 11 · Health (فيه مشكلة) and the three states |
| IN-05 | Done | 11 · Logs with masked payload, list states |
| IN-06 | Done | 11 · Retry queue, ignore with reason, list states |
| IN-07 | Done | 11 · Custom connector «سريع إكسبريس», test failed, version states |
| IN-08 | Done | 11 · Webhooks, secret shown once, event catalog |
| IN-09 | Done | 11 · API keys, shown once, expired / revoked |
| IN-10 | Done | 7 · Platform integrations with «صحة الربط عند الشركات» (new frame next to the old one) |
| IN-11 | Done | 11 · Paymob live-switch confirmation |
| IN-12 | Done | 11 · 5 marketplaces + Amazon.eg, Noon, Jumia «قريبًا» |
| IN-13 | Done | 11 · Wizard steps 1–2, test errors incl. R4, Odoo extra step |
| IN-14 | Done | 11 · «مين المرجع», stock locked |
| IN-15 | Done | 11 · Dry run 212 / 6 / 4 / 3, large catalog progress |
| IN-16 | Done | 11 · Mapping set with tier note |
| IN-17 | Done | 11 · Sync dashboard, 2 conflicts, all in sync |
| IN-18 | Done | 11 · #3181 panel, fee 15 on 1,198, write-back failed |
| RP-01 | Done | 12 · Library, empty «بتاعتي», list states |
| RP-02 | Done | 12 · «المرتجع حسب المحافظة» (25), Cairo drill-down, states |
| RP-03 | Done | 12 · Builder «المبيعات حسب القناة والشهر», states |
| RP-04 | Done | 12 · Calculated field «متوسط قيمة الطلب» |
| RP-05 | Done | 12 · Pivot channel × month |
| RP-06 | Done | 12 · لمسة «ملخص المتجر», فولت owner with one widget failing, TV mode; same board in file 6 |
| RP-07 | Done | 12 · Dashboard builder |
| RP-08 | Done | 12 · KPI library (6 definitions) |
| RP-09 | Done | 12 · Schedules, failed run, schedule sheet with preview |
| RP-10 | Done | 12 · Export centre, list states |

Q-01 … Q-09: all Pass.

Screens: file 11 17 · file 12 10 · file 6 42 · file 7 24.

Choices:
- File 7's old Integrations frame stays as it was; the updated version is a new frame in the new admin shell.
- The platform admin health table names the store's own card connector by its provider only (Kashier), so the two Paymob roles never share a screen.
- Average order value uses 1,742 orders as a sample count (the prompt gave no order count for فولت).

## Message 06 · purchasing, inventory, sales channels, quantity pricing, sales agents (new file 13; files 2, 3, 6, 7)

| ID | State | File · frames |
|---|---|---|
| PI-01 | Done | 13 · Owner today (5 tiles, 4 tasks), first time «ابدأ باستيراد المخزون» |
| PI-02 | Done | 13 · موبايل نوفا 12 grid with «?» per column, «مع المناديب 2», help pop-up |
| PI-03 | Done | 13 · Movements with source links, list states |
| PI-04 | Done | 13 · Inventory tab (IMEI, reorder 15/10, vendor, cost method), purchasing off |
| PI-05 | Done | 13 · PR list (PR-2026-0052), create from suggestions, list states |
| PI-06 | Done | 13 · PO-2026-0117, PO-2026-0119 with ApprovalBar, 5 states, list states |
| PI-07 | Done | 13 · GRN-2026-0098 phone «اتعدّ 38 من 40» with IMEI, over-receipt, batch/expiry |
| PI-08 | Done | 13 · VB-2026-0233 3-way match, 50 × 38 = 1,900, approval |
| PI-09 | Done | 13 · Landed cost 9,500 ÷ 38 = 250, posting preview |
| PI-10 | Done | 13 · TR-2026-0044 in transit, receive with discrepancy, list states |
| PI-11 | Done | 13 · Blind count (phone), variance −3 كابل = −285, list states |
| PI-12 | Done | 13 · Damage 2 × شاحن = −460 with approval, list states |
| PI-13 | Done | 13 · 4 suggestions with reasons, none state |
| PI-14 | Done | 13 · IMEI 35-209900-176148-1 → VLT-5530127, empty expiry list |
| PI-15 | Done | 13 · Vendors list, نوفا مصر page with registry alert, list states |
| SL-01 | Done | 13 · هشام home (14/6/3, 66%/47%, approval, visits), «مستنياك» with all 3 approvals |
| SL-02 | Done | 13 · All channels with chips and legend, empty per channel, list states |
| SL-03 | Done | (a) 13 · فولت manual order + credit hold; (b) 3 · لمسة manual order → #10491 |
| SL-04 | Done | 13 · QT-2026-0231 (122,760) with ApprovalBar, expired, list states |
| SL-05 | Done | 13 · Customers with storefront banner, سنتر الهدى page, list states |
| SL-06 | Done | 13 · قطاعي / جملة, precedence + example 165, overlap warning, list states |
| SL-07 | Done | 13 · Agents (role chip مبيعات), وليد page, deactivation blocked, list states |
| SL-08 | Done | 13 · Territories + map drawing, overlap warning, list states |
| SL-09 | Done | 13 · Plan editor, summary, November preview, statements, list states |
| SL-10 | Done | 13 · Agent app home, offline |
| SL-11 | Done | 13 · Customer/catalog, cart within allowance, over allowance, offline queued |
| SL-12 | Done | 13 · Visit check-in 11:10 ص, location off |
| SL-13 | Done | 13 · Collection on MAD-2026-00031, receipt RC-2026-1180 |
| SL-14 | Done | 13 · My commission 3,934.50 |
| SL-15 | Done | 13 · فرع المعادي settings |
| SL-16 | Done | 7 · Cards per channel, gap error, calculator (40 · 49.50), minimum-fee warning frame |
| SL-17 | Done | 7 · New version 40 → 35, 46 companies, notice, confirm with reason, past date blocked |
| SL-18 | Done | 6 · Product editor tiers, gap error 5/7, not-cheaper + below-cost warnings |
| SL-19 | Done | 13 · جملة كابل tiers (minimum 10), inherited product tiers greyed, gap error |
| SL-20 | Done | 2 · Product page (12 × 225 = 2,700, nudge), cart badge, price-changed banner, EN product + cart |
| SL-21 | Done | 13 · Agent catalog chips + hint, offline price-changed flag, portal cart |
| SL-22 | Done | (a) 13 · #3175 fee panel for owner, same order without it for هشام; (b) 3 · #10489 «هتتخصم لما الطلب يتأكد · 15 ج.م» |
| BP-01 | Done | 13 · طلباتي, طلب جديد (متاح 34,743), over-credit, list states |
| BP-02 | Done | 13 · Invoices + statement (65,257), list states |
| BP-03 | Done | 13 · Payments (RC-2026-1180), account, list states |

Q-01 … Q-09: all Pass. (Q-03: no frame in the agent app, the wholesale portal or the storefront mentions the order fee.)

Screens: file 2 30 · file 3 34 · file 6 43 · file 7 26 · file 13 36 · new this message 42 (36 + 6).

Choices:
- The agent app uses the SH-16 sales tabs (عملائي · طلب جديد · زياراتي · تحصيلاتي · هدفي); its home is the عملائي tab.
- سموحة shows «جاي 10» from TR-2026-0044; the reorder suggestion still counts only what is available and says so in the reason.
- Sample values the prompt did not give: inventory value 1,126,450, سماعة نوفا بودز below its limit, تيشيرت قطن بيزك cost 140 (for the below-cost warning), November commission example (410,000 vs 380,000 → 6,300).
- The فولت manual order example is 30 × كابل at 180 (fee 30 under the يدوي table, same as the store table).

## Message 07 · ERP setup, implementer console, platform admin (new file 14; file 7)

| ID | State | File · frames |
|---|---|---|
| ER-01 | Done | 14 · 7 services on (1,140 = 300 + 360 + 240 + 240), turn on «الدعم والشكاوى» (103.23, 2,310, 1 يناير), turn off, balance not enough, «موقوف لعدم الرصيد», pending request |
| ER-02 | Done | 14 · Tree + form + map pin + manager, «شركة ← فرع ← مخزن», duplicate code, teaching empty state |
| ER-03 | Done | 14 · Roles + PermissionMatrix + field rules + record scope, invite, «اتفرّج كأنك رامي عزت», role in use, last owner, list states |
| ER-04 | Done | 14 · «يوم الزيارة المفضل» editor + preview (implementer, sandbox), used-field warning, archived field, list states |
| ER-05 | Done | 14 · Form layout with locks, unsaved bar, drag hint |
| ER-06 | Done | 14 · MAD-{السنة}-{#####} → MAD-2026-00043, yearly reset, gap log, series exhausted |
| ER-07 | Done | 14 · Purchase-order approval (نسخة 2 شغالة / نسخة 1 متقفلة), escalation, delegation, 3 states, list states |
| ER-08 | Done | 14 · Audit with filters, before → after with references only, «السجل ده محدش يقدر يعدّله», list states |
| ER-09 | Done | 14 · Steps 3–5 (212 / 209 / 3), row errors, partial success, list states |
| ER-10 | Done | 14 · داليا home (فولت 100%, مخبز الريف 60%, توزيع الصفا 70%), tasks, access expired, list states |
| ER-11 | Done | 14 · مخبز الريف wizard, 10 steps, step 5 open with «ليه مهمة» and default |
| ER-12 | Done | 14 · 6 templates with «هيتضاف إيه», applied + conflict |
| ER-13 | Done | 14 · 7 changes (2 حقول · 1 سير عمل · 4 صلاحيات), owner approval, promoted / rolled back / conflict |
| PA-01 | Done | 7 · «المنصة سليمة؟» task cards + KPIs (1,284 · 9,330 · 128,940 · 1.02) |
| PA-02 | Done | 7 · Companies list with legend, فولت detail tabs, «قيد المراجعة» with reason, support entry with reason and end time, inside as support, create step 1, list states |
| PA-03 | Done | 7 · Dependencies, prices per user / agent, bundle, new price with reason, history, link to «رسوم الطلب حسب القناة» |
| PA-04 | Done | 7 · النخبة (3 منفّذين · 11 شركة), access windows, expiring alert, list states |
| PA-05 | Done | 7 · 7 KPI tiles with «?», table per account, drill only as support, no-data state |
| PA-06 | Done | 7 · Liability 2.84 مليون, fee revenue 2.04 مليون, services revenue, top-ups and adjustments, link to IV-10 |

Q-01 … Q-09: all Pass.
- Q-07: the implementer list in file 8 (SH-14) used «بيتجهّز» and «مسودة»; it now uses «لسه بيجهّز» and «شغال» with the same 3 accounts as file 14.
- Q-09: new frames in files 8–14 use the file 8 shells (workspace, agent app, B2B portal, implementer, admin); the 3-click table from message 02 still holds, since no navigation item moved.

Screens per file after round 6: 1 52 · 2 30 · 3 34 · 4 20 · 5 49 · 6 43 · 7 32 · 8 30 · 9 38 · 10 30 · 11 17 · 12 10 · 13 36 · 14 13 · total 434.

Choices:
- ER-04 is shown as the implementer in فولت's sandbox (matching the audit sample); the other account pages are shown as the owner.
- Services revenue for December (41,860) and the bundle price (600) are sample values the prompt did not give.
- PA-05 shows فولت's cash with agents as 35,080 = 15,080 delivery + 20,000 sales.
