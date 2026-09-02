using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<INewsFeedService, NewsFeedService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<NewsFeedContext>(options => options.UseSqlite(connectionString));
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapControllers();

await app.RunAsync();
