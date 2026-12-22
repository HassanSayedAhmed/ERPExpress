# Retest of Duet's rounds 8, 9 and 10 · branch `duet/round-10` (`8c67d2d`) · 22 December 2026

**Result: not accepted yet.** All 48 IDs were delivered and nothing from `main` was lost, but 22 IDs are only partly right. Send the 16 fixes in section 7, retest those, then merge.

| Round | IDs | Pass | Partial | Fail |
|---|---|---|---|---|
| 8 | 4 | 3 | 1 | 0 |
| 9 | 15 | 8 | 7 | 0 |
| 10 | 29 | 15 | 14 | 0 |
| **Total** | **48** | **26** | **22** | **0** |

Duet reported 47 Done and 1 Partly (R10-27).

The faults that matter most:

1. **The order button on a product page is crushed.** In file 2 ProductInline (3 frames), the new privacy line sits inside the sticky order bar. «الطلب الآن» becomes a square of about 44 px that nobody can read.
2. **9 boards and 1 side panel are cut at the bottom.** `main` has none. In the panel, «احفظ» and «إلغاء» are cut off.
3. **Samples contradict each other.** Egypt's legal review shows «لسه», but two Egyptian stores already use «جزئي» and «ظاهر». فولت's delivery attempts are 3 on one screen and 4 on others.

## 1. Round 8 · visual polish

| ID | Checked | Result |
|---|---|---|
| R8-01 | 216 dropdowns measured, 0 raw | Pass |
| R8-02 | 1,469 chips measured, 0 stretched. But 136 chips on 54 screens now stick to the top of their row (ER-03, IN-02, Categories…). **Our message caused this**: it asked for `align-self:flex-start` | Partial |
| R8-03 | Every listed frame highlights the right menu item | Pass |
| R8-04 | «(D17)» and «(D16)» are gone | Pass |

## 2. Round 9 · admin options

| ID | Checked | Result |
|---|---|---|
| R9-01 | PA-07 is there with the 12 groups that replaced the round 9 ones. The «شغال» column is missing, and the board is cut | Partial |
| R9-02 | PA-08: 6 frames, and save is disabled without a reason. In «إعداد خاص لشركة» the save buttons are cut off. Some choices show nothing selected | Partial |
| R9-03 | PA-09: 5 methods in order, accounts, add form, error state | Pass |
| R9-04 | «كود الاستلام» card: 3 limit choices, channel order, «الأدمن بس», link | Pass |
| R9-05 | OP-20: code and door payments are read-only (for the button layout see R10-26) | Pass |
| R9-06 | AP-07: 5 methods in order, 500 + 790 = 1,290. Without internet, the 3 disabled methods look the same as the enabled ones | Partial |
| R9-07 | AP-07 code step: all texts and the 4 frames | Pass |
| R9-08 | AP-03 line about offline codes | Pass |
| R9-09 | OP-03 is right. The OP-11 row uses VLT-5530140, which is a بوسطة shipment of 1,120 ج.م in OP-02, OP-03 and IN-05. That is below the 2,000 code limit | Partial |
| R9-10 | FN-08: both tabs, 14,549.00 − 218.24 = 14,330.76 | Pass |
| R9-11 | FN-13: 1340 = 14,549, 3100 = 1,702,409, both totals 3,251,599. FN-02 has 1340 | Pass |
| R9-12 | FN-01: the new tile is in both frames | Pass |
| R9-13 | FN-05: both rules are right, but dated «من 22 ديسمبر». The sample today is 16 December | Partial |
| R9-14 | The menu items are there. In the SH-15 search, «فريق الإدارة · سجل العمليات» repeats inside all 5 results, and the menu highlights 2 items | Partial |
| R9-15 | The spec section is there. One sentence says some lists "stay the same for every company in a market", which contradicts constitution XVI | Partial |

## 3. Round 10 · everything is configured

