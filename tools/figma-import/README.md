# Figma import

Copies the design exports (files `1`–`14` in the root) into Figma as layers you can edit: text, boxes and icons.

**Current Figma file:** [E-commerce platform design](https://www.figma.com/design/TYpXt38ED06BhvM17W3zJI/E-commerce-platform-design) (private, in Hassan's drafts). Imported on 28 December 2026 from the round 11 exports: 468 screens, 45,529 boxes, 46,840 texts, 15,512 icons.

The exports stay the source of truth. Figma is a copy: a change in the exports reaches Figma only when you run this again, and a change made in Figma does not come back here.

## Run it again after a design round

You need Node, Microsoft Edge and an internet connection (for the fonts). For another Chromium browser, set `BROWSER_PATH`.

**1. Read the screens** (about a minute), from this folder:

```powershell
npm ci
```

```powershell
npm run extract
```

It must end with `All good`. If it says `PROBLEM`, fix that first. For some files only: `node extract.mjs 2,5`.

**2. Build them in Figma** (about 18 minutes for all files):

1. Open a **new, empty** design file: <https://www.figma.com/design/new>. The script stops if the file has anything in it, so it never changes an older import.
2. Press F12, open **Console**, paste all of `build.js` and press Enter.
3. Press the yellow button at the top and pick all the files in `out/`.
4. Keep the tab open and in front until the console says `done`. The counts must match step 1.
5. Rename the file, and update the link above and in the root [README](../../README.md).

## Known limits

- **Figma Free:** one folder and 3 pages in a file. That is why the 14 files are sections on 3 pages. The grouping is `PAGES` in `build.js`.
- **Fonts:** Figma does not have IBM Plex Sans Arabic or Noto Kufi Arabic. Arabic uses Noto Sans Arabic, and a text that would be too wide is made a little smaller (6,219 of 46,840 texts in this import).
- **Fixed positions:** no components, auto layout or links between screens.
- Rotated boxes are drawn without rotation; the extract step prints `rotated` when there are any.

## Files

| File | What it does |
|---|---|
| `extract.mjs` | Step 1: opens every screen in a hidden Edge and writes `out/<number>.json.gz` |
| `walk.js` | Runs inside each screen and reads its boxes, texts and icons |
| `build.js` | Step 2: runs in the Figma tab and builds the layers |
