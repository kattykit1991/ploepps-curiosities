import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'

// Das #root aus index.html ist der Startpunkt für React. ! ist hier die TypeScript-Zusage, dass der Knoten existiert.
// StrictMode kann im Dev-Modus Render und Effects extra anstoßen. So fallen Seiteneffekte früher auf.
createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
