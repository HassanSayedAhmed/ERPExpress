# Feature Specification: Everything Is Configured (configuration and feature control)

**Feature Branch**: `010-configuration-engine`

**Created**: 2026-12-22

**Status**: Draft, reviewed. Two legal items stay open (see Assumptions).

**Input**: User description: "Everything is configured and can be opened or closed. The system will grow and become an ERP, so make everything configured, to suit any contract or any business."

**Governing document**: `.specify/memory/constitution.md` v2.0.0, Principle XVI (Everything Is Configured) and Principle III (Customer Data Visibility Is Set by the Admin).

**Companion files**:

- [settings-catalog.md](settings-catalog.md): the starting list of settings from every module, with default, level and who may change each one.
- [checklists/requirements.md](checklists/requirements.md): specification quality.
- [checklists/configurability.md](checklists/configurability.md): the check that every new spec, design and feature must pass.

## Clarifications

### Session 2026-12-22

- Q: Which rules may the platform admin not turn off? → A (founder): only four. One order fee per confirmed order (the amounts are editable), balanced accounting entries that are never deleted, the audit log, and customisation by settings instead of client-specific code.
- Q: Is hiding customer data before confirmation fixed? → A (founder): no. The platform admin sets it for each merchant.
- Q: What is the default for customer data on a new company? → A: hidden, as in all current designs. The admin opens it.
- Q: How is the fee kept when customer data is open? → A: shipping still needs a confirmed order, and the merchant can confirm by hand with «أكّد الطلب», which charges the fee once.
- Q: What does a company see when a feature is closed? → A: the feature disappears by default. The admin may choose «تبان ومقفولة» for a feature, so the company sees it locked with «اطلبها».
- Q: What happens to work already in progress when a feature is closed? → A: orders, shipments and documents already started finish with the settings they started with.

## User Scenarios & Testing *(mandatory)*

Actors:

- **Platform admin**: controls every setting on the platform.
- **Implementer**: prepares a company, inside what the admin allows.
- **Company owner or manager**: changes only the settings left open to the company.
- **Company staff, courier, shopper**: see the result. They never see a closed feature.

### User Story 1 - Open or close anything for a company (Priority: P1)

The admin opens a company, sees everything it has in one place, and turns a feature, step, field or method on or off. No developer is needed.

**Why this priority**: It is the founder's core rule. Every other story depends on it.

**Independent Test**: Close «المبيعات والمناديب» for one test company. Its menu, search, forms, reports and app no longer show it, another company still has it, and opening it again brings back all the data.

**Acceptance Scenarios**:

1. **Given** فولت has «المبيعات والمناديب» open, **When** the admin turns it off, **Then** a dialog lists what will stop (menu items, screens, reports, 2 sales agents who will lose app access) and asks for a reason and a date.
2. **Given** another feature depends on the one being closed, **When** the admin tries to save, **Then** the dialog names it and offers «اقفل الاتنين» or «رجوع».
3. **Given** a feature is closed, **When** any user of that company opens an old link to it, **Then** they see «الخدمة دي مش متاحة في حسابك» and a way back, never an error.
4. **Given** a feature is closed and then opened again, **When** the company opens it, **Then** all earlier data is there.
5. **Given** a feature is set to «تبان ومقفولة», **When** the owner sees it, **Then** it shows a lock and «اطلبها», and the request reaches the admin.

---

### User Story 2 - Set up a whole deal with one contract profile (Priority: P1)

The admin builds a named profile («ملف التعاقد») once: modules, features, limits, fees, data visibility and dates. Putting a company on the profile sets everything together.

**Why this priority**: The product must fit any contract. Setting hundreds of options by hand for each company would be slow and full of mistakes.

**Independent Test**: Create a profile, put a new company on it, and compare every setting of the company with the profile. All match.

**Acceptance Scenarios**:

1. **Given** the profile «توزيع وجملة», **When** the admin puts a new company on it, **Then** a summary shows everything that will be set, before saving.
2. **Given** a company on a profile, **When** the admin gives that company its own value for one setting, **Then** the value is marked «خاص بالشركة دي» and the rest still follow the profile.
3. **Given** a profile used by 31 companies, **When** the admin edits it, **Then** they choose «كل الشركات», «الشركات الجديدة بس» or «شركات أختارها», and see the count and the effect of each choice.
4. **Given** a contract with an end date, **When** it is 30 days from the end (default, ST-139), **Then** the admin is alerted. **When** the date passes, **Then** the company moves to what the admin chose: renew, a default profile, or read-only. «Read-only» closes the services with «للقراية بس» (FR-012, FR-014); it is not an account status, and the account stays «شغال» (002 FR-003).
5. **Given** two profiles, **When** the admin compares them, **Then** only the differences are listed.

