<script setup lang="ts">
import { ref, onMounted } from 'vue'
import searchInput from '@/components/searchInput/index.vue'
import logoLight from '@/assets/header-logo-light.webp'
import MobileNav from './Menu/MobileNav.vue';
import DesktopNav from './Menu/DesktopNav.vue';
const search = ref<string>('喜欢摸鱼不就是猫娘喵')


const handleSubmit = () => {
    console.log(search.value)
}
onMounted(() => {
    console.log(search.value)
})

</script>

<template>
    <div class="topbar">
        <div class="title">
            <span class="logo"></span>
            <img class="name" :src="logoLight" alt="">
            <!-- <text class="name">猫咪记事簿</text> -->
        </div>

        <DesktopNav class="desktop-nav" />

        <div class="right">
            <div class="search">
                <searchInput v-model="search" placeholder='搜一搜' @enter="handleSubmit" />
            </div>
            <MobileNav class="mobile-nav" />
        </div>
    </div>
</template>
<style scoped lang="scss">
.topbar {
    --inset-x: calc((1 - var(--hero-progress, 1)) * 10px);
    z-index: 10002;
    height: 100%;
    width: 100%;
    display: flex;
    align-items: center;
    flex-direction: row;
    justify-content: space-between;

    .title {
        margin: 0 10px;
        display: flex;
        align-items: center;
        flex-direction: row;
        gap: 10px;

        .logo {
            border-radius: calc(var(--inset-x) - 5px);
            background-color: var(--bg);
            width: var(--control-size);
            height: var(--control-size);
        }

        .name {
            height: var(--control-size);

            @media (max-width: 768px) {
                display: none;
            }
        }
    }

    @media (max-width: 768px) {
        .desktop-nav {
            display: none;
        }

    }

    .right {
        display: flex;
        align-items: center;
        flex-direction: row;
        margin-right: 10px;
        gap: 10px;

        /* .search {} */

        .mobile-nav {
            display: none;
        }

        @media (max-width: 768px) {

            .mobile-nav {
                display: flex;
            }
        }
    }
}
</style>
