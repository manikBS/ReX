import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'

export default defineConfig(async () => ({
  plugins: [react()],
  publicDir: 'public',
  /*server: {
    proxy: {
      '/api': {
        target: 'http://ec2-18-212-15-107.compute-1.amazonaws.com:8080', 
        changeOrigin: true,              
        secure: false,                   
      },
    },
  },*/
}));
