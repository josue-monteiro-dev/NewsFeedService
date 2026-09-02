using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController(NewsFeedContext db) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var items = await db.Tags.ToListAsync();
		return Ok(items);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get(long id)
	{
		var item = await db.Tags.FindAsync(id);
		if (item == null) return NotFound();
		return Ok(item);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] Tag model)
	{
		var added = (await db.Tags.AddAsync(model)).Entity;
		await db.SaveChangesAsync();
		return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(long id)
	{
		var item = await db.Tags.FindAsync(id);
		if (item == null) return NotFound();
		db.Tags.Remove(item);
		await db.SaveChangesAsync();
		return NoContent();
	}
}
