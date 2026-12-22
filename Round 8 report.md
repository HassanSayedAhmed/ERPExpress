# Round 8 report · 22 December 2026

Base: `main` at bb3b913. Only the 4 items below were changed.

| ID | State | Frames changed |
|---|---|---|
| R8-01 | Done | 180 dropdowns in 70 screens now use the file 1 pattern: a wrapper `<div class="select">`, the control with class `input`, and the chevron icon. The 42 dropdowns inside tables and mapping rows use a new small size (`.select.sm`, 40 px). File 12 RP-03: the «الطلبات» source button has the same dropdown look. Width styles moved to the wrapper; other attributes stay on the control. |
| R8-02 | Done | Fixed in the `.badge` component itself (`align-self:flex-start; justify-self:start; width:max-content`), so every chip in every file, including file 1 ERPStatusChip and ERPDocumentPage, is as wide as its text. |
| R8-03 | Done | Settings pages highlight «الإعدادات»: file 11 IN-01, IN-02, IN-06, IN-07, IN-08, IN-09, IN-11, IN-13, IN-16; file 14 ER-01 to ER-09; file 13 SL-15; file 8 SH-12 (3 frames), SH-14 (the frame inside فولت), SH-18 services frame; file 9 OP-20, OP-21. File 10 IV-01 (a) highlights «الضرايب» only. File 8 SH-09, SH-13 and the help frames highlight nothing. |
| R8-04 | Done | File 9 OP-20 «(D17)» and file 1 ConfirmDialog «(D16)» removed. |

## Points to check

- **IV-01 (b) لمسة:** this store has no «الضرايب» item (it has no taxes), so the frame highlights «الإعدادات», the same as the other settings pages.
- **IV-11 (file 3 «فواتير المنصة», desktop frame):** this store menu had no «المحفظة» item. I added «المحفظة» above «التقارير» and highlighted it, so the frame now has one more menu item than the other store frames.
- **Heights:** this workspace cannot render pages, so the new heights were not measured. Each changed screen got 28 px per dropdown (up to 4) and 20 px per small dropdown in a table, which should leave room, sometimes with a little extra space at the bottom. The changed screens and their dropdown counts:

- canvas10 · FN05Rules (2)
- canvas10 · IV03CalcSettings (1)
- canvas10 · IV05TemplateDesigner (1)
- canvas10 · IV08CreditNote (1)
- canvas11 · IN02Setup (1)
- canvas11 · IN03Mapping (5)
- canvas11 · IN07Builder (3)
- canvas11 · IN09ApiKeys (1)
- canvas11 · IN16MappingSet (2)
- canvas12 · RP03Builder (1)
- canvas12 · RP07DashBuilder (2)
- canvas12 · RP09Schedules (3)
- canvas13 · PI04ProductInventory (3)
- canvas13 · PI09LandedCost (2)
- canvas13 · PI10Transfers (3)
- canvas13 · SL03ManualOrder (1)
- canvas14 · ER02Structure (1)
- canvas14 · ER03Roles (6)
- canvas14 · ER04Fields (2)
- canvas14 · ER07Workflow (5)
- canvas14 · ER09Import (3)
- canvas14 · ER11SetupWizard (1)
- canvas14 · ER12Templates (1)
- canvas3 · OrdersDesktop (4)
- canvas3 · OrdersMobileTools (3)
- canvas3 · R6ManualOrder (2)
- canvas3 · WalletDesktop (2)
- canvas4 · DesignCategory (2)
- canvas4 · DesignDesktop (2)
- canvas4 · DesignPhone (1)
- canvas4 · DesignSections (2)
- canvas4 · OnbProductByType (3)
- canvas5 · Listing (1)
- canvas5 · ListingDesktop (1)
- canvas5 · ListingFilter (1)
- canvas6 · Customers (1)
- canvas6 · Discounts (1)
- canvas6 · MobileOpsB (1)
- canvas6 · ProductEditor (2)
- canvas6 · ProductTypeCards (3)
- canvas6 · ProductsDesktop (1)
- canvas6 · ProductsImport (8)
- canvas6 · ProductsListStates (1)
- canvas6 · Reports (1)
- canvas6 · SettingsMore (1)
- canvas6 · ShippingStates (3)
- canvas7 · AbuseCases (2)
- canvas7 · AdjustApprovals (2)
- canvas7 · AdminAuth (2)
- canvas7 · AdminConfirmDialogs (3)
- canvas7 · AuditLog (4)
- canvas7 · DedicatedDb (2)
- canvas7 · FeeSave (1)
- canvas7 · IntegrationSettings (2)
- canvas7 · Main (1)
- canvas7 · Merchants (2)
- canvas7 · R6AdminShell (1)
- canvas7 · R6Tenants (3)
- canvas7 · Wallets (1)
- canvas8 · SH12Settings (4)
- canvas8 · SH14Implementer (2)
- canvas8 · SH15Admin (1)
- canvas9 · AP04Pickups (1)
- canvas9 · OP04CreateShipment (5)
- canvas9 · OP05Import (1)
- canvas9 · OP18Prices (1)
- canvas9 · OP19Commission (1)
- canvas9 · OP20Settings (1)
- ds · ERPConditionBuilder (16)
- ds · ERPMappingTable (8)
- ds · ERPPermissionMatrix (16)
