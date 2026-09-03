using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Data.Dtos;

public record CreateNewsFeedItemDto(string Title, string Body, string AuthorName, bool AllowComments, long? CategoryId);

public record NewsFeedItemDto(long Id, string Title, string Body, string AuthorName, bool AllowComments, long? CategoryId);

public static class NewsFeedItemMappingExtensions
{
	public static NewsFeedItemDto ToDto(this NewsFeedItem n) => new(
		n.Id,
		n.Title,
		n.Body,
		n.AuthorName,
		n.AllowComments,
		n.CategoryId
	);

	public static IEnumerable<NewsFeedItemDto> ToDto(this IEnumerable<NewsFeedItem> items) => items.Select(i => i.ToDto());

	public static NewsFeedItem ToEntitie(this CreateNewsFeedItemDto d) => new()
	{
		Title = d.Title,
		Body = d.Body,
		AuthorName = d.AuthorName,
		AllowComments = d.AllowComments,
		CategoryId = d.CategoryId
	};

	public static NewsFeedItem ToEntitie(this NewsFeedItemDto d) => new()
	{
		Id = d.Id,
		Title = d.Title,
		Body = d.Body,
		AuthorName = d.AuthorName,
		AllowComments = d.AllowComments,
		CategoryId = d.CategoryId
	};
}
