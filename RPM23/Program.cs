using Microsoft.EntityFrameworkCore;
using RPM23.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connection = "Server=(localdb)\\MSSQLLocalDB;Database=StoreDB;Trusted_Connection=True;Encrypt=false;";
builder.Services.AddDbContext<StoreDbContext>(options => options.UseSqlServer(connection));

builder.Services.AddControllers().AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

// Явно указываем HTTP порт (5290)
builder.WebHost.UseUrls("http://localhost:5290");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ⚠️ ВАЖНО: Закомментировать или удалить эту строку!
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();