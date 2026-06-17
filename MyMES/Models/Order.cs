using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MyMES.Models;

namespace MyMES.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Number { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime Deadline { get; set; }
        public int Priority { get; set; } = 1; // 1 – высший

        public List<Operation> Operations { get; set; } = new();
    }
}