<script setup lang="ts">
import { ref, useTemplateRef, onMounted, onUnmounted, nextTick, computed, watch } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()

// 直接读取
const postId = route.params.postId

// 需要响应式（防止解构丢失响应性）
const postIdRef = computed(() => route.params.postId)

// 同一组件内路由切换时，需要监听
watch(
    () => route.params.postId,
    (newId, oldId) => {
        // 重新请求数据
        // fetchPost(newId)
        console.log(newId)

        console.log(postIdRef.value)
    }
)
import { MdEditor } from 'md-editor-v3';
import 'md-editor-v3/lib/style.css';

const text = ref('Hello Editor!');

import { MdPreview, MdCatalog } from 'md-editor-v3';
// preview.css相比style.css少了编辑器那部分样式
import 'md-editor-v3/lib/preview.css';
const id = 'preview-only';
const scrollElement = document.documentElement;
</script>
<template>
    <h1>blogPostDetail</h1>
    id：{{ postId }}
    <MdEditor v-model="text" />
    <MdPreview :id="id" :modelValue="text" />
    <MdCatalog :editorId="id" :scrollElement="scrollElement" />
</template>

<style scoped></style>
