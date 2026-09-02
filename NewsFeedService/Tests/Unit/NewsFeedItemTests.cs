using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Unit;

public class NewsFeedItemTests
{
	[Fact]
	public void Can_Create_NewsFeedItem()
	{
		var n = new NewsFeedItem { Title = "T", Body = "B", AuthorName = "A" };
		Assert.Equal("T", n.Title);
		Assert.Equal("B", n.Body);
	}

	[Fact]
	public void Relations_Defaults()
	{
		var n = new NewsFeedItem();
		Assert.NotNull(n.NewsFeedItemTags);
		Assert.NotNull(n.Comments);
	}
}
