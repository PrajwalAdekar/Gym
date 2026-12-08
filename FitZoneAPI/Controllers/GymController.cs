using AutoMapper;
using FitZoneAPI.Data;
using FitZoneAPI.DTO.Gym;
using FitZoneAPI.Entities;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using FitZoneAPI.Repositories.Interfaces;
using FitZoneAPI.Services.Interfaces;


namespace FitZoneAPI.Controllers
{
    [Route("api/gym")]
    [ApiController]
    public class GymController : ControllerBase
    {
        //private readonly FitZoneDbContext _dbContext;
        //private readonly IMapper _mapper;
        private readonly IGymService _gymService;

        public GymController(IGymService gymService)
        {
            _gymService = gymService;
        }

        [HttpGet]
        public async Task<IActionResult> GetGym()
        {
            var gyms = await _gymService.GetAllGymsAsync();
            return Ok(gyms);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetGymById(int id)
        {
            var gym = await _gymService.GetGymByIdAsync(id);
            if (gym == null)
            {
                return NotFound(new { message = $"Gym '{id}' not found." });
            }
            return Ok(gym);
        }

        [HttpPost]
        public async Task<ActionResult> CreateGym(GymCreateDTO gymCreateDTO)
        {
            var gym = await _gymService.AddGymAsync(gymCreateDTO);
            return CreatedAtAction(nameof(GetGymById), new { id = gym.Id }, gym);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> UpdateGym(int id, GymUpdateDTO gymUpdateDTO)
        {
            var gym = await _gymService.UpdateGymAsync(id, gymUpdateDTO);
            return Ok(gym);
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteGym(int id)
        {
            await _gymService.DeleteGymByIdAsync(id);

            return Ok(new { message = $"Gym '{id}' deleted successfully." });
        }

    }
}

