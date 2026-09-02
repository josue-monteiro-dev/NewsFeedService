using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Services;

/// <summary>
/// Filtros para busca de notícias
/// </summary>
public class Filters
{
		public long[]? Ids { get; set; }
	public string[]? Body { get; set; }
	public string[]? AuthorNames { get; set; }
	public string[]? Title { get; set; }

	/// <summary>
	/// Verifica se algum filtro foi aplicado
	/// </summary>
	public bool HasAnyFilter =>
		((Ids?.Length ?? 0) > 0) ||
		((Body?.Length ?? 0) > 0) ||
		((AuthorNames?.Length ?? 0) > 0) ||
		((Title?.Length ?? 0) > 0);
}

/// <summary>
/// Interface do serviço de notícias
/// </summary>
public interface INewsFeedService
{
	ValueTask<Result<List<NewsFeedItem>>> GetAsync(Filters? filters = null);
	ValueTask<Result<NewsFeedItem>> GetByIdAsync(long id);
	ValueTask<Result<NewsFeedItem>> AddAsync(NewsFeedItem newsFeedItem);
	ValueTask<Result<List<NewsFeedItem>>> AddRangeAsync(List<NewsFeedItem> newsItems);
	ValueTask<Result<NewsFeedItem>> UpdateAsync(NewsFeedItem newsFeedItem);
	ValueTask<Result> DeleteAsync(long id);
}

/// <summary>
/// Implementação do serviço de notícias com cache e notification pattern
/// </summary>
public class NewsFeedService(NewsFeedContext context, IMemoryCache cache) : INewsFeedService
{
	private const string CacheKey = "all_news";

	public async ValueTask<Result<List<NewsFeedItem>>> GetAsync(Filters? filters = null)
	{
		filters ??= new Filters();

		// Usar cache apenas quando não há filtros
		if (!filters.HasAnyFilter && cache.TryGetValue(CacheKey, out List<NewsFeedItem>? cachedItems))
			return Result<List<NewsFeedItem>>.Success(cachedItems!);

		var newsItems = context.NewsFeedItems.AsQueryable();

		// Aplicar filtros
		if ((filters.Ids?.Length ?? 0) > 0)
			newsItems = newsItems.Where(x => System.Linq.Enumerable.Contains<long>(filters.Ids!, x.Id));

		if ((filters.Body?.Length ?? 0) > 0)
			newsItems = newsItems.Where(x => System.Linq.Enumerable.Contains<string>(filters.Body!, x.Body));

		if ((filters.AuthorNames?.Length ?? 0) > 0)
			newsItems = newsItems.Where(x => System.Linq.Enumerable.Contains<string>(filters.AuthorNames!, x.AuthorName));

		if ((filters.Title?.Length ?? 0) > 0)
			newsItems = newsItems.Where(x => System.Linq.Enumerable.Contains<string>(filters.Title!, x.Title));

		// Simular query lenta quando buscando todos os itens sem filtros
		if (!filters.HasAnyFilter)
			await Task.Delay(2001);

		var result = await newsItems.ToListAsync();

		// Cachear resultado completo sem filtros
		if (!filters.HasAnyFilter)
			cache.Set(CacheKey, result, new MemoryCacheEntryOptions
			{
				AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
			});

		return Result<List<NewsFeedItem>>.Success(result);
	}

	public async ValueTask<Result<NewsFeedItem>> GetByIdAsync(long id)
	{
		if (id < 1)
			return Result<NewsFeedItem>.Failure("ID deve ser maior que 0");

		var result = await context.NewsFeedItems.FirstOrDefaultAsync(x => x.Id == id);

		if (result == null)
			return Result<NewsFeedItem>.Failure($"Notícia com ID {id} não encontrada");

		return Result<NewsFeedItem>.Success(result);
	}

