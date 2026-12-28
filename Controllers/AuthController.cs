using CarTracker.Data;
using CarTracker.Models;
using CarTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarTracker.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly AppDbContext _context;
		private readonly JwtService _jwtService;
		public AuthController(AppDbContext context, JwtService jwtService)
		{
			_context = context;
			_jwtService = jwtService;
		}



		[HttpPost("register")]
		public IActionResult Register([FromBody] AuthRequest request)
		{
			if(_context.Users.Any(u=>u.Username == request.Username))
				return BadRequest("Uporabnik s tem imenom že obstaja.");

			var user = new User
			{
				Username = request.Username,
				PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
			};

			_context.Users.Add(user);
			_context.SaveChanges();

			return Ok("Uporabnik ustvarjen.");

		}

		[HttpPost("login")]
		public IActionResult Login([FromBody] AuthRequest request)
		{


			var user=_context.Users.FirstOrDefault(u=>u.Username == request.Username);
			if (user == null)
				return Unauthorized("Napačno uporabniško ime ali geslo.");


			if(!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
				return Unauthorized("Napačno uporabniško ime ali geslo.");

			var token = _jwtService.GenerateToken(user.Id, user.Username);

			return Ok(new { token });

		}


		public class AuthRequest
		{
			public string Username { get; set; } = "";
			public string Password { get; set; } = "";
		}


	}
}


