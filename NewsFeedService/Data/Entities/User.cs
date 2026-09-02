namespace NewsFeedApp.Data.Entities;

public class User : Base
{
	public string Name { get; set; } = string.Empty;
	public DateTime DateOfBirth { get; set; }
	public string LeadSource { get; set; } = string.Empty;

	public UserProfile? Profile { get; set; }
	public ICollection<NewsFeedItem> NewsFeedItems { get; set; } = new List<NewsFeedItem>();
	public ICollection<Comment> Comments { get; set; } = new List<Comment>();
	public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
}
