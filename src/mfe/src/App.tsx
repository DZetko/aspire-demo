import { useEffect, useState } from 'react'
import './App.css'

type Greeting = { id: number; value: string }
type GreetingsResponse = { env: string; items: Greeting[] }

function App() {
  const [data, setData] = useState<GreetingsResponse>()
  const [error, setError] = useState<string>()
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const base = import.meta.env.VITE_API_URL ?? ''
    fetch(`${base}/greetings`)
      .then(r => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`)
        return r.json() as Promise<GreetingsResponse>
      })
      .then(setData)
      .catch(e => setError(String(e)))
      .finally(() => setLoading(false))
  }, [])

  return (
    <main style={{ fontFamily: 'system-ui, sans-serif', padding: 24 }}>
      <h1>Greetings from {data?.env.toUpperCase() ?? '…'}</h1>
      {loading && <p>Loading…</p>}
      {error && <pre style={{ color: 'crimson' }}>{error}</pre>}
      <ul>
        {data?.items.map(g => (
          <li key={g.id}>{g.value}</li>
        ))}
      </ul>
    </main>
  )
}

export default App
