using apbd_2026_ang_tut8.DTOs;
using apbd_2026_ang_tut8.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_2026_ang_tut8.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
	private readonly IDbService _dbService;

	public PcsController(IDbService dbService)
	{
		_dbService = dbService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var pcs = await _dbService.GetAllPCs();
		return Ok(pcs);
	}

	[HttpGet("{id:int}/components")]
	public async Task<IActionResult> GetById([FromRoute] int id)
	{
		var pc = await _dbService.GetPCWithComponentsById(id);
		if (pc == null) return NotFound();
		return Ok(pc);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] AddPCDto dto)
	{
		if (!ModelState.IsValid) return BadRequest(ModelState);
		var pc = await _dbService.AddPC(dto);
		return CreatedAtAction(nameof(GetAll), new { id = pc.Id }, pc);
	}

	[HttpPut("{id:int}")]
	public async Task<IActionResult> Update([FromRoute] int id, [FromBody] AddPCDto dto)
	{
		if (!ModelState.IsValid) return BadRequest(ModelState);
		var pc = await _dbService.UpdatePC(id, dto);
		if (pc == null) return NotFound();
		return Ok(pc);
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete([FromRoute] int id)
	{
		var deleted = await _dbService.DeletePC(id);
		if (!deleted) return NotFound();
		return NoContent();
	}
}
