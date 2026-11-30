# frontend/eslint.config.js

[Open actual source](../../frontend/eslint.config.js) · [Study index](../00_START_HERE.md)

## Purpose

Configure static checks for JS/JSX and React hook patterns.

## Dependencies, types and declarations

Uses flat configuration, browser globals, React hooks and React refresh rules, with generated distribution outputs ignored.

- Line 1. **import js from '@eslint/js'** supplies local code or tooling dependency.
- Line 2. **import globals from 'globals'** supplies local code or tooling dependency.
- Line 3. **import reactHooks from 'eslint-plugin-react-hooks'** supplies local code or tooling dependency.
- Line 4. **import reactRefresh from 'eslint-plugin-react-refresh'** supplies local code or tooling dependency.
- Line 5. **import { defineConfig, globalIgnores } from 'eslint/config'** supplies local code or tooling dependency.

## Connections and functions

Uses flat configuration, browser globals, React hooks and React refresh rules, with generated distribution outputs ignored.

## Code walkthrough

### Implementation (lines 1–22)

Uses flat configuration, browser globals, React hooks and React refresh rules, with generated distribution outputs ignored.

~~~js
import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import { defineConfig, globalIgnores } from 'eslint/config'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{js,jsx}'],
    extends: [
      js.configs.recommended,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      globals: globals.browser,
      parserOptions: { ecmaFeatures: { jsx: true } },
    },
  },
])
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Does ESLint exercise an endpoint?** It analyzes source statically.

## Revision

Uses flat configuration, browser globals, React hooks and React refresh rules, with generated distribution outputs ignored.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
