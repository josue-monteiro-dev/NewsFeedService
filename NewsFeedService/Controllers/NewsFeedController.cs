using Microsoft.AspNetCore.Mvc;
using NewsFeedApp.Data.Entities;
using NewsFeedApp.Services;

namespace NewsFeedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsFeedController(INewsFeedService newsFeedService) : ControllerBase
{
	/// <summary>
	/// Obter notícia por ID
	/// </summary>
	[HttpGet("{id}")]
	public async Task<IActionResult> Get(int id)
	{
		var result = await newsFeedService.GetByIdAsync(id);

		if (!result.IsSuccess)
			return BadRequest(new { errors = result.Messages });

		return Ok(result.Data);
	}

	/// <summary>
	/// Obter todas as notícias com filtros opcionais
	/// </summary>
	[HttpGet]
	public async Task<IActionResult> GetAll([FromQuery] Filters filters)
	{
		var result = await newsFeedService.GetAsync(filters);

		if (!result.IsSuccess)
			return BadRequest(new { errors = result.Messages });

		return Ok(result.Data);
	}

	/// <summary>
	/// Adicionar nova notícia
	/// </summary>
	[HttpPost]
	public async Task<IActionResult> Add([FromBody] NewsFeedItem newsFeedItem)
	{
		if (newsFeedItem == null)
			return BadRequest(new { errors = new[] { "Corpo da requisição é obrigatório" } });

		var result = await newsFeedService.AddAsync(newsFeedItem);

		if (!result.IsSuccess)
			return BadRequest(new { errors = result.Messages });

		return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data);
	}

	/// <summary>
	/// Atualizar notícia existente
	/// </summary>
	[HttpPut("{id}")]
	public async Task<IActionResult> Update(int id, [FromBody] NewsFeedItem newsFeedItem)
	{
		if (newsFeedItem == null)
			return BadRequest(new { errors = new[] { "Corpo da requisição é obrigatório" } });

		newsFeedItem.Id = id;

		var result = await newsFeedService.UpdateAsync(newsFeedItem);

		if (!result.IsSuccess)
			return BadRequest(new { errors = result.Messages });

		return Ok(result.Data);
	}

	/// <summary>
	/// Deletar notícia por ID
	/// </summary>
	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(int id)
	{
		var result = await newsFeedService.DeleteAsync(id);

		if (!result.IsSuccess)
			return BadRequest(new { errors = result.Messages });

		return NoContent();
	}
}

