namespace NewsFeedApp.Data.Entities;

public class Comment : Base
{
	public long NewsFeedItemId { get; set; }
	public NewsFeedItem NewsFeedItem { get; set; } = null!;

	public long? UserId { get; set; }
	public User? User { get; set; }

	public string Body { get; set; } = string.Empty;
	public bool IsModerated { get; set; }

	public long? ParentCommentId { get; set; }
	public Comment? ParentComment { get; set; }

	public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
