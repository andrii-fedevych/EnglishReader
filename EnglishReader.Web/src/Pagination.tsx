interface Props {
  page: number
  pageSize: number
  total: number
  onPage: (page: number) => void
  onPageSize: (size: number) => void
}

const SIZES = [20, 50, 100]

export default function Pagination({ page, pageSize, total, onPage, onPageSize }: Props) {
  const pages = Math.max(1, Math.ceil(total / pageSize))
  const from = total === 0 ? 0 : (page - 1) * pageSize + 1
  const to = Math.min(page * pageSize, total)

  return (
    <div className="pager">
      <span className="muted">{from}–{to} з {total}</span>
      <label className="pager-size">На сторінці
        <select value={pageSize} onChange={(e) => onPageSize(Number(e.target.value))}>
          {SIZES.map((s) => <option key={s} value={s}>{s}</option>)}
        </select>
      </label>
      <div className="row gap8">
        <button className="btn" disabled={page <= 1} onClick={() => onPage(1)} aria-label="Перша сторінка">«</button>
        <button className="btn" disabled={page <= 1} onClick={() => onPage(page - 1)}>Назад</button>
        <span className="pager-info">{page} / {pages}</span>
        <button className="btn" disabled={page >= pages} onClick={() => onPage(page + 1)}>Далі</button>
        <button className="btn" disabled={page >= pages} onClick={() => onPage(pages)} aria-label="Остання сторінка">»</button>
      </div>
    </div>
  )
}
