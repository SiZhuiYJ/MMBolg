// @/libs/api/blogPost/index.ts
import http from "@/libs/http";
import type {
  operation,
  Tag,
  AddTag,
  UploadBlog,
  BlogListItem,
  BlogDetail
} from "../types";

interface BlogList {
  blogs: BlogListItem[];
}
interface Blog {
  blog: BlogDetail;
}
interface BlogTags {
  tags: Tag[];
}
export const BlogPostApi = {
  // 获取文章列表
  PostBlogGetList() {
    return http.get<BlogList>(`/blog`);
  },
  // 获取文章详情
  PostBlogPostDetail(id: string | number) {
    return http.get<Blog>(`/blog/${id}`);
  },
  // 获取文章标签列表
  PostBlogGetTags() {
    return http.get<BlogTags>(`/blog/GetBlogTags`);
  },
  // 操作文章
  PostBlogPostEdit(blog: UploadBlog, operation: operation) {
    return http.post<Blog>(`/blog/UploadBlog/${operation}`, blog);
  },
  // 添加标签
  PostBlogAddTag(blogTag: AddTag) {
    return http.post<{ tagId: number }>(
      `/blog/AddBlogTag`,
      blogTag
    );
  },
};
