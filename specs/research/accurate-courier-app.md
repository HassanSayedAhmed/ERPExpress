# Research: Accurate courier app ("Prime Zone") — static analysis

**Source**: `D:\Hassan\ECommerce\prime.apk` (43,456,120 bytes). The user supplied it on 2026-12-21.
**Method**: static analysis only. The APK was **never installed or run**. It was copied into an isolated scratch folder and opened as a zip with `python -I`. `aapt2 dump badging` was run on it. Strings were extracted from the compiled Dart snapshot (`libapp.so`): UTF-8 identifiers and UTF-16 Arabic UI text.
**Limits**:
- Flutter AOT code cannot be decompiled into readable screens.
- The screen list is inferred from class names, GraphQL field and operation names, and UI labels.
- Status codes, cancellation/return reasons and zones are **fetched from the server at runtime**, so their actual values are not in the APK. The web study (`accurate-web-system.md`) must fill them in.
- No keys, URLs, tokens or personal data are recorded here on purpose.

---

## 1. App identity and permissions

| Item | Value |
|---|---|
| Package | `com.accurate.shipping.agent.prime` (Accurate courier-agent app, white-labelled for the tenant "Prime Zone") |
| Version | 5.4.1 (code 541), targetSdk 36, compileSdk 37 |
| Framework | **Flutter** (Dart AOT `libapp.so` + `libflutter.so`), Kotlin host, ABIs arm64-v8a / armeabi-v7a / x86_64 |
| Backend | **GraphQL** (queries, mutations, subscriptions; normalized cache) |
| Offline / local | `sqflite` + `Hive` (local DB and cache), GraphQL cache |
| Push | Firebase Cloud Messaging; Firebase Analytics + Crashlytics |
| White-label config | A bundled `.env` with `NAME`, `BACKEND_URL`, `FRONTEND_URL`, `PRIMARY_COLOR_LIGHT/DARK`, `MULTICOUNTRIES=false`, `LANGUAGES=en,ar`, `HIDE_POWERED_BY`. **One codebase, rebuilt per shipping company.** Login errors `INSTANCE_CODE_MISSING` / `INVALID_INSTANCE_CODE` / `SUBSCRIPTION_EXPIRED` show that Accurate is itself a multi-tenant SaaS for carriers. |
| Fonts / UI | Almarai, light and dark mode, Arabic + English |

**Permissions, and what they reveal:**

| Permission | Used for (inferred) |
|---|---|
| CAMERA, FLASHLIGHT | Barcode/QR scan of shipments, delivery photo, attachments |
| ACCESS_FINE/COARSE_LOCATION, FOREGROUND_SERVICE, WAKE_LOCK | **Continuous GPS tracking of the courier.** Batch upload through `createDeliveryAgentPosition([DeliveryAgentPositionInput])`. "Send current location" button. Location errors are reported. |
| READ_CALL_LOG, READ_PHONE_STATE | **Proof of call attempts.** The app reads the call log and records calls to the recipient (`createDeliveryCall`, `CallLogEntry`, `callType`, `callLogDate`). |
| RECORD_AUDIO | Probably from a camera/video plugin. No voice-note feature was found. |
| POST_NOTIFICATIONS, c2dm RECEIVE | Push: shipment, pickup, concierge and customer-request status updates; manifest approved |
| READ_MEDIA_*, legacy storage | Attach photos from the gallery |
| AD_ID, ADSERVICES_* | Pulled in by Firebase Analytics (a privacy smell for a work app) |

---

## 2. Screen inventory by flow (inferred)

**A. Entry and account**
- Splash.
- Login: «اسم المستخدم / البريد الإلكتروني» + «كلمة المرور». Errors: «يجب أن لا تقل كلمة المرور عن 6 أحرف», «لقد تم إيقاف حسابكم بواسطة مدير النظام», `EMAIL_NOT_VERIFIED`, `SUBSCRIPTION_EXPIRED`.
- Forced update: «يجب التحديث / تحديث التطبيق» (`VERSION_NOT_SUPPORTED`).
- «إنشاء حساب جديد» (Register new account).
- Settings: language, dark/light mode, «تغيير كلمة المرور», «حذف حسابي», «تسجيل الخروج».
- «غير مسموح بالدخول»: role-based screen permissions, for example `accounting.journal_entry_record.list`.

