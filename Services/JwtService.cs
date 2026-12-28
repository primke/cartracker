using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CarTracker.Services
{
	public class JwtService
	{
		private readonly IConfiguration _config;
		public JwtService(IConfiguration config)
		{
			_config = config;
		}
		public string GenerateToken(int userId, string username)
		{
			var jwtSettings = _config.GetSection("JwtSettings");
			var secretKey = jwtSettings["SecretKey"]!;
			var issuer = jwtSettings["Issuer"]!;
			var audience = jwtSettings["Audience"]!;
			var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"]!);

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
			new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
			new Claim(JwtRegisteredClaimNames.UniqueName, username),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
		};
			var token = new JwtSecurityToken(
		   issuer: issuer,
		   audience: audience,
		   claims: claims,
		   expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
		   signingCredentials: creds
	   );

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
