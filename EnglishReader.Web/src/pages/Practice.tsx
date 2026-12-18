import { useEffect, useMemo, useRef, useState } from 'react'
import Pagination from '../Pagination'
import { getWords, togglePracticed, type Word, type WordsQuery } from '../api'

type Day = 'all' | 'today' | 'yesterday'
const DAYS: { key: Day; label: string }[] = [
  { key: 'all', label: 'Усі' },
  { key: 'today', label: 'Сьогодні' },
  { key: 'yesterday', label: 'Вчора' },
]

export default function Practice() {
  const [words, setWords] = useState<Word[]>([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [day, setDay] = useState<Day>('all')
  const [date, setDate] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [peek, setPeek] = useState<number | null>(null)
  // таймери прибирання пройдених слів із таблиці (id слова → id таймера)
  const timers = useRef(new Map<number, number>())
  useEffect(() => () => timers.current.forEach(clearTimeout), [])

  useEffect(() => {
    // у практиці лише слова, які сьогодні треба повторити (IsPracticed = true)
    const q: WordsQuery = { isPracticed: true }
    if (day === 'today') q.addedToday = true
    if (day === 'yesterday') q.addedYesterday = true
    if (date) { q.dateFrom = date; q.dateTo = date }
    setLoading(true)
    setError('')
    getWords(q)
      .then(setWords)
      .catch((e) => setError(String(e.message ?? e)))
      .finally(() => setLoading(false))
  }, [day, date])

  const rows = useMemo(() => {
    const f = from ? Number(from) : 1
    const t = to ? Number(to) : Infinity
    return words.map((w, i) => ({ ...w, n: i + 1 })).filter((r) => r.n >= f && r.n <= t)
  }, [words, from, to])

  const pageRows = rows.slice((page - 1) * pageSize, page * pageSize)
  const lastPage = Math.max(1, Math.ceil(rows.length / pageSize))
  useEffect(() => { if (page > lastPage) setPage(lastPage) }, [page, lastPage])
  useEffect(() => { setPage(1) }, [day, date, from, to, pageSize])

  const due = words.filter((w) => w.isPracticed).length

  // «Пройдено»: бекенд перемикає IsPracticed. Пройдене слово ще HIDE_AFTER мс
  // лишається сірим (можна зняти галочку), а потім зникає з таблиці.
  // Зі знятою галочкою слово лишається в таблиці.
  const HIDE_AFTER = 2500
  const toggle = async (id: number) => {
    try {
      const res = await togglePracticed(id)
      setWords((ws) => ws.map((w) => (w.id === id ? { ...w, isPracticed: res.isPracticed } : w)))

      clearTimeout(timers.current.get(id))
      timers.current.delete(id)
      if (!res.isPracticed) {
        timers.current.set(id, window.setTimeout(() => {
          timers.current.delete(id)
          setWords((ws) => ws.filter((w) => w.id !== id))
        }, HIDE_AFTER))
      }
    } catch (e) {
      setError(String((e as Error).message))
    }
  }

  return (
    <>
      <div className="row baseline gap12 wrap">
        <h1>Практика</h1>
        <span className="due">Потрібно повторити: {due}</span>
      </div>

      <div className="filters">
        <div className="seg" role="group" aria-label="Коли додано">
          {DAYS.map((t) => (
            <button key={t.key} aria-pressed={day === t.key} className={day === t.key ? 'on' : ''}
              onClick={() => { setDay(t.key); setDate('') }}>{t.label}</button>
          ))}
        </div>
        <label className="field">Дата додавання
          <input type="date" value={date} onChange={(e) => { setDate(e.target.value); setDay('all') }} />
        </label>
        <div className="row end gap8">
          <label className="field">Номер від
            <input type="number" min={1} className="num" value={from} onChange={(e) => setFrom(e.target.value)} />
          </label>
          <label className="field">до
            <input type="number" min={1} className="num" value={to} onChange={(e) => setTo(e.target.value)} />
          </label>
        </div>
      </div>

      <div className="card">
        <table className="t">
          <thead>
            <tr>
              <th style={{ width: '8%' }}>№</th>
              <th style={{ width: '72%' }}>Переклад (наведи, щоб побачити слово)</th>
              <th style={{ width: '20%' }}>Пройдено</th>
            </tr>
          </thead>
          <tbody>
            {pageRows.map((r) => (
              <tr key={r.id} className={r.isPracticed ? '' : 'done'}>
                <td className="muted">{r.n}</td>
                <th scope="row" className="normal">
                  <button className="peek" onMouseEnter={() => setPeek(r.id)} onMouseLeave={() => setPeek(null)}
                    onFocus={() => setPeek(r.id)} onBlur={() => setPeek(null)} onClick={() => setPeek(r.id)}>
                    <span className="tr">{r.translate.join(' / ')}</span>
                    {peek === r.id && <span className="tag">{r.word}</span>}
                  </button>
                </th>
                <td>
                  <label className="check big">
                    <input type="checkbox" checked={!r.isPracticed} onChange={() => toggle(r.id)}
                      aria-label={`Пройдено: ${r.translate.join(' / ')}`} />
                  </label>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {loading && <p className="empty">Завантаження…</p>}
        {error && <p className="empty err">Помилка: {error}</p>}
        {!loading && !error && rows.length === 0 && (
          <p className="empty">За цими фільтрами слів немає. Обери «Усі» або зміни номери.</p>
        )}
      </div>
      <Pagination page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={setPageSize} />
    </>
  )
}
