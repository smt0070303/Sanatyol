using System;
using Microsoft.EntityFrameworkCore;
using Sanatyol.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection string'i oku
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. DbContext'i SQL Server ile kaydet
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles(); // index.html'i otomatik bulur
app.UseStaticFiles();  // wwwroot klasörünü dýþarý açar
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();
