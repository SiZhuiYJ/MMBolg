<script setup lang="ts">
import topbar from './components/header/topbar.vue';
import { ref, useTemplateRef, onMounted, onUnmounted, nextTick } from 'vue'
</script>

<template>
    <main class="main">
        <router-view />
    </main>
    <footer class="footer">

    </footer>
    <header class="header" ref="headerRef">
        <topbar />
    </header>
</template>

<style scoped>
.header,
.main,
.footer {
    width: 100%;
}

.header {
    --inset-x: calc((1 - var(--hero-progress, 1)) * 10px);
    --inset-y: calc((1 - var(--hero-progress, 1)) * 20px);
    --inset-w: calc((1 - var(--hero-progress, 1)) * 1px);
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    height: var(--header-h);
    top: var(--inset-x);
    left: var(--inset-y);
    right: var(--inset-y);
    width: calc(100% - var(--inset-y) * 2);
    /* ★ 动画这个变量 */

    /* 玻璃背景层：绝对定位，左右由变量控制 */
    isolation: isolate;
    border-radius: var(--inset-x);
}

/* 建立层叠上下文，让伪元素 z-index 可控 */
.header::before {
    content: '';
    position: absolute;
    height: var(--header-h);
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 10001;
    border-radius: var(--inset-x);
    pointer-events: none;
    /* 背景不挡交互 */

    background:
        linear-gradient(135deg,
            rgba(255, 255, 255, .16) 0%,
            rgba(255, 255, 255, .08) 45%,
            rgba(255, 255, 255, .02) 100%),
        color-mix(in srgb, var(--bg) 25%, transparent);
    border: var(--inset-w) solid color-mix(in srgb, var(--text) 14%, transparent);
    box-shadow:
        0 24px 60px rgba(2, 6, 23, .28),
        0 8px 20px rgba(2, 6, 23, .14),
        0 24px 70px rgba(227, 192, 223, 0.24),
        0 12px 30px rgba(17, 24, 39, 0.14),
        inset 0 1px 0 rgba(255, 255, 255, .32);
    backdrop-filter: blur(9px) saturate(85%);
    -webkit-backdrop-filter: blur(9px) saturate(85%);
}

/* 内容层：压在背景之上，不受背景缩进影响 */
.header>* {
    position: relative;
    z-index: 10002;
}

.main {
    /* margin-top: var(--header-h); */
}

.footer {
    height: 400px;
    background-color: #000;
}
</style>
