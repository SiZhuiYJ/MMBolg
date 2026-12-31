<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import { useRoute } from 'vue-router'
import { MdPreview, MdCatalog } from 'md-editor-v3'
import 'md-editor-v3/lib/preview.css';
import type { BlogDetail } from '@/features/blog/types'
import { BlogPostApi } from '@/features/blog/api'
import LikeButton from '@/features/blog/components/love.vue'

// import { MdEditor } from 'md-editor-v3';
// import 'md-editor-v3/lib/style.css';

// const text = ref<string>('[官网](https://www.meowmemoirs.cn/)')

const route = useRoute()
const scrollElement = document.documentElement

const blogDetail = ref<BlogDetail>()

const postId = computed(() => {
    const p = route.params.postId
    return Array.isArray(p) ? p[0] : p
})

// immediate: true 自动执行一次，onMounted 可以删掉
watch(
    postId,
    async (newId) => {
        if (!newId) return
        const { data } = await BlogPostApi.PostBlogPostDetail(newId)
        blogDetail.value = data.blog
        // console.log(blogDetail.value)
    },
    { immediate: true }
)
</script>
<template>
    <div class="blog">
        <h1>{{ blogDetail?.title }}</h1>
        <p class="view-count">
            <svg t="1798630488954" class="icon" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"
                p-id="1988" width="35" height="35">
                <path
                    d="M754.133333 242.773333c-10.88-10.88-26.666667-14.933333-41.386666-10.88-14.72 4.053333-26.24 15.786667-30.08 30.506667-2.986667 11.306667-21.333333 69.973333-40.32 130.133333-48.64-69.333333-119.04-181.12-138.026667-271.146666-1.28-8.533333-5.333333-16.853333-12.16-23.466667a42.666667 42.666667 0 0 0-60.16 0.213333l-0.426667 0.426667c-88.96 90.666667-161.28 261.12-155.093333 395.306667-19.2-24.96-33.28-49.066667-36.906667-67.84-3.626667-18.346667-18.56-32.213333-37.12-34.346667-18.56-2.133333-36.266667 8.106667-43.733333 25.173333-30.08 67.626667-42.666667 142.506667-36.053333 218.24 17.28 134.826667 117.546667 244.906667 261.333333 287.146667 37.12 11.093333 75.52 16.853333 114.346667 17.066667 147.413333 0 325.973333-85.76 382.293333-249.813334 71.68-208-48.426667-369.28-126.506667-446.72z m46.293334 418.346667C757.546667 785.92 612.906667 853.333333 498.986667 853.333333c-30.506667-0.213333-61.013333-4.693333-90.453334-13.44-87.04-25.386667-185.6-95.573333-200.746666-214.186666-2.346667-26.453333-1.493333-53.333333 2.133333-79.573334 49.066667 64.426667 114.346667 120.106667 125.013333 128.853334 14.72 12.373333 36.053333 13.226667 51.84 2.346666 15.786667-11.093333 22.186667-31.146667 15.786667-49.28l-30.933333-86.613333c-28.373333-79.146667 7.466667-221.653333 74.24-323.84 56.96 141.653333 173.226667 286.933333 178.986666 294.186667 9.813333 12.16 25.6 18.133333 40.96 15.146666 15.36-2.773333 27.946667-14.08 32.853334-29.013333 3.84-11.946667 26.026667-81.493333 43.946666-138.666667 53.12 71.04 100.693333 177.066667 57.813334 301.866667z"
                    p-id="1989"></path>
            </svg>
            {{ blogDetail?.viewCount }}
        </p>
        <LikeButton>{{ blogDetail?.likeCount }}</LikeButton>
        <ul>
            <li v-for="tag in blogDetail?.tags" :key="tag.id" :style="{ backgroundColor: tag.tagColor }">
                {{ tag.tagName }}</li>
        </ul>
        <!-- <MdEditor v-if="text" v-model="text" /> -->
        <MdPreview v-if="blogDetail" :id="`mmblog-${blogDetail.id}`" :modelValue="blogDetail.content" />
        <MdCatalog v-if="blogDetail" :editorId="`mmblog-${blogDetail.id}`" :scrollElement="scrollElement" />
    </div>
</template>

<style scoped lang="scss">
.blog {
    display: flex;
    flex-direction: column;
    gap: 20px;
    max-width: 800px;
    margin: 20px auto;
    margin-top: var(--header-h);


    .view-count {
        display: flex;
        align-items: center;
        gap: 5px;
        font-size: 20px;
    }
}

ul {
    display: flex;
    list-style-type: none;
    gap: 10px;
    flex-wrap: wrap;

    li {
        padding: 5px;
        border-radius: 5px;
        color: white;
    }
}
</style>