	public async ValueTask<Result<NewsFeedItem>> AddAsync(NewsFeedItem newsFeedItem)
	{
		// Validações
		var validationErrors = ValidateNewsFeedItem(newsFeedItem);
		if (validationErrors.Any())
			return Result<NewsFeedItem>.Failure(validationErrors);

		newsFeedItem.DateCreated = DateTime.UtcNow;
		await context.NewsFeedItems.AddAsync(newsFeedItem);
		await context.SaveChangesAsync();

		// Invalidar cache
		InvalidateCache();

		return Result<NewsFeedItem>.Success(newsFeedItem);
	}

	public async ValueTask<Result<List<NewsFeedItem>>> AddRangeAsync(List<NewsFeedItem> newsItems)
	{
		var items = newsItems.ToList();

		if (items.Count == 0)
			return Result<List<NewsFeedItem>>.Failure("Nenhum item para adicionar");

		// Validar todos os itens
		var validationErrors = new List<string>();
		foreach (var item in items)
		{
			validationErrors.AddRange(ValidateNewsFeedItem(item));
		}

		if (validationErrors.Any())
			return Result<List<NewsFeedItem>>.Failure(validationErrors);

		foreach (var item in items)
		{
			item.DateCreated = DateTime.UtcNow;
		}

		await context.NewsFeedItems.AddRangeAsync(items);
		await context.SaveChangesAsync();

		// Invalidar cache
		InvalidateCache();

		return Result<List<NewsFeedItem>>.Success(items);
	}

	public async ValueTask<Result<NewsFeedItem>> UpdateAsync(NewsFeedItem newsFeedItem)
	{
		if (newsFeedItem.Id < 1)
			return Result<NewsFeedItem>.Failure("ID deve ser maior que 0");

		var validationErrors = ValidateNewsFeedItem(newsFeedItem, isUpdate: true);
		if (validationErrors.Any())
			return Result<NewsFeedItem>.Failure(validationErrors);

		var newsItemForChanges = await context.NewsFeedItems.FirstOrDefaultAsync(x => x.Id == newsFeedItem.Id);

		if (newsItemForChanges == null)
			return Result<NewsFeedItem>.Failure($"Notícia com ID {newsFeedItem.Id} não encontrada");

		newsItemForChanges.Body = newsFeedItem.Body;
		newsItemForChanges.Title = newsFeedItem.Title;
		newsItemForChanges.AllowComments = newsFeedItem.AllowComments;

		context.NewsFeedItems.Update(newsItemForChanges);
		await context.SaveChangesAsync();

		// Invalidar cache
		InvalidateCache();

		return Result<NewsFeedItem>.Success(newsItemForChanges);
	}

	public async ValueTask<Result> DeleteAsync(long id)
	{
		if (id < 1)
			return Result.Failure("ID deve ser maior que 0");

		var newsFeedItem = await context.NewsFeedItems.FirstOrDefaultAsync(x => x.Id == id);

		if (newsFeedItem == null)
			return Result.Failure($"Notícia com ID {id} não encontrada");

		context.NewsFeedItems.Remove(newsFeedItem);
		await context.SaveChangesAsync();

		// Invalidar cache
		InvalidateCache();

		return Result.Success();
	}

	/// <summary>
	/// Validações consolidadas para NewsFeedItem
	/// </summary>
	private List<string> ValidateNewsFeedItem(NewsFeedItem item, bool isUpdate = false)
	{
		var errors = new List<string>();

		if (string.IsNullOrWhiteSpace(item.Title))
			errors.Add("Título é obrigatório");

		if (item.Title?.Length > 500)
			errors.Add("Título não pode ter mais de 500 caracteres");

		if (string.IsNullOrWhiteSpace(item.Body))
			errors.Add("Corpo da notícia é obrigatório");

		if (item.Body?.Length > 5000)
			errors.Add("Corpo não pode ter mais de 5000 caracteres");

		if (string.IsNullOrWhiteSpace(item.AuthorName))
			errors.Add("Nome do autor é obrigatório");

		if (item.AuthorName?.Length > 200)
			errors.Add("Nome do autor não pode ter mais de 200 caracteres");

		return errors;
	}

	/// <summary>
	/// Invalidar cache de notícias
	/// </summary>
	private void InvalidateCache()
	{
		cache.Remove(CacheKey);
	}
}
