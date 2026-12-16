using Microsoft.AspNetCore.Mvc;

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
    [FromQuery] uint x,
    [FromQuery] uint y) =>
{
    uint a = x > y? x : y;
    uint b = x < y? x : y;
    uint z = a - (uint)(a / b) * b;

    while (z != 0)
    {
        a = b;
        b = z;

        z = a - (uint)(a / b) * b;
    }

    return x * y / b;
});

app.Run();
