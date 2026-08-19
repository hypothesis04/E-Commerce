import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Proxy giúp Frontend gọi "/api/..." sẽ tự chuyển tiếp sang Backend .NET
    // Dùng HTTPS vì backend có app.UseHttpsRedirection()
    proxy: {
      '/api': {
        target: 'https://localhost:51628',
        changeOrigin: true,
        secure: false, // chấp nhận self-signed cert của .NET dev
      },
      '/images': {
        target: 'https://localhost:51628',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
