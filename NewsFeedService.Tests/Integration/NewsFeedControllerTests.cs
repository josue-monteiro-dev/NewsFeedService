using Microsoft.AspNetCore.Mvc.Testing;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Integration;

public class NewsFeedControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory;

	public NewsFeedControllerTests(WebApplicationFactory<Program> factory)
	{
		_factory = factory;
	}

	[Fact]
	public async Task GetAll_ReturnsSuccessStatusCode()
	{
		var client = _factory.CreateClient();
		var response = await client.GetAsync("/api/newsfeed");

		Assert.True(response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NoContent);
	}

	[Fact]
	public async Task Get_WithValidId_ReturnsSuccessStatusCode()
	{
		var client = _factory.CreateClient();
		var response = await client.GetAsync("/api/newsfeed/1");

		Assert.True(response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound);
	}
}
