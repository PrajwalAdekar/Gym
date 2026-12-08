using FitZoneAPI.Entities;

namespace FitZoneAPI.Repositories.Interfaces
{
    public interface IGymRepository
    {
        Task<List<Gym>> GetAllAsync();
        Task<Gym?> GetByIdAsync(int id);
        Task<Gym?> GetByNameAsync(string name, int? excludeId = null);
        Task AddAsync(Gym gym);
        Task SaveChangesAsync();
        Task DeleteAsync(Gym gym);
    }
}
