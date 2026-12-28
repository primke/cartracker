using CarTracker.Data;
using CarTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarTracker.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class VehichleController : ControllerBase
	{
		private readonly AppDbContext _context;
		public VehichleController(AppDbContext context)
		{
			_context = context;
		}
		private int GetCurrentUserId()
		{
			return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
		}

		[Authorize]
		[HttpGet]
		public IActionResult GetAll()
		{
			var userId = GetCurrentUserId();

			var vehicles = _context.Vehicles.Where(v=>v.UserId == userId).ToList();
			
			return Ok(vehicles);

		}
		[Authorize]
		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var userId = GetCurrentUserId();

			var vehicle = _context.Vehicles.Where(v => v.UserId == userId).FirstOrDefault(x => x.Id == id);
			if (vehicle == null) return NotFound();
			return Ok(vehicle);
		}
		[Authorize]
		[HttpPost]
		public IActionResult Post(Vehicle vehicle)
		{


			var userId = GetCurrentUserId();

			vehicle.UserId = userId;



			_context.Vehicles.Add(vehicle);
			_context.SaveChanges();
			return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, vehicle);
		}
		[Authorize]
		[HttpPut("{id}")]
		public IActionResult Put(int id, Vehicle updatedVehicle)


		{


			var userId = GetCurrentUserId();



			var current = _context.Vehicles.FirstOrDefault(v => v.Id == id && v.UserId == userId);
			current.Brand= updatedVehicle.Brand;
			current.Model= updatedVehicle.Model;
			current.Year= updatedVehicle.Year;
			_context.SaveChanges();
			return NoContent();


		}
		[Authorize]

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			var userId = GetCurrentUserId();

			var izbrisan = _context.Vehicles.FirstOrDefault(v => v.Id == id&&v.UserId==userId);
			if (izbrisan == null)
			{
				return NotFound(); 
			}
			_context.Vehicles.Remove(izbrisan);
			_context.SaveChanges();
			return NoContent();


		}

	}
}
