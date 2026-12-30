// 全局默认配置项

// 接口地址
export const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL || "").replace(/\/+$/, "");

//网页名称
export const APP_TITLE = import.meta.env.VITE_APP_TITLE;

// 路由模式[哈希模式 AND WEB模式 [hash | history, 这两个模式是固定死的，不能乱改值]
export const ROUTER_MODE = 'history'

// 首页地址[默认]
export const HOME_URL: string = "/home";

// pinia仓库前缀
export const CACHE_PREFIX: string = "MM-";

// Svg本地图片使用 - 开头才会生效
export const SVG_PREFIX: string = "mm-";

// 默认主题颜色（--theme-color / --accent-color / 日夜间切换波纹）
export const DEFAULT_THEME: string = "#e3c0df";