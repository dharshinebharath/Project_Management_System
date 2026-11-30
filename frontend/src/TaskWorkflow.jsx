import { useEffect, useState } from 'react'
import { api, downloadFile, formWithAttachments } from './api'

function displayTime(value) {
  const utcValue = /(?:Z|[+-]\d{2}:\d{2})$/.test(value) ? value : `${value}Z`
  return new Intl.DateTimeFormat(undefined, { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(utcValue))
}

export function NotificationMenu({ token, onOpen }) {
  const [inbox, setInbox] = useState({ unread: 0, items: [] })
  const [open, setOpen] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const controller = new AbortController()
    const refresh = async () => {
      try {
        const data = await api('/notifications', { token, signal: controller.signal })
        if (!controller.signal.aborted) { setInbox(data); setError('') }
      } catch (requestError) {
        if (!controller.signal.aborted) setError(requestError.message)
      }
    }
    refresh()
    const timer = window.setInterval(refresh, 6000)
    return () => { controller.abort(); window.clearInterval(timer) }
  }, [token])

  async function markRead(item) {
    try {
      await api(item ? `/notifications/${item.id}/read` : '/notifications/read-all', { token, method: 'PUT' })
      setInbox(await api('/notifications', { token }))
    } catch (requestError) {
      setError(requestError.message)
    }
    if (item) { setOpen(false); onOpen(item) }
  }

  return <div className="notification-menu">
    <button type="button" className="icon-button notification-trigger" aria-label={`Notifications, ${inbox.unread} unread`} aria-expanded={open} onClick={() => setOpen(!open)}>
      <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7"><path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4" /></svg>
      {inbox.unread > 0 && <span className="notification-count">{inbox.unread > 99 ? '99+' : inbox.unread}</span>}
    </button>
    {open && <section className="panel notification-panel" aria-label="Notifications">
      <div className="subheading"><h3>Notifications</h3>{inbox.unread > 0 && <button type="button" className="text-button" onClick={() => markRead()}>Mark all as read</button>}</div>
      {error && <p className="form-error" role="alert">{error}</p>}
      {inbox.items.length ? <ul>{inbox.items.map((item) => <li key={item.id}>
        <button type="button" className={item.readAt ? '' : 'unread'} onClick={() => markRead(item)}><span>{item.message}</span><small>{displayTime(item.createdAt)}</small></button>
      </li>)}</ul> : <p className="muted-copy">You have no notifications yet.</p>}
    </section>}
  </div>
}

export function TaskWorkflow({ projectId, task, session, activeProject, busy, onUpdate, onReview, onPassQa }) {
  const [data, setData] = useState(null)
  const [error, setError] = useState('')
  const [showCorrection, setShowCorrection] = useState(false)
  const { token, role, id } = session
  const endpoint = `/projects/${projectId}/tasks/${task.id}/workflow`
  const allowed = role !== 'QATester' || task.qaTesterId === id || task.assignedToId === id
  const isAssignee = task.assignedToId === id
  const isLead = role === 'TeamLead' && isAssignee
  const updatingQa = task.qaTesterId === id && task.status === 5
  const canReview = data?.canReview && [4, 7].includes(task.status)

  useEffect(() => {
    if (!allowed) return
    const controller = new AbortController()
    let loading = false
    async function refresh() {
      if (loading || document.hidden) return
      loading = true
      try {
        const result = await api(endpoint, { token, signal: controller.signal })
        if (!controller.signal.aborted) setData(result)
      } catch (requestError) {
        if (!controller.signal.aborted) setError(requestError.message)
      } finally { loading = false }
    }
    refresh()
    const timer = window.setInterval(refresh, 5000)
    return () => { controller.abort(); window.clearInterval(timer) }
  }, [allowed, endpoint, task.status, token])

  async function review(event) {
    event.preventDefault()
    const values = formWithAttachments(event.currentTarget)
    if (await onReview(task.id, values, 'return')) setShowCorrection(false)
  }

  async function download(attachment) {
    try { await downloadFile(`${endpoint}/attachments/${attachment.id}`, token, attachment.fileName) }
    catch (requestError) { setError(requestError.message) }
  }

  if (!allowed) return null
  const activity = data?.activity || []
  const bugAttachments = activity.filter((entry) => entry.kind === 'bug_report' && entry.attachments.length > 0)
  return <section className="task-workflow">
    {(task.requiresQa || task.qaTesterId) && <p className="muted-copy">
      {task.qaTesterName ? `QA Tester: ${task.qaTesterName}.` : 'This task requires QA testing.'}
      {task.qaPassedAt && ` Passed ${displayTime(task.qaPassedAt)}.`}
    </p>}
    {activeProject && <div className="table-actions task-workflow-actions">
      {isAssignee && task.status === 1 && <button type="button" className="button button-primary" disabled={busy} onClick={() => onUpdate(task.id, 2)}>Start task</button>}
      {isAssignee && [2, 8].includes(task.status) && <button type="button" className="button button-primary" disabled={busy} onClick={() => onUpdate(task.id, 4)}>{task.status === 8 ? 'Resubmit for review' : isLead ? 'Submit for manager review' : 'Submit for review'}</button>}
      {isLead && task.status === 2 && !task.requiresQa && !task.qaTesterId && <button type="button" className="button button-secondary" disabled={busy} onClick={() => onUpdate(task.id, 3)}>Mark completed</button>}
      {isAssignee && task.status === 6 && <button type="button" className="button button-primary" disabled={busy} onClick={() => onUpdate(task.id, 5)}>Resubmit to QA</button>}
      {updatingQa && <button type="button" className="approve-button" disabled={busy} onClick={() => onPassQa(task.id)}>Mark testing passed</button>}
      {canReview && <>
        {data.canApprove && <button type="button" className="approve-button" disabled={busy} onClick={() => onReview(task.id, { action: 'approve' }, 'approve')}>Approve</button>}
        <button type="button" className="reject-button" disabled={busy} onClick={() => setShowCorrection(true)}>Return for Correction</button>
        {task.status === 4 && <button type="button" className="qa-review-button" disabled={busy || !data.canSendToQa} onClick={async () => {
          if (await onReview(task.id, { action: 'qa' }, 'qa')) setShowCorrection(false)
        }}>Send to QA</button>}
      </>}
    </div>}
    {activeProject && canReview && task.status === 4 && !data.canSendToQa && <p className="muted-copy">No active QA tester is available on this task’s team.</p>}
    {activeProject && canReview && showCorrection && <form className="form-stack workflow-inline-form" onSubmit={review}>
      <input type="hidden" name="action" value="return" />
      <label>Correction description<textarea name="feedback" rows="4" maxLength="5000" required /><small>Required. Up to 5,000 characters.</small></label>
      <label>Attachments (optional)<input type="file" name="attachments" multiple /><small>Up to five files, 10 MB each and 20 MB total.</small></label>
      <div className="table-actions"><button className="button button-primary" type="submit" disabled={busy}>Return task</button><button type="button" className="text-button" onClick={() => setShowCorrection(false)}>Cancel</button></div>
    </form>}
    {error && <p className="form-error" role="alert">{error}</p>}
    {bugAttachments.length > 0 && <details className="workflow-section">
      <summary>Bug report attachments</summary>
      {bugAttachments.map((entry) => <div className="workflow-entry" key={entry.id}>
        <strong>{entry.content}</strong>
        {entry.attachments.map((attachment) => <button key={attachment.id} type="button" className="text-button" onClick={() => download(attachment)}>{attachment.fileName}</button>)}
      </div>)}
    </details>}
  </section>
}
