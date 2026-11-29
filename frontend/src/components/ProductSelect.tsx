import { useEffect, useId, useMemo, useRef, useState, type KeyboardEvent } from 'react'
import type { Product } from '../types'

type Props = {
  id?: string
  products: Product[]
  value: string
  onChange: (productId: string) => void
  emptyLabel: string
  /** Include on-hand qty in the option label (stock entry). */
  showQty?: boolean
  required?: boolean
  placeholder?: string
}

function labelFor(p: Product, showQty: boolean) {
  const base = `#${p.sequenceNumber} ${p.name}`
  return showQty ? `${base} (${p.quantity})` : base
}

function matches(p: Product, q: string) {
  if (!q) return true
  const hay = `${p.name} ${p.sku} ${p.sequenceNumber}`.toLowerCase()
  return hay.includes(q)
}

export default function ProductSelect({
  id,
  products,
  value,
  onChange,
  emptyLabel,
  showQty = false,
  required,
  placeholder = 'Search name / SKU / #…',
}: Props) {
  const listId = useId()
  const rootRef = useRef<HTMLDivElement>(null)
  const inputRef = useRef<HTMLInputElement>(null)
  const [open, setOpen] = useState(false)
  const [query, setQuery] = useState('')
  const [highlight, setHighlight] = useState(0)

  const selected = useMemo(() => products.find((p) => p.id === value), [products, value])

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase()
    return products.filter((p) => matches(p, q)).slice(0, 80)
  }, [products, query])

  const options = useMemo(() => {
    const rows: Array<{ id: string; label: string }> = [{ id: '', label: emptyLabel }]
    for (const p of filtered) {
      rows.push({ id: p.id, label: labelFor(p, showQty) })
    }
    return rows
  }, [emptyLabel, filtered, showQty])

  useEffect(() => {
    if (!open) return
    function onDoc(e: MouseEvent) {
      if (!rootRef.current?.contains(e.target as Node)) setOpen(false)
    }
    document.addEventListener('mousedown', onDoc)
    return () => document.removeEventListener('mousedown', onDoc)
  }, [open])

  useEffect(() => {
    // Prefer the first real product when the user is typing a search.
    setHighlight(query.trim() && options.length > 1 ? 1 : 0)
  }, [query, open, options.length])

  function openList(seed = '') {
    setQuery(seed)
    setOpen(true)
    requestAnimationFrame(() => inputRef.current?.focus())
  }

  function pick(id: string) {
    onChange(id)
    setOpen(false)
    setQuery('')
  }

  function onKeyDown(e: KeyboardEvent) {
    if (!open) {
      if (e.key === 'ArrowDown' || e.key === 'Enter') {
        e.preventDefault()
        openList()
      }
      return
    }

    if (e.key === 'Escape') {
      e.preventDefault()
      setOpen(false)
      setQuery('')
      return
    }

    if (e.key === 'ArrowDown') {
      e.preventDefault()
      setHighlight((h) => Math.min(h + 1, options.length - 1))
      return
    }

    if (e.key === 'ArrowUp') {
      e.preventDefault()
      setHighlight((h) => Math.max(h - 1, 0))
      return
    }

    if (e.key === 'Enter') {
      e.preventDefault()
      const row = options[highlight]
      if (row) pick(row.id)
    }
  }

  return (
    <div ref={rootRef} className="relative">
      {!open ? (
        <button
          type="button"
          id={id}
          className="field text-left flex items-center gap-2 w-full"
          aria-haspopup="listbox"
          aria-expanded={false}
          aria-controls={listId}
          onClick={() => openList()}
          onKeyDown={onKeyDown}
        >
          <span className={`flex-1 truncate ${selected ? '' : 'text-(--muted)'}`}>
            {selected ? labelFor(selected, showQty) : emptyLabel}
          </span>
          <span className="text-(--muted) text-xs shrink-0" aria-hidden>
            ▾
          </span>
        </button>
      ) : (
        <input
          ref={inputRef}
          id={id}
          className="field"
          role="combobox"
          aria-expanded
          aria-controls={listId}
          aria-autocomplete="list"
          aria-required={required || undefined}
          placeholder={placeholder}
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onKeyDown={onKeyDown}
          autoComplete="off"
        />
      )}

      {open && (
        <ul
          id={listId}
          role="listbox"
          className="absolute z-30 left-0 right-0 mt-1 max-h-60 overflow-auto border border-(--line) bg-white shadow-md rounded"
        >
          {options.map((row, i) => {
            const active = i === highlight
            const chosen = row.id === value
            return (
              <li key={row.id || '__empty'} role="option" aria-selected={chosen}>
                <button
                  type="button"
                  className={`w-full text-left px-3 py-2 text-sm ${
                    active ? 'bg-(--accent)/10 text-(--accent)' : 'hover:bg-[#f2f5f8]'
                  } ${chosen && !active ? 'font-semibold' : ''}`}
                  onMouseEnter={() => setHighlight(i)}
                  onClick={() => pick(row.id)}
                >
                  {row.label}
                </button>
              </li>
            )
          })}
          {filtered.length === 0 && (
            <li className="px-3 py-2 text-sm text-(--muted)">No products match</li>
          )}
        </ul>
      )}
    </div>
  )
}
