using System.ComponentModel.DataAnnotations;

namespace FitZoneAPI.DTO.Gym
{
    public class GymCreateDTO
    {
        [Required]
        [MaxLength(100)]
        public string? Name { get; set; }
        public string? Location { get; set; }
        public double MonthlyFee { get; set; }
        public int Capacity { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
