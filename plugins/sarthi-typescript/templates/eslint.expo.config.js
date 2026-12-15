const expo = require('eslint-config-expo/flat');

const features = [{{FEATURES}}];

const boundary = (packages, owner) =>
  packages.map((name) => ({ name, message: `Only ${owner} imports ${name}.` }));

const storagePaths = boundary(
  ['@react-native-async-storage/async-storage', 'expo-secure-store'],
  'src/shared/storage',
);

const sessionPaths = boundary([{{SESSION_PACKAGES}}], 'src/shared/session');

const otherFeaturesInternals = (own) =>
  features
    .filter((feature) => feature !== own)
    .map((feature) => ({
      group: [`**/${feature}/*`, `!**/${feature}/index`],
      message: `Import ${feature} through its index.ts, not its internals.`,
    }));

module.exports = [
  ...expo,
  { ignores: ['dist/*', '.expo/*', '.rnstorybook/storybook.requires.ts'] },
  {
    files: ['**/*.{ts,tsx}'],
    rules: {
      '@typescript-eslint/no-explicit-any': 'error',
      '@typescript-eslint/no-non-null-assertion': 'error',
    },
  },
  {
    rules: {
      'no-console': 'error',
      'no-restricted-imports': ['error', { paths: [...storagePaths, ...sessionPaths] }],
    },
  },
  ...features.map((feature) => ({
    files: [`src/${feature}/**`],
    rules: {
      'no-restricted-imports': [
        'error',
        { paths: [...storagePaths, ...sessionPaths], patterns: otherFeaturesInternals(feature) },
      ],
    },
  })),
  {
    files: ['src/**/*.tsx', 'app/**/*.tsx'],
    ignores: ['**/*.test.tsx', '**/*.stories.tsx'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...[
          'JSXText[value=/[A-Za-z]/]',
          'JSXAttribute[name.name=/^(label|title|placeholder|accessibilityLabel|accessibilityHint)$/] > Literal',
          'JSXElement > JSXExpressionContainer > ConditionalExpression > Literal[value=/[A-Za-z]/]',
        ].map((selector) => ({
          selector,
          message: 'Put app text in src/shared/i18n/en.ts and read it with useStrings().',
        })),
        ...[
          "CallExpression[callee.object.name='StyleSheet'][callee.property.name='create']",
          "JSXOpeningElement:not([name.object.name='Animated'], [name.name='Svg']) > JSXAttribute[name.name='style'] > JSXExpressionContainer > :matches(ObjectExpression, ArrayExpression, ArrowFunctionExpression)",
        ].map((selector) => ({
          selector,
          message: 'Style with class names (global.css holds the tokens), not a style object.',
        })),
        {
          selector:
            "JSXOpeningElement[name.name=/^(ScrollView|FlatList|SectionList)$/] > JSXAttribute[name.name='key']",
          message:
            'A key on a scroll view remounts it and everything inside it on every change. Scroll with a ref instead.',
        },
      ],
    },
  },
  {
    files: ['src/shared/storage/**', 'src/shared/session/**', 'src/test/**', 'jest.setup.ts'],
    rules: { 'no-restricted-imports': 'off' },
  },
];
