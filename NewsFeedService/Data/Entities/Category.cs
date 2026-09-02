namespace NewsFeedApp.Data.Entities;

public class Category : Base
{
	public string Name { get; set; } = string.Empty;
	public string? Slug { get; set; }

	public long? ParentCategoryId { get; set; }
	public Category? ParentCategory { get; set; }

	public ICollection<NewsFeedItem> NewsFeedItems { get; set; } = new List<NewsFeedItem>();
}
