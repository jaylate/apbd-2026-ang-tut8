using apbd_2026_ang_tut8.DTOs;

namespace apbd_2026_ang_tut8.Services;

public interface IDbService
{
	Task<IEnumerable<PCDto>> GetAllPCs();
	Task<PCComponentsDto?> GetPCWithComponentsById(int id);
	Task<PCDto> AddPC(AddPCDto dto);
	Task<PCDto?> UpdatePC(int id, AddPCDto dto);
	Task<bool> DeletePC(int id);
}
