using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Data.Dtos
{
  public record CreateUserDto(string Name, DateTime DateOfBirth, string LeadSource);

  public record UserDto(long Id, string Name, DateTime DateOfBirth, string LeadSource);

  public static class UserMappingExtensions
  {
  	public static UserDto ToDto(this User u) =>
  		new(
  			u.Id,
  			u.Name,
  			u.DateOfBirth,
  			u.LeadSource
  		);

  	public static IEnumerable<UserDto> ToDto(this IEnumerable<User> users) => users.Select(u => u.ToDto());

  	public static User ToEntitie(this CreateUserDto u) => new()
  	{
  		Name = u.Name,
  		DateOfBirth = u.DateOfBirth,
  		LeadSource = u.LeadSource
  	};

  	public static User ToEntitie(this UserDto u) => new()
  	{
  		Id = u.Id,
  		Name = u.Name,
  		DateOfBirth = u.DateOfBirth,
  		LeadSource = u.LeadSource
  	};
  }

}
