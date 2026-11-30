# frontend/vite.config.js

[Open actual source](../../frontend/vite.config.js) · [Study index](../00_START_HERE.md)

## Purpose

Configure Vite's React transformation and development API proxy.

## Dependencies, types and declarations

Imports defineConfig and the React plugin. Requests matching /api go to the backend HTTP port. import.meta.env in api.js can override the default.

- Line 1. **import react from '@vitejs/plugin-react'** supplies local code or tooling dependency.
- Line 2. **import { defineConfig } from 'vite'** supplies local code or tooling dependency.

## Connections and functions

Imports defineConfig and the React plugin. Requests matching /api go to the backend HTTP port. import.meta.env in api.js can override the default.

## Code walkthrough

### Implementation (lines 1–16)

Imports defineConfig and the React plugin. Requests matching /api go to the backend HTTP port. import.meta.env in api.js can override the default.

~~~js
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:5025',
        changeOrigin: true,
      },
    },
  },
})
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why proxy /api?** The browser can use one frontend origin in development.

## Revision

Imports defineConfig and the React plugin. Requests matching /api go to the backend HTTP port. import.meta.env in api.js can override the default.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
