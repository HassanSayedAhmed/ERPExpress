# Retest of round 12 · branch `duet/round-12` (`2b17b18`) · 28 December 2026

**Latest: accepted and merged. `duet/round-12-final` (`0785b1d`) passes all 16 items and all the fixes (section 8). It was merged into `main` on 30 December 2026 (`05c6278`).**

**First result, for `2b17b18`: not accepted.** 10 of the 16 items pass, 5 pass in part, and 1 fails. Duet's report says all 16 are done. It also says that no browser could run there, and most of the faults below can be seen only in a browser.

The message we tested against is [14-completeness-fixes.md](14-completeness-fixes.md). The fixes went into one message for Duet: [14b-round12-fixes.md](14b-round12-fixes.md).

**Second branch.** Duet pushed `duet/round-12-from-main` (`44c083d`) later the same day. It starts from the newer `main`, but its design files are the same, byte for byte, so this result covers both branches.

## 1. The 16 items

| ID | Checked | Result |
|---|---|---|
| R12-01 | 200 × 16 ÷ 31 = 103.23. The next charge is 1,140 + 103.23 = 1,243.23 on 1 January. The balance stays 2,310, and «مفيش حاجة بتتخصم دلوقتي» is there | Pass, seen |
| R12-02 | IV-10 and PA-06 say the money will be taken on 1 January | Pass |
| R12-03 | IV-11, the December row | Pass |
| R12-04 | Both texts in file 6 | Pass |
| R12-05 | «شرايح ثابتة» is plain text in the 3 frames, and the four moments are there. «يدوي» did not change. The board is cut by 14 px | Pass, seen |
| R12-06 | The three texts in RP-08, and the confirmation rate in files 6 and 12 | Pass, seen |
| R12-07 | The 12 numbers equal the catalogue, total 197. In PA-07 the ST-178 switch shows as a green dot. In PA-12 it is disabled in the markup but looks active, and an extra button «الكل» is next to it | Partial |
| R12-08 | FN-01, FN-14 and RP-03 are right, and so are the other charts of files 8, 10 and 12, except the English one, SH-19: «300,000» and «600,000» are still cut | Partial |
| R12-09 | The texts, the chips and the two states are there. The desktop list lost its style, the times contradict each other, and the phone list still offers «اعمل شحنة» (section 2) | Partial |
| R12-10 | OP-02 is right. The 3 frames of OP-03 are broken (section 2). The order page in file 3 is readable, but its times are wrong | Fail |
| R12-11 | Both directions, the message and the two steps. The board is cut by 196 px | Pass, seen |
| R12-12 | Files 7, 8 and 14 are right. The orders list in file 3 is under the name of لمسة, and lost its style (section 2) | Partial |
| R12-13 | ST-176, its two values and its effect. The first choice is squeezed into two lines | Pass, seen |
| R12-14 | All the states and the log are there. The frame «موقوف لعدم الرصيد» shows 2,310 ج.م «يكفي ~150 طلب». Three times are after «now» (1:34 م and 1:36 م) | Partial |
| R12-15 | No result and no hint. The old frame stays as a scenario | Pass, seen |
| R12-16 | 474 screens in both files, and the new rules. One wrong word: «المناديب» became "courier" in the confirmation rate. It means sales agents | Pass |

## 2. The serious problems

**OP-03 (R12-10).** In the three conflict frames, a piece of the page is missing between the header and the first card. The side menu, the shipment number and the status are gone, the cards lie on top of each other, and the conflict box is outside the frame. The board needs 5,205 px and has 1,832. The frames also keep the data of another shipment: 14,549 ج.م next to 1,290, and «اتسلمت · الكود صح 12:48 م» for a delivery at 11:05 ص. The numbers VLT-5530202 and #3195 from the report are not on the page.

**The orders lists on desktop, file 3 (R12-09, R12-12).** Three style classes of the original list were not copied: `flt`, `st` and `thumbs`. So each filter takes a full row, the product pictures are huge, and «إلغاء التحديد» is white on a light background.

**The list of the company with two storefronts (R12-12).** The side menu says «لمسة · lamsa.com», but the orders and the 2,310 ج.م belong to فولت. A developer who copies this could mix two companies.

