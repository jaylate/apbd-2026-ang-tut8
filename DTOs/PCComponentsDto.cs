using System.Text.Json.Serialization;

namespace apbd_2026_ang_tut8.DTOs;

public class PCComponentsDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public float Weight { get; set; }
	public int Warranty { get; set; }
	public DateTime CreatedAt { get; set; }
	public int Stock { get; set; }

	[JsonPropertyName("components")]
	public IEnumerable<PCComponentDto> Components { get; set; } = [];
}

public class PCComponentDto
{
	public int Amount { get; set; }
	public ComponentDto Component { get; set; } = null!;
}
