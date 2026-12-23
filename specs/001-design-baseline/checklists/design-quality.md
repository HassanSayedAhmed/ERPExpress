# Design Quality Checklist: Platform Design Baseline

**Purpose**: Check the visual design requirements (colour, typography, accessibility, consistency) against the constitution before the designs are frozen.
**Created**: 2026-12-17
**Feature**: [spec.md](../spec.md) · Evidence: [reports/design_audit.md](../reports/design_audit.md)

**Review Ownership**: Mark an item `[x]` only when the reviewer confirms the criterion is met in the latest export.
**Marker Semantics**: `[x]` means the requirement-quality criterion is satisfied. It does not mean implementation work is complete.

## Colour and contrast

- [x] CHK001 Core text pairs (ink, ink-2 on bg/surface) reach WCAG AA 4.5:1 in light and dark themes
- [x] CHK002 Every status badge (success, warning, danger, info, neutral) reaches 4.5:1 text contrast
- [x] CHK003 All 4 brand themes pass on-brand/brand and brand-text/bg contrast
- [ ] CHK004 ink-3 reaches 4.5:1 on every surface it is used on. Fails at 4.21–4.46 on surface-2, danger-soft and info-soft (fix: #6e675c)
- [ ] CHK005 Rating stars and toast icons reach 3:1 non-text contrast. Fails: accent stars 2.19, danger icon on toast 2.44
- [ ] CHK006 Interactive borders (inputs, selectable cards) reach 3:1. Fails: `line` is 1.38:1 in about 60 places
- [ ] CHK007 The brand generator guarantees contrast for light brand colours (dark on-brand text rule)
- [ ] CHK008 Platform admin is visually distinct from the merchant dashboard. Fails: 1.00:1 between the two sidebars

## Typography

- [x] CHK009 One Arabic UI family with matching Latin (IBM Plex Sans Arabic + IBM Plex Sans)
- [x] CHK010 Western tabular digits for prices, phones and order numbers, isolated in RTL
- [ ] CHK011 No text below 13 px. Fails: 6 classes + 417 inline usages at 11–12 px
- [ ] CHK012 Body text is 16 px everywhere. Fails: product details at 15 px
- [ ] CHK013 Arabic UI line-height ≥ 1.45. Fails: 1.33 is used
- [ ] CHK014 Brand display fonts actually render in the exported frames. Fails: the quoting bug in 132 style attributes
- [ ] CHK015 Font budget: at most 3 font files on the storefront's first view, self-hosted, no `@import`. Fails: 6 families / 18 weights
- [ ] CHK016 No unused font family offered. Fails: Inter

## Layout, components and tokens

- [ ] CHK017 44 × 44 px tap targets on real phones (not only in 390 px mock-ups)
- [ ] CHK018 Visible focus on every surface, including dark ones and error-state inputs
- [ ] CHK019 Spacing, type size and radius come from tokens. Fails: 0 spacing-token uses; 15 px and 8/12 px radius off-scale
- [ ] CHK020 One Switch and one Table component. Fails: 2 switches, 3 tables
- [x] CHK021 RTL: logical properties, mirrored directional icons, skeleton shimmer reversed
- [x] CHK022 Reduced motion respected; no gradients, glass or glow; shadows only on floating layers
- [x] CHK023 No emoji in UI (checked by script on all 468 screens, 2026-12-23)

## Content consistency

- [ ] CHK024 One glossary and one status vocabulary in every file
- [ ] CHK025 Each store uses one address form across its funnel (لمسة = محايد)
- [ ] CHK026 One sample dataset; totals = products + zone shipping; fees follow the tiers
- [ ] CHK027 Every time in Arabic frames uses ص/م; weekdays correct; no events after "now"

## Notes

- **2026-12-23:** the text after «Fails» is from round 4. Many of these were fixed in rounds 5–11 (for example the ink-3 colour, the stars, text under 13 px). Only CHK023 was confirmed and ticked in this review. The rest need a new check before they are ticked.
- 8 / 27 ticked. The failures are fixed by duet-prompts R5-2 (CHK024–027) and R5-3 (CHK004–020, CHK023).
- The overall look (warm neutrals, restrained colour, one filled button per screen, category-adaptive product pages) is strong. Don't let a redesign replace it.
