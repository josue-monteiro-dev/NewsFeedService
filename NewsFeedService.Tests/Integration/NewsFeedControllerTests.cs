using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewsFeedService.WebAPI.Data;

namespace NewsFeedService.Tests.Integration;

public class NewsFeedControllerTests
{
    private WebApplicationFactory<Program> CreateFactory()
    {
        var dbName = Guid.NewGuid().ToString();
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<NewsFeedContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<NewsFeedContext>(options =>
                    options.UseInMemoryDatabase(dbName));
            });
        });
    }

    [Fact]
    public async Task GetAll_FirstCall_TakesMoreThan2Seconds()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var sw = Stopwatch.StartNew();
        var response = await client.GetAsync("/api/newsfeed");
        sw.Stop();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(sw.ElapsedMilliseconds >= 2000,
            $"Expected >= 2000ms on first call but was {sw.ElapsedMilliseconds}ms");
    }

    [Fact]
    public async Task GetAll_SecondCall_ReturnsFasterThan2Seconds()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        await client.GetAsync("/api/newsfeed"); // populate cache

        var sw = Stopwatch.StartNew();
        var response = await client.GetAsync("/api/newsfeed");
        sw.Stop();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(sw.ElapsedMilliseconds < 2000,
            $"Expected < 2000ms from cache but was {sw.ElapsedMilliseconds}ms");
    }

    [Fact]
    public async Task GetAll_AfterPost_CacheIsInvalidatedAndNextCallIsSlow()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        await client.GetAsync("/api/newsfeed"); // populate cache

        var item = new NewsFeedItem { Title = "Test", AuthorName = "Author", Body = "Body", AllowComments = true };
        await client.PostAsJsonAsync("/api/newsfeed", item);

        var sw = Stopwatch.StartNew();
        var response = await client.GetAsync("/api/newsfeed");
        sw.Stop();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(sw.ElapsedMilliseconds >= 2000,
            $"Expected >= 2000ms after POST cache invalidation but was {sw.ElapsedMilliseconds}ms");
    }

    [Fact]
    public async Task GetAll_AfterDelete_CacheIsInvalidatedAndNextCallIsSlow()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var item = new NewsFeedItem { Title = "Title", AuthorName = "Author", Body = "Body", AllowComments = true };
        var postResponse = await client.PostAsJsonAsync("/api/newsfeed", item);
        var created = await postResponse.Content.ReadFromJsonAsync<NewsFeedItem>();

        await client.GetAsync("/api/newsfeed"); // populate cache

        await client.DeleteAsync($"/api/newsfeed/{created!.Id}");

        var sw = Stopwatch.StartNew();
        var response = await client.GetAsync("/api/newsfeed");
        sw.Stop();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(sw.ElapsedMilliseconds >= 2000,
            $"Expected >= 2000ms after DELETE cache invalidation but was {sw.ElapsedMilliseconds}ms");
    }

    [Fact]
    public async Task Post_AddsNewsFeedItem_Returns200WithItem()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var item = new NewsFeedItem { Title = "News Title", AuthorName = "Rick D.", Body = "News body", AllowComments = true };

        var response = await client.PostAsJsonAsync("/api/newsfeed", item);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<NewsFeedItem>();
        Assert.Equal("News Title", result!.Title);
        Assert.Equal("Rick D.", result.AuthorName);
    }

    [Fact]
    public async Task GetById_ExistingItem_Returns200WithItem()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var item = new NewsFeedItem { Title = "Test Title", AuthorName = "Author", Body = "Body", AllowComments = false };
        var postResponse = await client.PostAsJsonAsync("/api/newsfeed", item);
        var created = await postResponse.Content.ReadFromJsonAsync<NewsFeedItem>();

        var response = await client.GetAsync($"/api/newsfeed/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<NewsFeedItem>();
        Assert.Equal("Test Title", result!.Title);
    }

    [Fact]
    public async Task GetById_NonExistingItem_Returns404()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/newsfeed/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItem_Returns204()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var item = new NewsFeedItem { Title = "Title", AuthorName = "Author", Body = "Body", AllowComments = true };
        var postResponse = await client.PostAsJsonAsync("/api/newsfeed", item);
        var created = await postResponse.Content.ReadFromJsonAsync<NewsFeedItem>();

        var response = await client.DeleteAsync($"/api/newsfeed/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingItem_Returns404()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/newsfeed/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_WithAuthorNameFilter_ReturnsOnlyMatchingItems()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/newsfeed", new NewsFeedItem { Title = "T1", AuthorName = "Rick D.", Body = "B1", AllowComments = true });
        await client.PostAsJsonAsync("/api/newsfeed", new NewsFeedItem { Title = "T2", AuthorName = "Jane D.", Body = "B2", AllowComments = false });

        var response = await client.GetAsync("/api/newsfeed?AuthorNames=Rick D.");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<List<NewsFeedItem>>();
        Assert.NotNull(items);
        Assert.Single(items);
        Assert.Equal("Rick D.", items[0].AuthorName);
    }
}
