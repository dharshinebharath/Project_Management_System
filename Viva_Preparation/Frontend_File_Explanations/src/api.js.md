# frontend/src/api.js

[Open actual source](../../../frontend/src/api.js) · [Study index](../../00_START_HERE.md)

## Purpose

Centralize HTTP requests, JSON body creation and authenticated downloads.

## Dependencies, types and declarations

API_URL uses Vite environment config or /api. The API wrapper attaches bearer auth and uses response status/content type to decide what to return or throw. Downloads turn a Blob into an object URL, click an anchor and release it.



## Connections and functions

- **api** (line 3). Receives a relative endpoint path and optional fetch config with token. Adds headers as appropriate, awaits HTTP, converts non-success payloads to Error and resolves parsed JSON or an empty result for no content.
- **jsonBody** (line 32). Receives any JSON-serializable value and returns JSON.stringify(value) for fetch body.
- **downloadFile** (line 36). Receives path, token and filename. Fetches with bearer auth, rejects on failure, then uses a temporary anchor and object URL to trigger a browser download.

## Code walkthrough

### api (lines 1–31)

Receives a relative endpoint path and optional fetch config with token. Adds headers as appropriate, awaits HTTP, converts non-success payloads to Error and resolves parsed JSON or an empty result for no content.

~~~js
const API_URL = import.meta.env.VITE_API_URL || '/api'

export async function api(path, { token, ...options } = {}) {
  const headers = new Headers(options.headers)
  if (token) headers.set('Authorization', `Bearer ${token}`)

  if (options.body instanceof FormData) {
    // Let the browser set the multipart boundary.
  } else if (options.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  let response
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers })
  } catch (error) {
    if (error instanceof TypeError) {
      throw new Error(`Cannot reach the Novac API. Start the backend and try again. (${error.message})`, { cause: error })
    }
    throw error
  }
  if (!response.ok) {
    const message = (await response.text()) || `Request failed (${response.status})`
    throw new Error(message)
  }
  if (response.status === 204) return null

  const contentType = response.headers.get('content-type') || ''
  return contentType.includes('application/json') ? response.json() : response.text()
}
~~~


### jsonBody (lines 32–35)

Receives any JSON-serializable value and returns JSON.stringify(value) for fetch body.

~~~js
export function jsonBody(value) {
  return JSON.stringify(value)
}
~~~


### downloadFile (lines 36–52)

Receives path, token and filename. Fetches with bearer auth, rejects on failure, then uses a temporary anchor and object URL to trigger a browser download.

~~~js
export async function downloadFile(path, token, fileName) {
  const headers = token ? { Authorization: `Bearer ${token}` } : {}
  const response = await fetch(`${API_URL}${path}`, { headers })
  if (!response.ok) {
    const message = (await response.text()) || `Request failed (${response.status})`
    throw new Error(message)
  }
  const url = URL.createObjectURL(await response.blob())
  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  document.body.appendChild(link)
  link.click()
  link.remove()
  URL.revokeObjectURL(url)
}
~~~


## Practical example

GET /projects with a token is sent as /api/projects by default. A 200 JSON response becomes an array.

## Viva practice

**Should FormData use the JSON header?** The browser supplies multipart Content-Type and boundary.

## Revision

API_URL uses Vite environment config or /api. The API wrapper attaches bearer auth and uses response status/content type to decide what to return or throw. Downloads turn a Blob into an object URL, click an anchor and release it.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
