import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api/farmer-admin': {
        target: 'https://localhost:7001',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/farmer-admin/, '/api')
      },
      '/api/supplier-admin': {
        target: 'https://localhost:7011',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/supplier-admin/, '/api')
      },
      '/api/officer-admin': {
        target: 'https://localhost:7021',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/officer-admin/, '/api')
      },
      '/api/farmer': {
        target: 'https://localhost:7001',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/farmer/, '/api')
      },
      '/api/supplier': {
        target: 'https://localhost:7011',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/supplier/, '/api')
      },
      '/api/officer': {
        target: 'https://localhost:7021',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/officer/, '/api')
      },
      '/api/admin': {
        target: 'https://localhost:7031',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/admin/, '/api')
      },
      '/api/gateway': {
        target: 'https://localhost:7041',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/api\/gateway/, '/api')
      }
    }
  }
});
