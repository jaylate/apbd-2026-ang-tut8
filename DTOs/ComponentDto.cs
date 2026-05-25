namespace apbd_2026_ang_tut8.DTOs;

public class ComponentDto
{
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public ManufacturerDto Manufacturer { get; set; } = null!;
	public ComponentTypeDto Type { get; set; } = null!;
}

public class ManufacturerDto
{
	public int Id { get; set; }
	public string Abbreviation { get; set; } = string.Empty;
	public string FullName { get; set; } = string.Empty;
	public DateTime FoundationDate { get; set; }
}

public class ComponentTypeDto
{
	public int Id { get; set; }
	public string Abbreviation { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
}
