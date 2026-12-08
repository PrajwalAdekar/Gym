using System.ComponentModel.DataAnnotations;

namespace FitZoneAPI.DTO
{
    public class GymDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public double MonthlyFee { get; set; }
        public int Capacity { get; set; }
        public string? ImageUrl { get; set; }
       
    }
}