**B. Home / dashboard (`ShipmentStatistics`)**
- Tiles: «إجمالي عدد الشحنات», «Expected shipments», «عدد الشحنات المستلمة», «Number of pickups», «Pending collection», «شحنات قيد التسوية».
- Date filter: «من تاريخ / إلى تاريخ».
- «العمليات اليومية» (Daily operations).

**C. Pickups (first mile)**
- `ListPickups`: «طلبات الالتقاط», with Accept and «رفض الإلتقاط». Cancel actions: `CancelShipmentPickup` and `CancelMultShipmentPickup` (bulk).
- Pickup details: «وقت الالتقاط», «عدد الشحنات», sender block.
- Status update: «تم الالتقاط» / «لم يتم الالتقاط».
- «طلبات التقاط منتجات»: **warehouse pickups**, i.e. fulfilment stock moved into the warehouse (`WarehousePickup`, `WarehousePickupProduct`).

**D. Shipments (last mile)**
- `ListShipments` with status tabs (`shipmentListTitleFromStatus`), a barcode-scan search and continuous scan.
- «لا يوجد شحنات بهذا الكود».
- **Route ordering**: a drag-to-reorder list, «حفظ الترتيب», `orderDeliveryAgentShipments`.
- «Start delivery / بدء التوصيل».
- Shipment details («تفاصيل الشحنة»):
  - sender and recipient blocks, with call / «رسالة واتساب» / «رسالة نصية» buttons and a map;
  - products, fees, «التفاصيل المالية», «ملاحظات», «ملاحظات مندوب الشحن»;
  - «فتح الطرد» (open-package permission), «تفاصيل الطرد»;
  - tracking link («تم نسخ الرابط»);
  - history («سجل العمليات», `ShipmentsHistory`).
- **Deliver** (`DeliverShipment`):
  - full or partial: «تم التسليم بالكامل / تم التسليم جزئيا»;
  - pick which products were delivered and how many pieces;
  - collected amount, validated «ما تم استلامه يجب أن يكون أقل من أو يساوي القيمة الإجمالية»;
  - **delivery OTP** («كود الإستلام», `hasDeliveryOtp`);
  - **signature pad** («التوقيع»);
  - **delivery photo** (`DELIVERY_PHOTO`, «إرفاق صورة», camera or gallery);
  - confirm «هل ترغب في التأكيد؟».
- **Not delivered / postpone**: pick a reason from a server list (`listCancellationReasonsDropdown`); `RESCHEDULED` with a new date; notes.
- **Return**: `ReturnShipment` / `ReturnMultShipment` (bulk), «Out for return», «ارتجاع للراسل», return type (`SHP_RETURNING_TYPE`), «المنتجات المرتجعة / عدد القطع المرتجعة», return fees.
- **Branch hand-over**: «مناولة بين الفروع / Branch manifest transfer»; manifests (`ManifestEntry`, push `MANIFEST_APPROVED`).

**E. Concierge requests** (`ConciergeRequest`)
- Errand or service requests: list, review (accept/reject), deliver, cancel, «Unpaid».
- Accurate sells more than parcels: errands and document services.

**F. Customer requests** (`listCustomerRequests`, `updateCustomerRequestStatus`)
- Merchant or customer service tickets that the courier acts on.

**G. Messages**
- Per-shipment conversations: `StartShipmentConversation`, «الرسائل», «البحث في الرسائل...», read/unread, images in chat.
- «الإشعارات»: a notifications list.

