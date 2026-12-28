// @ts-check
const angular = require('angular-eslint');
const prettier = require('eslint-config-prettier/flat');
const tseslint = require('typescript-eslint');
const { sides, cssParser } = require('./lint/sides');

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
    plugins: { erp },
    rules: { 'erp/sides': 'error' },
  },
  {
    files: ['**/*.css'],
    languageOptions: { parser: cssParser },
    plugins: { erp },
    rules: { 'erp/sides': 'error' },
  },
);
