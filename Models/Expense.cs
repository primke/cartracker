using System.ComponentModel.DataAnnotations;

namespace CarTracker.Models
{
	public class Expense
	{
		public int Id { get; set; }
		[Required] [StringLength(100)]
		public string NameOfExpense { get; set; } = "";
		 [StringLength(1000)]
		public string Description { get; set; } = "";
		[Range(0, 1000000)]
		public int Cost { get; set; }

		
		[Range(1, int.MaxValue)]
		public int VehicleId { get; set; }
		public Vehicle? Vehicle { get; set; }
	}
}