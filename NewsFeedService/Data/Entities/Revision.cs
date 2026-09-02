namespace NewsFeedApp.Data.Entities;

public class Revision : Base
{
	public long NewsFeedItemId { get; set; }
	public NewsFeedItem NewsFeedItem { get; set; } = null!;

	public string Title { get; set; } = string.Empty;
	public string Body { get; set; } = string.Empty;
	public long? EditedByUserId { get; set; }
	public User? EditedBy { get; set; }
	public DateTime EditedAt { get; set; }
	public string? ChangeSummary { get; set; }
}
