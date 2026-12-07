using AutoMapper;
using FitZoneAPI.Common;
using FitZoneAPI.Data;
using FitZoneAPI.DTO.Gym;
using FitZoneAPI.Entities;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;

namespace FitZoneAPI.Controllers
{
    [Route("api/gym")]
    [ApiController]
    public class GymController : ControllerBase
    {
        private readonly FitZoneDbContext _dbContext;
        private readonly IMapper _mapper;

        public GymController(FitZoneDbContext dbContect, IMapper mapper)
        {
            _dbContext = dbContect;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetGym()
        {
            var gyms = await _dbContext.Gyms.ToListAsync();
            return Ok(gyms);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetGymById(int id)
        {
            var gym = await _dbContext.Gyms.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(gym);
        }

        [HttpPost]
        public async Task<ActionResult> AddGym(GymCreateDTO gymCreateDTO)
        {
            if (gymCreateDTO.Name == null)
            {
                return BadRequest(new { message = "Gym Name is required" });
            }

            var nameExists = await _dbContext.Gyms.FirstOrDefaultAsync(x => x.Name.ToLower() == gymCreateDTO.Name.ToLower());
            if (nameExists != null)
            {
                return Conflict(new { message = $"Gym '{gymCreateDTO.Name}' is already Exists" });
            }

            var gym = _mapper.Map<Gym>(gymCreateDTO);
            gym.CreatedDate = DateTime.UtcNow;
            await _dbContext.AddAsync(gym);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGymById), new { id = gym.Id }, gym);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult>UpdateGym(int id,  GymUpdateDTO gymUpdateDTO)
        {
            if (gymUpdateDTO.Id == null || gymUpdateDTO.Id<=0)
            {
                return BadRequest(new { message = $"Gym Id is required to update" });
            }
            if (id != gymUpdateDTO.Id)
            {
                return BadRequest(new { message = $"Incorrect Gym id to update" });
            }

            var existingGym = await _dbContext.Gyms.FirstOrDefaultAsync(x => x.Id== id);
            if (existingGym == null)
            {
                return NotFound(new { message = $"Gym '{gymUpdateDTO.Id}' does not exists" });
            }

            var duplicateGym = await _dbContext.Gyms.FirstOrDefaultAsync
                (x => x.Name.ToLower() == gymUpdateDTO.Name.ToLower() && x.Id != gymUpdateDTO.Id);
            if (duplicateGym != null)
            {
                return Conflict(new { message = $"Gym with name '{gymUpdateDTO.Name}' altready exists" });
            }
             _mapper.Map(gymUpdateDTO, existingGym);
            existingGym.UpdatedDate = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return Ok(existingGym);
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteGym(int id)
        {
            var existingGym = await _dbContext.Gyms.FirstOrDefaultAsync(x => x.Id == id);
            if (existingGym==null)
            {
                return NotFound(new { message = $"Gym with Id '{id}' does not exist!" });
            }
            _dbContext.Gyms.Remove(existingGym);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = $"Gym with id '{id}' deleted successfully" });
        }
    }
}

