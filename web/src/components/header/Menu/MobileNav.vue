<script setup lang="ts">
import SettingsMenu from "@/components/Menu/SettingsMenu.vue";
import SettingsMenuItem from "@/components/Menu/SettingsMenuItem.vue";
import { menuList, handleMenuClick, menuName } from './index'
</script>

<template>
    <!-- 保留原来的设置菜单（当前页名 + 汉堡 + 展开动画），
        尺寸由 SettingsMenu / SettingsMenuItem 按新顶栏（32 / 24px）收紧。 -->
    <SettingsMenu style="width: 50px;">
        <template #title>{{ menuName }}</template>
        <template #default="{ isOpen }">
            <SettingsMenuItem v-for="(value, index) in menuList" :key="value.path" :index="index" :isOpen="isOpen"
                @click="handleMenuClick(value.path)">
                {{ value.name }}
            </SettingsMenuItem>
        </template>
    </SettingsMenu>
</template>
<style lang="scss"></style>
