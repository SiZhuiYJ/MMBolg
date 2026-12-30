<script setup lang="ts">
import logoDark from '@/assets/site-logo-dark.webp'
import { useTemplateRef, onMounted, onUnmounted } from 'vue'
import gsap from 'gsap';
import { ScrollTrigger } from 'gsap/ScrollTrigger'
gsap.registerPlugin(ScrollTrigger)
let ctx: gsap.Context
const heroRef = useTemplateRef('heroRef')
onMounted(() => {
    if (!heroRef.value) return

    ctx = gsap.context(() => {
        gsap.fromTo(
            document.documentElement,
            { '--hero-progress': '1' },
            {
                '--hero-progress': '0',
                duration: 1.4,
                ease: 'power2.out',
                immediateRender: false,
            }
        )
        // 只动画根元素的 --hero-progress：0 → 1
        gsap.fromTo(
            document.documentElement,
            { '--hero-progress': '0' },
            {
                '--hero-progress': '1',
                ease: 'power2.out',
                immediateRender: false,
                scrollTrigger: {
                    trigger: heroRef.value!,
                    start: 'bottom bottom',
                    end: 'bottom top',
                    scrub: 1
                }
            }
        )
    })
})

onUnmounted(() => {
    ctx?.revert()                                          // 清 ScrollTrigger
    document.documentElement.style.removeProperty('--hero-progress')  // ★ 复位全局变量
})
</script>

<template>
    <div id="hero" class="hero" ref="heroRef">
        <div class="hero-img">
            <div class="title">
                <span class="text">唯有时间是万能的解</span>
                <img class="logo" :src="logoDark" alt="">
                <svg width="200" height="60" class="name">
                    <defs>
                        <mask id="hole">
                            <rect width="100%" height="100%" fill="#fff" />
                            <text x="50%" y="75%" text-anchor="middle" font-weight="700" font-size="40" font-family="宋体"
                                fill="#000">思追依旧</text>
                        </mask>
                    </defs>
                    <!-- 白色块，文字处被 mask 挖空 -->
                    <rect width="100%" height="100%" fill="#fff" mask="url(#hole)" />
                </svg>
            </div>
        </div>
    </div>
    <main class="site-main">
        <div class="blog-layout">
            <!-- 左侧辅助区 -->
            <aside class="blog-sidebar blog-sidebar--left">
                <section class="widget widget--categories">
                    <h2 class="widget__title">分类</h2>
                    <ul class="category-list">
                        <li class="category-list__item">
                            <a class="category-list__link" href="/category/frontend">前端</a>
                        </li>
                    </ul>
                </section>

                <section class="widget widget--author">
                    <h2 class="widget__title">关于作者</h2>
                    <p class="author-card__desc">...</p>
                </section>
            </aside>

            <!-- 中间主内容区，占大头 -->
            <section class="blog-feed">
                <header class="blog-feed__header">
                    <h2 class="blog-feed__title">推荐阅读</h2>
                </header>

                <div class="post-list">
                    <article class="post-card">
                        <a class="post-card__link" href="/blog/xxx">
                            <h3 class="post-card__title">文章标题</h3>
                            <p class="post-card__desc">文章摘要</p>
                        </a>
                        <div class="post-card__meta">
                            <time class="post-card__time">2026-12-12</time>
                        </div>
                    </article>
                </div>
            </section>

            <!-- 右侧杂项区 -->
            <aside class="blog-sidebar blog-sidebar--right">
                <section class="widget widget--tags">
                    <h2 class="widget__title">标签</h2>
                    <ul class="tag-list">
                        <li class="tag-list__item">
                            <a class="tag-list__link" href="/tags/vue">Vue</a>
                        </li>
                    </ul>
                </section>

                <section class="widget widget--hot">
                    <h2 class="widget__title">热门文章</h2>
                    <ul class="hot-list">
                        <li class="hot-list__item">
                            <a class="hot-list__link" href="/blog/xxx">文章标题</a>
                        </li>
                    </ul>
                </section>
            </aside>
        </div>
    </main>
</template>

<style scoped>
.hero,
.blog-layout {
    width: 100vw;
}

.hero {
    .hero-img {

        height: 100vh;
        background-image: url('bg-image.png');
        background-position: center;
        background-size: cover;
        background-repeat: no-repeat;

        .title {
            position: absolute;
            top: 50%;
            left: 30%;
            transform: translate(-50%, -50%);
            display: flex;
            flex-direction: column;
            align-items: center;

            .text {
                color: var(--text-strong);
            }

            .logo {
                max-height: 100px;
                max-width: 100vw;
                border-block: 4px solid var(--text-strong);
                margin-top: 10px;
            }

            .name {
                margin-top: 10px;
                border-radius: 10px;
            }

            @media (max-width: 768px) {
                width: 100VW;
                left: 50%;
            }
        }
    }
}

.blog-layout {
    grid-template-columns: 220px minmax(0, 1fr) 236px;
    align-items: start;
    gap: 24px;
    width: min(1180px, 100% - 64px);
    margin: 28px auto;
    display: grid;

    .blog-sidebar {
        background-color: var(--theme-color);
    }

    .blog-sidebar--left {
        height: 200px;
    }

    .blog-feed {
        min-width: 0;
        height: 1200px;
        background-color: var(--theme-color);
    }

    .blog-sidebar--right {
        height: 200px;

    }

    @media (max-width: 1024px) {

        grid-template-columns: 1fr;

        .blog-sidebar--left,
        .blog-sidebar--right {
            display: none;
        }
    }
}
</style>
