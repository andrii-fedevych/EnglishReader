import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// /api проксується на бекенд, тому CORS налаштовувати не потрібно
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: { '/api': 'http://localhost:5051' },
  },
})
