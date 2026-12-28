// Runs inside the rendered screen. Returns a tree of boxes, texts and svgs with coordinates relative to the parent box.
window.__walk = function () {
  const r1 = n => Math.round(n * 100) / 100;
  const cv = document.createElement('canvas').getContext('2d', { willReadFrequently: true });
  const cache = {};
  function col(s) { // -> [r,g,b,a] or null when transparent
    if (!s || s === 'transparent' || s === 'none') return null;
    if (s in cache) return cache[s];
    let m = s.match(/^rgba?\(([^)]+)\)$/), v;
    if (m) { const p = m[1].split(/[ ,\/]+/).map(Number); v = [p[0], p[1], p[2], p[3] === undefined ? 1 : p[3]]; }
    else { cv.clearRect(0, 0, 1, 1); cv.fillStyle = '#000'; cv.fillStyle = s; cv.fillRect(0, 0, 1, 1); const d = cv.getImageData(0, 0, 1, 1).data; v = [d[0], d[1], d[2], r1(d[3] / 255)]; }
    if (!v[3]) v = null;
    return cache[s] = v;
  }
  // 0. stop animations first, so two runs give the same result
  const still = document.createElement('style'); still.textContent = '*,*::before,*::after{animation:none!important;transition:none!important}'; document.head.appendChild(still);
  // 1. turn ::before/::after into real elements
  const all = [...document.body.querySelectorAll('*')].filter(e => !e.closest('svg') && !/^(SCRIPT|STYLE|TEMPLATE|LINK|NOSCRIPT|HEAD|TITLE|META)$/.test(e.tagName));
  const todo = [];
  for (const e of all) for (const p of ['::before', '::after']) {
    const c = getComputedStyle(e, p);
    if (!c.content || c.content === 'none' || c.content === 'normal' || c.display === 'none') continue;
    const css = []; for (const k of c) css.push(k + ':' + c.getPropertyValue(k));
    todo.push([e, p, css.join(';'), c.content]);
  }
  const off = document.createElement('style'); off.textContent = '.__np::before,.__np::after{content:none!important;display:none!important}'; document.head.appendChild(off);
  for (const [e, p, css, content] of todo) {
    if (/^(INPUT|SELECT|TEXTAREA|BR|IMG)$/.test(e.tagName)) continue;
    const s = document.createElement('span'); s.style.cssText = css; s.dataset.pseudo = '1';
    const m = content.match(/^"((?:[^"\\]|\\.)*)"/); s.textContent = m ? m[1].replace(/\\(.)/g, '$1') : '';
    e.classList.add('__np'); p === '::before' ? e.prepend(s) : e.append(s);
  }
  // 2. form fields become plain boxes with their visible text
  for (const f of [...document.body.querySelectorAll('input,select,textarea')]) {
    const c = getComputedStyle(f); if (c.display === 'none') continue;
    const b = f.getBoundingClientRect(), t = (f.type || '').toLowerCase();
    if (t === 'hidden') continue;
    if (t === 'checkbox' || t === 'radio') {
      if (c.appearance === 'none') continue;
      const ac = c.accentColor === 'auto' ? '#1a1815' : c.accentColor, s = document.createElement('span');
      s.style.cssText = `display:inline-block;box-sizing:border-box;flex:none;vertical-align:${c.verticalAlign};margin:${c.margin};width:${b.width}px;height:${b.height}px;border-radius:${t === 'radio' ? '50%' : '3px'};border:${f.checked && t === 'radio' ? b.width * .3 : 1.5}px solid ${f.checked ? ac : '#8a8276'};background:${f.checked && t === 'checkbox' ? ac : '#fff'}`;
      if (f.checked && t === 'checkbox') s.innerHTML = '<svg viewBox="0 0 24 24" style="display:block;width:100%;height:100%" fill="none" stroke="#fff" stroke-width="3.5"><path d="M5 12.5l4.5 4.5L19 7.5"/></svg>';
      s.dataset.nm = t; f.replaceWith(s); continue;
    }
    if (t === 'range' || t === 'color' || t === 'file') continue;
    const d = document.createElement('div'); const css = []; for (const k of c) css.push(k + ':' + c.getPropertyValue(k));
    d.style.cssText = css.join(';'); d.style.boxSizing = 'border-box'; d.style.width = b.width + 'px'; d.style.height = b.height + 'px';
    d.style.display = c.display.startsWith('inline') ? 'inline-flex' : 'flex'; d.style.alignItems = f.tagName === 'TEXTAREA' ? 'flex-start' : 'center'; d.style.overflow = 'hidden';
    d.dir = c.direction; d.dataset.nm = f.getAttribute('aria-label') || f.name || 'field';
    const txt = f.tagName === 'SELECT' ? (f.selectedOptions[0] || {}).textContent || '' : (t === 'password' ? '•'.repeat(f.value.length) : f.value);
    const sp = document.createElement('span'); sp.style.cssText = 'flex:1;min-width:0;text-align:' + c.textAlign + ';white-space:' + (f.tagName === 'TEXTAREA' ? 'pre-wrap' : 'nowrap');
    sp.textContent = txt.trim() || f.placeholder || ''; if (!txt.trim()) sp.style.color = getComputedStyle(f, '::placeholder').color;
    d.appendChild(sp);
    if (f.tagName === 'SELECT' && c.appearance !== 'none') { const a = document.createElement('span'); a.style.cssText = 'flex:none;width:16px;height:16px'; a.innerHTML = '<svg viewBox="0 0 24 24" style="display:block;width:16px;height:16px" fill="none" stroke="currentColor" stroke-width="2"><path d="M6 9l6 6 6-6"/></svg>'; d.appendChild(a); }
    f.replaceWith(d);
  }
  const stats = { box: 0, text: 0, svg: 0, warn: {} };
  const warn = k => stats.warn[k] = (stats.warn[k] || 0) + 1;
  function splitTop(s) { const o = []; let d = 0, c = ''; for (const ch of s) { if (ch === '(') d++; if (ch === ')') d--; if (ch === ',' && !d) { o.push(c.trim()); c = ''; } else c += ch; } if (c.trim()) o.push(c.trim()); return o; }
  function shadows(s) {
    if (!s || s === 'none') return;
    return splitTop(s).map(x => { const inset = /\binset\b/.test(x); const c = x.match(/^(rgba?\([^)]*\)|[a-z]+\([^)]*\))/); const n = x.replace(c ? c[0] : '', '').match(/-?[\d.]+px/g) || []; const k = col(c && c[0]); return k && { i: inset ? 1 : 0, c: k, v: n.map(parseFloat) }; }).filter(Boolean);
  }
  function grads(s, w, h) {
    const out = [];
    for (const g of splitTop(s)) {
      const m = g.match(/^(repeating-)?linear-gradient\((.*)\)$/s); if (!m) { if (g !== 'none') warn('bg:' + g.slice(0, 24)); continue; }
      
      const p = splitTop(m[2]); let a = 180;
      if (/deg$/.test(p[0])) a = parseFloat(p.shift()); else if (/^to /.test(p[0])) { const t = p.shift(); a = { 'to top': 0, 'to right': 90, 'to bottom': 180, 'to left': 270, 'to top right': 45, 'to bottom right': 135, 'to bottom left': 225, 'to top left': 315, 'to right top': 45, 'to right bottom': 135, 'to left bottom': 225, 'to left top': 315 }[t] ?? 180; }
      const st = p.map(x => { const c = x.match(/^[a-z]+\([^)]*\)|^\S+/)[0]; const q = [...x.slice(c.length).matchAll(/(-?[\d.]+)(%|px)/g)]; return { c: col(c) || [255, 255, 255, 0], p: q.length ? parseFloat(q[0][1]) / (q[0][2] === '%' ? 100 : (Math.abs(w * Math.sin(a * Math.PI / 180)) + Math.abs(h * Math.cos(a * Math.PI / 180)) || 1)) : null }; });
      if (st.length < 2) continue;
      if (st[0].p === null) st[0].p = 0; if (st[st.length - 1].p === null) st[st.length - 1].p = 1;
      for (let i = 1; i < st.length - 1; i++) if (st[i].p === null) st[i].p = i / (st.length - 1);
      if (m[1]) { const P = st[st.length - 1].p - st[0].p, one = st.slice(); if (P > 0 && P < 1) { const k = Math.max(1, Math.ceil(1 / P / Math.floor(60 / one.length))); st.length = 0; for (let j = 0; j * P * k < 1; j++) for (const x of one) if (j * P * k + x.p * k <= 1) st.push({ c: x.c, p: j * P * k + x.p * k }); } }
      out.push({ a, s: st.map(x => [Math.max(0, Math.min(1, x.p)), x.c]) });
    }
    return out;
  }
  function svgOut(e) {
    const b = e.getBoundingClientRect(); if (!b.width || !b.height) return null;
    const k = e.cloneNode(true), A = [e, ...e.querySelectorAll('*')], B = [k, ...k.querySelectorAll('*')];
    A.forEach((a, i) => {
      const c = getComputedStyle(a), o = B[i];
      if (c.display === 'none') { o.setAttribute('display', 'none'); }
      if (/^(svg|g|defs|title|desc|linearGradient|stop|clipPath|mask)$/.test(a.tagName)) { for (const q of ['style', 'class', 'aria-hidden', 'role']) o.removeAttribute(q); if (a.tagName === 'stop') { o.setAttribute('stop-color', c.stopColor); } if (a.tagName !== 'svg' && c.opacity !== '1') o.setAttribute('opacity', c.opacity); return; }
      const set = (n, v) => o.setAttribute(n, v);
      const paint = (n, v, op) => { if (v === 'none') return set(n, 'none'); if (/^url/.test(v)) return set(n, v.replace(/"/g, '')); const q = col(v); if (!q) return set(n, 'none'); set(n, '#' + q.slice(0, 3).map(x => Math.round(x).toString(16).padStart(2, '0')).join('')); const al = q[3] * parseFloat(op); al < 1 ? set(n + '-opacity', r1(al)) : o.removeAttribute(n + '-opacity'); };
      paint('fill', c.fill, c.fillOpacity); paint('stroke', c.stroke, c.strokeOpacity);
      if (c.stroke !== 'none') { set('stroke-width', parseFloat(c.strokeWidth)); set('stroke-linecap', c.strokeLinecap); set('stroke-linejoin', c.strokeLinejoin); if (c.strokeDasharray !== 'none') set('stroke-dasharray', c.strokeDasharray.replace(/px/g, '')); }
      if (c.opacity !== '1') set('opacity', c.opacity);
      if (/^(text|tspan)$/.test(a.tagName)) { set('font-family', c.fontFamily.split(',')[0].replace(/"/g, '')); set('font-size', parseFloat(c.fontSize)); set('font-weight', c.fontWeight); set('text-anchor', c.textAnchor); }
      o.removeAttribute('style'); o.removeAttribute('class');
    });
    for (const q of ['fill', 'stroke', 'stroke-width', 'stroke-linecap', 'stroke-linejoin']) k.removeAttribute(q);
    k.setAttribute('xmlns', 'http://www.w3.org/2000/svg');
    if (!k.getAttribute('viewBox')) k.setAttribute('viewBox', `0 0 ${b.width} ${b.height}`);
    k.setAttribute('width', r1(b.width)); k.setAttribute('height', r1(b.height));
    return { t: 'v', b, s: k.outerHTML.replace(/>\s+</g, '><') };
  }
  function lines(tn) { // visual lines of one text node
    const s = tn.data, out = [], rg = document.createRange(); let cur = null;
    for (let i = 0; i < s.length; i++) {
      const hi = s.charCodeAt(i) >= 0xD800 && s.charCodeAt(i) <= 0xDBFF ? 2 : 1;
      rg.setStart(tn, i); rg.setEnd(tn, i + hi); const q = rg.getClientRects(); const b = q[q.length - 1];
      const ch = s.substr(i, hi), sp = /\s/.test(ch); if (hi === 2) i++;
      if (!b || (!b.width && /\s/.test(ch))) { if (cur && /\s/.test(ch) && !/\s$/.test(cur.s)) cur.s += ' '; continue; }
      if (sp && (!cur || Math.abs(b.top - cur.t) > b.height * .6)) continue; // leading space never widens the box
      if (!cur || Math.abs(b.top - cur.t) > b.height * .6) { cur = { s: '', t: b.top, b: b.bottom, l: b.left, r: b.right }; out.push(cur); }
      cur.s += /\s/.test(ch) ? ' ' : ch; if (!/\s/.test(ch)) { cur.l = Math.min(cur.l, b.left); cur.r = Math.max(cur.r, b.right); }
    }
    return out.map(x => ({ ...x, s: x.s.replace(/ +/g, ' ').trim() })).filter(x => x.s && x.r > x.l);
  }
  function textOut(tn) {
    if (!tn.data.trim()) return [];
    const p = tn.parentElement, c = getComputedStyle(p); if (c.visibility === 'hidden' || parseFloat(c.fontSize) < 1) return [];
    const L = lines(tn); if (!L.length) return [];
    const k = col(c.color); if (!k) return [];
    const up = c.textTransform === 'uppercase' ? 1 : 0, dir = c.direction === 'rtl' ? 1 : 0;
    const base = { t: 't', f: c.fontFamily.split(',')[0].replace(/["']/g, '').trim(), z: parseFloat(c.fontSize), wt: +c.fontWeight, c: k, d: dir };
    if (c.fontStyle === 'italic') base.it = 1;
    if (c.letterSpacing !== 'normal' && parseFloat(c.letterSpacing)) base.ls = parseFloat(c.letterSpacing);
    let td = '', q = p; while (q && q !== document.body) { const qc = getComputedStyle(q); td += qc.textDecorationLine + ' '; if (/^inline-/.test(qc.display) || /absolute|fixed/.test(qc.position) || qc.float !== 'none') break; q = q.parentElement; }
    if (/underline/.test(td)) base.u = 1; if (/line-through/.test(td)) base.u = 2;
    let al = c.textAlign; al = al === 'center' ? 'c' : (al === 'right' || (al === 'end' && !dir) || ((al === 'start' || al === '-webkit-auto') && dir)) ? 'r' : 'l';
    const sole = [...p.childNodes].filter(n => n.nodeType === 1 || (n.nodeType === 3 && n.data.trim())).length === 1 && c.display !== 'inline';
    const fix = s => up ? s.toUpperCase() : s;
    if (sole && L.length > 1) {
      const l = Math.min(...L.map(x => x.l)), r = Math.max(...L.map(x => x.r));
      const lh = (L[L.length - 1].t - L[0].t) / (L.length - 1), h0 = L[0].b - L[0].t;
      return [{ ...base, a: al, s: L.map(x => fix(x.s)).join('\n'), lh: r1(lh), b: { left: l, top: L[0].t + h0 / 2 - lh / 2, width: r - l, height: lh * L.length } }];
    }
    return L.map(x => ({ ...base, a: L.length > 1 || !sole ? (dir ? 'r' : 'l') : al, s: fix(x.s), lh: r1(x.b - x.t), b: { left: x.l, top: x.t, width: x.r - x.l, height: x.b - x.t } }));
  }
  const nameOf = e => (e.dataset.nm || e.getAttribute('data-screen-label') || e.getAttribute('aria-label') || (e.dataset.pseudo ? 'deco' : '') || e.id || (typeof e.className === 'string' && e.className.replace('__np', '').trim().split(/\s+/)[0]) || e.tagName.toLowerCase()).slice(0, 60);
  function walk(e, ox, oy, root) {
    if (/^(SCRIPT|STYLE|TEMPLATE|LINK|NOSCRIPT|OPTION|DATALIST)$/.test(e.tagName)) return [];
    const c = getComputedStyle(e); if (c.display === 'none') return [];
    const op = parseFloat(c.opacity); if (op === 0) return [];
    if (e.tagName.toLowerCase() === 'svg') { if (c.visibility === 'hidden') return []; const v = svgOut(e); if (!v) return []; stats.svg++; const o = { t: 'v', x: r1(v.b.left - ox), y: r1(v.b.top - oy), w: r1(v.b.width), h: r1(v.b.height), s: v.s }; if (op < 1) o.o = r1(op); return [o]; }
    const b = e.getBoundingClientRect(), vis = c.visibility !== 'hidden';
    const bg = vis && col(c.backgroundColor), gr = vis && c.backgroundImage !== 'none' ? grads(c.backgroundImage, b.width, b.height) : [];
    const sh = vis && shadows(c.boxShadow), B = ['Top', 'Right', 'Bottom', 'Left'].map(s => ({ w: c['border' + s + 'Style'] === 'none' ? 0 : parseFloat(c['border' + s + 'Width']), c: col(c['border' + s + 'Color']), d: c['border' + s + 'Style'] }));
    const hasB = vis && B.some(x => x.w && x.c), clip = /hidden|auto|scroll|clip/.test(c.overflowX + c.overflowY) && b.width > 1 && b.height > 1;
    if (clip && b.width * b.height < 4 ) return [];
    if (c.clip === 'rect(0px, 0px, 0px, 0px)' || (c.position === 'absolute' && b.width <= 1 && b.height <= 1 && c.overflowX === 'hidden')) return []; // screen-reader only
    const inline = c.display === 'inline' && !root;
    const need = root || ((bg || gr.length || (sh && sh.length) || hasB || op < 1 || (clip && !inline)) && b.width > 0 && b.height > 0) || /^(FIGURE|HEADER|NAV|ASIDE|MAIN|SECTION|FOOTER|BUTTON|TABLE|TR|FORM|DIALOG)$/.test(e.tagName) && b.width > 0 && b.height > 0;
    const nx = need ? b.left : ox, ny = need ? b.top : oy; let kids = [];
    const list = [...e.childNodes].map((n, i) => { let z = 0; if (n.nodeType === 1) { const s = getComputedStyle(n); z = s.position === 'static' ? (s.zIndex !== 'auto' && /flex|grid/.test(c.display) ? +s.zIndex : 0) : (s.zIndex === 'auto' ? .5 : +s.zIndex || .5); } return { n, i, z }; }).sort((a, b) => a.z - b.z || a.i - b.i);
    for (const { n } of list) {
      if (n.nodeType === 3) for (const t of textOut(n)) { stats.text++; const { b: q, ...o } = t; kids.push({ ...o, x: r1(q.left - nx), y: r1(q.top - ny), w: r1(q.width), h: r1(q.height) }); }
      else if (n.nodeType === 1) kids.push(...walk(n, nx, ny));
    }
    if (c.display === 'list-item' && c.listStyleType !== 'none' && vis) {
      const mk = getComputedStyle(e, '::marker'), rtl = c.direction === 'rtl', z = parseFloat(c.fontSize), num = /decimal/.test(c.listStyleType), ix = [...e.parentElement.children].filter(n => n.tagName === 'LI').indexOf(e) + (e.parentElement.start || 1);
      const w = num ? z * .6 * String(ix).length + z * .3 : z * .4, lh = parseFloat(c.lineHeight) || z * 1.5, left = rtl ? b.right + z * .5 : b.left - z * .5 - w; stats.text++;
      kids.push({ t: 't', f: c.fontFamily.split(',')[0].replace(/["']/g, '').trim(), z, wt: +c.fontWeight, c: col(mk.color) || col(c.color), d: rtl ? 1 : 0, a: rtl ? 'l' : 'r', s: num ? ix + '.' : '•', lh: r1(lh), x: r1(left - nx), y: r1(b.top + parseFloat(c.paddingTop) - ny), w: r1(w), h: r1(lh) });
    }
    if (!need) return kids;
    if (!kids.length && !root && !bg && !gr.length && !hasB && !(sh && sh.length)) return [];
    stats.box++;
    const o = { t: 'b', n: nameOf(e), x: r1(b.left - ox), y: r1(b.top - oy), w: r1(b.width), h: r1(b.height) };
    if (bg) o.bg = bg; if (gr.length) o.gr = gr; if (sh && sh.length) o.sh = sh; if (op < 1) o.o = r1(op); if (clip) o.cl = 1;
    if (hasB) { o.bw = B.map(x => x.c ? x.w : 0); o.bc = B.map(x => x.w ? x.c : null); if (B.some(x => x.w && /dashed|dotted/.test(x.d))) o.bd = B.find(x => /dashed|dotted/.test(x.d)).d === 'dotted' ? 1 : 2; }
    const R = ['TopLeft', 'TopRight', 'BottomRight', 'BottomLeft'].map(k => { const v = c['border' + k + 'Radius'].split(' ')[0]; return v.endsWith('%') ? parseFloat(v) / 100 * Math.min(b.width, b.height) : parseFloat(v) || 0; }).map(v => r1(Math.min(v, Math.min(b.width, b.height) / 2)));
    if (R.some(Boolean)) o.r = R;
    const m = c.transform.match(/^matrix\(([^)]+)\)/); if (m) { const q = m[1].split(',').map(Number); if (Math.abs(q[1]) > .01) warn('rotated'); }
    if (kids.length) o.k = kids;
    return [o];
  }
  const rootEl = document.body, bb = rootEl.getBoundingClientRect();
  const tree = walk(rootEl, bb.left, bb.top, true)[0];
  return { tree, stats };
};
