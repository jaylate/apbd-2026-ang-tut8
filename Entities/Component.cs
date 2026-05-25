using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_2026_ang_tut8.Entities;

[Table("Components")]
public class Component
{
	[Key]
	[MaxLength(10)]
	[Column(TypeName = "char(10)")]
	public string Code { get; set; } = null!;

	[MaxLength(300)]
	public string Name { get; set; } = null!;

	public string Description { get; set; } = null!;


	public ICollection<PCComponent> PCComponents { get; set; } = [];

	public int ComponentTypeId { get; set; }
	public int ComponentManufacturerId { get; set; }

	[ForeignKey(nameof(ComponentTypeId))]
	public ComponentType ComponentType { get; set; } = null!;
	[ForeignKey(nameof(ComponentManufacturerId))]
	public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
}
