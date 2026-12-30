import type { RouteRecordRaw } from "vue-router";
import { HOME_URL } from "@/config/index";

/**
 * staticRouter[静态路由]
 */
export const staticRouter: RouteRecordRaw[] = [
  {
    path: "/",
    redirect: HOME_URL,
  },
  {
    path: "/home",
    name: "home",
    component: () => import("@/views/home/index.vue"),
  },

  {
    path: "/blog",
    name: "blog",
    component: () => import("@/views/blog/index.vue"),
  },
  {
    path: "/blog/:postId",
    name: "blogDetail",
    component: () => import("@/views/blog/blogPostDetail.vue"),
  },
];

/**
 * errorRouter (错误页面路由)
 */
export const errorRouter = [
  {
    path: "/404",
    name: "404",
    component: () => import("@/views/error/404.vue"),
  },
  // 找不到path将跳转404页面
  {
    path: "/:pathMatch(.*)*",
    component: () => import("@/views/error/404.vue"),
  },
];
