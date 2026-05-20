using SupplierLibrary.Models;
using SupplierLibrary.Repos;

var builder = WebApplication.CreateBuilder(args);
SupplierDBContext context = new SupplierDBContext();
context.Database.EnsureCreated();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ISupplierRepository, EFSupplierRepository>();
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
