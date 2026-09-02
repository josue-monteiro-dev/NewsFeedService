namespace NewsFeedApp.Data.Entities;

public class UserProfile : Base
{
	public long UserId { get; set; }
	public User User { get; set; } = null!;

	public string? Bio { get; set; }
	public string? AvatarUrl { get; set; }
	public string? Website { get; set; }
	public string? SocialLinks { get; set; }
}
