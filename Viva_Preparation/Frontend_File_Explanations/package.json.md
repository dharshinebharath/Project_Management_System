# frontend/package.json

[Open actual source](../../frontend/package.json) · [Study index](../00_START_HERE.md)

## Purpose

Declare frontend scripts and dependencies.

## Dependencies, types and declarations

Dev, build, lint and preview scripts use Vite/ESLint. Runtime dependencies include React, React DOM and Bootstrap.



## Connections and functions

Dev, build, lint and preview scripts use Vite/ESLint. Runtime dependencies include React, React DOM and Bootstrap.

## Code walkthrough

### Implementation (lines 1–29)

Dev, build, lint and preview scripts use Vite/ESLint. Runtime dependencies include React, React DOM and Bootstrap.

~~~json
{
  "name": "frontend",
  "private": true,
  "version": "0.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "vite build",
    "lint": "eslint .",
    "preview": "vite preview"
  },
  "dependencies": {
    "bootstrap": "^5.3.9",
    "react": "^19.3.1",
    "react-dom": "^19.3.1"
  },
  "devDependencies": {
    "@eslint/js": "^10.0.1",
    "@types/react": "^19.3.0",
    "@types/react-dom": "^19.3.0",
    "@vitejs/plugin-react": "^6.1.2",
    "eslint": "^10.14.0",
    "eslint-plugin-react-hooks": "^7.1.1",
    "eslint-plugin-react-refresh": "^0.5.7",
    "globals": "^17.13.0",
    "vite": "^8.3.6"
  }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**How does npm use the lockfile?** The lockfile records resolved package metadata for repeatable installs.

## Revision

Dev, build, lint and preview scripts use Vite/ESLint. Runtime dependencies include React, React DOM and Bootstrap.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
