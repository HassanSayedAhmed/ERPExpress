// @ts-check
const { test } = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');
const { ESLint } = require('eslint');

const eslint = new ESLint({ cwd: path.join(__dirname, '..') });

/** How many times the rule speaks, with the real settings of the project. */
async function count(/** @type {string} */ code, /** @type {string} */ file) {
  const [result] = await eslint.lintText(code, { filePath: `projects/dashboard/src/app/${file}` });
  assert.deepEqual(
    result.messages.filter((m) => m.fatal),
    [],
  );
  return result.messages.filter((m) => m.ruleId === 'erp/sides').length;
}

const component = (/** @type {string} */ styles, template = '') =>
  `import { Component } from '@angular/core';\n@Component({ selector: 'app-x', template: \`${template}\`, styles: ${styles} })\nexport class X {}\n`;

const refused = [
  'margin-left: 1px;',
  'left: 0;',
  'text-align: right;',
  'text-align: right !important;',
  'border-top-left-radius: 4px;',
  'float: left !important;',
  'background-position: left top;',
  'background: url(a.png) no-repeat right 4px center;',
  'transform-origin: top left;',
  'inset: 0; right: 4px;',
];
const allowed = [
  'margin-inline-start: 1px;',
  'border-start-start-radius: 4px;',
  'text-align: start; /* left to right */',
  'background: url(icons/left.svg);',
  'color: var(--copyright);',
];

test('a style file', async () => {
  for (const line of refused) {
    assert.equal(await count(`.a { ${line} }\n`, 'a.css'), 1, line);
  }
  for (const line of allowed) {
    assert.equal(await count(`.a { ${line} }\n`, 'a.css'), 0, line);
  }
});

test('the styles of a component', async () => {
  for (const line of refused) {
    assert.equal(await count(component(`\`.a { ${line} }\``), 'x.ts'), 1, line);
    assert.equal(await count(component(`['.a { ${line} }']`), 'x.ts'), 1, `${line} in a list`);
  }
  for (const line of allowed) {
    assert.equal(await count(component(`\`.a { ${line} }\``), 'x.ts'), 0, line);
  }
});

test('a template, in its own file and inside a component', async () => {
  const wrong = [
    '<p style="float: left !important">x</p>',
    '<p [style.border-top-left-radius]="4">x</p>',
    '<p [style.margin-left.px]="4">x</p>',
    `<p [ngStyle]="{ 'padding-right': size }">x</p>`,
    '<style>.a { background-position: left top; }</style>',
  ];
  const right = [
    '<p>Turn left, then right</p>',
    '<p title="left">x</p>',
    '<p style="margin-inline-start: 4px">x</p>',
    '<!-- <p style="float: left">x</p> -->',
  ];
  for (const line of wrong) {
    assert.equal(await count(`${line}\n`, 'x.html'), 1, line);
    assert.ok((await count(component("''", line), 'x.ts')) >= 1, `${line} inside a component`);
  }
  for (const line of right) {
    assert.equal(await count(`${line}\n`, 'x.html'), 0, line);
  }
});

test('the code of a component', async () => {
  assert.equal(await count(`export const a = { left: 0 };\n`, 'a.ts'), 1);
  assert.equal(await count(`element.style.setProperty('margin-left', '0');\n`, 'a.ts'), 1);
  assert.equal(await count(`// on the left: nothing\nexport const a = 'ArrowLeft';\n`, 'a.ts'), 0);
});
