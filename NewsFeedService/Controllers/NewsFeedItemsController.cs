using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsFeedItemsController(NewsFeedContext db) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var items = await db.NewsFeedItems.Include(n => n.Category).ToListAsync();
		return Ok(items);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get(long id)
	{
		var item = await db.NewsFeedItems.Include(n => n.Comments).FirstOrDefaultAsync(n => n.Id == id);
		if (item == null) return NotFound();
		return Ok(item);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] NewsFeedItem model)
	{
		var added = (await db.NewsFeedItems.AddAsync(model)).Entity;
		await db.SaveChangesAsync();
		return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update(long id, [FromBody] NewsFeedItem model)
	{
		var item = await db.NewsFeedItems.FindAsync(id);
		if (item == null) return NotFound();
		item.Title = model.Title;
		item.Body = model.Body;
		item.AllowComments = model.AllowComments;
		db.NewsFeedItems.Update(item);
		await db.SaveChangesAsync();
		return Ok(item);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(long id)
	{
		var item = await db.NewsFeedItems.FindAsync(id);
		if (item == null) return NotFound();
		db.NewsFeedItems.Remove(item);
		await db.SaveChangesAsync();
		return NoContent();
	}
}
