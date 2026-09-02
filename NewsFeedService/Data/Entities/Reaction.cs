namespace NewsFeedApp.Data.Entities;

public enum ReactionType
{
	Like = 1,
	Love = 2,
	Angry = 3,
	Sad = 4,
	Laugh = 5
}

public class Reaction : Base
{
	public long NewsFeedItemId { get; set; }
	public NewsFeedItem NewsFeedItem { get; set; } = null!;

	public long UserId { get; set; }
	public User User { get; set; } = null!;

	public ReactionType Type { get; set; }
}
