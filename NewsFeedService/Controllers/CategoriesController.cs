using Microsoft.AspNetCore.Mvc;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Data.Dtos;
using NewsFeedApp.Services;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService service, INotificationService notification) : ControllerBase
{
	[HttpGet]
	[ProducesResponseType(typeof(List<Category>), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	public async Task<IActionResult> GetAll([FromQuery] CategoryFilters? filters)
	{
		var items = await service.GetAllAsync(filters);
		if (items.Count == 0) return NoContent();
		return Ok(items);
	}

	[HttpGet("{id:long}")]
	[ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Get(long id)
	{
		var item = await service.GetByIdAsync(id);
		if (item == null) return NotFound();
		return Ok(item);
	}

	[HttpPost]
	[ProducesResponseType(typeof(Category), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Create(
		[FromBody] Category model,
		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var added = await service.CreateAsync(model);

		if (notification.HasNotifications)
			return BadRequest(notification.Notifications);

		return CreatedAtAction(nameof(Get), new { id = added!.Id }, added);
	}

	[HttpPut("{id:long}")]
	[ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Update(
		long id,
		[FromBody] Category model,
		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		model.Id = id;
		var updated = await service.UpdateAsync(model, loggedUserId, loggedUserName);

		if (updated is null && notification.HasNotifications)
			return BadRequest(notification.Notifications);

		if (updated is null) return NotFound();

		return Ok(updated);
	}

	[HttpPatch("{id:long}")]
	[ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Patch(
		long id,
		[FromBody] Category model,
		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		model.Id = id;
		var patched = await service.PatchAsync(model, loggedUserId, loggedUserName);

		if (patched is null && notification.HasNotifications)
			return BadRequest(notification.Notifications);

		if (patched is null) return NotFound();

		return Ok(patched);
	}

	[HttpDelete("{id:long}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Delete(
		long id,
		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var result = await service.DeleteAsync(id, loggedUserId, loggedUserName);

		if (result is null && notification.HasNotifications)
			return BadRequest(notification.Notifications);

		if (result is null) return NotFound();

		return NoContent();
	}
}
