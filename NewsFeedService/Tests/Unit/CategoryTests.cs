using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Unit;

public class CategoryTests
{
	[Fact]
	public void Can_Create_Category()
	{
		var c = new Category { Name = "Tech", Slug = "tech" };
		Assert.Equal("Tech", c.Name);
		Assert.Equal("tech", c.Slug);
	}

	[Fact]
	public void Category_Defaults_Are_Set()
	{
		var c = new Category();
		Assert.True(c.IsActive);
		Assert.True(c.CreatedAt <= DateTime.Now);
	}
}
