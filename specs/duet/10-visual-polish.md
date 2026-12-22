# Round 8 · visual polish message for Claude Duet

One box. Copy only the text inside it. The report is [retest-round8.md](retest-round8.md).

```text
ROUND 8 · VISUAL POLISH ONLY
Your round 7 export is accepted: all 7 fixes are right and it is merged into main. Start from main.
These 4 items are about looks. Do not change any text, number or row unless a line below says so.

R8-01  DROPDOWNS SHOW AS RAW BROWSER CONTROLS. 176 dropdowns in 68 screens put class="select" on the <select> itself. In your design system .select is the WRAPPER, so these get no border radius, no padding and no chevron, and on phones the text is cut (file 3 "Orders on mobile: filters and bulk").
  Use the file 1 pattern everywhere: <div class="select"><select class="input" …>…</select><chevron icon></div>. Same height as the text fields next to it. In tables and mapping rows use the small input size, not the raw control.
  Also file 12 RP-03: the source button «الطلبات» has class="select" on a <button>; make it the same look as a dropdown.
  Frames (number of dropdowns):
File 1: ERPConditionBuilder preview (16) | ERPMappingTable preview (8) | ERPPermissionMatrix preview (16)
File 3: Orders · desktop, filters and bulk actions (4) | Wallet · desktop, ledger and alert (2) | Orders on mobile: filters and bulk (3) | SL-03 b / SL-22 b Manual order and order fee (2)
File 4: Store design · brand, live preview (2) | Store design · phone (1) | Step 8 by store type (3)
File 5: Category listing (1) | Listing · filter sheet (1) | Category listing · desktop (1)
File 6: Products, desktop (1) | Product editor (2) | Discounts (1) | Customers (1) | قديم · اتستبدل بملخص المتجر (Reports) (1) | Product by store type (3) | Products list states (1) | CSV import (8) | Shipping settings (3) | Store settings (1) | Mobile B (1)
File 7: Dashboard (1) | Merchants (2) | Wallets and adjustments (1) | Audit log (new) (4) | Admin action confirmations (3) | Move to a dedicated database (2) | Adjustment approvals (2) | Abuse cases (2) | Fee save and simulation (1) | Admin sign in and team (2) | Integration settings and customer data (2) | Dashboard · new admin shell (Round 6) (1) | PA-02 Companies (3)
File 8: SH-12 Settings hub · 3 levels (4) | SH-14 Implementer shell (2) | SH-15 Platform admin shell · Dashboard redrawn (1)
File 9: OP-04 Create shipment (5) | OP-05 Import shipments (1) | OP-18 Delivery price lists (1) | OP-19 Commission lists (1) | OP-20 Delivery settings (1) | AP-04 Pickups (عادل) (1)
File 10: FN-05 Posting rules (2) | IV-03 Calculation settings (1) | IV-05 Template designer (1) | IV-08 Credit note CN-2026-0007 (1)
File 11: IN-02 Connector setup (بوسطة) (1) | IN-03 Status and field mapping (carrier) (5) | IN-07 Custom connector builder (سريع إكسبريس) (3) | IN-09 API keys (1) | IN-16 Mapping set (2)
File 12: RP-07 Dashboard builder (2) | RP-09 Schedules (3)
File 13: PI-04 Product form › inventory tab (3) | PI-09 Landed cost (2) | PI-10 Transfers (3) | SL-03 (a) Manual order form (فولت) (1)
File 14: ER-02 Company, branches and warehouses (1) | ER-03 Users and roles (6) | ER-04 Custom fields (2) | ER-07 Workflow and approval builder (5) | ER-09 Import centre (3) | ER-11 Setup wizard (مخبز الريف) (1) | ER-12 Industry templates (1)

R8-02  STATUS CHIPS STRETCH ACROSS THE CARD. 124 chips in 37 screens fill the whole width, so they look like a bar and not a chip. A chip is always as wide as its text. Fix it in the .badge component (align-self:flex-start; justify-self:start; width:max-content) and draw it in file 1 ERPStatusChip.
  Exceptions that keep their full width: none.
  Frames (number of chips):
File 1: ERPDocumentPage preview (12) | ERPStatusChip preview (20)
File 7: IN-10 Platform integrations (updated) (4) | SL-16 Order fee per channel (1) | PA-02 Companies (1)
File 8: SH-09 «مستنياك» approvals inbox (2) | SH-14 Implementer shell (2) | SH-17 B2B portal shell (wholesale customers) (1)
File 9: OP-03 Shipment page VLT-5530127 (2) | OP-06 Pickup requests (1) | OP-08 Dispatch board «وزّع على المناديب» (2) | OP-09 Run sheet KD-MAD-2026-01842 (5) | OP-12 Branch transfer BT-2026-0071 (4) | OP-23 (P3 · وضع شركة شحن) Shipper portal (2) | AP-05 Deliveries list (3) | AP-06 Shipment card VLT-5530127 (1) | AP-08 Not delivered (1)
File 10: FN-04 Entry page JV-2026-004812 (3) | FN-11 Receipt and payment vouchers (2) | IV-07 Invoice page MAD-2026-00042 (7)
File 11: IN-01 Integrations catalog (7) | IN-04 Connector health (3) | IN-07 Custom connector builder (سريع إكسبريس) (4) | IN-12 Catalog › متاجر وماركت بليس (8)
File 13: PI-05 Purchase requests (1) | PI-06 Purchase order (6) | PI-10 Transfers (1) | SL-02 Orders (all channels) (1) | SL-22 (a) Order page › fee panel (1) | SL-10 Agent app › home (وليد) (1) | SL-11 Agent app › new order / quotation (3) | SL-13 Agent app › collection and receipt (1) | SL-21 Agent app and portal › catalog and cart with tiers (2) | BP-01 Portal › طلباتي and new order (1) | BP-02 Portal › invoices and statement (1)
File 14: ER-07 Workflow and approval builder (3) | ER-10 Implementer home «عملائك وصلوا لفين؟» (4)

R8-03  WRONG ITEM HIGHLIGHTED IN THE SIDE MENU. The highlighted item must be the page the user is on.
  - Settings pages highlight «الرئيسية» or «شحنات النهارده». Highlight «الإعدادات» (bottom of the menu) instead: file 11 IN-01, IN-02, IN-06, IN-07, IN-08, IN-09, IN-11, IN-13, IN-16; file 14 ER-01 to ER-09; file 13 SL-15; file 8 SH-12 (all 3), SH-14, SH-18 services page; file 9 OP-20, OP-21.
  - File 10 IV-01: highlight «الضرايب», the same as IV-02 to IV-04.
  - File 3 IV-11, the frame that highlights «الرئيسية»: highlight «المحفظة».
  - File 8 SH-09 «مستنياك» and SH-13 help pages open from the top bar: highlight nothing in the side menu.

R8-04  INTERNAL DECISION CODES ARE VISIBLE TO USERS.
  - File 9 OP-20: "من إعداد المتجر (D17): «بيدفع الشحن بس» · …" → remove "(D17)".
  - File 1 ConfirmDialog preview: "… من غير ما تستنى الـ 6 ساعات (D16)." → remove "(D16)".

BEFORE YOU EXPORT
- Dropdowns will be taller, so measure every changed frame again and set its height to the full content.
- Compare with main: only these 4 items may differ. List anything else.
- Push to a NEW branch with "Round 8 report.md": ID | Done / Partly | frames changed.
If you run long, stop at a clean point and write "continue from R8-0X, file N".
```
