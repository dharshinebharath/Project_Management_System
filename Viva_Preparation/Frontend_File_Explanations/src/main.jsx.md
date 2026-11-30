# frontend/src/main.jsx

[Open actual source](../../../frontend/src/main.jsx) · [Study index](../../00_START_HERE.md)

## Purpose

Start the React root inside the HTML mount node.

## Dependencies, types and declarations

Imports StrictMode, createRoot, Bootstrap CSS, global CSS and App. StrictMode checks development behavior, including effect cleanup.

- Line 1. **import { StrictMode } from 'react'** supplies React hooks or development checks.
- Line 2. **import { createRoot } from 'react-dom/client'** supplies React DOM mounting.
- Line 3. **import 'bootstrap/dist/css/bootstrap.min.css'** supplies styles loaded through Vite.
- Line 4. **import './index.css'** supplies styles loaded through Vite.
- Line 5. **import App from './App.jsx'** supplies local code or tooling dependency.

## Connections and functions

Imports StrictMode, createRoot, Bootstrap CSS, global CSS and App. StrictMode checks development behavior, including effect cleanup.

## Code walkthrough

### Implementation (lines 1–12)

Imports StrictMode, createRoot, Bootstrap CSS, global CSS and App. StrictMode checks development behavior, including effect cleanup.

~~~jsx
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import 'bootstrap/dist/css/bootstrap.min.css'
import './index.css'
import App from './App.jsx'

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Where is root declared?** frontend/index.html.

## Revision

Imports StrictMode, createRoot, Bootstrap CSS, global CSS and App. StrictMode checks development behavior, including effect cleanup.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
