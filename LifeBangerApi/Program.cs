using LifeBangerApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDatabaseConnection(builder.Configuration);
builder.Services.AddScalarOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseHttpsRedirection();
app.Run();