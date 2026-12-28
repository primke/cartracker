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

		public int UserId { get; set; }
		public User? User { get; set; }

		public List<Expense> Expenses { get; set; } = new();
	}
}