---

### User Story 3 - Change a value and know where it comes from (Priority: P1)

Any setting can have a value at several levels. The admin always sees the value in force and the level it comes from.

**Why this priority**: Levels without a clear source would confuse everyone and cause wrong charges.

**Independent Test**: Set one limit at market, contract and company level. The company uses its own value; removing it returns the contract value, then the market value.

**Acceptance Scenarios**:

1. **Given** «أقصى عدد محاولات توصيل» is 3 for مصر and 5 for one company, **When** the admin opens the setting, **Then** they see «القيمة دلوقتي 5 · جاية من: الشركة» and the value at every level.
2. **Given** a company value, **When** the admin taps «ارجع للموروث», **Then** the value from the level above applies after confirmation.
3. **Given** the admin locks a value at market level, **When** anyone tries to change it lower down, **Then** it is read-only and shows «مقفول من مستوى السوق».
4. **Given** a limit, **When** the admin picks «من غير حد», **Then** no limit is applied anywhere the rule is used.

---

### User Story 4 - Choose what a merchant sees before confirmation (Priority: P1)

The admin sets, for each company, whether its team sees customer data before the order is confirmed: «مخفي», «جزئي» or «ظاهر».

**Why this priority**: The founder asked for it by name, and it touches orders, fees, privacy and reports.

**Independent Test**: Set three companies to the three modes, place the same order in each, and check the order list, order page, export, notification and report.

**Acceptance Scenarios**:

1. **Given** a new company, **When** nothing is changed, **Then** its mode is «مخفي» and unconfirmed orders show the governorate and city only.
2. **Given** the mode is «جزئي» with name and phone open, **When** an order arrives, **Then** the name and phone show, and district and street show «يظهر بعد التأكيد».
3. **Given** the mode is «ظاهر», **When** an order arrives, **Then** all customer data shows, with the chip «لسه متأكدش».
4. **Given** the phone is open, **When** the merchant taps «أكّد الطلب», **Then** a dialog shows the fee and its base. After confirming, the order is «مؤكد · من المتجر», the WhatsApp timer stops, and the fee is charged once.
5. **Given** the shopper confirms on WhatsApp at the same moment, **When** both arrive, **Then** one fee is charged and the first action is recorded.
6. **Given** the admin changes the mode, **When** it is saved with a reason, **Then** only orders created after the change follow it, and the company is notified.
7. **Given** any mode, **When** the shopper is at checkout, **Then** the privacy line matches the mode of that store.
8. **Given** any mode, **When** an order is not confirmed, **Then** it cannot be shipped, and nothing about the customer goes to carriers or ad pixels.

---

### User Story 5 - Add something new without a developer (Priority: P2)

The admin adds a payment method, reason, status label, field, message, tier, service or document type, and it works in every screen that uses the list.

**Why this priority**: «يقدر يضيف أي حاجة» is half of the concept. Opening and closing alone is not enough.

**Independent Test**: Add a failure reason and a payment method. Both show in the courier app, reports and filters for the chosen companies, and can be archived.

**Acceptance Scenarios**:

1. **Given** the list «أسباب عدم التسليم», **When** the admin adds a reason in Arabic and English, **Then** couriers see it at their next sync, and reports group by it.
2. **Given** a new payment method without an account to post to, **When** the admin saves, **Then** it is blocked with «اختار الحساب اللي الفلوس هتتسجل عليه».
3. **Given** a custom field on the customer, **When** it is added, **Then** it can be used in forms, filters, reports, import, export and documents.
4. **Given** an option that was used 1,204 times, **When** the admin removes it, **Then** it is archived: not offered any more, still readable in old records.
5. **Given** the last active option of a needed list, **When** the admin turns it off, **Then** it is blocked with the reason.

---

### User Story 6 - A company changes only what is open to it (Priority: P2)

The owner and the implementer see the settings they may change. Settings controlled by the platform are visible as read-only, or hidden if the admin chose so.

**Why this priority**: It keeps screens simple for companies while the admin keeps control.

**Independent Test**: Sign in as the owner of فولت. Every editable setting saves; every admin setting is read-only; nothing closed is shown.

