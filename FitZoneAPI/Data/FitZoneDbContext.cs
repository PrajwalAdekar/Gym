using FitZoneAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitZoneAPI.Data
{
    public class FitZoneDbContext : DbContext
    {
        public FitZoneDbContext(DbContextOptions<FitZoneDbContext> options) : base(options)
        {

        }
        public DbSet<Gym> Gyms { get; set; }
    }
}
