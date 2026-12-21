# Visual Design-System Audit: Arabic-first e-commerce SaaS (v4 export)

Scope: the 7 raw HTML exports (187 iframes, decoded), the clean text, spec.txt, and constitution Principles VII and X.
Method: python -I parsing of every `<style>` block, inline `style=""` attribute and `<svg class="ic">`. WCAG 2.x relative-luminance contrast was computed in Python.
Scaffolding is excluded where noted: presentation captions (#2b2925), phone-frame shadows and 20px frame radii, and the EcomDS product-art palette inside `<script>`.
Working files: `C:/Users/hsahmed/AppData/Local/Temp/claude/s/379842301441/scratchpad/agents/da_work/` (small_report.txt, ctx_report.txt, contrast_table.md, css_*.css).

---

## 0. Verdict

**The design is strong: 8/10 now, 9/10 after the fixes below.** The colour system is very good. Every core text pair passes AA in light and dark, with margin, and all four brand themes pass.
The token architecture (platform / brand / category layers) and the "brand generator with a contrast guarantee" are well thought out.
There are no gradients, glass, glow or emoji, apart from one emoji. Motion is restrained and respects reduced motion. RTL handling is mature.

The problems are not taste problems. They are **rule violations and implementation drift**:
1. **417 inline elements plus 6 shared CSS selectors render text at 11–12px.** The constitution says no text below 13px (MUST), and the design system itself claims 13px is the floor.
2. **The brand theming is broken in the exported markup.** The `--font-display` value contains raw double quotes inside a double-quoted `style=""`. This happens in 132 attributes across every storefront frame (files 2, 4 and 5) and in the BrandThemes card. So the display face and `radius-brand` never render, and headings that use `var(--font-display)` become invalid at computed-value time and fall back to inherited body text.
3. **The 44px phone rule for `.btn-sm` is a mock-up hack** (`[style*="width:390px"] .btn-sm`). In production, and in the 375px frames already, phones get 36px buttons.
4. **The focus ring is invisible on every ink-filled surface:** merchant sidebar, admin sidebar, toast, bulk bar and offline banner. Focus is also not visible on an input that is in the error state.
5. **Fonts:** 6 families and 18 styles are requested on every page, twice (a `<link>` plus a render-blocking `@import`). That is wrong for 3G, low-end Android traffic.
6. **Drift:** about 13,600 inline style attributes, 0 uses of `--space-*`, about 1,150 font sizes at 15px (not in the scale), and radii of 8px and 12px (not in the scale). Admin chrome colours are hard-coded.

---

## 1. Token inventory

### 1.1 Consistency across files
- `:where(:root){…}`: **byte-identical in all 187 frames of all 7 files** (md5 59282774). The dark block and the `prefers-color-scheme` block are identical too.
- Shared component CSS (about 23.6 KB): identical in files 2–7. File 1 differs only in scaffolding (`x-dc`/`helmet`).
- Per-screen CSS adds `.ot` and `.wt` tables, `.sw`/`.tg` switches, `.thumbs`, `.bulk` and `.pane`. These are local forks, not shared components. Two different switch implementations exist: `.sw` turns success-green when checked and `.tg` turns ink when checked. **Unify them into one Switch component.**

### 1.2 Colour tokens (light · dark)
| Token | Light | Dark | Role |
|---|---|---|---|
| bg | #ffffff | #121110 | page / card |
| surface | #f6f4f0 | #1c1a17 | quiet panels |
| surface-2 | #ebe7df | #282521 | pressed rows, neutral badge, disabled btn |
| line | #e0dbd2 | #38342e | hairline (never a control border) |
| line-strong | #8a8276 | #8c8478 | input, chip and secondary-button border |
| ink | #1a1815 | #f4f1eb | primary text |
| ink-2 | #5c564c | #bdb6aa | secondary text |
| ink-3 | #736c60 | #9b9488 | placeholder, old price, disabled |
| primary / on-primary | #1a1815 / #fff | #f4f1eb / #1a1815 | dashboard CTA |
| accent / on-accent / accent-soft | #e8a200 / #1a1815 / #fff3d1 | #f2b93b / #1a1815 / #3a2c0c | wallet, highlights |
| brand / on-brand / brand-soft / brand-text | #c2410c / #fff / #fdece3 / #a3360a | #f0773f / #1a1815 / #3b1f13 / #f59a6e | storefront (per merchant) |
| success / -soft | #13734a / #e2f3e9 | #5cc792 / #13301f | |
| warning / -soft | #8f5300 / #fff1d4 | #f0b54a / #352710 | |
| danger / -soft | #a8201a / #fde7e4 | #f8877d / #3b1815 | |
| info / -soft | #23618f / #e5eff7 | #82b9e0 / #14242f | |
| whatsapp / on-whatsapp / whatsapp-text | #0f7a43 / #fff / #0b6b3a | #2fbf71 / #0b1a11 / #5fd896 | |
| focus | #1a1815 | #f4f1eb | focus ring |
| overlay | rgba(20,18,15,.48) | rgba(0,0,0,.64) | scrim |
| skeleton / shine | #ebe7df / #f6f4f0 | #2a2723 / #34302b | |

**Brand themes found:**
| Theme | brand | on-brand | brand-soft | brand-text | display | radius |
|---|---|---|---|---|---|---|
| Default (brick) | #c2410c | #fff | #fdece3 | #a3360a | Plex Arabic | 10 |
| Luxury / fashion "لمسة" | #1c1c1c | #fff | #f6eef0 | #a63358 | Alexandria | 0 |
| Electronics "فولت" | #0b5f5b | #fff | #e3f0ef | #0b5f5b | Noto Kufi Arabic | 6 |
| Food "بيت العسل" | #8a4f10 | #fff | #fbf0dc | #7a450c | Almarai | 16 |
| Dark default | #f0773f | #1a1815 | #3b1f13 | #f59a6e | — | — |

Hard-coded product colours that are **not tokens**:
- Admin chrome #16181d / #f4f4f2 (about 134 uses).
- WhatsApp bubble #e7f8dd, link #027eb5, time #7a7a7a.
- Image-error overlay rgba(180,30,30,.55).
- `.tg::after` #fff.
- Luxury swatch chip #c8496b. This differs from its brand-text #a63358, so the swatch preview misrepresents the token.

### 1.3 Font families (`--font-*`)
| Var | Stack | Used for |
|---|---|---|
| --font-ui | "IBM Plex Sans Arabic", "Noto Sans Arabic", Tahoma, sans-serif | all Arabic UI/body (about 11.7k declarations) |
| --font-display | = font-ui by default; overridden per store | t-display/h1/h2, store logo, brandcard title |
| --font-en | "IBM Plex Sans", "IBM Plex Sans Arabic", system-ui | `[lang=en]`, times, tab counts, masks, lang toggle |
| --font-fashion / tech / soft / general | Alexandria / Noto Kufi Arabic / Almarai / Plex Arabic | brand display options |
| --font-enAlt | Inter | English option in Store design |

Weights in use: ui 400 (4.6k), 500 (2.1k), 600 (3.1k), 700 (2.0k); en 400/500/600/700; display 700 only.

### 1.4 Type scale (tokens) vs reality
Tokens: display 32/44 · h1 26/38 · h2 21/32 · h3 18/28 · body-lg 17/29 · body 16/27 · body-sm 14/23 · caption 13/20 · price-lg 24/32 · price 17/26. English headings use line-height 1.25 and English body 1.5.

Reality (inline px font declarations):
- The `t-*` classes are used only about 100 times. Inline px font declarations number about 4,400.
- Sizes outside the scale: **15px about 1,150** (also used in shared CSS: chip, tab, toast, `.tl b`, `.state p`), 20px about 70, 22px about 76, 19px 21, 28/30/34/36/40/44 occasionally.
- Below the floor: **11px 86 and 12px 331** (inline), plus shared CSS.

### 1.5 Spacing, radius, shadow, sizes
- **Spacing:** space-1…16 on a 4px grid (4, 8, 12, 16, 20, 24, 32, 40, 48, 64). Inline usage: 0 `var(--space-*)` against about 7,100 raw px. About 34% are off-grid values (6, 10, 14px, which the shared CSS itself also uses).
- **Radius:** xs 4 · sm 6 · md 10 · lg 16 · xl 24 · pill 999 · brand 10 (0/6/10/16). Inline usage: 8px ×473 and 12px ×89 (neither is in the scale), plus 2/3/5/28/32px.
- **Shadows:** shadow-1, shadow-pop (toast, dialog, floating + button) and shadow-sheet (sheet, order bar). They are used only on floating things. Good.
- **Sizes:** tap-min 44 · tap-cta 52 · field-h 48 · header-h 56 · icon 20/24.

---

## 2. WCAG contrast (computed)

AA text needs 4.5:1. Non-text (borders, icons, focus) needs 3:1.

### 2.1 Passing (selected)
| Pair | Ratio |
|---|---|
| ink / ink-2 / ink-3 on bg (L) | 17.72 / 7.27 / 5.19 |
| ink-2 on surface / surface-2 (L) | 6.61 / 5.89 |
| ink / ink-2 / ink-3 on bg (D) | 16.73 / 9.37 / 6.27 |
| ink-3 on surface-2 (D) | 5.07 |
| on-primary on primary | 17.72 (L) / 15.71 (D) |
| on-accent on accent | 8.10 (L) / 9.94 (D) |
| on-brand on brand: default / luxury / teal / honey / dark | 5.18 / 17.04 / 7.49 / 6.55 / 6.26 |
| brand-text on bg: default / luxury / teal / honey | 6.80 / 6.49 / 7.49 / 7.82 |
| brand-text on brand-soft (discount badge): default / luxury / teal / honey | 5.92 / 5.69 / 6.42 / 6.93 |
| Badges (L): success / warning / danger / info on their -soft | 5.09 / 5.52 / 6.14 / 5.67 |
| Badges (D) | 6.83 / 7.88 / 6.59 / 7.53 |
| Solid badges, white on status (L) | 5.87 / 6.17 / 7.28 / 6.61 |
| on-whatsapp on whatsapp | 5.41 (L) / 7.53 (D) |
| whatsapp-text on bg | 6.61 |
| line-strong (input border) on bg / surface | 3.79 / 3.45 (L); 5.11 / 4.70 (D) |
| ink on WA bubble #e7f8dd | 15.92 |
| ink-3 time on bubble | 4.67 |
| Admin #f4f4f2 on #16181d | 16.13 |

### 2.2 Failing, with fixes
| # | Pair (where) | Ratio | Need | Fix |
|---|---|---|---|---|
| C1 | ink-3 #736c60 on surface-2 #ebe7df (L) | 4.21 | 4.5 | **ink-3 → #6e675c** (4.53 on surface-2, 5.59 on bg, 4.72 on danger-soft, 4.80 on info-soft) |
| C2 | ink-3 placeholder on danger-soft #fde7e4 (error field bg) | 4.38 | 4.5 | same fix as C1 |
| C3 | ink-3 on info-soft #e5eff7 | 4.46 | 4.5 | same fix as C1 |
| C4 | accent #e8a200 as rating star / icon on bg (`.pcard .meta .ic`) | 2.19 | 3 | new **--rating: #b07800** (3.80 on bg, 3.46 on surface); keep accent for fills only |
| C5 | focus #1a1815 on ink-filled surfaces (merchant sidebar, toast Undo, `.bulk`, `.banner.dark`) and on admin #16181d | 1.00 | 3 | two-tone ring: `box-shadow:0 0 0 2px var(--bg),0 0 0 4px var(--focus)`, or `--focus-inverse:#ffffff` (17.7) inside inverse containers |
| C6 | Light toast: danger icon #a8201a on ink | 2.44 | 3 | **--status-on-inverse**: in light theme use #5cc792 / #f8877d / #f0b54a / #82b9e0 (8.47 / 7.38 / 9.63 / 8.41 on ink) |
| C7 | Dark toast: success / danger icons | 1.86 / 2.13 | 3 | already `color:inherit`; formalise with --status-on-inverse = light-theme status colours (5.21 / 6.45) |
| C8 | WA template button link #027eb5 on button strip (#f4fcf0) | 4.30 | 4.5 | **--wa-link: #026d9c** (5.46) |
| C9 | WA time #7a7a7a on bubble (file 6) | 3.86 | 4.5 | use var(--ink-2) (6.53) or ink-3 (4.67) |
| C10 | `line` #e0dbd2 used as a **control** border: `input type=color` in Store design (4_f10–12), selectable radio-card labels and link cards (files 2–7, about 60 instances) | 1.38 | 3 | use var(--line-strong) on every interactive boundary; `line` stays for dividers only (as the doc says) |
| C11 | ink-3 on surface-2 for the disabled button (exempt under 1.4.3) | 4.21 | — | the C1 fix covers it anyway |

**The brand generator is fine** for the four shipped themes. Add one rule to it: **choose on-brand = ink (#1a1815) when the brand colour is light** (yellow, lime, pink, sky), instead of darkening the hue into mud. Pick whichever on-brand needs the smaller lightness change to reach 4.5:1.
Also make the generator assert brand vs bg ≥ 3:1 (non-text CTA boundary) and brand-text ≥ 4.5 on bg, surface and brand-soft.

---

## 3. Typography

### 3.1 What is loaded
- Every frame loads **two** Google Fonts stylesheets:
  - a `<link>` with Plex Arabic 4w, Plex Sans 4w, Alexandria 2w, Noto Kufi 2w, Almarai 2w;
  - an `@import` inside `<style>` with the same families plus Inter 4w.
- That is **6 families and 18 styles**, from 2 CSS requests. `@import` is a chained, render-blocking request. There is no `preconnect`.
- `display=swap` is set.

### 3.2 Evaluation of the chosen faces
- **IBM Plex Sans Arabic (UI/body): keep it.**
  - It is a real UI family with 7 weights.
  - Its Latin is drawn from IBM Plex Sans, so Arabic/Latin harmony is the best in this set.
  - Letterforms and dots are clear, counters are open, and its low-contrast stroke holds up on low-DPI Android at 14–16px.
  - Weaknesses:
    - Arabic looks optically smaller than Latin at the same px. The system already compensates (+1–2px, line-height about 1.65).
    - It is static, not variable, so each weight is a file.
    - The maximum weight is 700.
  - At 13px it is acceptable for captions only.
- **Alternatives:**
  - **Noto Sans Arabic:** variable, best coverage, neutral, slightly heavier files. The best *fallback*, not a better primary.
  - **Cairo:** wide, eats horizontal space at 390px, and is very common in Egyptian stores (template feel).
  - **Tajawal:** small Arabic glyphs per em, so it looks tiny at 13–14px; weak Latin.
  - **Readex Pro:** variable, readable, harmonised Latin, but wide. A good display or marketing option, too wide for dense dashboards.
  - **Rubik:** its Arabic is less refined.
  - **Almarai:** very legible and well liked in the Gulf, but only 300/400/700/800 and basic Latin. Good as a display face, limiting as UI.
  - **Alexandria:** display only (geometric, wide).
  - **Inter:** best-in-class Latin UI, but no Arabic. Its skeleton differs from Plex Arabic's Latin, so mixed lines look patchy.
- **Display faces:**
  - Alexandria (fashion): good.
  - Noto Kufi Arabic (electronics): good. It is tall, so give multi-line headings line-height ≥ 1.45.
  - Almarai (food/beauty): good and warm.
  - Plex Arabic (general): good.
  - Keep exactly these four. Do not add more.
- **English:** IBM Plex Sans as the default is right (same family). **Drop Inter as a store option.** It adds a family to the matrix for almost no visible differentiation, and it pairs worse with Arabic.
- **Rules followed:** no letter-spacing on Arabic (the only letter-spacing is on LTR digit codes: `.mask` and the Fawry code). No italics anywhere. No `text-transform` on Arabic. Arabic body line-height is 1.69. Captions are 1.54.
- **Problems:**
  - Arabic UI text sits at line-height 1.33–1.38 in about 230 inline places (12/16 bottom-nav labels, 15/20, 18/24 and similar). Raise it to ≥ 1.45 for Arabic.
  - `font:…/1` is used on Arabic chips and tabs. That is fine on one line, but chips must not wrap.
- **Tabular digits:** `.num` (tabular-nums lining-nums, isolate) is used about 1,490 times. Good. **Verify that `tnum` survives in the served Plex Arabic subset** (render 1,111 against 8,888 and compare widths). Also add `font-variant-numeric:tabular-nums` to numeric table columns (`.ot`, `.wt`).
- **Fallbacks:** "Noto Sans Arabic" and Tahoma don't exist by that name on most Android phones. The real fallback is the system Naskh/UI Arabic, which is a different style, so swapping in Plex causes visible reflow.

### 3.3 Recommendation
- **Primary Arabic UI:** IBM Plex Sans Arabic (unchanged).
- **English:** IBM Plex Sans (unchanged). On Arabic pages, set `--font-en` to resolve to Plex Sans Arabic, whose Latin is drawn from Plex Sans. Timestamps, counts and "EN" then don't download a second family.
- **Display (brand):** Alexandria, Noto Kufi Arabic, Almarai, Plex Arabic. One weight (700) each.
- **Remove:** Inter.
- **Loading:**
  1. **Self-host woff2** from the storefront origin (Angular SSR). That removes the third-party DNS/TLS cost on 3G. Split `unicode-range` into Arabic (U+0600–06FF, U+0750–077F, U+FB50–FDFF, U+FE70–FEFF) and Basic Latin plus punctuation and digits.
  2. **Storefront critical path:**
     - Plex Arabic 400 and 700, Arabic subset. **Preload 400 only.**
     - Map storefront 600 → 700 and 500 → 400 where the UI is sub-16px, or keep 600 lazy.
     - Load only the store's chosen display face at 700, with `font-display:optional` (or `swap` plus a metric-matched fallback).
     - Never load the other three display faces.
  3. **Dashboards:** Plex Arabic 400/500/600/700 plus Plex Sans 400/600 Latin with `font-display:swap`. Repeat visits make these cheap.
  4. **Metric-matched fallback:** `@font-face{font-family:"Plex Arabic Fallback";src:local("Noto Sans Arabic UI"),local("Noto Naskh Arabic UI"),local("Segoe UI"),local("Tahoma");size-adjust/ascent-override/descent-override tuned}` to cut CLS.
  5. **Remove the `@import` and the duplicate `<link>`.** Budget: ≤ 3 font files and ≤ ~120 KB on the storefront first view. That figure is an estimate; measure it.
  6. The Store design preview may load the four display faces on demand. Only the preview should.

---

## 4. Violations and evidence

### 4.1 Text below 13px (constitution X MUST; also the system's own rule)
Shared CSS:
- `.count` 12px, used 46 times (cart and storefront badges);
- `.tab .n` 12px, used 35 times;
- `.wa-when` 11px and `.wa-quick small` 11px (WhatsApp templates);
- `.vt th` 12px;
- `.ot .sub` 12px, used 26 times (order-table sub-lines).

Inline sub-13px elements per file: 2 → 18 · 3 → 77 · 4 → 19 · 5 → 67 · 6 → 174 · 7 → 62 (**417**). Examples:
- Merchant bottom nav labels at 12px/16px (Arabic): الرئيسية, الطلبات, المحفظة, المنتجات, المزيد. 16 per frame set in file 6, 12 in file 3. **Most visible.**
- Checkout consent line "بالضغط على اطلب الآن…" at 12px (file 2, ×7). This is legal text, so it must be ≥ 13px.
- Price-per-100g "79 ج.م / 100 جم" at 12px (food PDP).
- Payment chips فيزا / ماستركارد / ميزة at 11px.
- WhatsApp timestamps at 11px (file 5, ×30+; file 6 also uses #7a7a7a).
- Sidebar store URL at 12px with opacity .8; sidebar count pill at 12px.
- KPI sub-lines "25 من 318 اتشحنوا" at 12px; activity times at 12px.
- Chart weekday labels at 11px (file 6); admin chart axis and values at 11px (file 7, ×28).
- Image-size warning "كبيرة أوي" at 12px; "بيصرف من المحفظة" at 11px.

**Fix:** a global floor `--fs-min:13px`. Bottom nav becomes 13/18 with label weight 500. Counts and pills become 13px/1 (min-width 22px, height 22px). Chart labels become 13px (thin the ticks instead).

### 4.2 Tap targets (44px on phones)
- `.btn-sm` is 36px by default. Phones get 44px only through `[style*="width:390px"]` / `[style*="width:360px"]`.
  - **In production there is no inline width.** Every phone gets 36px.
  - Already failing in the mocks: 4_f10–12 (375px frames, 9 `btn-sm`, including ↑↓ reorder icon buttons and "احفظ").
  - **Fix:** `.btn-sm{min-height:var(--tap-min)}` by default, and `@media (min-width:1024px) and (pointer:fine){.btn-sm{min-height:36px}}`.
- Remove-photo button "شيل الصورة" (file 5, storefront review upload): 28×28 with `all:unset`. That is a small target and **also wipes the focus outline**, because the inline `all:unset` beats `:focus-visible`. Fix: a 44px hit area (a ::before inset of −8px), and no `all:unset`.
- Phone checkboxes and radios at 18–20px: about 70 in phone context. Most sit inside 52–64px label rows, which is OK. Verify that every one is wrapped by its `<label>`.
- Desktop table inputs at 40px (shipping rates in file 6, admin fees in file 7): acceptable on desktop under the constitution. They pass WCAG 2.5.8 (24px).
- Switch `.sw`/`.tg` is 44×26. It needs a 44px row label as its hit area. Document that.

### 4.3 Focus visibility
- C5 above: the ring is invisible on ink and admin-chrome surfaces.
- **Error inputs:** `.field.is-error .input` (specificity 0,3,0) overrides `.input:focus` (0,2,0), so a focused invalid field looks identical to an unfocused one (2.4.7). Fix: `.field.is-error .input:focus{box-shadow:0 0 0 1px var(--danger),0 0 0 4px var(--danger-soft)}`, or the two-tone focus ring.
- `.input:focus{outline:none}` relies on a 1px box-shadow plus the border colour, which is 2px in total. That is acceptable, but use the same two-tone ring for consistency with buttons.

### 4.4 Brand-theme markup defect (export, high impact on review)
The storefront root carries `style="…;--font-display:"Noto Kufi Arabic","IBM Plex Sans Arabic",sans-serif;--radius-brand:6px;background:…;font-family:…;display:flex…"`. The inner double quotes end the attribute.

Counts: 132 attributes. File 2: 22/22 frames. File 5: 38/38. File 4: 2 frames. File 1: the BrandThemes teal card.

Effects as parsed:
- `--font-display` becomes `Alexandria,` or empty. Every `font: … var(--font-display)` (store logo, t-h1, t-h2, t-display) becomes invalid at computed-value time and inherits body 16px/400.
- `--radius-brand` is lost: the luxury 0px and food 16px themes show 10px.
- Root background, colour, font-family and flex column are lost.

**Fix:** use single quotes inside the value (`--font-display:'Noto Kufi Arabic','IBM Plex Sans Arabic',sans-serif`) or `&quot;`. In Angular, set theme vars through `style.setProperty`. Then re-review the brand fonts visually, because the current exports do not show them.

### 4.5 RTL icons, numerals, motion, "generic-AI" look
- **Chevrons:** 245 of 280 carry `.flip`. The 35 without it are all in hand-written LTR English variants (2_f07, 3_f25, 4_f18–19, 5_f01/36/37). That is correct visually but forks the markup. Always use the flip component.
- **Numerals:** Western digits are bidi-isolated (`bdi.num`) and phones are LTR. Good.
- **Motion:** reduced-motion kills all animation. The skeleton shimmer reverses in RTL. Durations are ≤ 200ms. Good.
- **Look:** 0 gradients (except the skeleton and the locked-customer hatch), 0 blur/glass, 1 emoji. Shadows appear only on floating items.
- **Emoji violation:** `🔗` as an icon-only button in 6_f33 (`btn btn-ghost btn-sm`, no aria-label). Replace it with a link SVG and `aria-label="انسخ الرابط"`.

### 4.6 Body size
The constitution requires 16px body. Product details lists are 15px/25px (2_f00 "التفاصيل"). Empty/error state body, banners, toasts and the `.cust` list are 14–15px. Move long-form storefront copy (product details, policies, reviews) to 16px. Keep 14–15px for UI meta.

---

## 5. Overall critique

- **Hierarchy:**
  - One filled CTA per screen, the brand-coloured "اطلب الآن · الدفع عند الاستلام", and the sticky order bar: correct for COD ad traffic.
  - The trust strip sits next to the price, and price weights are 700 at 17/24px. Good.
  - Risk: in the luxury theme, brand = #1c1c1c is about the same as ink and primary. The CTA, the announcement bar and the selected chip are then all black, and the only colour is brand-text rose. That is acceptable for luxury, but the selected state needs more than colour. It already uses a 2px border plus bold, which is fine.
- **Density at 390px:** a 2-column grid with 14px names (2-line clamp) and 17px prices, and a 3-column trust strip at 13px. Tight but legible. The merchant phone bottom nav at 12px is the weakest spot.
- **Consistency:**
  - Buttons are excellent: 559 `class="btn"` against about 73 inline-styled `<button>`, mostly storefront thumbnails and gallery.
  - Badges and status use one StatusBadge. Good.
  - Cards are inconsistent: radius 8, 10, 12 and 16px for the same card role across files. Admin uses 12px cards (×71), merchant 8px (×207) and `var(--radius-lg)` (×172).
  - Two switch implementations and three table forks (`.ot`, `.wt` ×2 variants).
- **Surface separation:**
  - Storefront is clearly distinct (brand plus display face).
  - **Merchant and admin are nearly indistinguishable:** sidebar #1a1815 against #16181d, a contrast of 1.00:1 between them. Admin is a high-privilege surface (adjustments, data views).
  - Fix: tokenise and differentiate, e.g. `--chrome-admin:#102a43` (deep navy) with `--chrome-admin-ink:#f0f4f8` (13.25:1), plus a persistent "إدارة المنصة" role band.
- **Keep (excellent):**
  - Warm neutral palette and status palette (all AA, both themes).
  - The token-layer model and the JSON theme.
  - The generator with its contrast rule.
  - tap-min / tap-cta / field-h.
  - 16px inputs (no iOS zoom).
  - Logical properties and the `.flip` convention.
  - `bdi.num` digits.
  - The skeleton RTL shimmer.
  - Reduced motion.
  - Shadows only on floaters.
  - No gradients, glass or emoji (bar one).
  - StatusBadge plus icon plus words.
  - IBM Plex Arabic/Latin pairing.
  - The four display faces matched to category mood.

---

## 6. Token changes (old → new)

| Token | Old | New | Why |
|---|---|---|---|
| --ink-3 (light) | #736c60 | **#6e675c** | 4.5:1 on surface-2, danger-soft, info-soft (C1–C3) |
| --rating (new) | — (used accent #e8a200) | **#b07800** light / #f2b93b dark | star/rating icons 3:1 (C4) |
| --focus-inverse (new) | — | **#ffffff** light / #121110 dark | ring on ink/admin surfaces (C5) |
| focus style | outline 2px var(--focus) | `outline:2px solid var(--focus);outline-offset:2px;box-shadow:0 0 0 4px var(--bg)`, or a two-tone ring | visible on any background |
| --success/danger/warning/info-on-inverse (new) | — | light: #5cc792 / #f8877d / #f0b54a / #82b9e0; dark: #13734a / #a8201a / #8f5300 / #23618f | toast icons (C6, C7) |
| --wa-bubble (new) | hard #e7f8dd | #e7f8dd | tokenise |
| --wa-link (new) | hard #027eb5 | **#026d9c** | 4.5:1 (C8) |
| WA time colour | #7a7a7a / ink-3 at 11px | var(--ink-2) at 13px | C9 + size floor |
| --chrome-admin / --chrome-admin-ink (new) | hard #16181d / #f4f4f2 | **#102a43 / #f0f4f8** | admin vs merchant separation |
| --chrome-merchant (new alias) | var(--ink) | var(--ink) | explicit |
| interactive borders | var(--line) in about 60 places | var(--line-strong) | 1.4.11 (C10) |
| --fs-min (new) | — | 13px | constitution floor |
| .count / .tab .n / .wa-when / .wa-quick small / .vt th / .ot .sub | 12 / 12 / 11 / 11 / 12 / 12px | 13px (counts 13px/1, min 22px) | floor |
| bottom-nav label | 12px/16px | 13px/18px, weight 500 | floor + Arabic line-height |
| type scale | no 15px | add **t-ui 15/24** (controls, list rows); map inline 19→18, 20/22→21 | matches real usage (about 1,150 × 15px) |
| Arabic line-height floor | 1.33 used | ≥ 1.45 for Arabic UI text; display ≥ 1.4 (≥ 1.45 for Noto Kufi) | tall Arabic glyphs |
| radius scale | xs4 sm6 md10 lg16 | either normalise inline 8→md, 12→lg, or adopt xs4 · sm8 · md12 · lg16 · xl24 and update brand options to 0/8/12/16 | 8px ×473 and 12px ×89 drift |
| .btn-sm | 36px; 44 only via `[style*=width:390px]` | 44px default; 36px only at `(min-width:1024px) and (pointer:fine)` | real phones |
| --font-en (on `lang=ar` pages) | "IBM Plex Sans", … | "IBM Plex Sans Arabic", … | no second family on Arabic pages |
| --font-enAlt (Inter) | offered | **remove** | perf + harmony |
| fallback stack | "Noto Sans Arabic", Tahoma | metric-matched "Plex Arabic Fallback" → local Noto Sans Arabic UI / Noto Naskh Arabic UI / Segoe UI / Tahoma | CLS on Android |
| font loading | `<link>` + `@import`, 6 families / 18 styles | self-hosted woff2; storefront: Plex Arabic 400 (preload) + 700 + the chosen display 700; dashboards: Plex Arabic 400–700 + Plex Sans 400/600 | 3G budget |
| theme var serialisation | `--font-display:"Noto Kufi Arabic",…` inside `style="…"` | single quotes or setProperty | broken brand rendering |
| Switch | `.sw` (green) and `.tg` (ink) | one Switch: checked = var(--ink) or var(--success), pick one; track off = line-strong | consistency |


## Appendix A: full computed contrast table
| Pair | FG | BG | Ratio | Need | Result | Note |
|---|---|---|---|---|---|---|
| [L] ink on bg | #1a1815 | #ffffff | 17.72 | 4.5 | PASS |  |
| [L] ink on surface | #1a1815 | #f6f4f0 | 16.13 | 4.5 | PASS |  |
| [L] ink on surface2 | #1a1815 | #ebe7df | 14.37 | 4.5 | PASS |  |
| [L] ink2 on bg | #5c564c | #ffffff | 7.27 | 4.5 | PASS |  |
| [L] ink2 on surface | #5c564c | #f6f4f0 | 6.61 | 4.5 | PASS |  |
| [L] ink2 on surface2 | #5c564c | #ebe7df | 5.89 | 4.5 | PASS |  |
| [L] ink3 on bg | #736c60 | #ffffff | 5.19 | 4.5 | PASS |  |
| [L] ink3 on surface | #736c60 | #f6f4f0 | 4.73 | 4.5 | PASS |  |
| [L] ink3 on surface2 | #736c60 | #ebe7df | 4.21 | 4.5 | FAIL |  |
| [L] on-primary on primary | #ffffff | #1a1815 | 17.72 | 4.5 | PASS |  |
| [L] on-accent on accent | #1a1815 | #e8a200 | 8.10 | 4.5 | PASS |  |
| [L] ink on accent-soft | #1a1815 | #fff3d1 | 16.02 | 4.5 | PASS |  |
| [L] accent (icon/fill) on bg | #e8a200 | #ffffff | 2.19 | 3 | FAIL | non-text 1.4.11 |
| [L] on-brand on brand (default) | #ffffff | #c2410c | 5.18 | 4.5 | PASS |  |
| [L] brand fill vs bg | #c2410c | #ffffff | 5.18 | 3 | PASS | non-text |
| [L] brand-text on bg | #a3360a | #ffffff | 6.80 | 4.5 | PASS |  |
| [L] brand-text on brand-soft | #a3360a | #fdece3 | 5.92 | 4.5 | PASS |  |
| [L] brand-text on surface | #a3360a | #f6f4f0 | 6.19 | 4.5 | PASS |  |
| [L] success on success-soft (badge) | #13734a | #e2f3e9 | 5.09 | 4.5 | PASS |  |
| [L] success on bg | #13734a | #ffffff | 5.87 | 4.5 | PASS |  |
| [L] bg on success (solid badge/btn) | #ffffff | #13734a | 5.87 | 4.5 | PASS |  |
| [L] warning on warning-soft (badge) | #8f5300 | #fff1d4 | 5.52 | 4.5 | PASS |  |
| [L] warning on bg | #8f5300 | #ffffff | 6.17 | 4.5 | PASS |  |
| [L] bg on warning (solid badge/btn) | #ffffff | #8f5300 | 6.17 | 4.5 | PASS |  |
| [L] danger on danger-soft (badge) | #a8201a | #fde7e4 | 6.14 | 4.5 | PASS |  |
| [L] danger on bg | #a8201a | #ffffff | 7.28 | 4.5 | PASS |  |
| [L] bg on danger (solid badge/btn) | #ffffff | #a8201a | 7.28 | 4.5 | PASS |  |
| [L] info on info-soft (badge) | #23618f | #e5eff7 | 5.67 | 4.5 | PASS |  |
| [L] info on bg | #23618f | #ffffff | 6.61 | 4.5 | PASS |  |
| [L] bg on info (solid badge/btn) | #ffffff | #23618f | 6.61 | 4.5 | PASS |  |
| [L] ink on danger-soft (error input text) | #1a1815 | #fde7e4 | 14.95 | 4.5 | PASS |  |
| [L] on-whatsapp on whatsapp | #ffffff | #0f7a43 | 5.41 | 4.5 | PASS |  |
| [L] whatsapp-text on bg | #0b6b3a | #ffffff | 6.61 | 4.5 | PASS |  |
| [L] line-strong on bg (input border) | #8a8276 | #ffffff | 3.79 | 3 | PASS | non-text |
| [L] line-strong on surface | #8a8276 | #f6f4f0 | 3.45 | 3 | PASS | non-text |
| [L] line-strong on danger-soft? n/a; line on bg | #e0dbd2 | #ffffff | 1.38 | 3 | FAIL | divider only (informational) |
| [L] ink3 placeholder on bg | #736c60 | #ffffff | 5.19 | 4.5 | PASS |  |
| [L] ink3 on surface (disabled input / off-line badge) | #736c60 | #f6f4f0 | 4.73 | 4.5 | PASS |  |
| [L] ink3 on surface-2 (disabled btn) | #736c60 | #ebe7df | 4.21 | 4.5 | FAIL | disabled exempt |
| [L] ink2 on surface-2 (tab count / neutral badge) | #5c564c | #ebe7df | 5.89 | 4.5 | PASS |  |
| [L] warning on warning-soft (tab alert) | #8f5300 | #fff1d4 | 5.52 | 4.5 | PASS |  |
| [L] focus ring on bg | #1a1815 | #ffffff | 17.72 | 3 | PASS | non-text |
| [L] focus ring on ink-filled surfaces (sidebar/toast/bulk) | #1a1815 | #1a1815 | 1.00 | 3 | FAIL | non-text |
| [L] bg text on ink (toast/bulk/sidebar) | #ffffff | #1a1815 | 17.72 | 4.5 | PASS |  |
| [L] success icon on ink (toast.ok) | #13734a | #1a1815 | 3.02 | 3 | PASS | non-text |
| [L] danger icon on ink (toast.err) | #a8201a | #1a1815 | 2.44 | 3 | FAIL | non-text |
| [L] sidebar 12px text bg@.8 on ink | #d1d1d0 | #1a1815 | 11.59 | 4.5 | PASS |  |
| [D] ink on bg | #f4f1eb | #121110 | 16.73 | 4.5 | PASS |  |
| [D] ink on surface | #f4f1eb | #1c1a17 | 15.40 | 4.5 | PASS |  |
| [D] ink on surface2 | #f4f1eb | #282521 | 13.53 | 4.5 | PASS |  |
| [D] ink2 on bg | #bdb6aa | #121110 | 9.37 | 4.5 | PASS |  |
| [D] ink2 on surface | #bdb6aa | #1c1a17 | 8.63 | 4.5 | PASS |  |
| [D] ink2 on surface2 | #bdb6aa | #282521 | 7.58 | 4.5 | PASS |  |
| [D] ink3 on bg | #9b9488 | #121110 | 6.27 | 4.5 | PASS |  |
| [D] ink3 on surface | #9b9488 | #1c1a17 | 5.78 | 4.5 | PASS |  |
| [D] ink3 on surface2 | #9b9488 | #282521 | 5.07 | 4.5 | PASS |  |
| [D] on-primary on primary | #1a1815 | #f4f1eb | 15.71 | 4.5 | PASS |  |
| [D] on-accent on accent | #1a1815 | #f2b93b | 9.94 | 4.5 | PASS |  |
| [D] ink on accent-soft | #f4f1eb | #3a2c0c | 12.05 | 4.5 | PASS |  |
| [D] accent (icon/fill) on bg | #f2b93b | #121110 | 10.58 | 3 | PASS | non-text 1.4.11 |
| [D] on-brand on brand (default) | #1a1815 | #f0773f | 6.26 | 4.5 | PASS |  |
| [D] brand fill vs bg | #f0773f | #121110 | 6.66 | 3 | PASS | non-text |
| [D] brand-text on bg | #f59a6e | #121110 | 8.74 | 4.5 | PASS |  |
| [D] brand-text on brand-soft | #f59a6e | #3b1f13 | 6.99 | 4.5 | PASS |  |
| [D] brand-text on surface | #f59a6e | #1c1a17 | 8.04 | 4.5 | PASS |  |
| [D] success on success-soft (badge) | #5cc792 | #13301f | 6.83 | 4.5 | PASS |  |
| [D] success on bg | #5cc792 | #121110 | 9.02 | 4.5 | PASS |  |
| [D] bg on success (solid badge/btn) | #121110 | #5cc792 | 9.02 | 4.5 | PASS |  |
| [D] warning on warning-soft (badge) | #f0b54a | #352710 | 7.88 | 4.5 | PASS |  |
| [D] warning on bg | #f0b54a | #121110 | 10.25 | 4.5 | PASS |  |
| [D] bg on warning (solid badge/btn) | #121110 | #f0b54a | 10.25 | 4.5 | PASS |  |
| [D] danger on danger-soft (badge) | #f8877d | #3b1815 | 6.59 | 4.5 | PASS |  |
| [D] danger on bg | #f8877d | #121110 | 7.86 | 4.5 | PASS |  |
| [D] bg on danger (solid badge/btn) | #121110 | #f8877d | 7.86 | 4.5 | PASS |  |
| [D] info on info-soft (badge) | #82b9e0 | #14242f | 7.53 | 4.5 | PASS |  |
| [D] info on bg | #82b9e0 | #121110 | 8.95 | 4.5 | PASS |  |
| [D] bg on info (solid badge/btn) | #121110 | #82b9e0 | 8.95 | 4.5 | PASS |  |
| [D] ink on danger-soft (error input text) | #f4f1eb | #3b1815 | 14.03 | 4.5 | PASS |  |
| [D] on-whatsapp on whatsapp | #0b1a11 | #2fbf71 | 7.53 | 4.5 | PASS |  |
| [D] whatsapp-text on bg | #5fd896 | #121110 | 10.55 | 4.5 | PASS |  |
| [D] line-strong on bg (input border) | #8c8478 | #121110 | 5.11 | 3 | PASS | non-text |
| [D] line-strong on surface | #8c8478 | #1c1a17 | 4.70 | 3 | PASS | non-text |
| [D] line-strong on danger-soft? n/a; line on bg | #38342e | #121110 | 1.53 | 3 | FAIL | divider only (informational) |
| [D] ink3 placeholder on bg | #9b9488 | #121110 | 6.27 | 4.5 | PASS |  |
| [D] ink3 on surface (disabled input / off-line badge) | #9b9488 | #1c1a17 | 5.78 | 4.5 | PASS |  |
| [D] ink3 on surface-2 (disabled btn) | #9b9488 | #282521 | 5.07 | 4.5 | PASS | disabled exempt |
| [D] ink2 on surface-2 (tab count / neutral badge) | #bdb6aa | #282521 | 7.58 | 4.5 | PASS |  |
| [D] warning on warning-soft (tab alert) | #f0b54a | #352710 | 7.88 | 4.5 | PASS |  |
| [D] focus ring on bg | #f4f1eb | #121110 | 16.73 | 3 | PASS | non-text |
| [D] focus ring on ink-filled surfaces (sidebar/toast/bulk) | #f4f1eb | #f4f1eb | 1.00 | 3 | FAIL | non-text |
| [D] bg text on ink (toast/bulk/sidebar) | #121110 | #f4f1eb | 16.73 | 4.5 | PASS |  |
| [D] success icon on ink (toast.ok) | #5cc792 | #f4f1eb | 1.86 | 3 | FAIL | non-text |
| [D] danger icon on ink (toast.err) | #f8877d | #f4f1eb | 2.13 | 3 | FAIL | non-text |
| [D] sidebar 12px text bg@.8 on ink | #3f3e3c | #f4f1eb | 9.48 | 4.5 | PASS |  |
| [T:Default brick] on-brand on brand | #ffffff | #c2410c | 5.18 | 4.5 | PASS |  |
| [T:Default brick] brand fill vs bg | #c2410c | #ffffff | 5.18 | 3 | PASS | non-text |
| [T:Default brick] brand-text on bg | #a3360a | #ffffff | 6.80 | 4.5 | PASS |  |
| [T:Default brick] brand-text on brand-soft (off badge) | #a3360a | #fdece3 | 5.92 | 4.5 | PASS |  |
| [T:Default brick] brand-text on surface (trust icon) | #a3360a | #f6f4f0 | 6.19 | 3 | PASS | icon non-text |
| [T:Default brick] on-brand on brand 12px count | #ffffff | #c2410c | 5.18 | 4.5 | PASS |  |
| [T:Luxury Alexandria] on-brand on brand | #ffffff | #1c1c1c | 17.04 | 4.5 | PASS |  |
| [T:Luxury Alexandria] brand fill vs bg | #1c1c1c | #ffffff | 17.04 | 3 | PASS | non-text |
| [T:Luxury Alexandria] brand-text on bg | #a63358 | #ffffff | 6.49 | 4.5 | PASS |  |
| [T:Luxury Alexandria] brand-text on brand-soft (off badge) | #a63358 | #f6eef0 | 5.69 | 4.5 | PASS |  |
| [T:Luxury Alexandria] brand-text on surface (trust icon) | #a63358 | #f6f4f0 | 5.91 | 3 | PASS | icon non-text |
| [T:Luxury Alexandria] on-brand on brand 12px count | #ffffff | #1c1c1c | 17.04 | 4.5 | PASS |  |
| [T:Electronics Noto Kufi teal] on-brand on brand | #ffffff | #0b5f5b | 7.49 | 4.5 | PASS |  |
| [T:Electronics Noto Kufi teal] brand fill vs bg | #0b5f5b | #ffffff | 7.49 | 3 | PASS | non-text |
| [T:Electronics Noto Kufi teal] brand-text on bg | #0b5f5b | #ffffff | 7.49 | 4.5 | PASS |  |
| [T:Electronics Noto Kufi teal] brand-text on brand-soft (off badge) | #0b5f5b | #e3f0ef | 6.42 | 4.5 | PASS |  |
| [T:Electronics Noto Kufi teal] brand-text on surface (trust icon) | #0b5f5b | #f6f4f0 | 6.82 | 3 | PASS | icon non-text |
| [T:Electronics Noto Kufi teal] on-brand on brand 12px count | #ffffff | #0b5f5b | 7.49 | 4.5 | PASS |  |
| [T:Food Almarai honey] on-brand on brand | #ffffff | #8a4f10 | 6.55 | 4.5 | PASS |  |
| [T:Food Almarai honey] brand fill vs bg | #8a4f10 | #ffffff | 6.55 | 3 | PASS | non-text |
| [T:Food Almarai honey] brand-text on bg | #7a450c | #ffffff | 7.82 | 4.5 | PASS |  |
| [T:Food Almarai honey] brand-text on brand-soft (off badge) | #7a450c | #fbf0dc | 6.93 | 4.5 | PASS |  |
| [T:Food Almarai honey] brand-text on surface (trust icon) | #7a450c | #f6f4f0 | 7.12 | 3 | PASS | icon non-text |
| [T:Food Almarai honey] on-brand on brand 12px count | #ffffff | #8a4f10 | 6.55 | 4.5 | PASS |  |
| [T:Dark default] on-brand on brand | #1a1815 | #f0773f | 6.26 | 4.5 | PASS |  |
| [T:Dark default] brand fill vs bg | #f0773f | #121110 | 6.66 | 3 | PASS | non-text |
| [T:Dark default] brand-text on bg | #f59a6e | #121110 | 8.74 | 4.5 | PASS |  |
| [T:Dark default] brand-text on brand-soft (off badge) | #f59a6e | #3b1f13 | 6.99 | 4.5 | PASS |  |
| [T:Dark default] brand-text on surface (trust icon) | #f59a6e | #1c1a17 | 8.04 | 3 | PASS | icon non-text |
| [T:Dark default] on-brand on brand 12px count | #1a1815 | #f0773f | 6.26 | 4.5 | PASS |  |
| [T:Luxury] swatch #c8496b (chip shown) on bg | #c8496b | #ffffff | 4.54 | 4.5 | PASS |  |
| [WA] ink on bubble #e7f8dd | #1a1815 | #e7f8dd | 15.92 | 4.5 | PASS |  |
| [WA] ink-3 time 11px on bubble | #736c60 | #e7f8dd | 4.67 | 4.5 | PASS |  |
| [WA] #7a7a7a time on bubble (file 6) | #7a7a7a | #e7f8dd | 3.86 | 4.5 | FAIL |  |
| [WA] link #027eb5 on button strip | #027eb5 | #f4fcf0 | 4.30 | 4.5 | FAIL |  |
| [WA] ink-2 on bubble | #5c564c | #e7f8dd | 6.53 | 4.5 | PASS |  |
| [Admin] #f4f4f2 on #16181d sidebar | #f4f4f2 | #16181d | 16.13 | 4.5 | PASS |  |
| [Admin] active item #f4f4f2 on white@.12 over #16181d | #f4f4f2 | #323438 | 11.32 | 4.5 | PASS |  |
| [Admin] 12px meta #f4f4f2@.8 on #16181d | #c8c8c7 | #16181d | 10.61 | 4.5 | PASS |  |
| [Merchant] sidebar badge on-accent on accent 12px | #1a1815 | #e8a200 | 8.10 | 4.5 | PASS |  |
| [Bulk] rgba(255,255,255,.35) border on ink | #6a6967 | #1a1815 | 3.23 | 3 | PASS | non-text |
| [Switch] line-strong off-track vs bg | #8a8276 | #ffffff | 3.79 | 3 | PASS | non-text |
| [Switch] success on-track vs bg | #13734a | #ffffff | 5.87 | 3 | PASS | non-text |
| [Soldout] ink-3 price on bg | #736c60 | #ffffff | 5.19 | 4.5 | PASS |  |
| [Overlay] dialog scrim | #ffffff | #8e8d8c | 3.31 | 1 | PASS | info |
