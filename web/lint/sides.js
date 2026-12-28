// @ts-check
const message =
  'The screens work in both directions. Use start and end, not left and right (T-25).';

/** `left` or `right` as a whole word of CSS, also inside a longer name such as border-top-left-radius. */
const word = /(?<![A-Za-z0-9_])(left|right)(?![A-Za-z0-9_])/g;
/** The same as a name or a value in code: 'margin-left', left: 0, 'right'. */
const inCode = /(?<=^|[\s;{"'`(-])(left|right)(?=\s*(?::|;|"|'|`|$|}))/gm;
/** The parts of a template that hold styles. Any other word there is text for people. */
const styleInTemplate =
  /<style[^>]*>[\s\S]*?<\/style>|(?<=\s)\[?(?:attr\.)?(?:style|ngStyle|align)(?:\.[\w-]+)*\]?\s*=\s*(?:"[^"]*"|'[^']*')/g;

/** The same length and lines, so that a place in it is a place in the file. */
const blank = (/** @type {string} */ text) => text.replace(/\S/g, ' ');
const withoutCssNotes = (/** @type {string} */ css) =>
  css.replace(/\/\*[\s\S]*?\*\/|url\([^)]*\)/g, blank);
const withoutNotes = (/** @type {string} */ code) =>
  code.replace(/\/\*[\s\S]*?\*\/|(?<!:)\/\/.*$/gm, blank);

/** @param {string} text @param {RegExp} pattern @param {number} [start] */
const places = (text, pattern, start = 0) =>
  [...text.matchAll(pattern)].map((found) => start + found.index);
const inCss = (/** @type {string} */ css, start = 0) => places(withoutCssNotes(css), word, start);
const inTemplate = (/** @type {string} */ html) => {
  const code = html.replace(/<!--[\s\S]*?-->/g, blank);
  return [...code.matchAll(styleInTemplate)].flatMap((found) => inCss(found[0], found.index));
};

/** Refuses left and right in style files, in the styles of a component, and in templates. */
const sides = {
  meta: { type: 'problem', messages: { side: message }, schema: [] },
  create: (/** @type {any} */ context) => {
    const { sourceCode, filename } = context;
    const text = sourceCode.getText();
    const isCode = filename.endsWith('.ts');
    /** @type {Set<number>} One place is told once, also when two ways find it. */
    const found = new Set(
      isCode
        ? places(withoutNotes(text), inCode)
        : filename.endsWith('.css')
          ? inCss(text)
          : inTemplate(text),
    );
    const tell = () => {
      for (const place of [...found].sort((a, b) => a - b)) {
        context.report({ loc: sourceCode.getLocFromIndex(place), messageId: 'side' });
      }
    };
    return isCode
      ? {
          /** `styles: '…'` or `styles: ['…']` of a component. */
          'Property[key.name="styles"] :matches(Literal, TemplateElement)': (
            /** @type {any} */ node,
          ) => {
            for (const place of inCss(sourceCode.getText(node), node.range[0])) {
              found.add(place);
            }
          },
          'Program:exit': tell,
        }
      : { Program: tell };
  },
};

/** A style file is one empty program with its text. */
const cssParser = {
  parseForESLint: (/** @type {string} */ text) => ({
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

module.exports = { sides, cssParser };
