using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27_FreedomUnits_TahaM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Taha Malik
            // 05/12/2026
            // Project: Freedom units

            // Velden
            Byte _keuze = 0;
            bool _herhalen = true;
            Double _celsius = 0;
            Double _fahrenheit = 0;

            // Programma

            // Intro
            Console.WriteLine("Dag beste gebruiker. Op deze programma kan je Fahrenheit naar Celcius omzetten en vice versa.\n");
            Console.Write("Druk op enter om te beginnen...");

            Console.ReadKey();
            Console.Clear();

            do
            {
                Console.Clear();
                
                // Stap 1: Keuzemenu
                Console.WriteLine("Keuzemenu\n");
                Console.WriteLine("     1. °C -> °F");
                Console.WriteLine("     2. °F -> °C");
                Console.WriteLine("     3. Afsluiten");
                Console.Write("\nUw keuze: ");

                try
                {
                    _keuze = Byte.Parse(Console.ReadLine());
                    Console.Clear();

                    // Als °C omzetten naar Fahrenheit:
                    if (_keuze == 1)
                    {
                        // Stap 2: Vraag graden Celsius met kommagetal toegelaten + opslaan
                        Console.Write("Geef in hoeveel Celsius je wilt omzetten, komma getallen zijn toegestaan: ");
                        _celsius = Double.Parse(Console.ReadLine());
                        Console.Clear();

                        // Stap 3: Voer berekening uit en toon het antwoord 
                        _fahrenheit = (_celsius * 1.8 + 32);
                        Console.WriteLine($"{_celsius.ToString()} °C is gelijk aan {Math.Round(_fahrenheit).ToString()} °F.");
                        Console.Write("\nDruk op enter om terug te keren naar het menu...");
                        Console.ReadKey();
                    }

                    // Als °F omzetten naar Celsius:
                    else if (_keuze == 2)
                    {
                        // Stap 4: Vraag graden Fahrenheit + opslaan
                        Console.Write("Geef het aantal °F dat je wilt omzetten: ");
                        _fahrenheit = Double.Parse(Console.ReadLine());
                        Console.Clear();

                        _celsius = (_fahrenheit - 32) / 1.8;
                        Console.WriteLine($"{_fahrenheit.ToString()} °F is gelijk aan {Math.Round(_celsius, 1).ToString()} °C.");
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu...");
                        Console.ReadKey();
                    }

                    // Als aflsuiten
                    else if (_keuze == 3)
                    {
                        _herhalen = false;
                        Console.WriteLine("Tot ziens!");
                    }

                    else
                    {
                        Console.WriteLine("U gaf een getal in dat niet op de keumenu stond");
                        Console.Write("Druk op enter om terug te keren naar het menu...");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    Console.Clear();
                    Console.Write("U gaf geen correcte invoer, Druk op enter om opnieuw te proberen...");

                    Console.ReadKey();
                    Console.Clear();

                }

            }
            while (_herhalen);
        }
    }
}