**Acceptance Scenarios**:

1. **Given** a setting with «الأدمن بس», **When** the owner opens it, **Then** it shows the value, a lock and «بيتحكم فيها مدير المنصة».
2. **Given** a setting with «الأدمن والمنفّذ», **When** the implementer has active access to the company, **Then** they can change it, and the change is recorded in their name.
3. **Given** the owner needs an admin setting changed, **When** they tap «اطلب تغيير», **Then** the admin receives the company, the setting, the current value and the note.
4. **Given** a setting has an allowed range (for example 1 to 5 attempts), **When** the owner enters 7, **Then** the field says «المسموح من 1 لـ 5».

---

### User Story 7 - Review, schedule and undo changes (Priority: P2)

Every change is recorded, can start on a future date, and can be restored.

**Why this priority**: With this much freedom, a wrong setting must be easy to find and undo.

**Independent Test**: Change a value, schedule another, restore the first. The history shows the three actions with person, time, reason, and old and new values.

**Acceptance Scenarios**:

1. **Given** a change with a future date, **When** the date arrives, **Then** it starts by itself, and until then it shows «مجدول من 1 يناير» and can be cancelled.
2. **Given** the history of a company, **When** the admin picks an earlier change, **Then** «رجّع القيمة دي» shows the effect and asks for a reason.
3. **Given** a problem started yesterday, **When** the admin filters the history by company and date, **Then** they see every setting that changed.
4. **Given** a group of risky settings (fees, data visibility, contract profile used by many companies), **When** the admin turned on «موافقة تانية», **Then** another admin approves before the change starts.

---

### User Story 8 - Fit a new kind of business (Priority: P3)

The admin creates a business type, such as a clinic, a factory or a delivery company, with its modules, fields, words and lists, and uses it for new companies.

**Why this priority**: It opens new markets for the ERP, but the first launch works with the existing six templates.

**Independent Test**: Copy the template «متجر عام», rename it, change its modules, fields and labels, and start a new company from it.

**Acceptance Scenarios**:

1. **Given** the business type «شركة توصيل», **When** a company starts from it, **Then** the storefront module is closed, delivery is open, and the menu shows only what it uses.
2. **Given** a business calls the customer «المريض», **When** the admin sets that label for the type, **Then** menus, forms, documents and reports use it.
3. **Given** a business type is edited, **When** companies already use it, **Then** they change only if the admin chooses to apply the update.

### Edge Cases

- **A feature is closed while someone is using it**: their open form can be saved for 15 minutes (default, ST-140), then it becomes read-only with a clear message.
- **A courier is offline when a setting changes**: the run finishes with the settings it left with, and the new ones arrive at the next sync.
- **Two admins edit the same setting**: the second one sees that the value changed, with the name and time, and must look again before saving.
- **A setting has no value at any level**: the default from the catalogue applies. A setting without a default cannot be published.
- **A company value falls outside a new range set above it**: the admin sees the list of affected companies and chooses to fix them or keep them as exceptions.
- **Closing a module that has open work** (open purchase orders, custody with couriers, unposted entries): the dialog lists the open items, and money items must be settled first.
- **Closing accounting for a company**: the screens close, and the entries still post in the background, so the books are complete if it opens again.
- **The store module is left out of a company's contract**: the storefront shows the closed page, waiting orders are finished or cancelled free, and the merchant is told 7 days before (default, ST-141). This is not a store status.
- **A contract gives free orders**: the tier amount is 0, and the wallet line still appears with 0, so every confirmed order has one fee line.
- **WhatsApp confirmation is turned off (ST-016) while customer data is «مخفي»**: the save is blocked, because a cash order could then never be confirmed, revealed or charged. The message asks to open the phone number first («جزئي» with the phone, or «ظاهر») and to keep hand confirmation on (ST-022). The same check runs in the other direction, and for a profile.
- **The data mode changes while orders wait**: waiting orders keep the mode they were created with, including the hidden parts.
- **A company moves to a profile that closes something it uses**: the summary lists it in red, and saving needs a tick on each item.
- **A market law needs a stricter rule**: the admin locks the value at market level, and no contract or company can loosen it.
- **A restore brings back an archived option**: the option becomes active again, and the summary says so.

## Requirements *(mandatory)*

### Functional Requirements

**The settings list**

