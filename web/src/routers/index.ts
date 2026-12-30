import { createRouter, createWebHashHistory, createWebHistory, } from "vue-router";
import { staticRouter, errorRouter } from "@/routers/modules/staticRouter";
import type { RouteLocationNormalized } from "vue-router";
import { ROUTER_MODE } from "@/config/index";
// 路由访问两种模式：带#号的哈希模式，正常路径的web模式。
const routerMode: any = {
    hash: () => createWebHashHistory(),
    history: () => createWebHistory(),
};

// 创建路由器对象
const router = createRouter({
    // 路由模式hash或者默认不带#
    history: routerMode[ROUTER_MODE](),
    routes: [
        ...staticRouter,
        ...errorRouter,
    ],
    strict: false,
    // 滚动行为
    scrollBehavior() {
        return {
            left: 0,
            top: 0,
        };
    },
});

/**
 * @description 前置路由
 * */
router.beforeEach(
    async (
        to: RouteLocationNormalized,
        from: RouteLocationNormalized,
    ) => {
        // 1、NProgress 开始
        // nprogress.start();


        return true
    },
);

/**
 * @description 后置路由
 */
// @ts-ignore
router.afterEach((
    to: RouteLocationNormalized,
    from: RouteLocationNormalized
) => {

    // 结束全屏动画
    // nprogress.done();
},
);

export default router;