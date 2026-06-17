using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using Microsoft.EntityFrameworkCore;
using MyMES.Data;
using MyMES.Models;
using MyMES.Services;

namespace MyMES.Views
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _db;
        private readonly IScheduleOptimizer _optimizer;

        public MainWindow()
        {
            InitializeComponent();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Data Source=mydb.db")
                .Options;
            _db = new AppDbContext(options);
            _optimizer = new GeneticOptimizer();
        }

        private void GenerateSchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orders = _db.Orders.Include(o => o.Operations).ToList();
                var machines = _db.Machines.ToList();

                if (!orders.Any() || !machines.Any())
                {
                    MessageBox.Show("Нет заказов или станков. Сначала добавьте тестовые данные.", "Информация");
                    return;
                }

                var schedules = _optimizer.GenerateOptimal(orders, machines);

                _db.Schedules.RemoveRange(_db.Schedules);
                _db.Schedules.AddRange(schedules);
                _db.SaveChanges();

                StatusBarItem.Content = $"Расписание сформировано! Добавлено {schedules.Count} назначений.";
                MessageBox.Show($"Расписание успешно создано! Количество операций: {schedules.Count}", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void ShowSchedule_Click(object sender, RoutedEventArgs e)
        {
            var window = new ScheduleWindow(_db);
            window.Owner = this;
            window.ShowDialog();
        }

        private void ShowDashboard_Click(object sender, RoutedEventArgs e)
        {
            var ordersCount = _db.Orders.Count();
            var machinesCount = _db.Machines.Count();
            var schedulesCount = _db.Schedules.Count();
            var message = $"Всего заказов: {ordersCount}\nСтанков: {machinesCount}\nНазначений: {schedulesCount}";
            MessageBox.Show(message, "Дашборд");
        }

        private void AddTestData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var order = new Order
                {
                    Number = "Z-001",
                    ProductName = "Вал приводной",
                    Quantity = 10,
                    Deadline = DateTime.Now.AddDays(5),
                    Priority = 1
                };

                var op1 = new Operation
                {
                    Description = "Токарная обработка",
                    Sequence = 1,
                    StandardTime = 30,
                    RequiredMachineId = 1,
                    Status = "Pending"
                };
                var op2 = new Operation
                {
                    Description = "Фрезерование шлицев",
                    Sequence = 2,
                    StandardTime = 45,
                    RequiredMachineId = 3,
                    Status = "Pending"
                };

                order.Operations.Add(op1);
                order.Operations.Add(op2);

                _db.Orders.Add(order);
                _db.SaveChanges();

                StatusBarItem.Content = "Тестовые данные добавлены.";
                MessageBox.Show("Добавлен тестовый заказ с двумя операциями.", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
    }
}