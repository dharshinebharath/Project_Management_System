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
    let message
    if (response.headers.get('content-type')?.includes('json')) {
      const problem = await response.json().catch(() => null)
      message = typeof problem === 'string' ? problem :
        Object.values(problem?.errors || {}).flat().join(' ') || problem?.detail || problem?.title
    } else {
      message = await response.text()
    }
    throw new Error(message || `Request failed (${response.status})`)
  }
  if (response.status === 204) return null

  const contentType = response.headers.get('content-type') || ''
  return contentType.includes('application/json') ? response.json() : response.text()
}

export function jsonBody(value) {
  return JSON.stringify(value)
}

export function formWithAttachments(form) {
  const data = new FormData(form)
  if (data.getAll('attachments').some((file) => file.size > 0 || file.name)) return data
  data.delete('attachments')
  return Object.fromEntries(data)
}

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
