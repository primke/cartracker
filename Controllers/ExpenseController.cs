using CarTracker.Data;
using CarTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CarTracker.Controllers
{

	[ApiController]
	[Route("[controller]")]
	public class ExpenseController : ControllerBase
	{
		private readonly AppDbContext _context;
		public ExpenseController(AppDbContext context)
		{
			_context = context;
		}
		private int GetCurrentUserId()
		{
			return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
		}


		[Authorize]
		[HttpGet("by-brand/{carBrand}")]
		public ActionResult Get(string carBrand)
		{
			// CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE NE DELA
			// CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE NE DELA
			// CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE NE DELA
			// CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE NE DELA
			// CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE NE DELA
			var brandTest = _context.Expenses.Where(e=> e.Vehicle.Brand==carBrand).Include(e => e.Vehicle).ToList();
			return Ok(brandTest);

			//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!


		}


		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{

			var userId= GetCurrentUserId();

			var Expense = _context.Expenses.Where(e=>e.Vehicle.UserId==userId).Include(e => e.Vehicle).ToList();
			return Ok(Expense);

		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{

			var expense=_context.Expenses.FirstOrDefault(x => x.Id == id);
			
			return Ok(expense);


		}



		[Authorize]
		[HttpPost]
		public IActionResult Post(Expense expense)
		{
			var userId = GetCurrentUserId();

			if (!_context.Vehicles.Any(v=>v.Id==expense.VehicleId&&v.UserId==userId))
				return BadRequest("Nimas tega avta!");

			_context.Expenses.Add(expense);
			_context.SaveChanges();
			return NoContent();

		}
		[Authorize]
		[HttpPut("{id}")]
		public IActionResult Put(int id, Expense newExpense)
		{

			var user = GetCurrentUserId();

			var trenutni = _context.Expenses.FirstOrDefault(e => e.Id == id && e.Vehicle.UserId == user);

			if (!_context.Vehicles.Any(v=>v.Id==newExpense.VehicleId&&v.UserId==user))
				return BadRequest("Nimas tega vozila kolega!");

			if (trenutni == null) return NotFound();

			if (!_context.Vehicles.Any(v => v.Id == newExpense.VehicleId))
				return BadRequest("Vozilo z tem ID-jem ne obstaja.");


			trenutni.NameOfExpense = newExpense.NameOfExpense;
			trenutni.Description=newExpense.Description;
			trenutni.Cost=newExpense.Cost;
			trenutni.VehicleId = newExpense.VehicleId;
			_context.SaveChanges();
			return NoContent();

		}


		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{

			var izbrisan= _context.Expenses.FirstOrDefault(e=>e.Id==id);
			_context.Expenses.Remove(izbrisan);
			_context.SaveChanges();
			return NoContent();




		}





	}
}
