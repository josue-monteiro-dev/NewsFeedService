namespace NewsFeedApp.Data.Dtos;

public class UserFilters : BaseFilters
{
	public string? Filter { get; set; }
	public string? Name { get; set; }
	public string? LeadSource { get; set; }
	public DateTime? DateOfBirth { get; set; }
}
