import { useState, type SubmitEvent } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { getErrorMessage } from '../api/client'
import { settingsApi } from '../api/endpoints'
import type { StoreSettings } from '../types'

export default function SettingsPage() {
  const qc = useQueryClient()
  const { data, isLoading, isError } = useQuery({
    queryKey: ['store-settings'],
    queryFn: settingsApi.store,
  })

  const [draft, setDraft] = useState<StoreSettings | null>(null)
  const [msg, setMsg] = useState('')
  const [err, setErr] = useState('')
  const form = draft ?? data

  function patch(partial: Partial<StoreSettings>) {
    if (!form) return
    setDraft({ ...form, ...partial })
  }

  const save = useMutation({
    mutationFn: (payload: StoreSettings) => settingsApi.updateStore(payload),
    onSuccess: (s) => {
      qc.setQueryData(['store-settings'], s)
      setDraft(null)
      setMsg('Settings saved')
      setErr('')
    },
    onError: (e) => {
      setErr(getErrorMessage(e))
      setMsg('')
    },
  })

  function onSubmit(e: SubmitEvent) {
    e.preventDefault()
    if (!form) return
    save.mutate({ ...form, vatPercent: Number(form.vatPercent) || 0 })
  }

  if (isLoading) return <p className="p-4">Loading…</p>
  if (isError || !form) return <p className="p-4 text-(--danger)">Failed to load settings.</p>

  return (
    <div className="page max-w-xl space-y-3">
      <div>
        <h2 className="text-xl font-bold">Settings</h2>
        <p className="text-sm text-(--muted)">
          Store identity, currency, and how VAT is applied at the register
        </p>
      </div>

      <form onSubmit={onSubmit} className="panel p-4 space-y-3">
        <div>
          <label className="field-label" htmlFor="set-name">Store name</label>
          <input id="set-name" className="field" value={form.name} onChange={(e) => patch({ name: e.target.value })} required />
        </div>
        <div>
          <label className="field-label" htmlFor="set-address">Address</label>
          <input id="set-address" className="field" value={form.address} onChange={(e) => patch({ address: e.target.value })} />
        </div>
        <div>
          <label className="field-label" htmlFor="set-phone">Phone</label>
          <input id="set-phone" className="field" value={form.phone} onChange={(e) => patch({ phone: e.target.value })} />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="field-label" htmlFor="set-currency">Currency</label>
            <input
              id="set-currency"
              className="field mono uppercase"
              maxLength={8}
              value={form.currency}
              onChange={(e) => patch({ currency: e.target.value.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="field-label" htmlFor="set-vat">VAT / tax %</label>
            <input
              id="set-vat"
              type="number"
              min={0}
              max={100}
              step={0.01}
              className="field mono"
              value={form.vatPercent}
              onChange={(e) => patch({ vatPercent: Number(e.target.value) || 0 })}
            />
          </div>
        </div>

        <div>
          <div className="field-label">Tax calculation</div>
          <div className="flex flex-col gap-2">
            <label className="flex gap-2 items-start border border-(--line) rounded p-3 cursor-pointer has-[:checked]:border-(--accent)">
              <input
                type="radio"
                name="taxMode"
                className="mt-1"
                checked={form.taxMode === 'Exclusive'}
                onChange={() => patch({ taxMode: 'Exclusive' })}
              />
              <span>
                <span className="font-medium block">Exclusive — add VAT on sale</span>
                <span className="text-xs text-(--muted)">
                  Shelf price is net. Register adds VAT% to the bill.
                </span>
              </span>
            </label>
            <label className="flex gap-2 items-start border border-(--line) rounded p-3 cursor-pointer has-[:checked]:border-(--accent)">
              <input
                type="radio"
                name="taxMode"
                className="mt-1"
                checked={form.taxMode === 'Inclusive'}
                onChange={() => patch({ taxMode: 'Inclusive' })}
              />
              <span>
                <span className="font-medium block">Inclusive — tax already in price</span>
                <span className="text-xs text-(--muted)">
                  Product prices include VAT. Charge the shelf total; VAT is only shown on the slip.
                </span>
              </span>
            </label>
          </div>
        </div>

        {(msg || err) && (
          <div className={`text-sm ${err ? 'toast-err' : 'toast-ok'}`}>{err || msg}</div>
        )}

        <button type="submit" className="btn btn-primary" disabled={save.isPending}>
          {save.isPending ? 'Saving…' : 'Save settings'}
        </button>
      </form>
    </div>
  )
}
