# Round 6 retest fixes · 21 December 2026

Every item in the 8 fix boxes of `specs/duet/08-retest-fixes.md` (from the retest in `retest-round6.md`) is done. All pages now hold **435 screens**: page 7 gained one board. The spec has a new section, "Round 6 retest fixes (21 December 2026)".

Checks after the rebuild: no `undefined`, `[object Object]` or `NaN%` on any page; tags balanced on every page; no boards overlapping; retired words only in the DS Voice glossary column. Screens were not checked visually, so a frame whose content grew may clip at the bottom.

## The 6 P1 business-rule breaks

| # | State | Fixed by |
|---|---|---|
| 1 Masking | Done | Q-07: page 13 keeps VLT-5530140 «مؤكد»; the hidden-data row uses VLT-5530161 |
| 2 Two Paymob roles | Done | Q-01: own wallet tile on page 7 IN-10; old card-gateway block on page 7 Integrations replaced by a note |
| 3 Blocking a number | Done | DL-07: 21 Dec block model on page 6 Customers states and Store settings |
| 4 Re-posting a reversed entry | Done | FN-04: reversed frame has only the link, no «رحّل» |
| 5 Suspended for balance | Done | ER-01: page 14 and page 8 SH-18 no longer say «يكفي» |
| 6 Door refusal | Done | AC-26: fixed sentence deleted from page 5 terms |

## Fix 1 · Master message (pages 1–7) and glossary sweep

| ID | State | Page · what changed |
|---|---|---|
| AC-26 | Done | 5 · terms follow the store setting only |
| AC-27 | Done | 2 · order placed copy; 4 and 5 · «مسح الفلاتر» |
| SW-10 / S-10 | Done | 5 · review page uses #10452 · 15 ديسمبر |
| AC-37 | Done | 1, 8, 9 · speaker SVG in place of the emoji |
| T222 | Done | 2, 6 · quantity prices say «مستوى كمية», never «شريحة» |
| AC-48 | Done | 3 · card-pending order is #10493 |
| DS-24 | Done | 1 · WhatsApp templates use the per-type orders, «undefined» removed, «18 قالب» header, voice switch |
| S-11 | Done | 5 · reminder #10477 8:12 ص, cancelled #10445 11:40 ص |
| AC-38 | Done | 1 · ConfirmationTimeline English column completed |
| AC-39 | Done | 5 · home desktop footer has all 6 links |
| AC-47 | Done | 7 · new board R6AdminListStates: 6 admin lists with empty, loading, error, offline |
| AC-18 | Done | 2 · «شحن لـ 25 محافظة · 2 لـ 6 أيام» (Arabic and English) |
| AC-36 | Done | Timeline, toast and customer card text at 15/24; state text 16/27 |
| AC-22 | Done | 2 · Saudi WhatsApp time 12:05 م |
| SD-04 | Done | 2 · desktop phone 012 9876 5432 |
| SD-03 | Done | 2, 5 · voice caption «فولت: مذكر · بيت العسل: محايد» |
| A-04 | Done | 7 · history row by كريم الشاذلي |
| M-25 | Done | 6 · review #10452 «أحمد · الجيزة» |
| SD-10 | Done | 8 · palette sample 799 ج.م |
| B-13 | Done | 6 · «اعمل شحنة للطلبات المؤكدة»; 13 · «من متجرك الإلكتروني» |

## Fix 2 · Message 01b

| ID | State | Page · what changed |
|---|---|---|
| DL-07 | Done | 6 · block button, dialog with 3 reasons, banner «من طلب #10452 · حظره مصطفى عادل …», list without digits, «إلغاء الحظر» |
| DL-03 | Done | 3 · top-up paid line 513 / 500 / 13; Paymob and Fawry 513; English «Pay EGP 513» |
| DL-06 | Done | 3 · −40 reveal dialog final copy, «اكشف البيانات» disabled |
| DL-02 | Done | 3 · card-pending order #10493 |
| DL-11 | Done | 7 · merchants chip and row, renamed «وصل حد المديونية (−500) 3» (see DL-16) |
| DL-09 | Done | 7 · one set of WhatsApp costs; signal «38 طلب من 13 رقم في ساعة · 0 اتأكد»; 2 new cases and tabs «الكل 11» |
| DL-12 | Done | 4, 6 · "No monthly fee for the store." |
| DL-15 | Done | Spec · exact strings and captions for decisions 3–9 |
| DL-16 | Done | 7 · debt-floor card on and off, merchant-detail override with reason, chip; 3 · −500 copy and new frame «سيناريو: طلب يدوي والرصيد −500» |

## Fix 3 · Message 02 (shell and ERP components)

