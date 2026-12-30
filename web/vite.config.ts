import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'
// 引入路径别名解析插件
import path from "path";
// 定义路径别名函数（简化配置，避免重复书写）
const resolve = (dir: string) => path.resolve(__dirname, dir);
// https://vite.dev/config/
export default defineConfig({
  devtools: {
    enabled: true, // 启用 DevTools
    // Remove this `apply` property to enable devtools for build as well
    apply: 'serve',
  },
  plugins: [vue()],
  // 开发服务器配置
  server: {
    headers: {
      "Cross-Origin-Opener-Policy": "same-origin", // 保护你的源站点免受攻击
      "Cross-Origin-Embedder-Policy": "require-corp", // 保护受害者免受你的源站点的影响
    },
    host: '0.0.0.0', // 设置服务器监听所有网络接口
  },
  /* ========================== 路径别名配置（工程化必备） ========================== */
  resolve: {
    // 路径别名（解决长相对路径问题，与 tsconfig.json 保持一致）
    alias: {
      '@': resolve('src'), // 核心别名：@ 指向 src 根目录（标准）
      '@/components': resolve('src/components'), // 组件目录
      '@/utils': resolve('src/utils'), // 工具函数目录
      '@/api': resolve('src/api'), // 接口请求目录
      '@/types': resolve('src/types'), // TypeScript 类型声明目录
      '@/assets': resolve('src/assets'), // 静态资源目录
      '@/store': resolve('src/store'), // 状态管理目录（Pinia）
      '@/router': resolve('src/router'), // 路由目录
    },
    // 省略文件后缀（简化导入，常用配置）
    extensions: ['.ts', '.tsx', '.vue', '.js', '.jsx', '.json', '.scss'],
  },
})
