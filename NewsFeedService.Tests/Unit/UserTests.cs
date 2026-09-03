using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Tests.Unit;

public class UserTests
{
	[Fact]
	public void Can_Create_User()
	{
		var u = new User { Name = "John", LeadSource = "site" };
		Assert.Equal("John", u.Name);
	}

	[Fact]
	public void User_Defaults()
	{
		var u = new User();
		Assert.True(u.IsActive);
	}
}
