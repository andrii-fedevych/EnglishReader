import { useEffect, useMemo, useState } from 'react'
import Pagination from '../Pagination'
import { getWords, syncWithAnki, togglePracticed, type Word, type WordsQuery } from '../api'

type Quick = 'all' | 'today' | 'yesterday'
const QUICK: { key: Quick; label: string }[] = [
  { key: 'all', label: 'Усі' },
  { key: 'today', label: 'Сьогодні' },
  { key: 'yesterday', label: 'Вчора' },
]

const COLS = [
  { key: 'word', label: 'Слово' },
  { key: 'tr', label: 'Переклад' },
  { key: 'ipa', label: 'Транскрипція' },
  { key: 'ua', label: 'Речення (укр)' },
  { key: 'en', label: 'Речення (англ)' },
  { key: 'date', label: 'Додано' },
  { key: 'practice', label: 'Практика' },
] as const
type ColKey = (typeof COLS)[number]['key']

const fmt = (iso: string) => iso.split('-').reverse().join('.')

// підсвічує жовтим збіг із пошуком (без урахування регістру)
function highlight(text: string, search: string) {
  const q = search.trim()
  if (!q) return text
  const i = text.toLowerCase().indexOf(q.toLowerCase())
  if (i < 0) return text
  return (
    <>
      {text.slice(0, i)}
      <mark className="hl">{text.slice(i, i + q.length)}</mark>
      {text.slice(i + q.length)}
    </>
  )
}