- **FR-001**: Every feature, screen, step, field, rule, limit, method, reason, channel, message, list and number that a client could want differently MUST be a setting in one catalogue. Starting content: [settings-catalog.md](settings-catalog.md).
- **FR-002**: Each setting MUST have: name in Arabic and English, group, module, kind (switch, number, amount, choice, list, text, schedule), default, allowed range, the levels it can be set at, who may change it, the effect in one sentence («لو قفلتها: …»), an example, and what it depends on.
- **FR-003**: Every number and list in the constitution, specs and designs MUST be loaded as a default value in the catalogue, never written into the product.
- **FR-004**: The catalogue MUST be searchable in Arabic and English by name, effect and module, and reachable from the command palette (002 FR-041).

**Open and close**

- **FR-010**: The admin MUST be able to turn on or off each module, feature, screen, step and optional field, for any level.
- **FR-011**: Something turned off MUST disappear from menus, search, forms, reports, dashboards, notifications, the courier and agent apps, and outside connections. Old links MUST show a clear message.
- **FR-012**: Its data MUST be kept. The admin chooses «للقراية بس» (default) or «مخفية». Read-only data is seen in two places: where an open screen links to it, and in the company's data export. *Founder decision 2026-12-22.* «مخفية» removes it from both.
- **FR-013**: Each feature MUST have a closed style: «تختفي» (default) or «تبان ومقفولة» with «اطلبها».
- **FR-014**: Before closing, the system MUST list what depends on the feature and any open work. Open money items MUST be settled first.
- **FR-015**: Work already started MUST finish with the settings it started with.

**Levels**

- **FR-020**: A setting MAY have a value at these levels, from general to specific: المنصة → السوق → نوع النشاط → التعاقد → الشركة → الفرع. «الشركة» is the client company (002 tenant). Settings that follow the law or the books (tax, invoices, numbering) MAY also be set per legal entity, between the company and the branch. Some settings have a company value that one record can replace: a product, a warehouse, a storefront (the «المتجر» group), a connection, a customer or a channel. The catalogue names that record in the levels column.
- **FR-021**: The most specific value MUST win, unless a higher level is locked. If two levels are locked, the higher one wins.
- **FR-022**: Every setting MUST show the value in force, the level it comes from, and the value at each other level.
- **FR-023**: A lower value MUST be removable with «ارجع للموروث».
- **FR-024**: Personal and role access stays with roles (002 FR-024). A role can never open something that is closed for the company.

**Contract profiles**

- **FR-030**: The admin MUST be able to create, copy, edit, compare, archive and schedule contract profiles.
- **FR-031**: A profile MUST hold: modules and features, limits (users, branches, warehouses, storefronts, agents, orders), order-fee tiers and module prices, customer-data mode, delivery and payment options, support level, start date, end date and what happens at the end.
- **FR-032**: Each company MUST be on exactly one profile. New companies start on the default profile, which the admin chooses per market.
- **FR-033**: Applying or changing a profile MUST show the differences first. Editing a used profile MUST ask which companies it applies to.
- **FR-034**: Prices in a profile MUST follow the same wallet and fee rules as standard prices (Principles I and II). A profile changes the amounts, never the way they are charged.
- **FR-035**: Existing bundles («باقات», 002 FR-011) MUST be usable as the modules part of a profile.

**Who may change it**

- **FR-040**: Each setting MUST be «الأدمن بس» (default for anything new), «الأدمن والمنفّذ» or «الأدمن والحساب». The admin can change this for the platform, a profile or one company. For «الأدمن والحساب», the implementer may prepare the value in the sandbox only, and the company owner's approval is needed before it moves to production (002 FR-033). *Founder decision 2026-12-22.*
- **FR-041**: Read-only settings MUST show the value, a lock and «بيتحكم فيها مدير المنصة». The admin MAY hide a setting from companies instead.
- **FR-042**: The owner MUST be able to ask for a change with «اطلب تغيير». The request appears in the admin's inbox and is answered with accept or refuse, and a note.
- **FR-043**: Inside the admin team, a permission MUST control which groups of settings each admin may change.

**Changing safely**

- **FR-050**: Every change MUST show its effect before saving: how many companies, orders in progress and users it touches.
- **FR-051**: Every change MUST need a reason and MAY have a future start date.
- **FR-052**: Every change MUST be written to the audit log: who, when, setting, level, old value, new value, reason, and approver if any.
- **FR-053**: The admin MUST be able to restore an earlier value, or a company's whole setup as it was on a date.
- **FR-054**: The admin MAY require a second approval for chosen groups. Default: on for fees and customer-data mode.
- **FR-055**: The admin MUST be able to change one setting for many companies at once, with the list shown first.
- **FR-056**: A change that starts now MUST reach every open screen within 1 minute, and offline apps at the next sync.
- **FR-057**: The admin MUST be able to preview the product as a company would see it («اتفرّج كأنك الشركة»), with no customer data.

