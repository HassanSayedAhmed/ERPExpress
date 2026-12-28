# Feature Specification: Bookings (appointments, nights and seats)

**Feature Branch**: `011-bookings`
**Created**: 2026-12-28
**Status**: Draft
**Input**: Owner, answering F-04: "Write a spec for it now." The question was about a booking service for clinics, hotels and trips: a date, a time and a seat.
**Decision (2026-12-28)**: The spec is written now. Building it is not planned yet, so no client is promised bookings before the plan is approved.
**Constitution**: v2.2.0, Principles I to V, VII, X, XI, XII, XV, XVI

**In short**: a company sells time or places instead of goods. A booking is an order in the same order list, with the same confirmation, wallet and invoices. What is new is the calendar: what is free, on which day, and for how many people.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Book an appointment (Priority: P1)

A shopper opens the store of a beauty centre, picks a service and a person, sees the free times, and books one from the phone.

**Why this priority**: It is the simplest kind of booking, and a complete product alone for clinics, salons and repair shops.

**Independent Test**: Set up one service of 45 minutes with one person who works from 12:00 to 18:00. Book 13:00. The time is no longer offered to anyone else, and the booking is in the order list.

**Acceptance Scenarios**:

1. **Given** the service «تنظيف بشرة · 45 دقيقة» with «نور», **When** the shopper opens الأحد 3 يناير, **Then** only times that fit the whole 45 minutes and the rest after it are shown, in the company's time zone.
2. **Given** two shoppers open the same time, **When** the first one books it, **Then** the second one sees «الميعاد ده اتحجز، اختار ميعاد تاني» with the nearest free times, and no second booking is made.
3. **Given** a booking paid on arrival, **When** it is sent, **Then** the shopper gets the WhatsApp confirmation, and the time is held until the answer or until the hold ends.
4. **Given** the shopper confirms, **When** the order becomes «مؤكد», **Then** the order fee is charged once, as for any order, and the calendar shows the booking as confirmed.

---

### User Story 2 - Run the day (Priority: P1)

The receptionist opens «النهارده», sees who is coming to whom and when, adds a phone booking, moves one, and marks who came.

**Why this priority**: Without a calendar for the team, bookings from the store clash with the ones taken by phone.

**Independent Test**: Add a booking by hand, move it to another time, mark it «حضر», and see each step in the order's history.

**Acceptance Scenarios**:

1. **Given** the day view, **When** it opens, **Then** there is one column for each person or room, with the bookings, the free times and the closed times.
2. **Given** a booking at 13:00, **When** the receptionist moves it to 15:00, **Then** 13:00 is free again, the shopper gets a message with the new time, and no new fee is charged.
3. **Given** the person is on leave on a day with 4 bookings, **When** the leave is saved, **Then** the 4 bookings are listed, and each one must be moved or cancelled before the leave is closed.
4. **Given** the time passed and nobody came, **When** the receptionist marks «ما حضرش», **Then** the company's rule for a no-show is applied (what is kept from the deposit).

---

### User Story 3 - Pay a deposit and cancel by clear rules (Priority: P1)

**Why this priority**: No-shows are the main loss in bookings. A deposit and a clear rule reduce them.

**Independent Test**: Set a deposit of 30% and free cancelling until 24 hours before. Cancel one booking 2 days before and one 3 hours before. The two results differ as the rule says.

**Acceptance Scenarios**:

1. **Given** a deposit of 30% on a service of 600 ج.م, **When** the shopper books, **Then** the page shows «هتدفع دلوقتي 180 ج.م والباقي 420 ج.م وانت هناك» and the cancelling rule, before payment.
2. **Given** the card payment succeeds in the company's own gateway, **When** the result arrives, **Then** the booking is confirmed without a WhatsApp question, and the deposit is kept as an advance payment (005 FR-024).
3. **Given** free cancelling until 24 hours before, **When** the shopper cancels 2 days before, **Then** the company is asked to return the deposit from its gateway, and the time is free at once.
4. **Given** the same rule, **When** the shopper cancels 3 hours before, **Then** they see what will not come back before they agree.

---

### User Story 4 - Book nights (Priority: P2)

A guest books a double room in a small hotel from 10 to 13 January.

**Why this priority**: It uses the same base, but it needs prices by night and a count for each room type.

**Independent Test**: A type with 5 rooms and 4 bookings on 11 January takes one more booking that includes that night, and refuses the next one.

**Acceptance Scenarios**:

1. **Given** the type «غرفة مزدوجة» with 5 rooms, **When** one night in the asked period is full, **Then** the type is not offered for that period, and the nearest free period is suggested.
2. **Given** a price of 900 on weekdays and 1,200 on الخميس والجمعة, **When** the guest picks 3 nights, **Then** the total shows each night with its price.
3. **Given** a minimum of 2 nights in a season, **When** the guest asks for 1, **Then** the page says «أقل حجز في الفترة دي ليلتين».

