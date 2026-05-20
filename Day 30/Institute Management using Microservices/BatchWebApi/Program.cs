using BatchLibrary.Models;
using BatchLibrary.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
BatchDBContext context = new BatchDBContext();
context.Database.EnsureCreated();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IBatchRepository, EFBatchRepository>();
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
