using AutoMapper;
using FitZoneAPI.DTO.Gym;
using FitZoneAPI.Entities;
using FitZoneAPI.Repositories.Interfaces;
using FitZoneAPI.Services.Interfaces;
using FitZoneAPI.Controllers;
using Microsoft.EntityFrameworkCore;

namespace FitZoneAPI.Services
{
    public class GymService : IGymService
    {
        private readonly IGymRepository _gymRepository;
        private readonly IMapper _mapper;
        public GymService(IGymRepository gymRepository, IMapper mapper)
        {
            _gymRepository = gymRepository;
            _mapper = mapper;
        }

        public async Task<List<Gym>> GetAllGymsAsync()
        {
            return await _gymRepository.GetAllAsync();
        }

        public async Task<Gym?> GetGymByIdAsync(int id)
        {
            return await _gymRepository.GetByIdAsync(id);
        }

        public async Task<Gym> AddGymAsync(GymCreateDTO gymCreateDTO)
        {
            if (gymCreateDTO.Name == null)
            {
                throw new ArgumentException("Gym Name is required.");
            }

            var existing = await _gymRepository.GetByNameAsync(gymCreateDTO.Name);
            if (existing != null)
            {
                throw new InvalidOperationException($"Gym '{gymCreateDTO.Name}' already exists.");
            }

            var gym = _mapper.Map<Gym>(gymCreateDTO);
            gym.CreatedDate = DateTime.UtcNow;

            await _gymRepository.AddAsync(gym);
            await _gymRepository.SaveChangesAsync();

            return gym;
        }

        public async Task<Gym> UpdateGymAsync(int id, GymUpdateDTO gymUpdateDTO)
        {
            if (gymUpdateDTO.Id == null || id != gymUpdateDTO.Id)
            {
                throw new ArgumentException("Invalid or mismatched Gym Id.");
            }

            var existingGym = await _gymRepository.GetByIdAsync(id);
            if (existingGym == null)
            {
                throw new KeyNotFoundException($"Gym '{id}' not found.");
            }

            var duplicate = await _gymRepository.GetByNameAsync(gymUpdateDTO.Name, excludeId: id);
            if (duplicate != null)
            {
                throw new InvalidOperationException($"Gym with name '{gymUpdateDTO.Name}' already exists.");
            }

            _mapper.Map(gymUpdateDTO, existingGym);
            existingGym.UpdatedDate = DateTime.UtcNow;

            await _gymRepository.SaveChangesAsync();
            return existingGym;
        }

        public async Task<Gym> DeleteGymByIdAsync(int id)
        {
            var existing = await _gymRepository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Gym '{id}' not found.");
            }
            await _gymRepository.DeleteAsync(existing);
            await _gymRepository.SaveChangesAsync();
            return existing;
        }


    }
}