---

### User Story 5 - Book seats on a date (Priority: P2)

A trip to العين السخنة on الجمعة 15 يناير has 40 places. A course or an event works the same way.

**Independent Test**: Sell 38 places, then try to book 3. The page offers 2, or the waiting list.

**Acceptance Scenarios**:

1. **Given** 2 places left, **When** a shopper asks for 3, **Then** the page says «فاضل مكانين بس» and offers the waiting list if it is on.
2. **Given** a trip with numbered seats, **When** the shopper picks 12 and 13, **Then** both are held for the hold time, and shown as taken to others.
3. **Given** a minimum of 15 people by a date, **When** the date comes with 11, **Then** the company is asked to go on or to cancel. Cancelling tells everyone, and returns what they paid by the rules.
4. **Given** a place becomes free, **When** the waiting list is on, **Then** the first in the list gets an offer with a time limit, then the next one.

---

### Edge Cases

- **The clock**: every time is in the company's time zone. A shopper in another zone sees the zone's name. A change of the summer clock never moves a booking.
- **The confirmation would end after the booking starts**: the waiting time is cut to end before the start (setting «آخر وقت للرد»). An unanswered booking is cancelled, and the time is free.
- **The confirmation is paused** («التأكيد متوقف» or the shared number is down): the hold does not end while the message waits, up to a limit. Then the company is asked to decide.
- **The company changes its working hours**: bookings already made stay, and are listed for a decision.
- **One booking needs two things** (a doctor and a room): it is offered only when both are free.
- **The service was archived or its price changed**: bookings already made keep their name and price.
- **Several bookings by one phone**: the limits of 001 FR-066 apply, and the company can set how many future bookings one phone may have.
- **The booking service is closed for a company**: new bookings stop, and bookings already made are finished first (Principle XVI).
- **A shopper asks to delete their data** (001 FR-081): a future booking is finished or cancelled first.

## Requirements *(mandatory)*

### Functional Requirements

**What can be booked**
- **FR-001**: The system MUST support three kinds: **ميعاد** (a service with a length), **مبيت** (nights) and **مكان** (places on a date). A company can use one or more. The words change by business type (010 FR-064): «كشف», «جلسة», «غرفة», «رحلة».
- **FR-002**: A bookable service is a product (007 FR-001) without stock. It has a price, pictures, variants and add-ons, as any product.
- **FR-003**: A **resource** is a person, a room or a thing that can be busy. It belongs to a branch and has working hours, days off, and the services it can do. A service can need more than one resource.
- **FR-004**: Free times MUST come from working hours, days off, public holidays of the market, bookings, holds, and the rest time before and after a service.
- **FR-005**: The same time, night or seat MUST never be sold twice, whatever the channel and however many people book at the same moment. A company may allow a number over the limit (setting, 0 by default), and the calendar shows it clearly.

**Booking**
- **FR-010**: A shopper MUST be able to book from the storefront on a phone without an account. The page shows the price, the deposit, the place, and the cancelling rule before sending.
- **FR-011**: A place is held while the shopper pays or confirms. The hold ends by itself after a set time.
- **FR-012**: A booking MUST be an order in the one pipeline (008 FR-002), with its own label «حجز». It follows the customer-data mode of the company (010 FR-070), the confirmation rules (001 FR-010 to FR-016) and the blocked numbers (001 FR-073). It has no shipment.
- **FR-013**: The order fee MUST be charged once, at the moments of Principle I. The admin sets the fee table for bookings (008 FR-040). By default it is the storefront table. The base is the price of the booking after discount, not the deposit.
- **FR-014**: A customer can book more than one time in one order (a course of 6 sessions). Each time can be moved alone. The fee is charged once for the order.
- **FR-015**: Reminders are sent before the time (default: one day and 2 hours before) through the notification matrix (002 FR-025). The shopper can answer «جاي», «عايز أغيّر» or «مش هقدر».
- **FR-016**: The shopper moves or cancels from the order page, inside the company's rule.

**Money**
- **FR-020**: The company chooses how a booking is paid: all now, a deposit now, or all on arrival. A payment by card goes to the company's **own** gateway (Principle V). The platform never holds this money.
- **FR-021**: A deposit is an advance payment (005 FR-024). It is matched to the invoice when the service is given. When its VAT is due follows the accountant's answer (L-08).
- **FR-022**: Cancelling and no-show rules MUST be set by the company as steps, for example: free until 24 hours before, then the deposit is kept. The rule that was shown when booking stays with the booking.
- **FR-023**: Prices can differ by day, season, time of day, length of stay and number of people. A discount and a coupon work as in the store (001 FR-004).

