using FitZoneAPI.Data;
using FitZoneAPI.Entities;
using FitZoneAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitZoneAPI.Repositories
{
    public class GymRepository : IGymRepository
    {
        private readonly FitZoneDbContext _dbContext;
        public GymRepository(FitZoneDbContext dbContext)
        {
            _dbContext = dbContext;
        }
       public async Task<List<Gym>> GetAllAsync()
        {
            return await _dbContext.Gyms.ToListAsync();
        }
        public async Task<Gym?> GetByIdAsync(int id)
        {
            return await _dbContext.Gyms.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Gym?> GetByNameAsync(string name, int? excludeId = null)
        {
            return await _dbContext.Gyms.FirstOrDefaultAsync(x =>
                x.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || x.Id != excludeId.Value));
        }

        public async Task AddAsync(Gym gym)
        {
            await _dbContext.Gyms.AddAsync(gym);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Gym gym)
        {
            _dbContext.Gyms.Remove(gym);
            //return Task.CompletedTask;
        }
    }
}
