<script setup lang="ts">
import { menuList, handleMenuClick, isActive } from './index'
import { useRoute } from 'vue-router'
// 判断当前路由的根路由
const route = useRoute()
const activeMenu = (path: string) => {
    const rootSegment = '/' + route.path.split('/')[1]
    console.log('rootSegment', rootSegment)
    return path === rootSegment
}
</script>

<template>
    <ul class="list">
        <li v-for="(value, index) in menuList" :key="value.path" :index="index" @click="handleMenuClick(value.path)"
            :class="{ 'is-active': activeMenu(value.path) }">
            {{ value.name }}</li>
    </ul>
</template>
<style scoped lang="scss">
ul {
    display: flex;
    align-items: center;
    flex-direction: row;
    list-style-type: none;
    height: var(--control-size);
    gap: 10px;
    // background-color: var(--bg);
    // border-radius: calc(var(--control-size) * .25);
    border-block: 2px solid rgba(234, 76, 137, 0.4);
    padding: 0 2.5px;
    transition: .3s ease;
    margin-right: 5px;

    li {
        padding: 5px;
    }

    .is-active {
        color: var(--text-strong);
        box-shadow: 0 0 0 2px rgb(234 76 137 / 10%);
        border: 2px solid rgba(234, 76, 137, 0.4);
        background-color: var(--theme-color);
        border-radius: 7px;
        font-weight: 700;
    }
}
</style>
