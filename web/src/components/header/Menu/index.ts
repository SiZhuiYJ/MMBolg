import { ref, computed } from "vue";
import router from "@/routers/index";

// 导航列表
export const menuList = ref([
    { name: "首页", path: "/home" },
    { name: "博客", path: "/blog" },
    { name: "文章", path: "/articles" },
    { name: "归档", path: "/archives" },
    { name: "友链", path: "/links" },
    { name: "关于", path: "/about" },
]);

// 导航
export const handleMenuClick = (path: string) => {
    router.push(path);
};

// 下拉按钮上显示当前子页名称
export const menuName = computed(() => {
    const currentPath = router.currentRoute.value.path;
    const currentMenu = menuList.value.find((menu) => menu.path === currentPath);
    return currentMenu ? currentMenu.name : menuList.value[0].name;
});

// 下拉按钮上显示当前子页名称
export const isActive = (path: string) => {
    const currentPath = router.currentRoute.value.path;
    return currentPath === path;
};

