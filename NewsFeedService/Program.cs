using NewsFeedService.WebAPI;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.UseStartup<Startup>();
    })
    .Build();

await host.RunAsync();

public partial class Program { }