export default function Study() {
  const [words, setWords] = useState<Word[]>([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [quick, setQuick] = useState<Quick>('all')
  const [date, setDate] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [search, setSearch] = useState('')
  const [desc, setDesc] = useState(true)
  const [shown, setShown] = useState<Record<ColKey, boolean>>({
    word: true, tr: true, ipa: true, ua: true, en: true, date: true, practice: true,
  })
  const [syncMsg, setSyncMsg] = useState('')
  const [syncing, setSyncing] = useState(false)
  const [reload, setReload] = useState(0)

  useEffect(() => {
    const q: WordsQuery = {}
    if (quick === 'today') q.addedToday = true
    if (quick === 'yesterday') q.addedYesterday = true
    if (date) { q.dateFrom = date; q.dateTo = date }
    setLoading(true)
    setError('')
    getWords(q)
      .then(setWords)
      .catch((e) => setError(String(e.message ?? e)))
      .finally(() => setLoading(false))
  }, [quick, date, reload])

  // № — порядковий номер у списку (за датою додавання, найновіші першими)
  const rows = useMemo(() => {
    const sorted = [...words].sort((a, b) => a.dateAdded.localeCompare(b.dateAdded) * (desc ? -1 : 1) || a.id - b.id)
    const f = from ? Number(from) : 1
    const t = to ? Number(to) : Infinity
    // пошук лише за словом, без урахування регістру
    const q = search.trim().toLowerCase()
    const match = (w: Word) => !q || w.word.toLowerCase().includes(q)
    return sorted
      .map((w, i) => ({ ...w, n: i + 1 }))
      .filter((r) => r.n >= f && r.n <= t && match(r))
  }, [words, desc, from, to, search])

  const pageRows = rows.slice((page - 1) * pageSize, page * pageSize)
  const lastPage = Math.max(1, Math.ceil(rows.length / pageSize))
  useEffect(() => { if (page > lastPage) setPage(lastPage) }, [page, lastPage])
  useEffect(() => { setPage(1) }, [quick, date, from, to, search, desc, pageSize])

  const filtered = quick !== 'all' || date || from || to || search
  const reset = () => { setQuick('all'); setDate(''); setFrom(''); setTo(''); setSearch('') }

  // додає слово в практику (або прибирає): бекенд перемикає IsPracticed за id
  const toggleWord = async (id: number) => {
    try {
      const res = await togglePracticed(id)
      setWords((ws) => ws.map((w) => (w.id === id ? { ...w, isPracticed: res.isPracticed } : w)))
    } catch (e) {
      setError(String((e as Error).message))
    }
  }

  const sync = async () => {
    setSyncing(true)
    setSyncMsg('')
    try {
      setSyncMsg(await syncWithAnki())
      setReload((r) => r + 1)
    } catch (e) {
      setSyncMsg('Помилка: ' + (e as Error).message)
    } finally {
      setSyncing(false)
    }
  }

  return (
    <>
      <div className="row between">
        <div className="row baseline gap12">
          <h1>Вивчення</h1>
          <span className="muted">Показано слів: {rows.length}</span>
        </div>
        <button className="btn" onClick={sync} disabled={syncing}>
          {syncing ? 'Синхронізація…' : 'Синхронізувати з Anki'}
        </button>
      </div>
      {syncMsg && <p className="notice">{syncMsg}</p>}

      <div className="filters">
        <label className="field search">Пошук
          <input type="text" value={search} onChange={(e) => setSearch(e.target.value)} />
        </label>
        <div className="seg" role="group" aria-label="Швидкий фільтр">
          {QUICK.map((t) => (
            <button key={t.key} aria-pressed={quick === t.key} className={quick === t.key ? 'on' : ''}
              onClick={() => { setQuick(t.key); setDate('') }}>{t.label}</button>
          ))}
        </div>
        <label className="field">Дата додавання
          <input type="date" value={date} onChange={(e) => { setDate(e.target.value); setQuick('all') }} />
        </label>
        <div className="row end gap8">
          <label className="field">Номер від
            <input type="number" min={1} className="num" value={from} onChange={(e) => setFrom(e.target.value)} />
          </label>
          <label className="field">до
            <input type="number" min={1} className="num" value={to} onChange={(e) => setTo(e.target.value)} />
          </label>
        </div>
        {filtered && <button className="link" onClick={reset}>Скинути фільтри</button>}
      </div>

      <fieldset className="cols">
        <legend>Стовпці</legend>
        {COLS.map((c) => (
          <label key={c.key} className="check">
            <input type="checkbox" checked={shown[c.key]}
              onChange={() => setShown((s) => ({ ...s, [c.key]: !s[c.key] }))} />
            {c.label}
          </label>
        ))}
      </fieldset>

      <div className="card">
        <table className="t">
          <thead>
            <tr>
              <th style={{ width: '5%' }}>№</th>
              {shown.word && <th style={{ width: '11%' }}>Слово</th>}
              {shown.tr && <th style={{ width: '15%' }}>Переклад</th>}
              {shown.ipa && <th style={{ width: '12%' }}>Транскрипція</th>}
              {shown.ua && <th style={{ width: '17%' }}>Речення (укр)</th>}
              {shown.en && <th style={{ width: '17%' }}>Речення (англ)</th>}
              {shown.date && (
                <th style={{ width: '10%' }}>
                  <button className="sort" onClick={() => setDesc((d) => !d)}>Додано {desc ? '↓' : '↑'}</button>
                </th>
              )}
              {shown.practice && <th style={{ width: '13%' }}>Практика</th>}
            </tr>
          </thead>
          <tbody>
            {pageRows.map((r) => (
              <tr key={r.id}>
                <td className="muted">{r.n}</td>
                {shown.word && <th scope="row" className="bold">{highlight(r.word, search)}</th>}
                {shown.tr && <td>{r.translate.join(' / ')}</td>}
                {shown.ipa && <td className="muted">{r.transcription}</td>}
                {shown.ua && <td>{r.ukrainianSentences}</td>}
                {shown.en && <td>{r.englishSentences}</td>}
                {shown.date && <td className="muted nowrap">{fmt(r.dateAdded)}</td>}
                {shown.practice && <td>
                  <button
                    className={`btn small${r.isPracticed ? ' active' : ''}`}
                    aria-pressed={r.isPracticed}
                    title={r.isPracticed ? 'Прибрати з практики' : 'Додати в практику'}
                    onClick={() => toggleWord(r.id)}
                  >
                    {r.isPracticed ? '✓ В практиці' : '+ В практику'}
                  </button>
                </td>}
              </tr>
            ))}
          </tbody>
        </table>
        {loading && <p className="empty">Завантаження…</p>}
        {error && <p className="empty err">Не вдалося завантажити слова: {error}</p>}
        {!loading && !error && rows.length === 0 && (
          <p className="empty">За цими фільтрами слів немає. Зміни пошук, дату або номери.</p>
        )}
      </div>
      <Pagination page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={setPageSize} />
    </>
  )
}
