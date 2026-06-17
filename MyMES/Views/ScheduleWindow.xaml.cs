using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using MyMES.Data;

namespace MyMES.Views
{
    public partial class ScheduleWindow : Window
    {
        public ScheduleWindow(AppDbContext db)
        {
            InitializeComponent();

            var schedules = db.Schedules
                .Include(s => s.Operation)
                .Include(s => s.Machine)
                .ToList();

            ScheduleGrid.ItemsSource = schedules;
        }
    }
}