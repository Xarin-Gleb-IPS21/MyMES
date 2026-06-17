using MyMES.Models;
using System.Collections.Generic;

namespace MyMES.Services
{
    public interface IScheduleOptimizer
    {
        List<Schedule> GenerateOptimal(List<Order> orders, List<Machine> machines);
    }
}