**H. Money: the courier's wallet and ledger**
- «كشف حساب» (account statement): «الرصيد الافتتاحي / الرصيد الختامي», «طبيعة الحركة», «Transaction type», and a link to the courier's **GL account**. Error: «لا يوجد حساب أستاذ».
- «التحصيل» (collection): `collectedAmount`, `collectionDueAmount`, `pendingCollectionAmount`, «المبلغ المستحق», «الصافي».
- «العمولة» (commission): `commissionAmount`, `paidCommission` / `notPaidCommission`.
- «تسوية مالية» (settlement), «شحنات قيد التسوية», «طلبات رصيد قيد التسوية».
- «طلبات تعبئة / سحب الرصيد»: top-up and withdrawal requests (`Topup request`, `Withdrawal request`), with «رقم الحساب» and «المستفيد».
- Unpaid shipments (`UnpaidShipments`).
- «وسيلة النقل» / Vehicles: the courier's vehicle.

---

## 3. Status model and reason codes

Status codes are **server lookups**: `listStatus`, `statusList`, `secondaryStatus`, `customReturnStatus`, and the lookup types `SHP_REQUEST_STATUS`, `SHP_DELIVERY_TYPE`, `SHP_RETURNING_TYPE`. The app maps them to Arabic and English labels.

**Statuses found in the app (AR / EN):**

| Stage | Arabic | English / code |
|---|---|---|
| Pickup | قيد الإرسال للمندوب | Sent to agent (`ASSIGNED`) |
| Pickup | قيد الإلتقاط | Pending pickup |
| Pickup | تم الالتقاط / لم يتم الالتقاط / رفض الإلتقاط | Picked up / Not picked up / Pickup rejected (`RJCT`) |
| Warehouse | — | `inWarehouse`, `inDeliveryAgentCustody` (custody flags) |
| Transfer | مناولة بين الفروع | Branch transfer (manifest) |
| Last mile | قيد التوصيل | Out for delivery (`INPROGRESS` / `ONWAY`*) |
| Last mile | تم التسليم بالكامل / تم التسليم جزئيا | Fully / Partially delivered (`DELIVERED`) |
| Last mile | لم يتم التسليم / لم يسلم | Not delivered (+ reason) |
| Last mile | — | `RESCHEDULED` (postponed with date) |
| Return | قيد الارتجاع / Out for return | Returning |
| Return | ارتجاع للراسل / Returning to shipper | `RITS` / `FROM_RITS`* |
| Return | تم الارجاع | Returned (`RTRN`) |
| Requests | قيد الموافقة / موافقة / رفض | Pending approval / Accepted / Rejected |
| Requests | تم التنفيذ / لم يتم التنفيذ | Done / Not done |
| Money | `COLLECTED`, `PAID`, `PENDING` | Collected / Paid / Pending |

*Codes marked \* are inferred from names and must be confirmed on the web system.

> **Confirmed on the web system (2026-12-21):**
> - `RITS` = «تم الاستلام بالمخزن», meaning received in the warehouse. It is not a return code.
> - Return to sender is `RTS` «ارتجاع للراسل».
> - Out for delivery is `OTD`. `ONWAY` does not exist on the web side.
>
> The full list of 19 codes is in [accurate-web-system.md §4.1](accurate-web-system.md).

**Payment type codes**: `CASH`, `PRPD` (prepaid), `CRDT` (credit / on account), `PMNT`. **Request type**: `PRQST`.

**Reasons**: the cancellation, not-delivered and return reasons are **an admin-managed list** (`CancellationReason` with an id, filtered per use). The APK holds no fixed reason list.

---

## 4. Shipment fields (from the GraphQL model)

