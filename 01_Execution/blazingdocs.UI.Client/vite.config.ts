import { defineConfig } from 'vite'

export default defineConfig({
  server: { proxy: { '/api': 'http://127.0.0.1:5000' } },
  build: { outDir: '../blazingdocs.UI.Server/wwwroot/client', emptyOutDir: true },
  base: '/client/',
})
