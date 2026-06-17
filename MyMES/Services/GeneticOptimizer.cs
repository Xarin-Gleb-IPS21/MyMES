using MyMES.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMES.Services
{
    public class GeneticOptimizer : IScheduleOptimizer
    {
        public List<Schedule> GenerateOptimal(List<Order> orders, List<Machine> machines)
        {
            // Для демонстрации используем жадный алгоритм (последовательное назначение)
            var schedules = new List<Schedule>();
            var currentTime = DateTime.Now.Date.AddHours(8); // начало рабочего дня

            var sortedOrders = orders.OrderBy(o => o.Priority).ThenBy(o => o.Deadline).ToList();

            foreach (var order in sortedOrders)
            {
                foreach (var op in order.Operations.OrderBy(o => o.Sequence))
                {
                    var machine = machines.FirstOrDefault(m => m.Id == op.RequiredMachineId);
                    if (machine == null) continue;

                    var start = currentTime;
                    var end = start.AddMinutes(op.StandardTime + machine.SetupTime);

                    schedules.Add(new Schedule
                    {
                        OperationId = op.Id,
                        MachineId = machine.Id,
                        StartTime = start,
                        EndTime = end
                    });

                    currentTime = end;
                }
            }

            return schedules;
        }
    }
}