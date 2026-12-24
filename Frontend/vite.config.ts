import path from 'node:path'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      '@': path.resolve(import.meta.dirname, './src'),
    },
  },
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5177',
        changeOrigin: false,
      },
    },
  },
  build: {
    rolldownOptions: {
      output: {
        codeSplitting: {
          groups: [
            {
              name: 'react-core',
              test: /node_modules[\\/](react|react-dom|react-router|scheduler)[\\/]/,
              priority: 30,
            },
            {
              name: 'state-data',
              test: /node_modules[\\/](@reduxjs|react-redux|@tanstack|axios|redux|immer|reselect|use-sync-external-store)[\\/]/,
              priority: 20,
            },
            {
              name: 'i18n',
              test: /node_modules[\\/](i18next|react-i18next|@formatjs|intl-messageformat|html-parse-stringify)[\\/]/,
              priority: 15,
            },
            {
              name: 'ui-forms',
              test: /node_modules[\\/](framer-motion|motion-dom|motion-utils|sonner|radix-ui|@radix-ui|react-icons|formik|yup|property-expr|tiny-warning|toposort|deepmerge|clsx|tailwind-merge)[\\/]/,
              priority: 10,
            },
            {
              name: 'vendor',
              test: /node_modules/,
              priority: 1,
            },
          ],
        },
      },
    },
  },
})
