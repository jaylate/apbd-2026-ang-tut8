using apbd_2026_ang_tut8.Data;
using apbd_2026_ang_tut8.DTOs;
using apbd_2026_ang_tut8.Entities;
using Microsoft.EntityFrameworkCore;

namespace apbd_2026_ang_tut8.Services;

public class DbService : IDbService
{
	private readonly AppDbContext _context;

	public DbService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<PCDto>> GetAllPCs()
	{
		return await _context.PCs
			.Select(p => new PCDto
			{
				Id = p.Id,
				Name = p.Name,
				Weight = p.Weight,
				Warranty = p.Warranty,
				CreatedAt = p.CreatedAt,
				Stock = p.Stock
			})
			.ToListAsync();
	}

	public async Task<PCComponentsDto?> GetPCWithComponentsById(int id)
	{
		var pc = await _context.PCs
			.Include(p => p.PCComponents)
				.ThenInclude(pc => pc.Component)
					.ThenInclude(c => c.ComponentType)
			.Include(p => p.PCComponents)
				.ThenInclude(pc => pc.Component)
					.ThenInclude(c => c.ComponentManufacturer)
			.FirstOrDefaultAsync(p => p.Id == id);

		if (pc == null) return null;

		return new PCComponentsDto
		{
			Id = pc.Id,
			Name = pc.Name,
			Weight = pc.Weight,
			Warranty = pc.Warranty,
			CreatedAt = pc.CreatedAt,
			Stock = pc.Stock,
			Components = pc.PCComponents.Select(pcc => new PCComponentDto
			{
				Amount = pcc.Amount,
				Component = new ComponentDto
				{
					Code = pcc.Component.Code,
					Name = pcc.Component.Name,
					Description = pcc.Component.Description,
					Manufacturer = new ManufacturerDto
					{
						Id = pcc.Component.ComponentManufacturer.Id,
						Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
						FullName = pcc.Component.ComponentManufacturer.FullName,
						FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
					},
					Type = new ComponentTypeDto
					{
						Id = pcc.Component.ComponentType.Id,
						Abbreviation = pcc.Component.ComponentType.Abbreviation,
						Name = pcc.Component.ComponentType.Name
					}
				}
			})
		};
	}

	public async Task<PCDto> AddPC(AddPCDto dto)
	{
		var pc = new PC
		{
			Name = dto.Name,
			Weight = dto.Weight,
			Warranty = dto.Warranty,
			CreatedAt = dto.CreatedAt,
			Stock = dto.Stock
		};

		_context.PCs.Add(pc);
		await _context.SaveChangesAsync();

		return new PCDto
		{
			Id = pc.Id,
			Name = pc.Name,
			Weight = pc.Weight,
			Warranty = pc.Warranty,
			CreatedAt = pc.CreatedAt,
			Stock = pc.Stock
		};
	}

	public async Task<PCDto?> UpdatePC(int id, AddPCDto dto)
	{
		var pc = await _context.PCs.FindAsync(id);
		if (pc == null) return null;

		pc.Name = dto.Name;
		pc.Weight = dto.Weight;
		pc.Warranty = dto.Warranty;
		pc.CreatedAt = dto.CreatedAt;
		pc.Stock = dto.Stock;

		await _context.SaveChangesAsync();

		return new PCDto
		{
			Id = pc.Id,
			Name = pc.Name,
			Weight = pc.Weight,
			Warranty = pc.Warranty,
			CreatedAt = pc.CreatedAt,
			Stock = pc.Stock
		};
	}

	public async Task<bool> DeletePC(int id)
	{
		var pc = await _context.PCs.FindAsync(id);
		if (pc == null) return false;

		_context.PCs.Remove(pc);
		await _context.SaveChangesAsync();
		return true;
	}
}
