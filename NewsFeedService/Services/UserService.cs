using LinqKit;
using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Dtos;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Data.Util;
using NewsFeedApp.Data.Validations;

namespace NewsFeedApp.Services;

public interface IUserService
{
	Task<User?> GetByIdAsync(long id);
	Task<List<User>> GetAllAsync(UserFilters filters);
	Task<User?> CreateAsync(User model);
	Task<User?> UpdateAsync(User model, long loggedUserId, string loggedUserName);
	Task<User?> PatchAsync(User model, long loggedUserId, string loggedUserName);
	Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName);
}

public sealed class UserService(
	NewsFeedContext db,
	ILogger<UserService> logger,
	INotificationService notification) : IUserService
{
	public async Task<User?> GetByIdAsync(long id) => await db.Users.FirstOrDefaultAsync(f => f.Id == id).ConfigureAwait(false);

	public async Task<List<User>> GetAllAsync(UserFilters filters)
	{
		var predicate = PredicateBuilder.New<User>(true);

		#region Filters

		if (filters.Id.HasValue)
			predicate.And(a => a.Id == filters.Id);

		if (filters.IsActive.HasValue)
			predicate.And(a => a.IsActive == filters.IsActive);

		if (filters.CreatedAt.HasValue && filters.CreatedAt > DateTime.MinValue)
			predicate.And(a => a.CreatedAt == filters.CreatedAt.Value.Date);

		if (filters.UpdatedAt.HasValue && filters.UpdatedAt > DateTime.MinValue)
			predicate.And(a => a.UpdatedAt == filters.UpdatedAt.Value.Date);

		if (filters.DeletedAt.HasValue && filters.DeletedAt > DateTime.MinValue)
			predicate.And(a => a.DeletedAt == filters.DeletedAt.Value.Date);

		if (!string.IsNullOrEmpty(filters.Filter))
		{
			predicate.And(a =>
				EF.Functions.Like(a.Name, filters.Filter.LikeConcat()) ||
				EF.Functions.Like(a.LeadSource, filters.Filter.LikeConcat())
			);
		}

		if (!string.IsNullOrEmpty(filters.Name))
			predicate.And(a => EF.Functions.Like(a.Name, filters.Name.LikeConcat()));

		if (!string.IsNullOrEmpty(filters.LeadSource))
			predicate.And(a => EF.Functions.Like(a.LeadSource, filters.LeadSource.LikeConcat()));

		if (filters.DateOfBirth.HasValue && filters.DateOfBirth > DateTime.MinValue)
			predicate.And(a => a.DateOfBirth == filters.DateOfBirth.Value.Date);

		#endregion

		var query = db.Users.Where(predicate);

		#region OrderBy

		query = filters?.OrderBy switch
		{
			"1" => query.OrderBy(o => o.Name),
			"2" => query.OrderByDescending(o => o.Name),
			"3" => query.OrderBy(o => o.CreatedAt),
			"4" => query.OrderByDescending(o => o.CreatedAt),
			_ => query.OrderBy(o => o.Id)
		};

		#endregion

#if DEBUG
		var queryString = query.ToQueryString();
#endif

		return await query.ToListAsync().ConfigureAwait(false);
	}

	public async Task<User?> CreateAsync(User model)
	{
		var validation = await model.ValidateCreateAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		var addResult = await db.Users.AddAsync(model).ConfigureAwait(false);
		await db.SaveChangesAsync().ConfigureAwait(false);

		return addResult.Entity;
	}

	public async Task<User?> UpdateAsync(User model, long loggedUserId, string loggedUserName)
	{
		var validation = await model.ValidateUpdateAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		var entitie = await GetByIdAsync(model.Id);
		if (entitie == null) return null;

		if (entitie.EntityUpdated(model))
		{
			entitie.UpdatedAt = DateTime.Now;
			entitie.UpdatedBy = loggedUserName;
			db.Users.Update(entitie);
			await db.SaveChangesAsync().ConfigureAwait(false);

			logger.LogInformation(string.Format("User Id {0} Updated", model.Id));
		}

		return entitie;
	}

	public async Task<User?> PatchAsync(User model, long loggedUserId, string loggedUserName)
	{
		var validation = await model.ValidatePatchAsync();
		if (!validation.IsValid)
		{
			notification.AddNotifications(validation);
			return default;
		}

		var entitie = await GetByIdAsync(model.Id);
		if (entitie == null) return null;

		if (entitie.EntityUpdated(model))
		{
			entitie.UpdatedAt = DateTime.Now;
			entitie.UpdatedBy = loggedUserName;
			db.Users.Update(entitie);
			await db.SaveChangesAsync().ConfigureAwait(false);

			logger.LogInformation(string.Format("User Id {0} Patched", model.Id));
		}

		return entitie;
	}

	public async Task<bool?> DeleteAsync(long id, long loggedUserId, string loggedUserName)
	{
		var entitie = await GetByIdAsync(id);
		if (entitie == null) return null;

		entitie.IsActive = false;
		entitie.DeletedAt = DateTime.Now;
		entitie.UpdatedBy = loggedUserName;

		db.Users.Update(entitie);
		await db.SaveChangesAsync().ConfigureAwait(false);

		logger.LogInformation(string.Format("User Id {0} Deleted", id));

		return true;
	}
}
