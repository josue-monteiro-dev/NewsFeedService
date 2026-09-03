using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Data.Dtos;
using NewsFeedApp.Data.Util;

namespace NewsFeedApp.Services;

public interface ITagService
{
	Task<List<Tag>> GetAllAsync(TagFilters? filters = null);
	Task<Tag?> GetByIdAsync(long id);
	Task<Tag?> CreateAsync(Tag model);
	Task<Tag?> UpdateAsync(Tag model, long loggedUserId, string loggedUserName);
	Task<Tag?> PatchAsync(Tag model, long loggedUserId, string loggedUserName);
	Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName);
}

public sealed class TagService(
	NewsFeedContext db,
	ILogger<TagService> logger,
	INotificationService notification) : ITagService
{
	public async Task<List<Tag>> GetAllAsync(TagFilters? filters = null)
	{
		filters ??= new TagFilters();

		var query = db.Tags.AsQueryable();

		if (!string.IsNullOrEmpty(filters.Name))
			query = query.Where(t => EF.Functions.Like(t.Name, filters.Name.LikeConcat()));

		if (!string.IsNullOrEmpty(filters.Slug))
			query = query.Where(t => EF.Functions.Like(t.Slug, filters.Slug.LikeConcat()));

		if (filters.IsActive.HasValue)
			query = query.Where(t => t.IsActive == filters.IsActive);

		return await query.ToListAsync();
	}

	public async Task<Tag?> GetByIdAsync(long id) => await db.Tags.FirstOrDefaultAsync(f => f.Id == id);

	public async Task<Tag?> CreateAsync(Tag model)
	{
		var added = (await db.Tags.AddAsync(model)).Entity;
		await db.SaveChangesAsync();
		return added;
	}

	public async Task<Tag?> UpdateAsync(Tag model, long loggedUserId, string loggedUserName)
	{
		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.Tags.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"Tag Id {model.Id} Updated");
		}

		return ent;
	}

	public async Task<Tag?> PatchAsync(Tag model, long loggedUserId, string loggedUserName)
	{
		var ent = await GetByIdAsync(model.Id);
		if (ent == null) return null;

		if (ent.EntityUpdated(model))
		{
			ent.UpdatedAt = DateTime.Now;
			ent.UpdatedBy = loggedUserName;
			db.Tags.Update(ent);
			await db.SaveChangesAsync();
			logger.LogInformation($"Tag Id {model.Id} Patched");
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

		db.Tags.Update(ent);
		await db.SaveChangesAsync();

		logger.LogInformation($"Tag Id {id} Deleted");

		return true;
	}
}
