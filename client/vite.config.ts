import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// If deploying to GitHub Pages under /<repo>/, set base to '/<repo>/'.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api": "http://localhost:5000" // ✅ proxy API calls to .NET backend
    }
  }
})