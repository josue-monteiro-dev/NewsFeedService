using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Unit;

public class TagTests
{
	[Fact]
	public void Can_Create_Tag()
	{
		var t = new Tag { Name = "dotnet", Slug = "dotnet" };
		Assert.Equal("dotnet", t.Name);
	}

	[Fact]
	public void Tag_Defaults()
	{
		var t = new Tag();
		Assert.True(t.IsActive);
	}
}
