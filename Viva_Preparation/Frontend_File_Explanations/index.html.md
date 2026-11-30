# frontend/index.html

[Open actual source](../../frontend/index.html) · [Study index](../00_START_HERE.md)

## Purpose

Supply document title, favicon, metadata and root element for React.

## Dependencies, types and declarations

The module script loads src/main.jsx. The viewport meta tag helps responsive CSS scale on mobile devices.



## Connections and functions

The module script loads src/main.jsx. The viewport meta tag helps responsive CSS scale on mobile devices.

## Code walkthrough

### Implementation (lines 1–15)

The module script loads src/main.jsx. The viewport meta tag helps responsive CSS scale on mobile devices.

~~~html
<!doctype html>
<html lang="en">
  <head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="theme-color" content="#f7f8fb" />
    <meta name="description" content="Plan projects, coordinate teams, and keep work moving with Novac." />
    <title>Novac — Project workspace</title>
  </head>
  <body>
    <div id="root"></div>
    <script type="module" src="/src/main.jsx"></script>
  </body>
</html>
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**What if root is removed?** main.jsx can no longer mount the app in that element.

## Revision

The module script loads src/main.jsx. The viewport meta tag helps responsive CSS scale on mobile devices.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
