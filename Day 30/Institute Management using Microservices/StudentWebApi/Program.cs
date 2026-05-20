using StudentLibrary.Models;
using StudentLibrary.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
StudentDBContext context = new StudentDBContext();
context.Database.EnsureCreated();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IStudentRepository, EFStudentRepository>();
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
