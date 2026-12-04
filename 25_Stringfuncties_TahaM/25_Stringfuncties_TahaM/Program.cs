using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25_Stringfuncties_TahaM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Taha Malik
            // 04/12/2026
            // Project: Stringfuncties (overzicht)

            // Velden
            String _functie = "";
            String _zin = "       Dit is een voorbeeldzin       ";

            // Programma

            // Length
            _functie = "Werelden";
            Console.WriteLine($"Werelden is {_functie.Length} letters lang");
            Console.WriteLine();

            // Substring
            Console.WriteLine($"De eerste 3 letters daarvan zijn: {_functie.Substring(0, 3)} ");
            Console.WriteLine();

            // Index Of
            Console.WriteLine($"De letter r komt voor op de {_functie.IndexOf("r") + 1}de plaats\n");
            Console.WriteLine($"De laatste e is op de {_functie.LastIndexOf("e") + 1}de plaats\n");
            Console.WriteLine($"De tweede e is op de {_functie.IndexOf("e", 2) + 1}e plaats\n");

            // To Upper
            Console.WriteLine(_functie.ToUpper());
            Console.WriteLine();

            // To Lower
            Console.WriteLine(_functie.ToLower());
            Console.WriteLine();

            // Trim
            Console.WriteLine($"Originele zin:'begin'{_zin}'end'\n");
            Console.WriteLine($"Zin met TrimStart:'begin'{_zin.TrimStart()}'end'\n");
            Console.WriteLine($"Zin met TrimEnd: 'begin'{_zin.TrimEnd()}'end'\n");
            Console.WriteLine($"Zin met Trim: 'begin'{_zin.Trim()}'end'\n");

            // Replace
            Console.WriteLine($"Zin met replace: {_zin.Replace(" ", "_")}");
        }
    }
}
