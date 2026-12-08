using System.ComponentModel.DataAnnotations;

namespace FinanceDashboard.Client.DTO
{
    public class FortuneDTO
    {
        [Required, Range(typeof(double), "1", "1000000")]
        public double Worth { get; set; }

    }

    public record FortuneDisplayDTO(double worth, DateTime timestamp); 
}
