# frontend/src/index.css

[Open actual source](../../../frontend/src/index.css) · [Study index](../../00_START_HERE.md)

## Purpose

Establish global typography, reset and shared CSS variables.

## Dependencies, types and declarations

Root variables store palette and shadow values. Body sizing is inherited across the workspace. Button and input font rules maintain consistency.



## Connections and functions

Root variables store palette and shadow values. Body sizing is inherited across the workspace. Button and input font rules maintain consistency.

## Code walkthrough

### Implementation (lines 1–42)

Root variables store palette and shadow values. Body sizing is inherited across the workspace. Button and input font rules maintain consistency.

~~~css
@import url('https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&family=Manrope:wght@400;500;600;700;800&display=swap');

:root {
  font-family: 'DM Sans', 'Segoe UI', sans-serif;
  color: #242a37;
  background: #f7f8fb;
  font-synthesis: none;
  text-rendering: optimizeLegibility;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  font-optical-sizing: auto;
  font-weight: 400;

  --ink: #242a37;
  --muted: #8b92a2;
  --line: #eceef3;
  --purple: #6d63d9;
  --purple-dark: #5b50c8;
  --green: #2f9d79;
  --surface: #fff;
  --shadow: 0 8px 26px rgba(34, 41, 58, 0.045);
}

* { box-sizing: border-box; }

body {
  min-width: 320px;
  min-height: 100vh;
  margin: 0;
}

button, input, select, textarea { font: inherit; }
button { cursor: pointer; }
button:disabled { cursor: not-allowed; opacity: .62; }
button:focus-visible, a:focus-visible, input:focus-visible, select:focus-visible, textarea:focus-visible {
  outline: 3px solid rgba(109, 99, 217, .25);
  outline-offset: 2px;
}

h1, h2, h3, p { margin-top: 0; }
h1, h2, h3 { font-family: Manrope, 'DM Sans', sans-serif; }
~~~


## Read a global rule

The @import asks for DM Sans and Manrope. The font stacks fall through if those aren't available. :root sets shared variables such as --purple which App.css references with var(--purple). box-sizing: border-box means a declared width includes padding and border. The body supplies minimum viewport sizing, controls inherit the font, focus-visible rules add keyboard outlines, and heading rules set a distinct font family.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Where are shared colors defined?** In the root custom properties.

## Revision

Root variables store palette and shadow values. Body sizing is inherited across the workspace. Button and input font rules maintain consistency.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
