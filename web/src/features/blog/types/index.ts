// types/blog.ts

/** 标签（对应 blog_tag 表） */
export interface BlogTag {
  id: number;
  tagName: string;
  tagColor: string;      // 如 "#FF8800"
  tagIcon: string;
  tagDescription?: string;
  tagStatus: 0 | 1;      // 0-禁用 1-启用
  isDeleted: 0 | 1;
  createTime: string;
  updateTime: string;
}

/** 博客列表项（GET /blog 返回） */
export interface BlogListItem {
  id: number;
  title: string;
  summary: string | null;
  createTime: string;    // ISO 8601: "2025-10-31T21:49:17"
  viewCount: number;
  likeCount: number;
  tags: BlogTag[];
}

/** 博客详情（GET /blog/{id} 返回，比列表多 content） */
export interface BlogDetail extends BlogListItem {
  content: string;
  userId: number;
  updateTime: string;
  isDeleted: 0 | 1;
  extAttr1?: string | null;
  extAttr2?: string | null;
  extAttr3?: string | null;
}

// ===========================================
// 旧
// ===========================================
export type operation = "add" | "update";

export interface Tag {
  tagName: string;
  id: number;
  tagColor: string;
}
// 上传博客
export interface UploadBlog {
  id: number,
  title: string,
  summary: string,
  content: string,
  tags: string
}
// 添加标签
export interface AddTag {
  TagColor: string;
  TagDescription: string;
  TagIcon: string;
  TagName: string;
}

export interface EditBlog {
  id: number,
  title: string,
  summary: string,
  content: string,
  tags: string[]
}