| ID | Checked | Result |
|---|---|---|
| R10-01 to R10-06 | The 6 components, Arabic and English, all states (each ID passes) | Pass |
| R10-07 | 12 groups, 139 settings as in the catalogue, exactly 4 fixed rules. The Egypt legal review shows «لسه». The bulk list shows توزيع الصفا and فولت as «3 من السوق», but they have their own values (5 and 4). Broken text «· الشركات إعدادات» | Partial |
| R10-08 | Levels, range, lock, schedule and restore are there. 313 px of the board are cut, and «مين يقدر يغيّره» shows nothing selected in 2 frames | Partial |
| R10-09 | PA-10: 1,345 + 31 + 14 + 1 = 1,391 | Pass |
| R10-10 | PA-11: the 6 tabs are there. «الربط» is closed in «متجر + ERP», but فولت is on this profile and uses it in file 11. The limit choices show nothing selected | Partial |
| R10-11 | PA-12 tab and profile change are right. It says «2 إعدادات خاصة» but shows 3 rows from «الشركة» | Partial |
| R10-12 | 6 frames, السعودية disabled, alert 41% against 18%. In the ستايل هاوس frame «ظاهر» is not selected | Partial |
| R10-13 | PA-13: block, dependencies, 900 instead of 1,140 | Pass |
| R10-14 | PA-14: columns, filters, restore | Pass |
| R10-15 | PA-15: as our message asked. The فولت example is weak: in SH-12 فولت can change that value itself | Pass |
| R10-16 | PA-16: 6 templates, total 1,391, «عيادة» with preview | Pass |
| R10-17 | «ظاهر» order: the content is right. 136 px of the desktop board are cut | Partial |
| R10-18 | Dialog: 15 ج.م, 8,420 ← 8,405, and the case of not enough balance | Pass |
| R10-19 | «جزئي» order: fields and fee are right. The board is cut, and the headphones show a picture of a dress | Partial |
| R10-20 | The list follows the mode. 136 px of the board are cut | Partial |
| R10-21 | The 3 requested frames are right. ProductInline breaks the order button | Partial |
| R10-22 | SH-12: all 3 kinds of row. فولت's attempts are 4 here, but 3 in OP-20 and AP-08, with two different editors | Partial |
| R10-23 | Closed المبيعات is gone from the menu and the search. The old-link page is there | Pass |
| R10-24 | One permission covers reveal and confirm, as FR-072 says. The read-only row is there | Pass |
| R10-25 | ER-01 and ER-12 are done. The SH-14 menu still says «القوالب», and ER-11 for مخبز الريف shows «فولت» at the top | Partial |
| R10-26 | AP-02 and OP-20 are done. OP-20 is cut, and 3 «اطلب تغيير» buttons stretch across the row | Partial |
| R10-27 | As Duet said: the settings screens in files 4, 10, 11, 12 and 13 are not reviewed. This is already R11-12 | Partial |
| R10-28 | The 5 pages are in the menus, and the PA-01 task is there. The SH-15 search is broken (R9-14) | Partial |
| R10-29 | The spec section is in both the Word file and the PDF, with 457 screens in both | Pass |

## 4. Compared with `main`

- 435 screens became 457: 22 new, 0 lost. 116 old screens have changes to their content.
- Files 5 and 6: the `.bin` and `.txt` copies are identical.
- **One change was not requested and is in none of Duet's reports.** Commit `8c67d2d`, pushed after the round 10 report, changes the small order button in the store design screen from 799 to 749 (DesignDesktop and DesignCategory). It does not match the real form in file 2, where the button shows the total with shipping: 749 + 50 = 799. The large preview on the same board still says 799.

## 5. Business rules

| Rule | Result |
|---|---|
| لمسة hides customer data before confirmation | Pass. No customer phone number was added to any لمسة frame |
| One fee for a confirmed order, no shipment before confirmation | Pass on the new order frames |
| Only 4 fixed rules | Pass, same words everywhere |
| 1,391 companies · 15,080 with couriers | Pass |
| «جزئي» and «ظاهر» need the legal review of the market (FR-078) | **Broken in the sample**: Egypt shows «لسه» (R10-07) |

## 6. How it was checked, and what was not

All 457 screens were opened in real Chrome and measured for cut content, overlaps, raw dropdowns, stretched chips and script errors. About 30 frames were also viewed by eye, mostly new ones. The rest were not, so small visual faults are still possible.

Older problems, already in `main` and not counted above:

- 5 boards lose selected choices for the same reason as fix 5: IN-17, PI-04, order dialogs, wallet, English onboarding.
- File 7 still shows the codes «IN-10» and «IV-10» to users.
- The older protection screen in file 7 has limits that differ from PA-07.

## 7. Fix message for Duet

Copy only the text inside the box.

