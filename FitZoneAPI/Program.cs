using Microsoft.EntityFrameworkCore;
using FitZoneAPI.Data;
using FitZoneAPI.Entities;
using FitZoneAPI.DTO;
using FitZoneAPI.DTO.Gym;
using FitZoneAPI.Repositories.Interfaces;
using FitZoneAPI.Repositories;
using FitZoneAPI.Services.Interfaces;
using FitZoneAPI.Services;
using FitZoneAPI.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

//db connection
builder.Services.AddDbContext<FitZoneDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Automapper to map
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<Gym, GymDTO>().ReverseMap();
    o.CreateMap<Gym, GymCreateDTO>().ReverseMap();
    o.CreateMap<Gym, GymUpdateDTO>().ReverseMap();
});

//inretfaces
builder.Services.AddScoped<IGymRepository, GymRepository>();
builder.Services.AddScoped<IGymService, GymService>();

//exceptions
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseExceptionHandler();

app.MapControllers();

app.Run();
