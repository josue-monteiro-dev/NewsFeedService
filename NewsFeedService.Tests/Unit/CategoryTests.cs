using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Unit;

public class CategoryTests
{
	[Fact]
	public void Can_Create_Category()
	{
		var c = new Category { Name = "Tech", Slug = "tech" };
		Assert.Equal("Tech", c.Name);
	}

	[Fact]
	public void Category_Defaults()
	{
		var c = new Category();
		Assert.True(c.IsActive);
	}
}