**Adding new things**

- **FR-060**: The admin MUST be able to add, edit, reorder and archive items in every list: payment methods, delivery-code channels, reasons, secondary statuses, service types, fee tiers, taxes and charges, document types, notification events and messages, units, roles, business types and markets.
- **FR-061**: Custom fields, forms, workflows, numbering, documents, reports and dashboards MUST be added through 002, 004 and 006, and MUST appear in the same catalogue.
- **FR-062**: An item that needs something to work (an account, a connection, a translation) MUST NOT be turned on until it is complete, and the message says what is missing.
- **FR-063**: A used item MUST be archived, never deleted. A needed list MUST keep at least one active item.
- **FR-064**: Labels and business words («العميل», «الطلب», «المندوب») MUST be editable per business type and company, in Arabic and English. The four fixed rules and statuses used in reports keep one internal meaning whatever the label.

**Customer data before confirmation**

- **FR-070**: The platform admin MUST set the mode for each company: «مخفي» (default), «جزئي» (choose from name, phone, district, street) or «ظاهر». Only the platform admin can change it.
- **FR-071**: The mode MUST apply everywhere the same way: lists, order page, search, exports, notifications, reports, documents and connections. In «مخفي» nothing changes from the current rules.
- **FR-072**: While the phone is visible, the merchant MUST be able to confirm by hand with «أكّد الطلب». It shows the fee, needs the same balance as a reveal (001 FR-070), charges once and sets «مؤكد · من المتجر». It uses the same permission as reveal (001 FR-041), because it spends wallet money, and it counts as a confirmed order in every report.
- **FR-073**: «كشف» MUST show only when something is still hidden. When everything is visible, «أكّد الطلب» replaces it.
- **FR-074**: Unconfirmed orders MUST NOT be shipped, and their customer data MUST NOT go to carriers, ad pixels or other connections, in any mode.
- **FR-075**: The team's permission to see customer data (001 FR-041) MUST still apply. Each view of an open field on an unconfirmed order is logged.
- **FR-076**: The checkout privacy line MUST match the mode:
  - «مخفي»: «الاسم والرقم مش بيظهروا للمتجر غير بعد تأكيد الطلب.»
  - «جزئي»: names the open fields, for example «المتجر بيشوف الاسم والرقم دلوقتي، والعنوان بعد التأكيد.»
  - «ظاهر»: «المتجر بيشوف الاسم والرقم والعنوان علشان يجهّز الطلب.»
- **FR-077**: The admin MUST see, for companies in «جزئي» or «ظاهر», the share of orders cancelled before confirmation compared with similar companies, with an alert above a limit the admin sets (default 20 points, ST-012), to catch orders completed outside the platform.
- **FR-078**: «جزئي» and «ظاهر» MUST stay off for a market until the admin records that the legal review for that market is done.

**What stays fixed**

- **FR-080**: These four rules MUST be shown in the settings screen with a lock and one line of explanation, and MUST have no switch:
  1. One order fee per confirmed order. The tiers, amounts and dates are editable.
  2. Accounting entries are balanced and never deleted. Accounts and posting rules are editable.
  3. The audit log is always on. How long it is kept is editable, with a minimum set by law.
  4. Clients are customised by settings, not by client-specific code.
- **FR-081**: Keeping each company's data separate and sign-in security MUST NOT appear as settings.

**Keeping the rule alive**

- **FR-090**: A new feature MUST NOT be released until its settings are in the catalogue with a default, levels, who may change it and the effect text.
- **FR-091**: Every feature MUST be tested turned on, turned off, and turned off then on again.
- **FR-092**: Every spec, design round and review MUST pass [checklists/configurability.md](checklists/configurability.md).
- **FR-093**: A request that settings cannot meet MUST become a general setting for all companies, or be refused. It never becomes special code for one client.

### Key Entities

