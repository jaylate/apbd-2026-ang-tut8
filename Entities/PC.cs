using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_2026_ang_tut8.Entities;

[Table("PCs")]
public class PC
{
	[Key]
	public int Id { get; set; }

	[MaxLength(50)]
	public string Name { get; set; } = null!;

	public float Weight { get; set; }

	public int Warranty { get; set; }

	[Column(TypeName = "datetime")]
	public DateTime CreatedAt { get; set; }

	public int Stock { get; set; }

	public ICollection<PCComponent> PCComponents { get; set; } = [];
}