| Group | Fields |
|---|---|
| Identity | `code`, `trackingId`, `trackingUrl`, `description`, `notes`, `deliveryAgentNotes`, `secondaryStatus`, `status` |
| Sender | `senderName`, `senderMobile`, `senderPhone`, `senderAddress`, `senderZone`, `senderSubzone`, `senderPostalCode`, `senderLatitude/Longitude` |
| Recipient | `recipientName`, `recipientMobile`, `recipientPhone`, `recipientAddress`, `recipientZone(Id)`, `recipientSubzone(Id)`, `recipientPostalCode`, `recipientLatitude/Longitude` |
| Parcel | `piecesCount`, `weight`, `packing` (موادتغليف), «نوع الطرد», open-package flag, `shipmentProducts` (product, quantity, price) |
| Service | `deliveryType` (`SHP_DELIVERY_TYPE`), `returnType` (`SHP_RETURNING_TYPE`), `deliveryDate`, `branch`, `lastDeliveryAgent`, `vehicle` |
| Money | `price`, `priceType`, `totalAmount`, `totalProductsPrice`, `deliveryFees`, `extraWeightFees`, `collectionFees`, `returnFees`, `allDueFees`, `shipmentSurcharges[]`, `paymentType`, `taxable`, `collectedAmount`, `deliveredAmount` |
| Proof | `deliveryOtp` / `hasDeliveryOtp`, signature, `photos` (`DELIVERY_PHOTO`), call log entries, GPS positions |
| Returns | `returnPiecesCount`, returned products, `customReturnStatus` |
| History | `ShipmentTransactions` (`listShipmentTransactions`), conversation |

---

## 5. Assessment for our product

### Strengths to copy

1. **Proof of delivery stack**: OTP + signature + photo + GPS + call log. Disputes become cheap.
2. **Partial delivery** at product level, with a validated collected amount.
3. **Courier = account in the ledger**: a GL account, opening/closing balance, custody, commission paid/unpaid, settlement. This is real accounting, not a counter.
4. **Server-driven lookups**: statuses, reasons, delivery and return types are admin-configurable. This fits our Principle XI (configurable ERP).
5. **Route ordering** by the courier (drag to reorder, save).
6. **Bulk actions**: multi-cancel pickup, multi-return, continuous scan.
7. **White-label + instance code**: one app, many tenants.
8. **Push per event**: shipment, pickup, manifest, request.
9. **Fulfilment pickups** (warehouse product pickups) and concierge errands as extra revenue lines.

### Weaknesses to avoid

1. **READ_CALL_LOG + ad-ID**: invasive, and Play Store risk. Our app logs calls it starts itself (a click-to-call event) instead of reading the phone's call log.
2. **Statuses as server codes with no built-in explanation**: a courier sees labels with no "what happens next". This contradicts Principle XIII.
3. **Money screens are accountant-shaped** («طبيعة الحركة», «حساب أستاذ»). A courier needs one number: «معاك كام فلوس للشركة دلوقتي».
4. Translation leftovers and typos are visible in the strings («Rejecte pickup», «Concirge», «Gallary»): no shared copy source (Principle IX).
5. Login has a 6-character password minimum and no device binding or PIN visible.
6. No offline-first evidence for delivery actions beyond caching. A queue for no-signal areas is needed.

### MUST requirements for our courier app (CA = courier app)

- **CA-01**: Android app (Flutter or native), Arabic RTL first, with English. One tenant-aware build; the tenant is chosen by a store/company code at first login.
- **CA-02**: Courier login with phone + password and an optional 4-digit app PIN. The admin can disable a courier at once, and their session ends.
- **CA-03**: Home shows today only:
  - to pick up, to deliver, delivered, failed;
  - **cash in hand (custody)**;
  - commission earned today.
- **CA-04**: Pickup list with accept/reject (reason required), scan-to-confirm per parcel, and bulk actions.
- **CA-05**: Delivery run:
  - ordered list with drag-to-reorder and "optimize by distance";
  - one tap on Start marks it out for delivery and sends the shopper a WhatsApp from the platform number (Principle IV voice).
- **CA-06**: Shipment card shows only what the courier needs:
  - name, phone (call / WhatsApp buttons through the platform where possible), address + map pin, COD amount;
  - an open-package allowed/not flag, the number of pieces, and notes.
  - **No phone digits are ever shown before the order is confirmed** (Principle III; couriers only receive confirmed orders).
