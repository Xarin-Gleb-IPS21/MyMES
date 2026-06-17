using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMES.Models
{
    public class Operation
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Sequence { get; set; }
        public double StandardTime { get; set; } // минуты
        public int RequiredMachineId { get; set; }

        [ForeignKey("OrderId")]
        public Order? Order { get; set; }

        [ForeignKey("RequiredMachineId")]
        public Machine? RequiredMachine { get; set; }

        public double? ActualTime { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed
    }
}