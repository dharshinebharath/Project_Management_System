import { useEffect, useRef } from 'react'
import './GlareHover.css'

const ease = (value) => (1 - Math.cos(Math.PI * value)) / 2

export default function GlareHover({
  children,
  className = '',
  width = '100%',
  height = '100%',
  borderRadius = '18px',
  borderColor = 'transparent',
  glareColor = '#ffffff',
  glareOpacity = 0.45,
  glareAngle = -45,
  glareSize = 32,
}) {
  const rootRef = useRef(null)
  const glareRef = useRef(null)
  const bandRef = useRef(null)
  const frameRef = useRef(0)

  useEffect(() => {
    const root = rootRef.current
    const glare = glareRef.current
    const band = bandRef.current
    if (!root || !glare || !band) return undefined

    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
    let reach = 0
    let current = -1
    let sweep = null

    function measure() {
      const diagonal = Math.hypot(root.clientWidth, root.clientHeight)
      const bandWidth = Math.max(8, diagonal * glareSize / 100)
      reach = diagonal / 2 + bandWidth / 2
      band.style.width = `${bandWidth}px`
      band.style.height = `${diagonal + bandWidth}px`
      band.style.transform = `translate(-50%, -50%) rotate(${glareAngle}deg) translateX(${-reach}px)`
    }

    function draw(now) {
      if (!sweep) {
        frameRef.current = 0
        return
      }
      const progress = Math.min(1, (now - sweep.start) / 650)
      current = sweep.from + (sweep.to - sweep.from) * ease(progress)
      band.style.transform = `translate(-50%, -50%) rotate(${glareAngle}deg) translateX(${current}px)`
      glare.style.opacity = String(glareOpacity * Math.sin(progress * Math.PI))
      if (progress < 1) {
        frameRef.current = requestAnimationFrame(draw)
      } else {
        sweep = null
        current = -1
        band.style.transform = `translate(-50%, -50%) rotate(${glareAngle}deg) translateX(${-reach}px)`
        glare.style.opacity = '0'
        frameRef.current = 0
      }
    }

    function play(event) {
      if (reducedMotion || !reach) return
      const bounds = root.getBoundingClientRect()
      const pointer = !Number.isFinite(event.clientX) || event.clientX - bounds.left < bounds.width / 2 ? 1 : -1
      const from = current === -1 ? -pointer * reach : current
      sweep = { from, to: pointer * reach, start: performance.now() }
      cancelAnimationFrame(frameRef.current)
      frameRef.current = requestAnimationFrame(draw)
    }

    measure()
    const observer = new ResizeObserver(measure)
    observer.observe(root)
    root.addEventListener('pointerenter', play)
    root.addEventListener('focusin', play)

    return () => {
      observer.disconnect()
      root.removeEventListener('pointerenter', play)
      root.removeEventListener('focusin', play)
      cancelAnimationFrame(frameRef.current)
    }
  }, [glareAngle, glareOpacity, glareSize])

  return (
    <div
      ref={rootRef}
      className={`glare-hover ${className}`.trim()}
      style={{ '--glare-width': width, '--glare-height': height, '--glare-radius': borderRadius, '--glare-border': borderColor }}
    >
      {children}
      <span ref={glareRef} className="glare-hover__glare" aria-hidden="true">
        <span ref={bandRef} className="glare-hover__band" style={{ background: `linear-gradient(90deg, transparent, ${glareColor}, transparent)` }} />
      </span>
    </div>
  )
}
