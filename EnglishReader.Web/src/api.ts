export interface Word {
  id: number
  word: string
  translate: string[]
  englishSentences: string
  ukrainianSentences: string
  transcription: string
  isPracticed: boolean
  dateAdded: string // yyyy-MM-dd
}

export interface WordsQuery {
  dateFrom?: string
  dateTo?: string
  addedToday?: boolean
  addedYesterday?: boolean
  isPracticed?: boolean
}

const PAGE_SIZE = 100 // максимум, який дозволяє бекенд

async function check(res: Response) {
  if (!res.ok) throw new Error(`${res.status} ${await res.text()}`)
  return res
}

// Бекенд віддає слова сторінками, тож збираємо всі сторінки підряд
export async function getWords(query: WordsQuery = {}): Promise<Word[]> {
  const all: Word[] = []
  for (let page = 1; ; page++) {
    const params = new URLSearchParams({ page: String(page), pageSize: String(PAGE_SIZE) })
    for (const [k, v] of Object.entries(query)) {
      if (v !== undefined && v !== false) params.set(k, String(v))
    }
    const res = await check(await fetch(`/api/vocabulary?${params}`))
    const chunk: Word[] = await res.json()
    all.push(...chunk)
    if (chunk.length < PAGE_SIZE) return all
  }
}

// Синхронізація слів з Anki (через AnkiConnect на бекенді)
export async function syncWithAnki(): Promise<string> {
  const res = await check(await fetch('/api/vocabulary', { method: 'POST' }))
  return res.text()
}

// Перемикає IsPracticed слова
export async function togglePracticed(id: number): Promise<{ id: number; isPracticed: boolean }> {
  const res = await check(await fetch(`/api/practiced/${id}`, { method: 'POST' }))
  return res.json()
}
