# Round 12 fixes · message for Claude Duet

One box, 10 items (R12F-01 to R12F-10). Written on 28 December 2026, after the review of `duet/round-12`: [retest-round12.md](retest-round12.md). The second branch, `duet/round-12-from-main` (`44c083d`), has the same design files, so every fault is still there.

**قبل ما تبعتها:**

- انسخ اللي جوه الصندوق بس. الرسالة كاملة لوحدها، ومفيش حاجة لازم تترفع الأول.
- ابعتها قبل رسالة 15. **اتبعتت ورجعت يوم 28 ديسمبر**، والنتيجة في [retest-round12.md](retest-round12.md) §7.

```text
ROUND 12 FIXES · R12F-01 to R12F-10
Start from your branch duet/round-12-from-main (44c083d). Do not start Round 13.
We opened every board of that branch in Chrome. The design files are the same as in duet/round-12 (2b17b18), and none of the faults below is fixed. Your report marks these items Done, so please check each one in the exported file, not in your source.
Everything not named here is accepted. Do not change it.
"Now" stays الأربع 16 ديسمبر 2026, 1:20 م. No time on any screen is later than that.

A · BROKEN FRAMES (do these first)

R12F-01  File 9, OP-03, the 3 frames "سيناريو: اتسلمت من غير نت بعد ما الطلب اتلغى" (open, close with a reason, closed).
  The fault: in the export, the HTML jumps from the company name "فولت" in the header straight to "اتحصّلت كاش". Everything between them is missing: the rest of the header, the side menu, the shipment header, the tabs and the stage line. So the cards sit on top of each other, a stray ">" shows, and the content runs outside the frame.
  The fix: delete the 3 frames. Copy the whole first frame of the same board ("شحنة اتسلمت") 3 times, then change the data. Nothing of VLT-5530127 may remain (14,499 · 14,549 · 11,549 · 160 · 12:48 م · 12:31 م · #3171 · مروة حسني · 004512 · "الكود صح" · the card payment).
  Data for all 3 frames:
  - Header: طلب #3172 · شحنة VLT-5530202 · كشف KD-MAD-2026-01842. (Your report says #3195. Use #3172: the order was confirmed at 9:20 ص, right after #3171.)
  - الطرف: هدى منير · 011 2345 6677 · المعادي، شارع 151، عمارة 6. التاريخ 16 ديسمبر 2026. الفرع: فرع المعادي · حسن جمال.
  - Status: اتسلمت, with the chip "حصل تعارض" next to it. The line under it: "الكاش 1,290 ج.م محسوب مع المندوب".
  - Milestones: اتطلبت 16 ديسمبر 9:20 ص · طلب #3172 | اتحصّلت كاش 16 ديسمبر 11:05 ص · حسن جمال | دخلت الخزنة — | عمولة المندوب اتصرفت —.
  - إثبات التسليم: الكود "مش مطلوب · المبلغ أقل من 2,000 ج.م" | الموقع "اتسجل وقت التسليم 11:05 ص · من غير نت" | الدفع "كاش · 1,290 ج.م".
  - Log, newest first: وصل للسيستم (كان من غير نت) · النظام · 12:10 م | الطلب اتلغى · التاجر · 11:20 ص | اتسلمت · حسن جمال · 11:05 ص | خرجت للتوصيل · KD-MAD-2026-01842 · إسلام ممدوح · 10:05 ص | اتطلب شحنها بعد تأكيد الطلب · النظام · 9:20 ص.
  - إزاي اتحسبت: القاهرة ← القاهرة لحد 5 كجم = 45. النتيجة 45 ج.م. There is no collection line: it starts above 3,000.
  - Money: المنتج 1,240 | الشحن اللي العميل بيدفعه 50 | المطلوب تحصيله 1,290 | تكلفة التوصيل عليك 45.
  - The conflict box goes under the shipment header, inside the frame, with the texts you already wrote.
  Frame 2 adds the field "سبب (مطلوب)" and its buttons. Frame 3 has no button, and the log starts with "التعارض اتقفل · إسلام ممدوح · 1:15 م" and the reason you already wrote.

R12F-02  File 3, the 2 desktop orders lists: the last frame of "سيناريو: اتأكد والمخزون خلص", and "سيناريو: شركة عندها متجرين · الطلبات".
  The fault: the boards use the classes flt, st and thumbs, but their rules were not copied. So each filter takes a full row, the product pictures are huge, and the selection bar has no dark background.
  The fix: copy the WHOLE second <style> block (647 characters) of the board "Orders · desktop, filters and bulk actions" into both boards. We tried this on a copy and the lists look right again. The rules that were missing:
    .thumbs{display:flex;align-items:center;gap:8px}
    .thumbs .st{display:flex}
    .thumbs .st span{width:36px;height:36px;border-radius:8px;overflow:hidden;border:2px solid var(--bg);display:block}
    .thumbs .st span+span{margin-inline-start:-12px}
    .flt{display:flex;flex-wrap:wrap;gap:8px;align-items:flex-end}
    .flt .field{flex:1 1 170px;gap:4px}
  With the extra filter, "ترجيع الفلوس" falls to a second row and stretches. Keep it the same width as the others.
  In the first list, the row of #10541 has no product picture. Add the one of فستان كتان ميدي.

R12F-03  File 3, "سيناريو: شركة عندها متجرين · الطلبات".
  The fault: the list belongs to فولت, but it shows the name, link and menu of لمسة, and لمسة's order numbers, customers and amounts.
  The fix: use the shell of فولت, as in your file 14 board "سيناريو: شركة عندها متجرين": top bar with فولت, the wallet 2,310 ج.م, and the ERP side menu with المبيعات › الطلبات open. "لمسة" and "lamsa.com" appear nowhere on the board. Keep the filter "المتجر" and the storefront name on each row.
  Replace all the rows with these 6. Total = products + 50 shipping. The fee is on the products only:
    #3198 | فولت | النهارده 1:02 م | سماعة لاسلكية بعزل ضوضاء | الرقم يظهر بعد التأكيد | القاهرة · مدينة نصر | 1,349 | 15 لو اتأكد · على 1,299 | مستني التأكيد · الكشف متاح بعد 5 س 42 د | لسه
    #3197 | فولت أوتلت | النهارده 12:31 م | شاحن سريع 45 وات | نادر حليم | الجيزة · الدقي | 499 | 5 اتخصمت عند التأكيد · على 449 | مؤكد | لسه
    #3196 | فولت | النهارده 11:48 ص | سماعة نوفا بودز | مها توفيق | القاهرة · المعادي | 1,248 | 15 اتخصمت عند التأكيد · على 1,198 | مؤكد | لسه
    #3163 | فولت أوتلت | إمبارح 9:15 م | سماعة سلك USB-C | الرقم يظهر بعد التأكيد | الجيزة · فيصل | 299 | 5 لو اتأكد · على 249 | من غير رد | لسه
    #3158 | فولت | إمبارح 4:20 م | موبايل نوفا 12 برو | وليد منصور | الإسكندرية · سموحة | 19,049 | 30 اتخصمت عند التأكيد · على 18,999 | اتشحن | بوسطة
    #3149 | فولت أوتلت | 12 ديسمبر 1:20 م | شاحن سريع 45 وات × 2 | ياسر عبده | القاهرة · حلوان | 948 | 15 اتخصمت عند التأكيد · على 898 | اتسلّم | حسن جمال
  Tabs: الكل 41 · مستني التأكيد 3 · من غير رد 2 · مؤكد 6 · مدفوع بالكارت 2 · اتشحن 9 · اتسلّم 14 · اتسلّم جزئيًا 1 · مرتجع 2 · ملغي 2. The two selected rows are #3197 and #3196. The last line: "عرض 1 لـ 6 من 41 · آخر 7 أيام".

B · WRONG TIMES AND NUMBERS

R12F-04  File 3, times. The WhatsApp card and the order log were copied from #10486 (11:46, 11:50, 11:58), so they contradict the header.
  - #10541, the 2 phone frames: اتعمل الطلب 12:40 م · اتبعتت 12:40 م · اتسلّمت 12:40 م · اتقرت 12:52 م · اتأكد 1:05 م. In the log, اتعمل and رسالة التأكيد اتسلّمت are 12:40 م, and العميل أكد and اتخصم are 1:05 م.
  - The conflict order: اتعمل 9:30 ص · اتبعتت 9:30 ص · اتسلّمت 9:30 ص · اتقرت 9:38 ص · اتأكد 9:41 ص. The same times in the log. Then اتشحن 10:10 ص and اتسلّم 11:05 ص stay.
  - Its number #10542 becomes #10482 everywhere. It was made at 9:30 ص, before #10484 (10:31 ص).
R12F-05  File 3, the lists of "اتأكد والمخزون خلص", phone and desktop:
  - Phone: "اعمل شحنة" on #10541 still works. Make it disabled, with "مفيش مخزون كفاية للطلب ده" under it, as on the order page.
  - The desktop says الكل 96 and مؤكد 6, the phone says 97 and 7. Both say 97 and 7. The normal lists stay 96 and 6.
  - The phone says "الصورة الساعة 12:24 م", but #10541 was confirmed at 1:05 م. It becomes "1:20 م". In both lists the waiting time is then 5 س 0 د for #10489 and 4 س 38 د for #10488.
R12F-06  File 14, "صدّر كل بيانات الشركة", and ER-08:
  - بيتجهّز "بدأ 1:05 م". جاهز "اتجهّز 1:12 م", in both frames that show it. In ER-08: طلب التصدير 1:05 م · الملف جاهز 1:12 م · نزّل الملف 1:15 م.
  - The frame وقت «موقوف لعدم الرصيد» shows a wallet of 2,310 ج.م. It becomes "المحفظة 0 ج.م", as in the same case on ER-01.
R12F-07  Small texts:
  - File 7, PA-02, tab المتاجر: "طلبات ديسمبر" becomes 118 for فولت and 23 for فولت أوتلت. Your 1,312 + 79 make 1,391, which is the number of companies on the platform.
  - File 14, المتاجر: "2 متجر" becomes "متجرين", "1 متجر" becomes "متجر واحد", "2 من 2 متجر" becomes "2 من 2 متاجر".
  - Design spec, .docx and .pdf, confirmation rate: "courier" becomes "sales agent" (المناديب here are مناديب المبيعات).

C · CONTROLS AND CHARTS

R12F-08  ST-178 and ST-176, file 7:
  - PA-07: the switch "متابعة كمية المنتجات" is a green dot. The cause is the rule .tbl input[type=checkbox]{width:20px;height:20px}. Add .tbl input.switch{width:44px;height:26px} to that board.
  - PA-12: the same switch is disabled, but it looks active. Show it muted, with a lock. Remove the button "الكل" next to "السوق ← الشركة".
  - PA-07, ST-176: "متتحسبش (الافتراضي)" is squeezed into two lines. Keep it on one line.
R12F-09  Cut axis numbers, the rest of R12-08:
  - File 8, SH-19 (English): "300,000" and "600,000" lose their first digit. The numbers are on the LEFT there, so the space is needed on the left: start the grid lines at x = 64 and end the numbers at x = 56.
  - File 1, the ERPChartCard component: the same fault in its samples. Give the axis the width of its longest number.

D · CUT BOARDS

R12F-10  7 boards are shorter than their content, so the bottom is cut. No old board is cut on main. Heights of the <iframe>:
  - File 3, phone list "اتأكد والمخزون خلص · الطلبات": 2900 → 3200.
  - File 3, conflict order "اتسلمت من غير نت…": 2100 → 2500.
  - File 3, "اتأكد والمخزون خلص": 2600 → 2800, after R12F-02.
  - File 3, "شركة عندها متجرين · الطلبات": measure again after R12F-03.
  - File 7, PA-12: 2632 → 2860. File 7, SL-16: 2083 → 2120.
  - File 9, OP-03: measure again after R12F-01.
  If you cannot open a browser, make the board clearly taller than you expect. Some empty space at the bottom is fine. A cut is not.

BEFORE YOU PUSH, check the EXPORTED files, not the source:
- File 9, OP-03, the 3 conflict frames: each has the side menu, "شحنة VLT-5530202", the 6 tabs and "1,290", and none has "14,549" or "12:48 م".
- File 3, the two-storefront board: 0 results for "لمسة", "lamsa.com" and "#104".
- File 3: 0 results for "#10542". The three #10541 and #10482 pages have no "11:46 ص" and no "11:58 ص".
- Both desktop lists contain ".flt{" and ".thumbs{".
- Files 7 and 14: 0 results for "1,312", "1:34 م" and "1:36 م".
- 474 screens, the same as before. No customer data on an order that is not confirmed.
- Every changed <figure> is complete: no stray ">" and no unfinished tag.
Push to a NEW branch, duet/round-12-fixes. In "Round 12 report.md" add a table: ID | Done / Partly / Not done | what you checked in the exported file. Write "not opened in a browser" where that is true.
```
