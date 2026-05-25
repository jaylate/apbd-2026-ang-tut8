using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_2026_ang_tut8.Entities;

[Table("PCComponents")]
[PrimaryKey(nameof(PCId), nameof(ComponentCode))]
public class PCComponent
{
	public int PCId { get; set; }
	public string ComponentCode { get; set; } = null!;

	public int Amount { get; set; }

	[ForeignKey(nameof(PCId))]
	public PC PC { get; set; } = null!;
	[ForeignKey(nameof(ComponentCode))]
	public Component Component { get; set; } = null!;
}
