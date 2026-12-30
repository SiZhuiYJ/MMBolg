<template>
    <label class="like">
        <input class="like__input" type="checkbox" checked />
        <div class="like__button">
            <div class="like__text">
                <slot></slot>
            </div>
            <svg class="like__icon" stroke="currentColor" stroke-width="1.5" viewBox="0 0 24 24"
                xmlns="http://www.w3.org/2000/svg">
                <path
                    d="M21 8.25c0-2.485-2.099-4.5-4.688-4.5-1.935 0-3.597 1.126-4.312 2.733-.715-1.607-2.377-2.733-4.313-2.733C5.1 3.75 3 5.765 3 8.25c0 7.22 9 12 9 12s9-4.78 9-12Z"
                    stroke-linejoin="round" stroke-linecap="round" />
            </svg>
        </div>
    </label>
</template>
<style scoped lang="scss">
.like {
    --pink-700: #be185d;
    /* border-pink-700 */
    --pink-500: #ec4899;
    /* text-pink-500 / fill-pink-500 */
    --ease: cubic-bezier(0.4, 0, 0.2, 1);
    /* Tailwind 默认缓动 */
    --dur: 150ms;
    /* transition-all / transition 默认时长 */
}

/* input: hidden */
.like__input {
    display: none;
}

/* 按钮本体（原 group + 各种工具类） */
.like__button {
    display: flex;
    width: fit-content;
    align-items: center;
    gap: 0.5rem;
    /* gap-2 */
    overflow: hidden;
    cursor: pointer;
    border: 1px solid var(--pink-700);
    border-radius: 9999px;
    /* rounded-full */
    padding: 0.5rem 0.75rem;
    /* p-2 + px-3 */
    font-weight: 800;
    /* font-extrabold */
    color: var(--pink-500);
    fill: none;
    /* fill-none */
    transition: all var(--dur) var(--ease);
    /* transition-all */
}

/* active:scale-90 */
.like__button:active {
    transform: scale(0.9);
}

/* peer-checked:fill-pink-500 */
.like__input:checked~.like__button {
    fill: var(--pink-500);
}

/* peer-checked:hover:text-white */
.like__input:checked~.like__button:hover {
    color: #fff;
}

/* 文字（z-10 + transition） */
.like__text {
    z-index: 10;
    transition: all var(--dur) var(--ease);
}

/* group-hover:translate-x-4 */
.like__button:hover .like__text {
    transform: translateX(1rem);
}

/* 图标（size-6 + transition + duration-500） */
.like__icon {
    width: 1.5rem;
    height: 1.5rem;
    transition: all 500ms var(--ease);
}

/* group-hover:scale-[1100%] */
.like__button:hover .like__icon {
    transform: scale(11);
}
</style>
