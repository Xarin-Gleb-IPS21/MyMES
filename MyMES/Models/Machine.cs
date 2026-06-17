using System.ComponentModel.DataAnnotations;

namespace MyMES.Models
{
    public class Machine
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public double SetupTime { get; set; } // минуты
    }
}