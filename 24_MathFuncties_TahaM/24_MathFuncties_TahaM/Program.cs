using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24_MathFuncties_TahaM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Taha Malik
            // 04/12/2026
            // Project: Math Functies

            //Velden
            Double _getal1 = 161.284;
            Double _getal2 = 9;
            int _getal3 = -9;
            Byte _getal4 = 4;
            Byte _getal5 = 0;

            Console.WriteLine($"1 = {_getal1}  2 = {_getal2}  3 = {_getal3}  4 = {_getal4}  5 = {_getal5}\n");

            // Min
            Console.WriteLine("Min 1 2");
            Console.WriteLine(Math.Min(_getal1, _getal2));
            Console.WriteLine();

            // Max
            Console.WriteLine("Max 1 2");
            Console.WriteLine(Math.Max(_getal1,_getal2));
            Console.WriteLine();

            // Round
            Console.WriteLine("Round");
            Console.WriteLine(Math.Round(_getal1));
            Console.WriteLine(Math.Round(_getal1, 2));
            // normaal afronden ipv op even getal, wanneer getal op 0.5 land
                Console.WriteLine(Math.Round(_getal1, MidpointRounding.AwayFromZero));
            Console.WriteLine();

            // Abs
            Console.WriteLine("Abs 1 3");
            Console.WriteLine(Math.Abs(_getal1));
            Console.WriteLine(Math.Abs(_getal3));
            Console.WriteLine();

            // Sqrt
            Console.WriteLine("Sqrt");
            Console.WriteLine(Math.Sqrt(_getal2));
            Console.WriteLine();

            // Pow
            Console.WriteLine("Pow");
            Console.WriteLine(Math.Pow(_getal4, 2));
            Console.WriteLine();

            // Pi
            Console.WriteLine("PI");
            Console.WriteLine(Math.PI);
            Console.WriteLine();

            // Sign
            Console.WriteLine("Sign 3 4 5");
            Console.WriteLine(Math.Sign(_getal3));
            Console.WriteLine(Math.Sign(_getal4));
            Console.WriteLine(Math.Sign(_getal5));
            Console.WriteLine(); 

        }
    }
}
