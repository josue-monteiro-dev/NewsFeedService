namespace NewsFeedApp.Data.Entities;

public class Tag : Base
{
	public string Name { get; set; } = string.Empty;
	public string? Slug { get; set; }

	public ICollection<NewsFeedItemTag> NewsFeedItemTags { get; set; } = new List<NewsFeedItemTag>();
}
