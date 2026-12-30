using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace api.Models.DataBaseContext;

public partial class MMBlogContext : DbContext
{
    public MMBlogContext()
    {
    }

    public MMBlogContext(DbContextOptions<MMBlogContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Blog> Blogs { get; set; }

    public virtual DbSet<BlogTag> BlogTags { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Blog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("blogs", tb => tb.HasComment("博客表"));

            entity.HasIndex(e => new { e.Title, e.Content }, "ft_title_content")
                .HasAnnotation("MySql:FullTextIndex", true)
                .HasAnnotation("MySql:FullTextParser", "ngram)',");

            entity.HasIndex(e => new { e.IsDeleted, e.CreateTime }, "idx_blog_status");

            entity.HasIndex(e => e.CreateTime, "idx_create_time");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id)
                .HasComment("博客ID")
                .HasColumnName("id");
            entity.Property(e => e.Content)
                .HasComment("博客正文内容")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.ExtAttr1)
                .HasMaxLength(255)
                .HasComment("扩展字段1")
                .HasColumnName("ext_attr1");
            entity.Property(e => e.ExtAttr2)
                .HasMaxLength(255)
                .HasComment("扩展字段2")
                .HasColumnName("ext_attr2");
            entity.Property(e => e.ExtAttr3)
                .HasMaxLength(255)
                .HasComment("扩展字段3")
                .HasColumnName("ext_attr3");
            entity.Property(e => e.IsDeleted)
                .HasComment("逻辑删除: 0-正常 1-删除")
                .HasColumnName("is_deleted");
            entity.Property(e => e.LikeCount)
                .HasComment("点赞数")
                .HasColumnName("like_count");
            entity.Property(e => e.Summary)
                .HasMaxLength(100)
                .HasComment("博客摘要内容")
                .HasColumnName("summary");
            entity.Property(e => e.Title)
                .HasComment("博客标题")
                .HasColumnName("title");
            entity.Property(e => e.UpdateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("更新时间")
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UserId)
                .HasComment("作者用户ID(关联 user.id)")
                .HasColumnName("user_id");
            entity.Property(e => e.ViewCount)
                .HasComment("浏览量")
                .HasColumnName("view_count");

            entity.HasOne(d => d.User).WithMany(p => p.Blogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_blog_user");

            entity.HasMany(d => d.Tags).WithMany(p => p.Blogs)
                .UsingEntity<Dictionary<string, object>>(
                    "BlogTag1",
                    r => r.HasOne<BlogTag>().WithMany()
                        .HasForeignKey("TagId")
                        .HasConstraintName("fk_bt_tag"),
                    l => l.HasOne<Blog>().WithMany()
                        .HasForeignKey("BlogId")
                        .HasConstraintName("fk_bt_blog"),
                    j =>
                    {
                        j.HasKey("BlogId", "TagId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("blog_tags", tb => tb.HasComment("博客-标签关联表(多对多)"));
                        j.HasIndex(new[] { "TagId" }, "idx_tag_id");
                        j.IndexerProperty<ulong>("BlogId")
                            .HasComment("博客ID(关联 blogs.id)")
                            .HasColumnName("blog_id");
                        j.IndexerProperty<ulong>("TagId")
                            .HasComment("标签ID(关联 blog_tag.id)")
                            .HasColumnName("tag_id");
                    });
        });

        modelBuilder.Entity<BlogTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("blog_tag", tb => tb.HasComment("博客标签表"));

            entity.HasIndex(e => new { e.IsDeleted, e.TagStatus }, "idx_tag_global_status");

