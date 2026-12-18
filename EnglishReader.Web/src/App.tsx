import { useState } from 'react'
import Study from './pages/Study'
import Practice from './pages/Practice'

type Tab = 'study' | 'practice'

export default function App() {
  const [tab, setTab] = useState<Tab>('study')
  const link = (t: Tab, label: string) => (
    <a
      href="#"
      className={`nav-link${tab === t ? ' active' : ''}`}
      aria-current={tab === t ? 'page' : undefined}
      onClick={(e) => {
        e.preventDefault()
        setTab(t)
      }}
    >
      {label}
    </a>
  )

  return (
    <>
      <header className="header">
        <div className="container header-in">
          <div className="logo">Словник</div>
          <nav className="nav">
            {link('study', 'Вивчення')}
            {link('practice', 'Практика')}
          </nav>
        </div>
      </header>
      <main className="container main">{tab === 'study' ? <Study /> : <Practice />}</main>
    </>
  )
}