- **CA-07**: Deliver with a configurable proof per tenant (any of OTP / signature / photo / GPS stamp):
  - full or **partial delivery by product**;
  - the collected amount must be ≤ due, and a payment method (cash / card on the courier's device / wallet transfer) is chosen.
- **CA-08**: Not delivered:
  - reason from the tenant's admin-managed list;
  - postpone with date, "return to sender", or "refused at door".
  - The refusal applies the store's D17 setting (مش بيدفع حاجة / بيدفع الشحن بس), with the same sentence everywhere.
- **CA-09**: Attempts and call events are logged automatically when the courier calls from the app. **No READ_CALL_LOG.**
- **CA-10**: GPS is tracked only while a run is active (a visible foreground notification), batched, and shown live to the dispatcher.
- **CA-11**: Offline queue: every action is saved locally and synced later, with a clear «مستني نت – هيتبعت لوحده» badge.
- **CA-12**: Returns: bulk return to the hub or the sender, piece counts, return fee per the tenant's rules.
- **CA-13**: Cash custody and settlement:
  - each courier is a sub-ledger account (Principle XII);
  - collected COD raises custody;
  - hand-over at the branch creates a settlement voucher the cashier approves;
  - commission accrues per delivered order (rate or amount per tenant / zone).
- **CA-14**: Courier statement in plain words: «استلمت – سلّمت للخزنة – معاك دلوقتي – عمولتك». The accountant view is a separate screen.
- **CA-15**: Every status shows one line explaining what happens next (Principle XIII). Copy lives in one shared dictionary (Principle IX).
- **CA-16**: Push notifications for a new assignment, a changed address, a cancelled order, and settlement approved/rejected.
- **CA-17**: Branch transfer manifest: scan out, scan in, mismatch report.
- **CA-18**: Statuses, reasons, delivery types and return types are tenant-configurable lookups, each with a system meaning (a fixed core status) so reports and accounting stay correct (Principles XI, XV).
- **CA-19**: Forced-update and kill switch per tenant. Delete-account flow (Play policy). No ad-ID.
- **CA-20**: 44px tap targets, 16px body text, and one-hand use (primary actions at the bottom); WCAG AA (Principle X).

---

## 6. Mapping to our constitution (v1.1.0)

| Principle | Effect on the courier app |
|---|---|
| I. Pay only for confirmed orders | Couriers only get confirmed or card-paid orders. A failed delivery never re-charges the platform fee (A1: the fee is fixed after confirmation). |
| III. Data hidden before confirmation | The courier never sees an unconfirmed order. The phone is shown only on assigned confirmed orders, and the access is logged (VIII). |
| IV. WhatsApp from the platform | "Out for delivery" and "courier arriving" messages use the store voice (A3) from the shared number. |
| VI. Store status model | A store in «المتجر مقفول» or «قيد المراجعة» still lets couriers finish runs already assigned. No new assignments. |
| VIII. Accountability | Every status change, cash amount, proof and edit is stored with who, when and where (GPS). |
| IX. One source of truth | Status labels, reasons and help lines come from one dictionary shared with the merchant and admin screens. |
| X. Accessible | Tap targets, contrast and text size as above. Works in sunlight (high-contrast mode). |
| XI. Configurable ERP core | Statuses, reasons, proof rules, commission and fees are configured by implementers per tenant. Couriers and branches are modules switched on per tenant. |
| XII. Accounting integrity | COD custody, settlement and commission post balanced journal entries to the courier's sub-ledger, the cash box and the merchant's payable. Nothing is edited after posting: reversals only. |
| XIII. Self-explanatory UX | One-line "what next" on every status. The money screen speaks plain Arabic. |
| XIV. Integration-first | Same status contract for our own couriers and for carriers (Bosta etc.) through the adapter layer, so the merchant sees one timeline. |
| XV. Data and reporting | Courier KPIs feed the report builder: success rate, attempts per order, cash held over 24h, commission and route time. |