**Times.** #10541 was made at 12:40 م and confirmed at 1:05 م, but its message log says 11:46 ص and 11:58 ص. #10542 was made at 9:30 ص and delivered at 11:05 ص, but its log says it was confirmed at 11:58 ص.

## 3. The boards that are cut

| Board | Has | Needs |
|---|---|---|
| File 9, OP-03 | 1,832 | 5,205 (less after the repair) |
| File 3, «اتأكد والمخزون خلص» | 2,600 | 4,294 (less after the repair) |
| File 3, «اتأكد والمخزون خلص · الطلبات» | 2,900 | 3,154 |
| File 3, «اتسلمت من غير نت…» | 2,100 | 2,458 |
| File 3, «شركة عندها متجرين · الطلبات» | 2,142 | 2,448 (less after the repair) |
| File 7, PA-12 | 2,632 | 2,828 |
| File 7, SL-16 | 2,083 | 2,097 |

## 4. Compared with `main`

- 474 screens: 468 before, 6 new, 0 lost. 28 old screens changed, all of them because of this round. The other 440 are the same, byte for byte.
- The branch started from the right version, and a trial merge with today's `main` has no conflicts.
- No customer data shows on an unconfirmed order in the new frames.
- 1,391, 15,080, 1,240 and 2,310 are unchanged outside the scenarios. In PA-02 the orders of the two storefronts add up to 1,391. That number is the count of companies, so this is only a coincidence to avoid.
- Files 5 and 6: the `.bin` and `.txt` copies are identical.

## 5. What has to be fixed

| ID | Item | Fix |
|---|---|---|
| R12F-01 | R12-10 | Build the 3 OP-03 frames again from the first frame of the board, with the data of VLT-5530202 only: 1,290 ج.م, delivered 11:05 ص, reached the system 12:10 م, order #3172 (#3195 does not fit: the order was confirmed next to #3171) |
| R12F-02 | R12-09, R12-12 | Copy the missing styles into the two desktop lists |
| R12F-03 | R12-12 | The list of the two storefronts carries the name and menu of فولت |
| R12F-04 | R12-09, R12-10 | The log of #10541: made 12:40 م, confirmed 1:05 م. The log of #10542: made 9:30 ص, confirmed 9:41 ص. Its number becomes #10482, because it was made before #10484 |
| R12F-05 | R12-09 | Phone list: «اعمل شحنة» on #10541 is disabled with the reason. The total is the same on phone and desktop |
| R12F-06 | R12-14 | A balance of 0 in the frame «موقوف لعدم الرصيد». No time after 1:20 م |
| R12F-07 | R12-16, R12-12 | "Sales agents" in the design spec. Two order counts that do not add up to 1,391 |
| R12F-08 | R12-07, R12-13 | The ST-176 choice on one line. A full switch in PA-07. In PA-12 it looks disabled, and «الكل» is removed |
| R12F-09 | R12-08 | The axis numbers in SH-19, and in the chart sample of file 1 |
| R12F-10 | All | The heights of section 3, measured after the repairs |

## 6. How it was checked

Every board was compared with `main`, by text and by code. The 34 new or changed boards were opened in Chrome and measured: height, cut text, small text, lost choices and page errors. All 17 boards with charts were measured for cut numbers. The new frames were viewed by eye, some of them only in part. The missing styles (R12F-02) were tried on a copy of the two lists, and they fix the layout. No design file was changed.

## 7. Retest of the fixes · `duet/round-12-fixes` (`14af5e0`) · 28 December 2026

| ID | Checked | Result |
|---|---|---|
| R12F-01 | The 3 frames of OP-03 are whole: menu, shipment number, tabs, stage line and conflict box. Only the data of VLT-5530202 | Pass, seen |
| R12F-02 | Both desktop lists look right again. The filters have one width, and #10541 has its picture | Pass, seen |
| R12F-03 | The shell of فولت, the 6 orders, tabs that add up to 41, and no trace of لمسة | Pass, seen |
| R12F-04 | The times of #10541 and #10482, in the message card and in the log | Pass, seen |
| R12F-05 | The button is disabled with its reason, 97 and 7 in both lists, 1:20 م | Pass, seen |
| R12F-06 | 1:05 · 1:12 · 1:15 م, and «المحفظة 0 ج.م» | Pass |
| R12F-07 | 118 and 23, the storefront wording, and "sales agent" in both files | Pass |
| R12F-08 | PA-07 has a full switch. PA-12 is muted with a lock, and «الكل» is gone | Pass, seen |
| R12F-09 | SH-19 is right. In file 1 the English samples are right, but the Arabic ones are still cut | Partial |
| R12F-10 | 6 of the 7 boards are not cut any more. «اتأكد والمخزون خلص» still overflows | Partial |

