# Round 12 last fixes · message for Claude Duet

One box, 6 items (R12G-01 to R12G-06). Written on 29 December 2026, after the retest of `duet/round-12-fixes` (`14af5e0`): [retest-round12.md](retest-round12.md) §7. Every fix was tried on a copy in Chrome and it works.

**اتبعتت ورجعت واتقبلت يوم 29 ديسمبر، واتدمجت يوم 30 ديسمبر.** النتيجة في [retest-round12.md](retest-round12.md) §8.

```text
ROUND 12 · LAST FIXES · R12G-01 to R12G-06
Start from your branch duet/round-12-fixes (14af5e0). Do not start Round 13.
Thank you: R12F-01 to R12F-08 are accepted. We opened the exported boards in Chrome, and measured all 474 for cut boards, cut chart numbers and reversed times. Only the 6 items below are left. We tried each fix on a copy in Chrome, and it works. Please apply them exactly as written.
Hassan's decision: in the desktop list of "اتأكد والمخزون خلص", the stock filter stays on "الكل", as you did. Do not change it.
Everything not named here is accepted. Do not change it.

R12G-01  File 1, board "ERPChartCard preview", the ARABIC samples (light and dark). The English ones are right.
  Fault: the axis shows only one digit of 300,000 and 600,000, and the other numbers are cut too.
  Cause: the 18 numbers are at x="416" with text-anchor="end". The page is right to left, so "end" is the LEFT edge, and the number is drawn outside the chart.
  Fix: on these 18 <text x="416" …> elements only, text-anchor="end" becomes text-anchor="start". x stays 416. The grid stays as it is.
  Result to expect: 600,000 · 300,000 · 0, then 600 · 300 · 0, then 2,000 · 1,000 · 0, all complete, to the right of the grid.

R12G-02  File 3, board "سيناريو: اتأكد والمخزون خلص" (the wide one, 5 frames).
  Fault: the board is always 136 px taller than its iframe, whatever height you give it.
  Cause: its 3 desktop frames have min-height:100vh. In an iframe, 100vh is the height of the iframe, so the frames grow with it.
  Fix: in these 3 frames, min-height:100vh becomes min-height:900px. The board's own min-height:3200px becomes 2760px, and the iframe height becomes 2760.

R12G-03  File 3, board "سيناريو: شركة عندها متجرين · الطلبات".
  Fault: #3158 (اتشحن) and #3149 (اتسلّم) can be selected for a new shipment.
  Fix: their two checkboxes become the same as the shipped rows in the normal list:
    <input type="checkbox" aria-label="حدد طلب 3158" aria-describedby="tip-ship" disabled title="الطلبات المؤكدة بس اللي تتشحن">
    <input type="checkbox" aria-label="حدد طلب 3149" aria-describedby="tip-ship" disabled title="الطلبات المؤكدة بس اللي تتشحن">
  #3197 and #3196 stay selected. #3198 and #3163 stay disabled.

R12G-04  File 7, board "PA-12 company settings · فولت", the 2 frames where the save is refused. The rule for both: after a refused save, the screen shows the SAVED value everywhere.
  a) Frame "سيناريو: قفل تأكيد واتساب والبيانات مخفية": the switch "تأكيد واتساب لطلبات الدفع عند الاستلام" is drawn off, but the change was not saved. Add "checked" to it, so it is on. The line "كانت: شغال · غيّرتها لـ: مقفول" stays.
  b) Frame "سيناريو: بيانات العميل مخفي وتأكيد واتساب مقفول": the top says "جزئي", which is right. Lower, in the open group "بيانات العملاء", the row of the same setting "بيانات العميل قبل التأكيد" still says "مخفي" with a lock, and has a badge "مقفول". The value becomes "جزئي" without the lock, and the badge "مقفول" is removed from that row. Do this in frame b only. In frame a, "مخفي" and "مقفول" are right.
  c) In both frames, remove the button "رجّع القيمة": the value is already back. "احفظ" stays disabled.

R12G-05  Times are reversed: "ص 11:46" instead of "11:46 ص". This is an old fault, it is on main too.
  Cause: in the shared stylesheet, .tl time has direction:ltr.
  Fix: remove direction:ltr from that one rule:
    before: .tl time{font:500 13px/28px var(--font-en);color:var(--ink-2);direction:ltr}
    after:  .tl time{font:500 13px/28px var(--font-en);color:var(--ink-2)}
  The rule is in all 474 boards, so all of them get this one-line change. That is expected.
  The boards where it shows:
  - File 1: ConfirmationTimeline preview.
  - File 3: Order detail · waiting for WhatsApp | · no reply, Reveal | · confirmed, choose carrier | · shipped, tracking | · desktop | سيناريو: بيانات ظاهرة · ستايل هاوس #20944 | سيناريو: بيانات جزئية · تك زون #88320 | سيناريو: الوضع الليلي · تفاصيل طلب مستني تأكيد | سيناريو: اتأكد والمخزون خلص | سيناريو: اتسلمت من غير نت بعد ما الطلب اتلغى.
  The English board "Order detail · no reply · English" stays right: it takes its direction from the page.

R12G-06  Empty space at the bottom of 2 boards. Change the board's own min-height and the iframe height together:
  - File 9, OP-03: 2400 becomes 1700.
  - File 3, "سيناريو: شركة عندها متجرين · الطلبات": 2530 becomes 1500.

DO NOT CHANGE IN THIS ROUND
- The numbers of the settings groups in PA-07 and PA-12, and the total 197. The catalogue on main has grown since, and a later message updates them once.
- Any text, number, time or order that is not named above.

BEFORE YOU PUSH, check the EXPORTED files, not the source:
- File 1: 0 results for text-anchor="end" on a <text x="416"…>, and 18 results for <text x="416" … text-anchor="start".
- File 3, the board of R12G-02: 0 results for "100vh".
- File 3, the two-storefront board: 6 checkboxes, 4 of them disabled, 2 checked.
- File 7, PA-12: 0 results for "رجّع القيمة". In frame b, 0 results for a badge "مخفي" and 0 for a badge "مقفول".
- All 14 files: 0 results for "color:var(--ink-2);direction:ltr}" in the rule .tl time.
- 474 screens, the same as before. Apart from the rule of R12G-05, only these 5 boards are different from 14af5e0: ERPChartCard preview (file 1), the 2 boards of file 3 in R12G-02 and R12G-03, PA-12 (file 7), OP-03 (file 9).
- If the .bin copies of files 5 and 6 carry the same stylesheet, they stay identical to their .txt.
Push to a NEW branch, duet/round-12-final. In "Round 12 report.md" add a table: ID | Done / Not done | what you found in the exported file. Write "not opened in a browser" where that is true.
```
