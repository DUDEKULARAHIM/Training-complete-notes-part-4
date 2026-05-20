using POLibrary.Models;
using POLibrary.Repos;

var builder = WebApplication.CreateBuilder(args);
PODBContext context = new PODBContext();
context.Database.EnsureCreated();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IPOMasterRepository, EFPOMasterRepository>();
builder.Services.AddScoped<IPODetailRepository, EFPODetailRepository>();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
