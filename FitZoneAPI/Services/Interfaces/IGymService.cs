using FitZoneAPI.DTO.Gym;
using FitZoneAPI.Entities;

namespace FitZoneAPI.Services.Interfaces
{
    public interface IGymService
    {
        Task<List<Gym>> GetAllGymsAsync();
        Task<Gym?> GetGymByIdAsync(int id);
        Task<Gym> AddGymAsync(GymCreateDTO gymCreateDTO);
        Task<Gym> UpdateGymAsync(int id, GymUpdateDTO gymUpdateDTO);
        Task<Gym> DeleteGymByIdAsync(int id);
    } 
}

