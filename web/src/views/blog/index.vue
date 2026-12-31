<script setup lang="ts">
import { ref, useTemplateRef, onMounted, onUnmounted, nextTick } from 'vue'
import type { BlogListItem } from '@/features/blog/types'
import { BlogPostApi } from '@/features/blog/api'
const blogList = ref<BlogListItem[]>([])
onMounted(async () => {
    const { data } = await BlogPostApi.PostBlogGetList()
    console.log(data)
    blogList.value = data.blogs
})
</script>

<template>
    <h1>Blog Posts</h1>
    <ul>
        <li v-for="value in blogList" :key="value.id">
            <router-link :to="`/blog/${value.id}`">{{ value.title }}</router-link>
        </li>
    </ul>
</template>

<style scoped>
h1 {
    margin-top: var(--header-h);

}

ul {
    display: flex;
    align-items: center;
    flex-direction: column;
    gap: 10px;
}
</style>