| ID | State | Page · what changed |
|---|---|---|
| SH-17 | Done | 8 · #3175 22,857 «مؤكد» → MAD-2026-00042; #3142 42,400 |
| DSX-10 | Done | 1 · document page with draft, waiting and cancelled states; calc 20,050 · 2,807 · 22,857 |
| DSX-11 | Done | 1 · qty 5 «قطاعي», line total 69,500 |
| SH-18 | Done | 8 · wallet chip and services per user and per agent (chip value, see below) |
| SH-09, SH-10, SH-11, SH-13, SH-16, SH-07, SH-19 | Done | 8 · inbox as the owner with PO-0119; notification «اتعملت · 22,857 · 11:40 ص»; first-day frames; dates; agent bar kept; palette query frame; English avatar, logo and aria |
| DSX-06, 08, 09, 14, 15, 18, 19, 20, 22, 23, 25 | Done | 1 · checklist done state; data list English states; grouped filters; tree search; «بتاعه» scope and field rules; help column; scan station English; money milestones; chart tooltip and English states; print page break and English; English support bar |
| Q-08 | Done | 8 and 1 · list states on SH-09, SH-10, TreeView, Timeline |

## Fix 4 · Message 03 (delivery ops and courier app)

| ID | State | Page · what changed |
|---|---|---|
| AP-07, AP-08, AP-03, AP-05 | Done | 9 · signature and doorman photo; all 13 reasons; pickup PK-2026-0389 with reject reason; done copy 21,002 with 1 return |
| OP-01, 02, 03, 04, 07, 08, 09, 11, 18, 19, 20 | Done | 9 · سيد رجب alert; saved views and 3 selected; shipment tabs; fee calc matching the form; «خط تاني»; 17 spaces; VLT-5530133; reason groups; calc line; Helwan 10 per delivery, 7 per pickup; refusal reasons |
| OP-20b | Done | 9 · editable delivery-code row with switch; 7 · per-market default |
| Q-08, Q-03, X-01 to X-04 | Done | List states; next-step lines; English AP-01 and AP-02; parcels from KD-MAD-2026-01842; VOLT-24; P3 sidebar note |

## Fix 5 · Message 04 (accounting, invoices, tax)

| ID | State | Page · what changed |
|---|---|---|
| FN-04, FN-08, FN-09, FN-10, FN-13, FN-16, FN-01 | Done | 10 · reversed entry link only; RC-2026-1175; «اتقرا 46 شحنة»; aging 22,857 / 42,400; balanced trial balance with definitions; نوفا withholding; approvals tile |
| IV-07, IV-12, IV-11, IV-02, IV-01 | Done | MAD-2026-00042 dated today; 5 · receipt row LAM-R-2026-00311; 3 · «فواتير المنصة» link; conflict frame; expired packaging-fee row |
| Q-09, Q-02, Q-03 | Done | List states; owner sidebar hides «القيود»; VAT calcs 517.02 / 263.42 / 1,786.72 |

## Fix 6 · Message 05 (integrations and reports)

| ID | State | Page · what changed |
|---|---|---|
| Q-01, Q-07/IN-05 | Done | See P1 #1 and #2 |
| IN-01, 02, 05, 06, 08, 12, 13, 14, 17, Q-02, Q-09 | Done | 11 · countries line; API thumbnail; 90-day retention; search and pages; deliveries list; WooCommerce chips; Odoo step; ownership rows; broken links; connector header; list states |
| RP-02, 03, 04, 05, 06, 09 | Done | 12 · #10427 and #10409; source and field pickers; examples; expanded store; widgets; run log. 6 · old Reports board marked replaced |

## Fix 7 · Message 06 (purchasing, inventory, sales, agents)

| ID | State | Page · what changed |
|---|---|---|
| SL-16, SL-18 | Done | 7 · lowest-fee card off and overlap frame; 6 · Save disabled on gap, overlap frame |
| SL-13, BP-02, BP-03 | Done | 13 · MAD-2026-00031 20,000 / فاضل 20,000; statement table; الغربية / طنطا |
| SL-02, SL-03, SL-04, SL-10, PI-10, Q-09 | Done | 13 · channel empty states; #10493; «المندوب» and «العميل قبل العرض»; visits; «تحويل جديد»; list states |

## Fix 8 · Message 07 (ERP setup, implementer, platform admin)

| ID | State | Page · what changed |
|---|---|---|
| ER-01 | Done | 14 and 8 · scenario chips 600 / 0 with totals; «يكفي» removed |
| ER-03, Q-04, Q-03 | Done | 14 · implementer access frame and revoke dialog; «عميل تجربة 1»; account picker and sandbox bar |
| PA-02, PA-03, PA-04 | Done | 7 · wallet column and services; «هيأثر على 46 شركة · +2,300 ج.م في الشهر»; partners and extend frames |
| Q-08, P3, Q-09 | Done | List states on 14 and 7; no-permission ask lines; «المستخدمين والأدوار» everywhere |

## Where the pages differ from the fix boxes

- **Q-07:** VLT-5530152 is already a confirmed parcel on page 9, so the hidden row uses VLT-5530161.
- **RP-02:** #10461 is already used, so the pages use #10427 and #10409.
- **DSX-20:** Fix 3 says «اتطلبت 15 ديسمبر 10:02 ص», but the sample rule in Fix 7 puts #3175 on 16 December. The pages use «16 ديسمبر 10:50 ص».
- **SH-18:** Fix 3 says the chip is «المحفظة −40 ج.م», Fix 8 says «المحفظة 0 ج.م · اشحن». The pages follow Fix 8, the later box.
