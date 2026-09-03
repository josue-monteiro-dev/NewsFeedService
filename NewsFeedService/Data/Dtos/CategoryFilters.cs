namespace NewsFeedApp.Data.Dtos;

public class CategoryFilters : BaseFilters
{
	public string? Name { get; set; }
	public string? Slug { get; set; }

	/// <summary>
	/// Verifica se algum filtro foi aplicado
	/// </summary>
	public bool HasAnyFilter =>
		!string.IsNullOrEmpty(Name) ||
		!string.IsNullOrEmpty(Slug);
}