- **Setting (الإعداد)**: one thing that can be opened, closed or given a value. Has a default, range, levels, owner and effect text.
- **Setting value (القيمة)**: the value of a setting at one level, with start date, reason and author.
- **Option list and option (القايمة والاختيار)**: items the admin adds, orders, turns on or archives.
- **Contract profile (ملف التعاقد)**: a named set of values for one kind of deal. Has versions, dates and companies.
- **Business type (نوع النشاط)**: a starting setup for a kind of business: modules, fields, words, lists.
- **Company setup (إعدادات الشركة)**: the result for one company: its profile plus its own values.
- **Change record (سجل التغيير)**: who changed what, when, why, from what to what, and who approved.
- **Change request (طلب تغيير)**: a company's request to change an admin setting.

## Information Architecture

**Platform admin** (footer «الإعدادات», plus «الشركات»):

| # | Screen | Purpose | Main content | States |
|---|---|---|---|---|
| 1 | الاختيارات والحدود | Find and change any setting | market switch, groups, search, value, on/off, who may change it, fixed rules at the end | list states, no results, locked |
| 2 | تفاصيل إعداد | Change one setting | effect text, value at each level, who may change it, date, reason, history | inherited, own value, locked, scheduled, waiting for approval |
| 3 | ملفات التعاقد | Manage deals | profiles, companies on each, dates, compare | default, scheduled, ending soon, archived |
| 4 | ملف تعاقد | Build one deal | tabs: الخدمات · الحدود · الأسعار · بيانات العملاء · التوصيل والدفع · المدة | draft, active, choose companies |
| 5 | شركة › الإعدادات | Everything open or closed for one company | profile, own values, data mode, preview, compare with profile | on profile, has own values |
| 6 | قفل خدمة | Close safely | what stops, what depends on it, open work, reason, date | blocked by open money |
| 7 | سجل الإعدادات | Find and undo a change | filters, old and new value, restore | restored, scheduled |
| 8 | طلبات التغيير | Answer companies | company, setting, note, accept or refuse | waiting, answered |
| 9 | أنواع النشاط | Start new kinds of business | modules, fields, words, lists | draft, active |

**Company** (footer «الإعدادات»): the same settings hub, showing only what is open to the company, read-only settings with a lock, and «اطلب تغيير».

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An admin puts a new company on a contract profile, with every setting correct, in 5 minutes or less.
- **SC-002**: An admin finds and changes any setting in 60 seconds or less, in tests with 5 people.
- **SC-003**: 100% of new client requirements in the pilot are met by settings, with 0 client-specific changes to the product.
- **SC-004**: After closing any feature, 0 places in the product still show it, in the check of every menu, screen, report and app.
- **SC-005**: Opening a closed feature again brings back 100% of its data.
- **SC-006**: 100% of setting changes appear in the history with person, time, reason, old and new value.
- **SC-007**: Every confirmed order has exactly one fee line in all three data modes, with 0 differences in tests.
- **SC-008**: In «مخفي», 0 cases of hidden customer data appear before confirmation. In «جزئي», 0 cases of a field that is still hidden.
- **SC-009**: 9 of 10 company owners in tests can say who controls a read-only setting and how to ask for a change.

## Assumptions

- The platform admin is trusted to change any setting except the four fixed rules. Other admins get groups of settings by permission.
- The default for a new company is the current behaviour in all specs and designs. Nothing changes for existing companies until the admin changes it.
- All numbers here (30 days, 15 minutes, 20 points, 5 minutes) are defaults in the catalogue.
- **Out of scope:** personal preferences of one user (language, table columns), and settings for a single order. Both stay in their own features.
- Expected size at launch: about 1,400 companies, 150 settings and 20 contract profiles. The screens must stay easy to use with 10 times as many.
- A business type combines services that exist. It changes modules, fields, words and lists, not the data model. Businesses that sell a date or a seat (trips, hotels, clinic appointments) need a bookings service that is not specified yet, so they must not be promised to clients before that ([open-items.md](../open-items.md), G-01).
- The six launch templates (002 FR-032) become the first business types. The seventh, «شركة شحن», comes with 009.
- The settings screens are part of the platform and cannot be turned off for the platform admin.
- **Legal, open:** a lawyer must confirm for each market that «جزئي» and «ظاهر» are allowed, and what the shopper must be told. Until then they stay off (FR-078).
- **Legal, open:** the shortest time the audit log and accounting records must be kept in each market. Until then the period can only be made longer.

## Dependencies

- **002** supplies companies, roles, custom fields, workflows, sandbox and audit. Its FR-062–FR-065 are the summary of this feature.
- **001** supplies order states, fees, reveal and the wallet. **003–009** register their settings here.
- Build with 002, before the other modules, so each one is born with its settings.