**The 4 faults that are left.** They are in one message for Duet, with the time fault and the empty space: [14c-round12-last-fixes.md](14c-round12-last-fixes.md). On 29 December all 474 boards were measured in Chrome for cut boards, cut chart numbers and reversed times, and nothing else came up. All the fixes were tried on copies and work.

| ID | Where | Fault | Fix |
|---|---|---|---|
| R12G-01 | File 1, ERPChartCard, the Arabic samples | «600,000» shows one digit. The numbers sit at x = 416 with `text-anchor="end"`, and in a right-to-left page that pushes them outside | `text-anchor="start"` on the 18 numbers. Tried on a copy: nothing is cut |
| R12G-02 | File 3, «اتأكد والمخزون خلص» | The 3 desktop frames have `min-height:100vh`, so they grow with the board and always pass it by 136 px. Only empty background is cut | `min-height:900px` for the frames, and a board height of 2,760. Tried on a copy: it needs 2,742 |
| R12G-03 | File 3, the list of the two storefronts | #3158 (shipped) and #3149 (delivered) can be selected for shipping. In the normal list such rows are disabled | Disable the two boxes |
| R12G-04 | File 7, PA-12, the two blocked saves | In the second one the top says «جزئي», but the row of the same setting below still says «مخفي · مقفول». In the first one the switch shows the refused value, not the saved one | The row below says «جزئي» without the lock. The switch of the first one is on. «رجّع القيمة» is removed from both |

Two boards have a lot of empty space at the bottom: OP-03 (2,400, needs 1,658) and the two storefronts (2,530, needs 1,454). This is not a fault, and it can be trimmed with R12G-02.

**Already on `main`, not from this round:** in the message card of every order page, the time shows as «ص 11:46» instead of «11:46 ص». The cause is `direction:ltr` on `.tl time`.

**Hassan's decision (28 December):** in the desktop list of «اتأكد والمخزون خلص», the stock filter stays on «الكل».

**Checked again:** 474 screens, none lost and none new. Only the 14 boards that the message named have changed. A trial merge with `main` has no conflicts.

## 8. Last retest · `duet/round-12-final` (`0785b1d`) · 29 December 2026 · accepted

| ID | Checked | Result |
|---|---|---|
| R12G-01 | The 18 axis numbers of the Arabic samples are complete | Pass, seen |
| R12G-02 | The board fits its height, 2,760 | Pass, seen |
| R12G-03 | #3158 and #3149 cannot be selected | Pass, seen |
| R12G-04 | Both refused saves show the saved value everywhere, and «رجّع القيمة» is gone | Pass, seen |
| R12G-05 | «9:30 ص» reads the right way. The old rule is in 0 boards, the new one in 474 | Pass, seen |
| R12G-06 | OP-03 is 1,700 and the two storefronts are 1,500. Nothing is cut | Pass, seen |

- All 474 boards were measured in Chrome: 0 cut boards, 0 cut chart numbers, 0 reversed times.
- Compared with `14af5e0`, only the 5 named boards and the one shared rule have changed. No board was lost or added.
- The `.bin` copies of files 5 and 6 are identical to their `.txt`.
- A trial merge with `main` (`16815db`) has no conflicts, and no design file has changed on `main` since Duet started.
- Not part of this round: PA-07 and PA-12 say 197 settings, and the catalogue on `main` has 244. Message 18 updates the number once (R16-30).
- Checked a second time on 30 December, before the merge: the text of all 474 boards was compared with `14af5e0`, and the 5 changed boards were opened in Chromium. The result is the same.
