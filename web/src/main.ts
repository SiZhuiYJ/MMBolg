import { createApp } from 'vue'
import './style.css'
import App from './App.vue'
// 路由管理 - Vue Router
import router from "./routers";
const app = createApp(App)
// 注册Vue Router路由系统
app.use(router);

app.mount('#app')      
