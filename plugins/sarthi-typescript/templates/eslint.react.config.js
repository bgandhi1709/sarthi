import js from '@eslint/js';
import reactHooks from 'eslint-plugin-react-hooks';
import tseslint from 'typescript-eslint';

const features = [{{FEATURES}}];

const boundary = (packages, owner) =>
  packages.map((name) => ({ name, message: `Only ${owner} imports ${name}.` }));

const sessionPaths = boundary([{{SESSION_PACKAGES}}], 'src/shared/session');

const storageGlobals = ['localStorage', 'sessionStorage', 'indexedDB'].map((name) => ({
  name,
  message: `Only src/shared/storage uses ${name}.`,
}));

const otherFeaturesInternals = (own) =>
  features
    .filter((feature) => feature !== own)
    .map((feature) => ({
      group: [`**/${feature}/*`, `!**/${feature}/index`],
      message: `Import ${feature} through its index.ts, not its internals.`,
    }));

export default tseslint.config(
  { ignores: ['dist', 'coverage', 'storybook-static'] },
  js.configs.recommended,
  ...tseslint.configs.strict,
  {
    files: ['src/**/*.{ts,tsx}'],
    plugins: { 'react-hooks': reactHooks },
    rules: {
      ...reactHooks.configs.recommended.rules,
      'no-console': 'error',
      'no-restricted-globals': ['error', ...storageGlobals],
      'no-restricted-properties': [
        'error',
        ...storageGlobals.map(({ name, message }) => ({ object: 'window', property: name, message })),
      ],
      'no-restricted-imports': ['error', { paths: sessionPaths }],
    },
  },
  ...features.map((feature) => ({
    files: [`src/${feature}/**`],
    rules: {
      'no-restricted-imports': ['error', { paths: sessionPaths, patterns: otherFeaturesInternals(feature) }],
    },
  })),
  {
    files: ['src/**/*.tsx'],
    ignores: ['**/*.test.tsx', '**/*.stories.tsx'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...[
          'JSXText[value=/[A-Za-z]/]',
          'JSXAttribute[name.name=/^(title|placeholder|alt|aria-label|label)$/] > Literal',
          'JSXElement > JSXExpressionContainer > ConditionalExpression > Literal[value=/[A-Za-z]/]',
        ].map((selector) => ({
          selector,
          message: 'Put app text in src/shared/i18n/en.ts and read it from there.',
        })),
        {
          selector: "JSXAttribute[name.name='style'] > JSXExpressionContainer > ObjectExpression",
          message: 'Style with class names (the stylesheet holds the tokens), not a style object.',
        },
      ],
    },
  },
  {
    files: ['src/shared/storage/**', 'src/shared/session/**', 'src/test/**'],
    rules: { 'no-restricted-globals': 'off', 'no-restricted-properties': 'off', 'no-restricted-imports': 'off' },
  },
);
