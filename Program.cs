using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_08_01
{
    record Student(string Group, string Name, int Avg);

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var students = new List<Student>
            {
                new("A-1", "Anna", 96),
                new("A-1", "Ivan", 87),
                new("A-2", "Oleh", 92),
                new("A-2", "Ira",  78),
                new("B-1", "Nira", 60),
                new("B-1", "Biga", 4),
                new("B-2", "Abam", 92),
                new("B-2", "Kark", 81),
                new("C-1", "Denn", 94),
                new("C-1", "Alex", 61)
            };

            var filter = students
                .Where(s => s.Avg >= 80)
                .OrderByDescending(s => s.Avg)
                .ThenBy(s => s.Name)
                .Select(s => new { s.Name, s.Avg })
                .ToList();

            Console.WriteLine("Топ студенти:");
            foreach (var x in filter)
                Console.WriteLine($"{x.Name} — {x.Avg}");
            
            Console.WriteLine("\n-------------------------------------\n");

            var groups = from s in students
                         group s by s.Group into Groups
                         select new
                         {
                             Group = Groups.Key,
                             Count = Groups.Count(),
                             AvgGroup = Groups.Average(s => s.Avg)
                         };


            Console.WriteLine("Групи:");
            foreach (var x in groups)
                Console.WriteLine($"Група: {x.Group} | Кількість студентів: {x.Count} | Середній бал = {x.AvgGroup}");

            Console.WriteLine("\n-------------------------------------\n");

            var orders = from g in groups
                         orderby g.AvgGroup descending
                         select new
                         {
                             Group = g.Group,
                             Count = g.Count,
                             AvgGroup = g.AvgGroup
                         };

            Console.WriteLine("Топ груп за AVG:");
            foreach (var x in orders)
                Console.WriteLine($"Група: {x.Group} | Кількість студентів: {x.Count} | Середній бал = {x.AvgGroup}");

        }


    }
}

