using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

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

app.MapGet("/", () => "API is running");

app.MapGet("app/dias_ubnigazhyp1_gmail_com", (
    [FromQuery] string x,
    [FromQuery] string y) =>
{
    ulong num1, num2;
    ulong a, b;
    if (UInt64.TryParse(x, out num1) && UInt64.TryParse(y, out num2) && num1 != 0 && num2 != 0)
    {
        a = num1 > num2? num1 : num2;
        b = num1 > num2? num2 : num1;
    }
    else
    {
        return "NaN";
    }

    ulong z = a - (ulong)(a / b) * b;

    while (z != 0)
    {
        a = b;
        b = z;

        z = a - (ulong)(a / b) * b;
    }

    return (((BigInteger)num1 * (BigInteger)num2) / b).ToString();
});

app.Run();
