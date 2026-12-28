// Step 2: paste this whole file into the browser console of a NEW, EMPTY Figma design file, then pick the files of out/.
// It builds every screen as editable layers. It stops if the file already has something in it.
window.__imp = window.__imp || {};
(function (I) {
  const AR = /[\u0600-\u06FF\u0750-\u077F\uFB50-\uFDFF\uFE70-\uFEFF]/, WN = { 100: 'Thin', 200: 'ExtraLight', 300: 'Light', 400: 'Regular', 500: 'Medium', 600: 'SemiBold', 700: 'Bold', 800: 'ExtraBold', 900: 'Black' };
  const rgb = c => ({ r: c[0] / 255, g: c[1] / 255, b: c[2] / 255 });
  const solid = c => ({ type: 'SOLID', color: rgb(c), opacity: c[3] });
  const avail = new Set(), loaded = new Set();
  const pick = (fam, w, it) => { const o = [w, 700, 600, 500, 400]; for (const x of o) { const s = (WN[x] || 'Regular') + (it ? ' Italic' : ''); if (avail.has(fam + '|' + s)) return { family: fam, style: s }; } return { family: 'IBM Plex Sans', style: WN[w] || 'Regular' }; };
  const fontsFor = (f, w, it) => {
    if (f === 'Alexandria' || f === 'Almarai') return [pick(f, w), pick(f, w)];
    if (/mono|consol|courier/i.test(f)) return [pick('Noto Sans Arabic', w), pick('IBM Plex Mono', w, it)];
    return [pick('Noto Sans Arabic', w), pick('IBM Plex Sans', w, it)];
  };
  const load = async f => { const k = f.family + '|' + f.style; if (!loaded.has(k)) { await figma.loadFontAsync(f); loaded.add(k); } };
  const semi = f => { const s = f.style === 'Regular' ? 'SemiCondensed' : 'SemiCondensed ' + f.style; return avail.has(f.family + '|' + s) ? { family: f.family, style: s } : f; };
  function runs(s) { const o = []; let k = null, st = 0; for (let i = 0; i < s.length; i++) { const a = AR.test(s[i]) ? 1 : /\s|[\u200e\u200f]/.test(s[i]) ? k : 0; if (k === null) k = a; if (a !== null && a !== k) { o.push([st, i, k]); st = i; k = a; } } o.push([st, s.length, k]); return o; }
  async function text(o) {
    const [fa, fl] = fontsFor(o.f, o.wt, o.it), sc = semi(fa); await load(fa); await load(fl); await load(sc);
    let s = o.s; const strong = s.match(/[A-Za-z\u0590-\u08FF]/); if (o.d ? !(strong && AR.test(strong[0])) : strong && AR.test(strong[0])) s = s.split('\n').map(x => (o.d ? '\u200F' : '\u200E') + x).join('\n');
    const rs = runs(s), main = rs.length === 1 && rs[0][2] ? fa : fl, tk = [main.family, main.style, o.z, o.lh, o.ls, o.c, o.u, o.a].join(); let tp = I.tpl.get(tk);
    if (!tp) { tp = figma.createText(); tp.fontName = main; tp.fontSize = o.z; tp.lineHeight = { unit: 'PIXELS', value: Math.max(1, o.lh) }; if (o.ls) tp.letterSpacing = { unit: 'PIXELS', value: o.ls }; tp.fills = [solid(o.c)]; if (o.u) tp.textDecoration = o.u === 1 ? 'UNDERLINE' : 'STRIKETHROUGH'; tp.textAlignHorizontal = { l: 'LEFT', r: 'RIGHT', c: 'CENTER' }[o.a]; tp.textAutoResize = 'WIDTH_AND_HEIGHT'; I.tpl.set(tk, tp); }
    const t = tp.clone(); t.characters = s; if (rs.length > 1) for (const [a, b, k] of rs) if (k) t.setRangeFontName(a, b, fa);
    if (t.width > o.w * 1.015 + .5 && sc !== fa) for (const [a, b, k] of rs) if (k) t.setRangeFontName(a, b, sc);
    if (t.width > o.w * 1.015 + .5) { const z = Math.max(o.z * .82, o.z * o.w / t.width); t.fontSize = Math.round(z * 10) / 10; I.stat.shrunk++; }
    t.x = o.a === 'r' ? o.x + o.w - t.width : o.a === 'c' ? o.x + (o.w - t.width) / 2 : o.x; t.y = o.y + (o.h - t.height) / 2;
    I.stat.text++; return t;
  }
  function grad(g, w, h) { // CSS angle -> figma transform
    const a = g.a * Math.PI / 180, dx = Math.sin(a), dy = -Math.cos(a), L = Math.abs(w * dx) + Math.abs(h * dy) || 1;
    const p = dx * w / L, q = dy * h / L; // t = p*u + q*v + r, with t=.5 at centre
    return { type: 'GRADIENT_LINEAR', gradientTransform: [[p, q, .5 - p / 2 - q / 2], [-q, p, .5 + q / 2 - p / 2]], gradientStops: g.s.map(([x, c]) => ({ position: x, color: { ...rgb(c), a: c[3] } })) };
  }
  const key = o => { const { x, y, k, ...r } = o; const v = JSON.stringify(r) + (k ? '[' + k.map(c => c.x + ',' + c.y + key(c)).join('|') + ']' : ''); let id = I.keys.get(v); if (!id) I.keys.set(v, id = I.keys.size + 1); o.__k = id; return '#' + id; };
  const count = o => { if (o.t === 't') I.stat.text++; else if (o.t === 'v') I.stat.svg++; else { I.stat.box++; (o.k || []).forEach(count); } };
  async function node(o) { // identical pieces are duplicated instead of rebuilt
    const h = I.made.get(o.__k);
    if (h) { const c = h.n.clone(); c.x = o.x + h.dx; c.y = o.y + h.dy; count(o); I.stat.cloned++; return c; }
    const n = await make(o); if (n) I.made.set(o.__k, { n, dx: n.x - o.x, dy: n.y - o.y }); return n;
  }
  async function make(o) {
    if (o.t === 't') return text(o);
    if (o.t === 'v') { let v; try { v = figma.createNodeFromSvg(o.s); } catch (e) { I.stat.err.push('svg ' + e.message + ' ' + o.s.slice(0, 120)); return null; } v.name = 'icon'; v.x = o.x; v.y = o.y; if (o.o) v.opacity = o.o; I.stat.svg++; return v; }
    const f = figma.createFrame(); f.name = o.n; f.resizeWithoutConstraints(Math.max(.01, o.w), Math.max(.01, o.h)); f.x = o.x; f.y = o.y; f.clipsContent = !!o.cl;
    const fl = []; if (o.bg) fl.push(solid(o.bg)); if (o.gr) for (const g of [...o.gr].reverse()) fl.push(grad(g, o.w, o.h)); f.fills = fl;
    if (o.r) { f.topLeftRadius = o.r[0]; f.topRightRadius = o.r[1]; f.bottomRightRadius = o.r[2]; f.bottomLeftRadius = o.r[3]; }
    if (o.bw) { const c = o.bc.find(Boolean); f.strokes = [solid(c)]; f.strokeAlign = 'INSIDE'; f.strokeTopWeight = o.bw[0]; f.strokeRightWeight = o.bw[1]; f.strokeBottomWeight = o.bw[2]; f.strokeLeftWeight = o.bw[3]; if (o.bd) f.dashPattern = o.bd === 1 ? [1, 3] : [4, 4]; }
    if (o.sh) f.effects = o.sh.map(s => ({ type: s.i ? 'INNER_SHADOW' : 'DROP_SHADOW', color: { ...rgb(s.c), a: s.c[3] }, offset: { x: s.v[0] || 0, y: s.v[1] || 0 }, radius: s.v[2] || 0, spread: s.v[3] || 0, visible: true, blendMode: 'NORMAL' }));
    if (o.o) f.opacity = o.o; I.stat.box++;
    for (const k of o.k || []) { const c = await node(k); if (c) f.appendChild(c); }
    return f;
  }
  I.read = async file => { const d = JSON.parse(await new Response(file.stream().pipeThrough(new DecompressionStream('gzip'))).text()); return d; };
  I.run = async (d, page, X, Y) => { // builds one design file as a section on a page
    if (!avail.size) for (const f of await figma.listAvailableFontsAsync()) avail.add(f.fontName.family + '|' + f.fontName.style);
    await figma.setCurrentPageAsync(page); const hf = { family: 'IBM Plex Sans', style: 'SemiBold' }; await load(hf); await load({ family: 'Noto Sans Arabic', style: 'SemiBold' });
    I.keys = new Map(); I.made = new Map(); I.tpl = new Map(); for (const s of d.screens) key(s.tree); const sec = figma.createSection(); sec.name = d.file; sec.fills = [solid([246, 244, 240, 1])]; sec.x = X; sec.y = Y; let y = 160, maxW = 2000, last = null, x = 160, rowH = 0; const MW = 16000;
    for (const s of d.screens) {
      I.stat.now = d.file + ' / ' + s.tree.n;
      if (s.g !== last) { if (last !== null) y += rowH + 240; x = 160; rowH = 0; last = s.g; if (s.g) { const t = figma.createText(); t.fontName = hf; t.characters = s.g; t.fontSize = 64; t.fills = [solid([26, 24, 21, 1])]; sec.appendChild(t); t.x = 160; t.y = y; y += 140; } }
      if (x > 160 && x + s.tree.w > MW) { x = 160; y += rowH + 200; rowH = 0; }
      const f = await node(s.tree); sec.appendChild(f); f.x = x; f.y = y; x += s.tree.w + 160; rowH = Math.max(rowH, s.tree.h); maxW = Math.max(maxW, x);
      I.stat.boards++; I.ids.push([d.file, s.tree.n, f.id]); sec.resizeWithoutConstraints(maxW, y + rowH + 160); await new Promise(r => { const c = new MessageChannel(); c.port1.onmessage = r; c.port2.postMessage(0); });
    }
    for (const t of I.tpl.values()) t.remove(); return sec;
  };
})(window.__imp);
(function (I) {
  // Figma Free allows 3 pages in a file, so the design files are grouped. A file number that is not here goes to the last page.
  const PAGES = [['Design system & storefront', [1, 8, 2, 5]], ['Merchant & ERP', [3, 4, 6, 10, 11, 12, 13]], ['Platform admin & delivery', [7, 14, 9]]];
  I.ids = []; I.stat = { box: 0, text: 0, svg: 0, boards: 0, shrunk: 0, cloned: 0, err: [], state: 'ready' };
  I.all = async files => {
    const by = {}; for (const f of files) { const m = f.name.match(/^(\d+)\.json\.gz$/); if (m) by[+m[1]] = f; }
    const known = PAGES.flatMap(p => p[1]), plan = PAGES.map(([n, l], i) => [n, [...l, ...(i === PAGES.length - 1 ? Object.keys(by).map(Number).filter(x => !known.includes(x)) : [])].filter(x => by[x])]).filter(p => p[1].length);
    if (!plan.length) throw new Error('No <number>.json.gz files were picked');
    for (const p of figma.root.children) { await p.loadAsync(); if (p.children.length) throw new Error('This Figma file is not empty. Open a new design file first.'); }
    const t0 = performance.now(); I.stat.state = 'running'; let want = 0;
    for (let i = 0; i < plan.length; i++) {
      const page = figma.root.children[i] || figma.createPage(); page.name = plan[i][0]; page.backgrounds = [{ type: 'SOLID', color: { r: .92, g: .905, b: .875 } }]; let X = 0;
      for (const n of plan[i][1]) { const d = await I.read(by[n]); want += d.screens.length; const s = await I.run(d, page, X, 0); X += s.width + 1200; console.log(`${d.file}: ${d.screens.length} screens`); }
    }
    I.stat.state = I.stat.boards === want && !I.stat.err.length ? 'done' : 'done with problems';
    console.log(`${I.stat.state}: ${I.stat.boards} of ${want} screens, ${I.stat.box} boxes, ${I.stat.text} texts, ${I.stat.svg} icons, ${Math.round((performance.now() - t0) / 1000)}s`, I.stat.err);
  };
  document.getElementById('__up')?.remove();
  const i = document.createElement('input'); i.type = 'file'; i.multiple = true; i.accept = '.gz'; i.id = '__up'; i.setAttribute('aria-label', 'design import files');
  i.style.cssText = 'position:fixed;left:50%;top:12px;transform:translateX(-50%);z-index:99999;padding:12px;background:#e8a200;color:#1a1815;border-radius:8px';
  i.onchange = () => { const f = [...i.files]; i.remove(); I.all(f).catch(e => { I.stat.state = 'stopped: ' + e.message; console.error('Import stopped:', e.message); }); };
  document.body.appendChild(i);
})(window.__imp);
'Pick the files of out/ with the yellow button at the top'
