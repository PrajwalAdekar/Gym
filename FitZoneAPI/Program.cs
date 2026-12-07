using Microsoft.EntityFrameworkCore;
using FitZoneAPI.Data;
using FitZoneAPI.Entities;
using FitZoneAPI.DTO;
using FitZoneAPI.DTO.Gym;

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

builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<Gym, GymDTO>().ReverseMap();
    o.CreateMap<Gym, GymCreateDTO>().ReverseMap();
    o.CreateMap<Gym, GymUpdateDTO>().ReverseMap();
});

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
