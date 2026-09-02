namespace NewsFeedApp.Data.Entities;

public class Media : Base
{
	public long NewsFeedItemId { get; set; }
	public NewsFeedItem NewsFeedItem { get; set; } = null!;

	public string Url { get; set; } = string.Empty;
	public string? MimeType { get; set; }
	public string? Caption { get; set; }
	public int Order { get; set; }
}
