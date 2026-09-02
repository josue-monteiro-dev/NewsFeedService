namespace NewsFeedApp.Data.Entities;

public class NewsFeedItemTag
{
	public long NewsFeedItemId { get; set; }
	public NewsFeedItem NewsFeedItem { get; set; } = null!;

	public long TagId { get; set; }
	public Tag Tag { get; set; } = null!;
}
