// @ts-check
const angular = require('angular-eslint');
const prettier = require('eslint-config-prettier/flat');
const tseslint = require('typescript-eslint');

const message =
  'The screens work in both directions. Use start and end, not left and right (T-25).';
/** `left` or `right` as a side: a property such as margin-left, or a value such as text-align: right. */
const side = String.raw`(^|[\s;{"'\x60(-])(left|right)\s*(:|;|"|'|\x60|$|})`;

/** Reads the styles too, because ESLint has no rule of its own for them. */
const sides = {
  meta: { type: 'problem', messages: { side: message }, schema: [] },
  create: (context) => ({
    'Program:exit'() {
      const code = context.sourceCode
        .getText()
        .replace(/\/\*[\s\S]*?\*\/|\/\/.*$/gm, (found) => found.replace(/\S/g, ' '));
      for (const found of code.matchAll(new RegExp(side, 'gm'))) {
        context.report({
          loc: context.sourceCode.getLocFromIndex(found.index + found[1].length),
          messageId: 'side',
        });
      }
    },
  }),
};

/** A style file is one empty program with its text. */
const cssParser = {
  parseForESLint: (text) => ({
    ast: {
      type: 'Program',
      body: [],
      comments: [],
      tokens: [],
      sourceType: 'module',
      range: [0, text.length],
      loc: { start: { line: 1, column: 0 }, end: { line: text.split('\n').length, column: 0 } },
    },
    visitorKeys: { Program: [] },
  }),
};

const erp = { rules: { sides } };

module.exports = tseslint.config(
  { ignores: ['dist/', '.angular/', 'node_modules/', 'projects/shared/api/src/foundation.ts'] },
  {
    files: ['**/*.ts'],
    extends: [
      ...tseslint.configs.strict,
      ...tseslint.configs.stylistic,
      ...angular.configs.tsRecommended,
      prettier,
    ],
    processor: angular.processInlineTemplates,
    plugins: { erp },
    rules: {
      'erp/sides': 'error',
      '@typescript-eslint/no-extraneous-class': 'off',
      '@typescript-eslint/no-unused-vars': [
        'error',
        { argsIgnorePattern: '^_', varsIgnorePattern: '^_' },
      ],
      '@angular-eslint/component-selector': [
        'error',
        { type: 'element', prefix: ['app', 'erp'], style: 'kebab-case' },
      ],
    },
  },
  {
    files: ['**/*.html'],
    extends: [...angular.configs.templateRecommended, ...angular.configs.templateAccessibility],
  },
  {
    files: ['**/*.css'],
    languageOptions: { parser: cssParser },
    plugins: { erp },
    rules: { 'erp/sides': 'error' },
  },
);
