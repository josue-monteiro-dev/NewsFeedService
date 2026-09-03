using Microsoft.AspNetCore.Mvc;
using NewsFeedApp.Data.Dtos;
using NewsFeedApp.Services;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(
  	IUserService service,
  	INotificationService notification) : ControllerBase
{
	// GET /user/2
	[HttpGet("{id:long}")]
	[ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Get([FromRoute] long id)
	{
		var entitie = await service.GetByIdAsync(id);
		if (entitie is null) return NotFound();
		return Ok(entitie.ToDto());
	}

	// GET /user?Filter=ana&IsActive=true&OrderBy=1...
	[HttpGet]
	[ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	public async Task<IActionResult> GetAll([FromQuery] UserFilters filters)
	{
		var list = await service.GetAllAsync(filters);
		if (list.Count == 0) return NoContent();
		return Ok(list.ToDto());
	}

	// POST /user
	[HttpPost]
	[ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Create(
		[FromBody] CreateUserDto model,
		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var created = await service.CreateAsync(model.ToEntitie());

		if (notification.HasNotifications)
			return BadRequest(notification.Notifications);

		return CreatedAtAction(nameof(Get), new { id = created!.Id }, created.ToDto());
	}

	// PUT /user
	[HttpPut]
	[ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Update(
  		[FromBody] UserDto model,
  		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
  		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var updated = await service.UpdateAsync(model.ToEntitie(), loggedUserId, loggedUserName);

		if (updated is null && notification.HasNotifications)
			return BadRequest(notification.Notifications);

		if (updated is null) return NotFound();

		return Ok(updated.ToDto());
	}

	// PATCH /user
	[HttpPatch]
	[ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Patch(
  		[FromBody] UserDto model,
  		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
  		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var patched = await service.PatchAsync(model.ToEntitie(), loggedUserId, loggedUserName);

		if (patched is null && notification.HasNotifications)
			return BadRequest(notification);

		if (patched is null)
			return NotFound();

		return Ok(patched.ToDto());
	}

	// DELETE /user/2
	[HttpDelete("{id:long}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Delete(
  		[FromRoute] long id,
  		[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
  		[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
	{
		var result = await service.DeleteAsync(id, loggedUserId, loggedUserName);
		if (result is null) return NotFound();
		return NoContent();
	}
}
