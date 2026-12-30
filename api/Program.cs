using Microsoft.EntityFrameworkCore;
using api.Models.DataBaseContext;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region 数据库连接
//  scaffold-dbcontext 'Server=localhost;Database=MMBlog;charset=utf8;uid=root;pwd=CjxCewwA7CiMk4ce;port=3306;' Pomelo.EntityFrameworkCore.MySql -OutputDir Models/DataBaseContext -context MMBlogContext -Force

//protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//    => optionsBuilder.UseMySql("server=localhost;database=MMBlog;charset=utf8;uid=root;pwd=CjxCewwA7CiMk4ce;port=3306", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.7.0-mysql"));

builder.Services.AddDbContext<MMBlogContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("MyDatabaseConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MyDatabaseConnection"))));
#endregion


#region 跨域配置
builder.Services.AddCors(o => o.AddPolicy("MyCors", b => b.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
#endregion

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();



#region 配置CORS
app.UseCors("MyCors");
#endregion
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
