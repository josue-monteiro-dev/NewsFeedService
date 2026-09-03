using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Data.Util;
using NewsFeedApp.Data.Validations;
using System.Data.Entity;

namespace NewsFeedApp.Services;

public interface INewsFeedItemService
{
	Task<List<NewsFeedItem>> GetAllAsync();
	Task<NewsFeedItem?> GetByIdAsync(long id);
	Task<NewsFeedItem?> CreateAsync(NewsFeedItem model);
	Task<NewsFeedItem?> UpdateAsync(NewsFeedItem model, long loggedUserId, string loggedUserName);
	Task<NewsFeedItem?> PatchAsync(NewsFeedItem model, long loggedUserId, string loggedUserName);
	Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName);
}

public sealed class NewsFeedItemService(
	NewsFeedContext db,
	ILogger<NewsFeedItemService> logger,
	INotificationService notification) : INewsFeedItemService
{
	private const string CacheKey = "all_news";

	public async Task<List<NewsFeedItem>> GetAllAsync()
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
	}

	public async Task<NewsFeedItem?> GetByIdAsync(long id) => await db.NewsFeedItems.Include(n => n.Comments).FirstOrDefaultAsync(n => n.Id == id);

	public async Task<NewsFeedItem?> CreateAsync(NewsFeedItem model)
	{
		var validation = await model.ValidateCreateAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		model.DateCreated = DateTime.UtcNow;
		var added = (await db.NewsFeedItems.AddAsync(model)).Entity;
		await db.SaveChangesAsync();

		// Invalidate cache if present
		try { db.Database.CommitTransaction(); } catch { }

		return added;
	}

	public async Task<NewsFeedItem?> UpdateAsync(NewsFeedItem model, long loggedUserId, string loggedUserName)
	{
		var validation = await model.ValidateUpdateAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.Title = model.Title;
			ent.Body = model.Body;
			ent.AllowComments = model.AllowComments;
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.NewsFeedItems.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"NewsFeedItem Id {model.Id} Updated");
		}

		return ent;
	}

	public async Task<NewsFeedItem?> PatchAsync(NewsFeedItem model, long loggedUserId, string loggedUserName)
	{
		var validation = await model.ValidatePatchAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.NewsFeedItems.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"NewsFeedItem Id {model.Id} Patched");
		}

		return ent;
	}

	public async Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName)
	{
		var ent = await GetByIdAsync(id);
		if (ent == null) return null;

		ent.IsActive = false;
		ent.DeletedAt = DateTime.Now;
		ent.UpdatedBy = loggedUserName;

		db.NewsFeedItems.Update(ent);
		await db.SaveChangesAsync();

		logger.LogInformation($"NewsFeedItem Id {id} Deleted");

		return true;
	}
}
