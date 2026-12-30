using api.Models;
using api.Models.DataBaseContext;
using api.Models.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace api.Controllers
{
    [Route("blog")]
    [ApiController]
    public class BolgController(MMBlogContext context) : ControllerBase
    {
        MMBlogContext _dbContext = context;

        [HttpGet]
        public async Task<IActionResult> GetBlogList(int page = 1, int size = 10)
        {
            var blogs = await _dbContext.Blogs.AsNoTracking().Where(b => b.IsDeleted == 0).OrderByDescending(b => b.CreateTime).Skip((page - 1) * size).Take(size).Select(b => new
            {
                b.Id,
                b.Title,
                b.Summary,
                b.CreateTime,
                b.ViewCount,
                b.LikeCount,
                Tags = b.Tags.Where(t => t.IsDeleted == 0).Select(t => new
                {
                    t.Id,
                    t.TagName,
                    t.TagColor,
                    t.TagIcon
                }).ToList()
            }).ToListAsync();
            return Ok(new HttpData
            {
                Code = 200,
                Data = new
                {
                    blogs
                },
                Message = "获取成功"
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBlog(ulong id)
        {
            var blog = await _dbContext.Blogs
                .AsNoTracking()
                .Where(b => b.IsDeleted == 0 && b.Id == id)
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Summary,
                    b.Content,
                    b.CreateTime,
                    b.ViewCount,
                    b.LikeCount,
                    Tags = b.Tags
                        .Where(t => t.IsDeleted == 0)
                        .Select(t => new
                        {
                            t.Id,
                            t.TagName,
                            t.TagColor,
                            t.TagIcon
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(); 

            if (blog is null)
            {
                return Ok(new HttpData { Code = 404, Message = "博客不存在" });
            }

            return Ok(new HttpData
            {
                Code = 200,
                Data = new
                {
                    blog
                },
                Message = "获取成功"
            });
        }
    }
}
