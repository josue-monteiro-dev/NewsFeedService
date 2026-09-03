using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Data.Dtos;
using NewsFeedApp.Data.Util;

namespace NewsFeedApp.Services;

public interface ICategoryService
{
	Task<List<Category>> GetAllAsync(CategoryFilters? filters = null);
	Task<Category?> GetByIdAsync(long id);
	Task<Category?> CreateAsync(Category model);
	Task<Category?> UpdateAsync(Category model, long loggedUserId, string loggedUserName);
	Task<Category?> PatchAsync(Category model, long loggedUserId, string loggedUserName);
	Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName);
}

public sealed class CategoryService(
	NewsFeedContext db,
	ILogger<CategoryService> logger,
	INotificationService notification) : ICategoryService
{
	public async Task<List<Category>> GetAllAsync(CategoryFilters? filters = null)
	{
		filters ??= new CategoryFilters();

		var query = db.Categories.AsQueryable();

		if (!string.IsNullOrEmpty(filters.Name))
			query = query.Where(c => EF.Functions.Like(c.Name, filters.Name.LikeConcat()));

		if (!string.IsNullOrEmpty(filters.Slug))
			query = query.Where(c => EF.Functions.Like(c.Slug, filters.Slug.LikeConcat()));

		if (filters.IsActive.HasValue)
			query = query.Where(c => c.IsActive == filters.IsActive);

		return await query.ToListAsync();
	}

	public async Task<Category?> GetByIdAsync(long id) => await db.Categories.FirstOrDefaultAsync(f => f.Id == id);

	public async Task<Category?> CreateAsync(Category model)
	{
		// Se houver validações, usar notification (não há validators implementados para Category ainda)
		var added = (await db.Categories.AddAsync(model)).Entity;
		await db.SaveChangesAsync();
		return added;
	}

	public async Task<Category?> UpdateAsync(Category model, long loggedUserId, string loggedUserName)
	{
		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.Categories.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"Category Id {model.Id} Updated");
		}

		return ent;
	}

	public async Task<Category?> PatchAsync(Category model, long loggedUserId, string loggedUserName)
	{
		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.Categories.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"Category Id {model.Id} Patched");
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

		db.Categories.Update(ent);
		await db.SaveChangesAsync();

		logger.LogInformation($"Category Id {id} Deleted");

		return true;
	}
}
