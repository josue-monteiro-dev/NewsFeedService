using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(NewsFeedContext db) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var items = await db.Categories.ToListAsync();
		return Ok(items);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get(long id)
	{
		var item = await db.Categories.FindAsync(id);
		if (item == null) return NotFound();
		return Ok(item);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] Category model)
	{
		var added = (await db.Categories.AddAsync(model)).Entity;
		await db.SaveChangesAsync();
		return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(long id)
	{
		var item = await db.Categories.FindAsync(id);
		if (item == null) return NotFound();
		db.Categories.Remove(item);
		await db.SaveChangesAsync();
		return NoContent();
	}
}
