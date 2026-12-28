import fs from 'fs'; import path from 'path'; import zlib from 'zlib'; import crypto from 'crypto'; import puppeteer from 'puppeteer-core';
// Step 1: opens every screen of the design exports in a hidden Edge and saves its boxes, texts and icons.
// Usage: node extract.mjs [file numbers, e.g. 2,5]   (no number = all files). Result: out/<number>.json.gz
import { fileURLToPath } from 'url';
const here = path.dirname(fileURLToPath(import.meta.url)), src = path.resolve(here, '../..'), out = path.join(here, 'out'), cacheDir = path.join(here, 'fontcache');
const only = process.argv[2], EDGE = process.env.BROWSER_PATH || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', AT_ONCE = 8;
let problems = 0; const problem = (...a) => { problems++; console.log('PROBLEM', ...a); };
const un = s => s.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&#39;|&#x27;/g, "'").replace(/&amp;/g, '&');
fs.mkdirSync(out, { recursive: true }); fs.mkdirSync(cacheDir, { recursive: true });
const walkSrc = fs.readFileSync(new URL('./walk.js', import.meta.url), 'utf8');
const br = await puppeteer.launch({ executablePath: EDGE, headless: true, args: ['--disable-extensions', '--no-first-run', '--force-color-profile=srgb'] });
const mem = new Map(), UA = await br.userAgent();
const get = u => { if (!mem.has(u)) mem.set(u, (async () => { const k = path.join(cacheDir, crypto.createHash('sha1').update(u).digest('hex')); if (fs.existsSync(k)) return fs.readFileSync(k); for (let i = 0; i < 4; i++) { try { const r = await fetch(u, { headers: { 'user-agent': UA.replace('Headless', '') } }); if (r.ok) { const b = Buffer.from(await r.arrayBuffer()); const tmp = k + '.' + process.pid; fs.writeFileSync(tmp, b); fs.renameSync(tmp, k); return b; } } catch {} await new Promise(r => setTimeout(r, 500 * (i + 1))); } throw new Error('font ' + u); })()); return mem.get(u); };
const files = fs.readdirSync(src).filter(f => /^\d+ .*\.txt$/.test(f)).sort((a, b) => parseInt(a) - parseInt(b));
for (const f of files) {
  const num = parseInt(f); if (only && !only.split(',').includes(String(num))) continue;
  const h = fs.readFileSync(path.join(src, f), 'utf8');
  const parts = [...h.matchAll(/<section class="grp"[^>]*>([\s\S]*?)(?=<section class="grp"|$)/g)].map(m => ({ g: un((m[1].match(/<h2[^>]*>([\s\S]*?)<\/h2>/) || [, ''])[1].replace(/<[^>]+>/g, '')), b: m[1] }));
  const screens = []; const tot = { box: 0, text: 0, svg: 0, warn: {} };
  const jobs = []; for (const { g, b } of parts) for (const m of b.matchAll(/<iframe title="([^"]*)" width="(\d+)" height="(\d+)"[^>]*srcdoc="([^"]*)"/g)) jobs.push([g, m]);
  let next = 0; const worker = async () => { while (next < jobs.length) { const i = next++, [g, m] = jobs[i], [, t, w, ht, d] = m, pg = await br.newPage();
    try {
      await pg.setRequestInterception(true); pg.on('request', async q => { const u = q.url(); if (!/^https?:/.test(u)) return q.continue(); if (!/^https:\/\/fonts\.(googleapis|gstatic)\.com\//.test(u)) return q.abort(); try { const b = await get(u); await q.respond({ status: 200, contentType: u.includes('googleapis') ? 'text/css' : 'font/woff2', headers: { 'access-control-allow-origin': '*' }, body: b }); } catch (e) { problem('font not loaded', u.slice(0, 80)); q.abort().catch(() => {}); } });
      await pg.setViewport({ width: +w, height: +ht }); await pg.setContent(un(d), { waitUntil: 'load', timeout: 60000 });
      await pg.evaluate(async () => { await document.fonts.ready; await new Promise(r => setTimeout(r, 150)); await document.fonts.ready; });
      const fontsOk = await pg.evaluate(() => [...document.fonts].some(f => f.status === 'loaded')); if (!fontsOk) problem('no fonts', num, t);
      await pg.evaluate(walkSrc); const { tree, stats } = await pg.evaluate(() => window.__walk());
      tree.n = un(t); tree.w = +w; tree.h = Math.max(+ht, tree.h); tree.cl = 1; if (!tree.bg) tree.bg = [255, 255, 255, 1];
      screens[i] = { g, tree }; for (const k of ['box', 'text', 'svg']) tot[k] += stats[k]; for (const k in stats.warn) tot.warn[k] = (tot.warn[k] || 0) + stats.warn[k];
      if (stats.text < 1) problem('no text', num, t);
    } catch (e) { problem('screen failed', num, t, e.message); }
    await pg.close(); } };
  await Promise.all(Array.from({ length: AT_ONCE }, worker));
  const want = (h.match(/<iframe/g) || []).length, got = screens.filter(Boolean).length; if (got !== want) problem(`file ${num}: ${got} of ${want} screens`);
  const js = JSON.stringify({ file: f.replace(/\.txt$/, ''), screens }), gz = zlib.gzipSync(js);
  fs.writeFileSync(path.join(out, num + '.json.gz'), gz);
  console.log(`${num}: ${got} of ${want} screens, ${tot.box} boxes, ${tot.text} texts, ${tot.svg} icons`, Object.keys(tot.warn).length ? JSON.stringify(tot.warn) : '');
}
await br.close();
console.log(problems ? `${problems} problems: do not import yet` : 'All good. Next: step 2 in README.md');
process.exit(problems ? 1 : 0);
