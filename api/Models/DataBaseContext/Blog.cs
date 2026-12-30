using System;
using System.Collections.Generic;

namespace api.Models.DataBaseContext;

/// <summary>
/// 博客表
/// </summary>
public partial class Blog
{
    /// <summary>
    /// 博客ID
    /// </summary>
    public ulong Id { get; set; }

    /// <summary>
    /// 作者用户ID(关联 user.id)
    /// </summary>
    public ulong UserId { get; set; }

    /// <summary>
    /// 博客标题
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// 博客摘要内容
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// 博客正文内容
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 浏览量
    /// </summary>
    public uint ViewCount { get; set; }

    /// <summary>
    /// 点赞数
    /// </summary>
    public uint LikeCount { get; set; }

    /// <summary>
    /// 逻辑删除: 0-正常 1-删除
    /// </summary>
    public sbyte IsDeleted { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdateTime { get; set; }

    /// <summary>
    /// 扩展字段1
    /// </summary>
    public string? ExtAttr1 { get; set; }

    /// <summary>
    /// 扩展字段2
    /// </summary>
    public string? ExtAttr2 { get; set; }

    /// <summary>
    /// 扩展字段3
    /// </summary>
    public string? ExtAttr3 { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<BlogTag> Tags { get; set; } = new List<BlogTag>();
}
