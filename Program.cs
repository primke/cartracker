using CarTracker.Data;
using CarTracker.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlite("Data Source=app.db"));

builder.Services.AddControllers()
	.AddJsonOptions(options => //ce ne JSON loopa neke fore kuj neke
	{
		options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
	});
builder.Services.AddEndpointsApiExplorer(); // omogoèi Swashbucklu, da najde vse endpointe
builder.Services.AddSwaggerGen();           // generira /swagger/v1/swagger.json
builder.Services.AddScoped<JwtService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();     // servira JSON na /swagger/v1/swagger.json
	app.UseSwaggerUI();   // servira lepo UI stran na /swagger
}

// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();