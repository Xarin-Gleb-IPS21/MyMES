using Microsoft.EntityFrameworkCore;
using MyMES.Models;

namespace MyMES.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Machine> Machines { get; set; }
        public DbSet<Operation> Operations { get; set; }
        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Начальные данные – станки
            modelBuilder.Entity<Machine>().HasData(
                new Machine { Id = 1, Name = "Токарный станок 1", Type = "Токарный", SetupTime = 15 },
                new Machine { Id = 2, Name = "Токарный станок 2", Type = "Токарный", SetupTime = 15 },
                new Machine { Id = 3, Name = "Фрезерный станок 1", Type = "Фрезерный", SetupTime = 20 },
                new Machine { Id = 4, Name = "Фрезерный станок 2", Type = "Фрезерный", SetupTime = 20 }
            );
        }
    }
}