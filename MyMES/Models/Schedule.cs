using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMES.Models
{
    public class Schedule
    {
        [Key]
        public int Id { get; set; }
        public int OperationId { get; set; }
        public int MachineId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        [ForeignKey("OperationId")]
        public Operation? Operation { get; set; }

        [ForeignKey("MachineId")]
        public Machine? Machine { get; set; }
    }
}