            entity.HasIndex(e => e.TagStatus, "idx_tag_status");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.HasIndex(e => e.TagName, "udx_tag_name").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("标签ID")
                .HasColumnName("id");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.ExtAttr1)
                .HasMaxLength(255)
                .HasComment("扩展字段1")
                .HasColumnName("ext_attr1");
            entity.Property(e => e.ExtAttr2)
                .HasMaxLength(255)
                .HasComment("扩展字段2")
                .HasColumnName("ext_attr2");
            entity.Property(e => e.ExtAttr3)
                .HasMaxLength(255)
                .HasComment("扩展字段3")
                .HasColumnName("ext_attr3");
            entity.Property(e => e.IsDeleted)
                .HasComment("逻辑删除: 0-正常 1-删除")
                .HasColumnName("is_deleted");
            entity.Property(e => e.TagColor)
                .HasMaxLength(7)
                .HasComment("标签颜色(如 #FF8800)")
                .HasColumnName("tag_color");
            entity.Property(e => e.TagDescription)
                .HasMaxLength(200)
                .HasComment("标签描述")
                .HasColumnName("tag_description");
            entity.Property(e => e.TagIcon)
                .HasMaxLength(100)
                .HasComment("标签图标URL/类名")
                .HasColumnName("tag_icon");
            entity.Property(e => e.TagName)
                .HasMaxLength(20)
                .HasComment("标签名称(全局唯一)")
                .HasColumnName("tag_name");
            entity.Property(e => e.TagStatus)
                .HasDefaultValueSql("'1'")
                .HasComment("启用状态: 0-禁用 1-启用")
                .HasColumnName("tag_status");
            entity.Property(e => e.UpdateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("更新时间")
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UserId)
                .HasComment("创建者用户ID(关联 user.id)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.BlogTags)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_blog_tag_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user", tb => tb.HasComment("用户表"));

            entity.HasIndex(e => e.PermissionLevel, "idx_permission_level");

            entity.HasIndex(e => new { e.IsDeleted, e.PermissionLevel }, "idx_user_status");

            entity.HasIndex(e => e.Account, "udx_account").IsUnique();

            entity.HasIndex(e => e.UserEmail, "udx_user_email").IsUnique();

            entity.HasIndex(e => e.UserName, "udx_user_name").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("用户ID")
                .HasColumnName("id");
            entity.Property(e => e.Account)
                .HasMaxLength(20)
                .HasDefaultValueSql("'rainbow_001'")
                .HasComment("RainbowID(对外展示的唯一编号)")
                .HasColumnName("account");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.ExtAttr1)
                .HasMaxLength(255)
                .HasComment("扩展字段1")
                .HasColumnName("ext_attr1");
            entity.Property(e => e.ExtAttr2)
                .HasMaxLength(255)
                .HasComment("扩展字段2")
                .HasColumnName("ext_attr2");
            entity.Property(e => e.ExtAttr3)
                .HasMaxLength(255)
                .HasComment("扩展字段3")
                .HasColumnName("ext_attr3");
            entity.Property(e => e.IsDeleted)
                .HasComment("逻辑删除: 0-正常 1-删除")
                .HasColumnName("is_deleted");
            entity.Property(e => e.PermissionLevel)
                .HasMaxLength(10)
                .HasDefaultValueSql("'v1'")
                .HasComment("权限等级: v1-普通用户 admin-管理员")
                .HasColumnName("permission_level");
            entity.Property(e => e.SecurityAnswer)
                .HasMaxLength(200)
                .HasComment("密保答案")
                .HasColumnName("security_answer");
            entity.Property(e => e.SecurityQuestion)
                .HasMaxLength(200)
                .HasComment("密保问题")
                .HasColumnName("security_question");
            entity.Property(e => e.UpdateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("更新时间")
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UserEmail)
                .HasMaxLength(30)
                .HasComment("邮箱")
                .HasColumnName("user_email");
            entity.Property(e => e.UserImg)
                .HasMaxLength(100)
                .HasDefaultValueSql("'default_avatar.jpg'")
                .HasComment("头像URL/路径")
                .HasColumnName("user_img");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .HasDefaultValueSql("'rainbow_user'")
                .HasComment("用户名")
                .HasColumnName("user_name");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(255)
                .HasComment("密码(加密存储)")
                .HasColumnName("user_password");
            entity.Property(e => e.UserPhone)
                .HasMaxLength(11)
                .IsFixedLength()
                .HasComment("手机号")
                .HasColumnName("user_phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
