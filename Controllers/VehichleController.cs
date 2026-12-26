using CarTracker.Data;
using CarTracker.Models;
using Microsoft.AspNetCore.Mvc;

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

		[HttpGet]
		public IActionResult GetAll()
		{
			var Vehicle = _context.Vehicles.ToList();
			return Ok(Vehicle);

		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var vehicle = _context.Vehicles.FirstOrDefault(x => x.Id == id);
			return Ok(vehicle);
		}

		[HttpPost]
		public IActionResult Post(Vehicle vehicle)
		{

			if (!_context.Vehicles.Any(v => v.Id == vehicle.Id))
				return BadRequest("There is no car with this ID");


			_context.Vehicles.Add(vehicle);
			_context.SaveChanges();
			return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, vehicle);
		}

		[HttpPut("{id}")]
		public IActionResult Put(int id, Vehicle updatedVehicle)
		{
			var current =_context.Vehicles.FirstOrDefault(x=>x.Id == id);
			current.Brand= updatedVehicle.Brand;
			current.Model= updatedVehicle.Model;
			current.Year= updatedVehicle.Year;
			_context.SaveChanges();
			return NoContent();


		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{

			var izbrisan = _context.Vehicles.FirstOrDefault(x => x.Id == id);
			_context.Vehicles.Remove(izbrisan);
			_context.SaveChanges();
			return NoContent();


		}

	}
}
