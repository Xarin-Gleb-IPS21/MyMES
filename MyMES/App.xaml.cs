using System.Windows;
using Microsoft.EntityFrameworkCore;
using MyMES.Data;

namespace MyMES
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new AppDbContext(
                new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite("Data Source=mydb.db")
                    .Options))
            {
                // Создаём БД и таблицы, если их нет
                context.Database.EnsureCreated();
            }
        }
    }
}