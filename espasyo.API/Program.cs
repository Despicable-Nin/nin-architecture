var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<espasyo.API.Services.JwtTokenService>();
builder.Services.AddScoped<espasyo.API.Services.IUserService, espasyo.API.Services.UserService>();
builder.Services.AddScoped<espasyo.API.Services.IncidentService>();
builder.Services.AddScoped<espasyo.API.Services.AnalysisRunService>();
builder.Services.AddScoped<espasyo.API.Services.ForecastRunService>();
builder.Services.AddScoped<espasyo.API.Services.ForecastPreferencesService>();
builder.Services.AddScoped<espasyo.API.Services.ManpowerService>();
builder.Services.AddScoped<espasyo.API.Services.PrecinctsService>();
builder.Services.AddScoped<espasyo.API.Services.StreetService>();
builder.Services.AddScoped<espasyo.API.Services.IGeocodeService, espasyo.API.Services.GeocodeService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();