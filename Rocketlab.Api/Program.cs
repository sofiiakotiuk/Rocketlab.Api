using Microsoft.EntityFrameworkCore;
using Rocketlab.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
builder.Services.AddDbContext<RocketlabContext>(options=>options.UseInMemoryDatabase("RocketDb"));
var app = builder.Build();

//app.MapGet("/root", () => "Hello World!");
await app.SeedData();
app.MapEndpoints();
app.Run();