```text
ROUND 10 · FIXES AFTER THE RETEST
Continue on branch duet/round-10. Fix only these 16 items. Keep every other screen, number and text as it is.
Sample "now" stays الأربع 16 ديسمبر 2026, 1:20 م.

SERIOUS
R10F-01  File 2, ProductInline, 3 frames: the privacy line is inside the sticky order bar and crushes «الطلب الآن» to a 44 px square. Take it out of the bar. Put it in the form, directly above the form's own order button. The button in the bar gets its full width back.
R10F-02  9 boards are cut at the bottom. Set the frame height to at least:
  - File 7: R9Options 2465 · R10SettingEditor 2405 · R10CloseService 1496 · R10Profile 1496
  - File 3: R10VisibleData 1636 · R10PartialData 1617 · R10OrdersModes 1536
  - File 8: SH15Admin 1476
  - File 9: OP20Settings 2873
  Measure the real content height. Do not estimate it.
R10F-03  File 7, R9OptionEditor, frame «إعداد خاص لشركة»: «احفظ» and «إلغاء» are cut off. Make the frame taller, or keep the buttons fixed at the bottom of the panel.
R10F-04  File 8, SH-15, frame "إعداد": each search result shows only its own name and path. Remove «فريق الإدارة · سجل العمليات» from inside the 5 results. Highlight only «الاختيارات والحدود» in the menu. Searching for "الدفع" also finds «طرق الدفع عند الباب».
R10F-05  Choices that show nothing selected: frames on one board share the same radio name, so the browser keeps only the last one. Give every frame its own names. Boards: R10CustomerData, R10Profile, R10SettingEditor, R9OptionEditor. Same old fault: IN17Sync, PI04, OrderDialogs, R6Wallet, OnbEnA.

SAMPLES THAT CONTRADICT EACH OTHER
R10F-06  PA-07, مصر: "المراجعة القانونية للسوق خلصت" becomes "خلصت", because تك زون (جزئي) and ستايل هاوس (ظاهر) are Egyptian. السعودية stays "لسه".
R10F-07  فولت, أقصى عدد محاولات توصيل = 4, changed by منى زكي on 16 ديسمبر, working from the next run. Use this in SH-12, OP-20 ("بعد الرابعة"), PA-07, PA-12 and PA-14. AP-08 today stays "3 من 3", because today's run started before the change.
R10F-08  PA-07 bulk list: توزيع الصفا is 5 and فولت is 4, both «جاية من: الشركة». Remove the broken text "· الشركات إعدادات". Write "17 إعداد" and "22 إعداد".
R10F-09  PA-11 «متجر + ERP»: «الربط» is open, because فولت is on this profile and uses it in file 11. PA-10 already says «كل الخدمات».
R10F-10  PA-12 فولت: the number of «إعدادات خاصة» equals the rows that come from «الشركة» (3).
R10F-11  OP-11, the code problem row: use a new waybill number that is not used anywhere else, for a shipment of 2,000 ج.م or more. VLT-5530140 belongs to بوسطة.
R10F-12  Small corrections:
  - FN-05: the 2 new rules start on 1 ديسمبر, not 22 ديسمبر.
  - R10PartialData: a picture of headphones, not a dress.
  - SH-14 menu: «القوالب» becomes «أنواع النشاط».
  - ER-11, new frame: the company at the top is مخبز الريف, not فولت.
  - PA-15: replace the فولت request with "كود الاستلام · عايزينه لكل الطلبات", the same request as in SH-12.
R10F-13  File 4, DesignDesktop and DesignCategory: put the small order button back to 799. It is the total with shipping, as in file 2. List every change you make outside the message in your report.

LAYOUT
R10F-14  .badge, all files: our earlier instruction was wrong. Remove align-self:flex-start and add height:max-content. Keep width:max-content and justify-self:start. Chips go back to the middle of their row and still do not stretch.
R10F-15  OP-20: «اطلب تغيير» has its normal width at the side of the row, in all 5 rows. AP-07 «مفيش نت»: فوري, محفظة موبايل and إنستاباي must look disabled. PA-07: add the «شغال» column back beside «جاية من».
R10F-16  Spec, section "The admin controls the options": the sentence that says some lists and limits stay the same for every company in a market becomes: "Each list has a default for the market. The platform admin can change it for one company." OP-20 no longer shows the badge «للقراية بس», so remove it from the text too.

BEFORE YOU EXPORT
- Open every changed board in a browser and look at its bottom edge.
- لمسة still hides customer data before confirmation.
- Still 457 screens, 1,391 companies, 15,080 with couriers.
- Push to duet/round-10 with "Round 10 fixes report.md": ID | Done / Partly | frames changed.
R10-27 is not in this message. It comes in round 11.
```

The chip fix (R10F-14) was tested on all 457 screens. No chip stretches, and chips go back to the place they had in `main`.

## 8. التوصية

**متعملش merge دلوقتي.** الشغل كويس في مجمله: مفيش شاشة ضاعت، وقواعد البيزنس سليمة، والحسابات مظبوطة. بس من الـ 48 بند، 26 تمام و22 ناقصهم حاجة، مع إن Duet كاتب إن 47 خلصوا.

أهم 3 أسباب:

1. زرار «الطلب الآن» في صفحة المنتج اتضغط وبقى مربع صغير مش مقروء. ده أهم زرار في المتجر.
2. فيه 9 شاشات مقطوعة من تحت، ولوحة تعديل زراير الحفظ فيها مش باينة.
3. فيه أرقام بتناقض بعضها، زي محاولات التوصيل لفولت: 3 في شاشة و4 في شاشة تانية.

**الخطوات بالترتيب:**

1. ابعت لـ Duet الرسالة اللي في الجزء 7 (16 تصليح، أغلبهم صغير).
2. لما يخلص، نراجع الـ 16 بند دول بس، ونتأكد إن مفيش حاجة تانية اتغيّرت.
3. بعدها نعمل merge، ونبعت الجولة 11.

بند R10-27 (مراجعة شاشات الإعدادات) مش محتاج يعطّل الـ merge، لأنه موجود في الجولة 11.