**The team**
- **FR-030**: The calendar MUST show a day, a week and a list, by branch and by resource, with drag to move, and a printed list for the day.
- **FR-031**: A person sees only their own calendar, unless their role allows more (002 roles and record scope).
- **FR-032**: Statuses: مستني تأكيد · مؤكد · وصل · بدأ · خلص · ما حضرش · اتلغى. Each change has a time and a person.
- **FR-033**: Notes on a booking are private to the roles the company chooses. The system asks for **no** medical information. It warns against writing it in notes, and the clinic's own medical file is out of scope.

**Reports and other services**
- **FR-040**: Bookings is a reporting source (004 FR-001): how full each resource is, no-shows, cancelling, income by service, and the time between booking and visit.
- **FR-041**: Bookings can be read and made through the API (003 FR-012), with the same rule of FR-005. A calendar link that shows only «مشغول» can be given to a person of the team.

### Settings this feature adds

They get their ST numbers in the [settings catalogue](../010-configuration-engine/settings-catalog.md) when the plan is written (010 FR-090).

| Setting | Kind | Default | Who |
|---|---|---|---|
| خدمة الحجوزات | switch | off | الأدمن بس |
| أنواع الحجز المفتوحة: ميعاد، مبيت، مكان | list | ميعاد | الأدمن بس |
| رسوم الطلب للحجوزات | schedule | زي المتجر | الأدمن بس |
| مدة حجز المكان قبل الدفع أو التأكيد | limit | 15 minutes for payment · until the answer for confirmation | الأدمن والحساب |
| آخر وقت للرد قبل الميعاد | limit | 3 hours | الأدمن والحساب |
| أقرب ميعاد وأبعد ميعاد | limit | 2 hours · 60 days | الأدمن والحساب |
| العربون | choice + limit | off | الأدمن والحساب |
| قواعد الإلغاء وعدم الحضور | schedule | مجاني لحد 24 ساعة قبلها | الأدمن والحساب |
| مواعيد التذكير | list | 1 day · 2 hours | الأدمن والحساب |
| قايمة الانتظار ومدة العرض | switch + limit | off · 2 hours | الأدمن والحساب |
| حجز فوق العدد | limit | 0 | الأدمن والحساب |
| أقصى حجوزات جاية للرقم الواحد | limit | 3 | الأدمن والحساب |

### Key Entities

- **Bookable service**: a product, its kind, length, rest time, the resources it needs, the payment way.
- **Resource**: person, room or thing; branch, working hours, days off, how many at one time.
- **Date with places**: a trip, a course or an event on a date: places, seats if numbered, minimum, last date to book.
- **Booking**: the order line, start and end, resources, number of people, status, the cancelling rule that was shown.
- **Hold**: what is held, for whom, until when.
- **Waiting list entry**: the service or date, the customer, the order in the list, the offer and its end.
- **Season price**: the period, the days, the price or the difference.

## Success Criteria *(mandatory)*

- **SC-001**: A shopper books an appointment on a phone in 90 seconds or less.
- **SC-002**: 0 double bookings in a test where 100 people ask for the same place at the same moment.
- **SC-003**: A new company opens its first bookable service in 10 minutes or less, without help.
- **SC-004**: The receptionist adds a phone booking in 30 seconds or less.
- **SC-005**: 100% of kept and returned deposits match the rule that was shown when booking.
- **SC-006**: No-shows go down by a third in the pilot companies within 3 months of turning on reminders and deposits.

## Assumptions

- Out of scope: airline tickets and hotel networks (Amadeus, Booking.com), medical files, insurance claims, visas, and paid video calls.
- The service comes after the first real merchants. It needs 001 (storefront, confirmation), 005 (advance payments), 006 (invoices) and 008 (order pipeline) first.
- All numbers here are defaults.
- **Before the plan**, two things need an answer. They are in [open-items.md](../open-items.md): the constitution's list of services has no bookings yet (F-14), and a clinic's booking can show something about a person's health (L-11).

## Screens to design

| # | Screen | Purpose | States |
|---|---|---|---|
| 1 | Storefront · service page with free times | Book an appointment | no free time this week, just taken, closed day |
| 2 | Storefront · nights | Pick the period and the room type | full night, minimum nights |
| 3 | Storefront · places on a date | Pick the number or the seats | few left, full with waiting list |
| 4 | Storefront · deposit and rule | See what is paid now and what comes back | card failed, hold ended |
| 5 | Order page · my booking | Move, cancel, add to the phone's calendar | too late to cancel for free |
| 6 | «النهارده» and the calendar | Run the day | empty day, leave with bookings |
| 7 | New booking by hand | Phone and walk-in | no free time, over the number |
| 8 | Resources and working hours | Who and what can be booked | days off that clash with bookings |
| 9 | Booking settings | Deposit, rules, reminders | read-only rows set by the admin |
