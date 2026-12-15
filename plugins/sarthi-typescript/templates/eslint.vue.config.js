import js from '@eslint/js';
import pluginVue from 'eslint-plugin-vue';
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
  ...pluginVue.configs['flat/recommended'],
  {
    files: ['src/**/*.vue'],
    languageOptions: { parserOptions: { parser: tseslint.parser } },
  },
  {
    files: ['src/**/*.{ts,vue}'],
    rules: {
      'no-undef': 'off',
      'no-console': 'error',
      'no-restricted-globals': ['error', ...storageGlobals],
      'no-restricted-properties': [
        'error',
        ...storageGlobals.map(({ name, message }) => ({ object: 'window', property: name, message })),
      ],
      'no-restricted-imports': ['error', { paths: sessionPaths }],
      'vue/block-lang': ['error', { script: { lang: 'ts' } }],
      'vue/component-api-style': ['error', ['script-setup']],
    },
  },
  ...features.map((feature) => ({
    files: [`src/${feature}/**`],
    rules: {
      'no-restricted-imports': ['error', { paths: sessionPaths, patterns: otherFeaturesInternals(feature) }],
    },
  })),
  {
    files: ['src/**/*.vue'],
    ignores: ['**/*.stories.*'],
    rules: {
      'vue/no-bare-strings-in-template': 'error',
      'vue/no-static-inline-styles': 'error',
    },
  },
  {
    files: ['src/shared/storage/**', 'src/shared/session/**', 'src/test/**'],
    rules: { 'no-restricted-globals': 'off', 'no-restricted-properties': 'off', 'no-restricted-imports': 'off' },
  },
);
