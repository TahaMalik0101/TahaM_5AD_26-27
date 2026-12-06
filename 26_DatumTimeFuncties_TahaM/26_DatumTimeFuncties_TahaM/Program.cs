using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _26_DatumTimeFuncties_TahaM
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Taha Malik
            // 05/12/2026
            // Project: DatumTime Functies

            // Velden
            DateTime _start = new DateTime(2026, 9, 15, 8, 30, 45);
            DateTime _eind = new DateTime(2026, 12, 20, 17, 45, 30);
            DateTime _datum = DateTime.Now;
            DateTime _dag = DateTime.Today;

            // Programma

            Console.WriteLine(_start.Date);
            Console.WriteLine(_eind);
            Console.WriteLine();

            Console.WriteLine(_start.Day);
            Console.WriteLine(_start.Month);
            Console.WriteLine(_start.Year);
            Console.WriteLine(_start.Hour);
            Console.WriteLine(_start.Minute);
            Console.WriteLine(_start.Second);
            Console.WriteLine();

            Console.WriteLine(_start.DayOfWeek);
            Console.WriteLine(_start.DayOfYear);
            Console.WriteLine();

            Console.WriteLine(_datum);
            Console.WriteLine(_dag);
            Console.WriteLine();

            Console.WriteLine($"Huidige datum in 10 dagen: {_datum.AddDays(10).ToString()}");
            Console.WriteLine($"Huidige datum binnen 3 uur: {_datum.AddHours(3).ToString()}");
            Console.WriteLine($"Huidige uur binnen 45 minuten: {_datum.AddMinutes(45).ToString()}");
            Console.WriteLine($"Huidige datum binnen 2 maand: {_datum.AddMonths(2).ToString()}");
            Console.WriteLine($"Huide tijd binnen 30 seconden: {_datum.AddSeconds(30).ToString()}");


        }
    }
}
