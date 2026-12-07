using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "taskmanager.db");
var connectionString = builder.Configuration.GetConnectionString("TaskManager")
    ?? $"Data Source={databasePath}";

builder.Services.AddDbContext<TaskManagerDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<TaskManagerDbContext>();
    database.Database.EnsureCreated();
}

app.Run();

public partial class Program
{
}
