using System.ComponentModel.DataAnnotations;
namespace CarTracker.Models
{
	public class Vehicle
	{
		public int Id { get; set; }
		[Required] [StringLength(50)]
		public string Brand { get; set; } = "";
		[Required] [StringLength(50)]
		public string Model { get; set; } = "";
		[Range(1900, 2100)]
		public int Year { get; set; }

		// 1 : N – eno vozilo ima več stroškov
		public List<Expense> Expenses { get; set; } = new();
	}
}