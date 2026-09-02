namespace NewsFeedApp.Data.Entities;

public class NewsFeedItem : Base
{
	public string Title { get; set; } = string.Empty;
	public string AuthorName { get; set; } = string.Empty;
	public string Body { get; set; } = string.Empty;
	public DateTime DateCreated { get; set; }
	public bool AllowComments { get; set; }

	// Relations
	public long? CreatedById { get; set; }
	public User? CreatedBy { get; set; }

	public long? CategoryId { get; set; }
	public Category? Category { get; set; }

	public ICollection<NewsFeedItemTag> NewsFeedItemTags { get; set; } = new List<NewsFeedItemTag>();
	public ICollection<Comment> Comments { get; set; } = new List<Comment>();
	public ICollection<Media> Media { get; set; } = new List<Media>();
	public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
	public ICollection<Revision> Revisions { get; set; } = new List<Revision>();
}
