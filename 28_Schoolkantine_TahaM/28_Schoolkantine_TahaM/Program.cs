using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace _28_Schoolkantine_TahaM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Taha Malik
            // 06/12/2026
            // Project: Schoolkantine

            // Velden
            int _keuze = 0;    
            const decimal _broodje = 2.50M;
            const decimal _drankje = 1.80M;
            const Byte _voorraadBrood = 60;
            Byte _klanten = 47;
            Byte _verkochtBroodjes = 47;
            Byte _verkochtDrank = 38;
            Decimal _omzet = (_verkochtBroodjes * _broodje) + (_verkochtDrank * _drankje);

            // Programma
            // 
            //Intro
            Console.WriteLine("Welkom meneer de directeur in de kantine programma.\nHier kan je info opzoeken over wat er verkocht is geweest in de kantine");
            Console.Write("\nDruk op een toets om het keuzemenu te zien...");

            Console.ReadKey();
            Console.Clear();

            do
            {
                Console.Clear();

                try
                {
                    // Stap 1: Keuzemenu
                    Console.WriteLine("Keuzemenu: \n");
                    Console.WriteLine("1. Totale omzet en winst");
                    Console.WriteLine("2. Gemiddelde besteding/klant");
                    Console.WriteLine("3. Resterende broojdes");
                    Console.WriteLine("4. Openingstijden");
                    Console.WriteLine("5. Hoeveel klanten er snoep kregen");
                    Console.WriteLine("6. Aantal verkochte drankjes even of oneven");
                    Console.WriteLine("7. Aflsuiten\n");

                    Console.Write("Uw keuze: ");
                    _keuze = int.Parse(Console.ReadLine());
                    
                    Console.Clear();

                    // Stap 2: Als 1 winst
                    if (_keuze == 1)
                    {
                        // Stap 3: Bereken de winst en omzet
                        Console.WriteLine($"De totale omzet van de dag is:  {_omzet.ToString()} euro.");
                        Console.WriteLine($"De totale winst van de dag is: {(_omzet - 85).ToString()} euro.");
                    }

                    // Stap 4: Als 2 gemiddelde besteding
                    else if (_keuze == 2)
                    {
                        double gemiddeldeBestg = Convert.ToDouble(_omzet / _klanten);

                        // Stap 5: Bereken gemiddelde besteding
                        Console.WriteLine($"Het gemiddelde dat een klant besteedde is: {Math.Round(gemiddeldeBestg, 2).ToString()} euro.");
                    }

                    // Stap 6: Als 3 voorraad broodjes
                    else if (_keuze == 3)
                    {
                        // Stap 7: Weergeef voorraad broodjes
                        Console.WriteLine($"Het voorraad broodjes dat nog overschiet is: {(_voorraadBrood - _verkochtBroodjes).ToString()} broodjes. ({_verkochtBroodjes} verkocht)");
                    }

                    // Stap 8: Als 4 openingstijd
                    else if (_keuze == 4)
                    {
                        // Stap 9: Weergeef in uren en minuten
                        int openingsminuten = 135;
                        Byte uren = Convert.ToByte(openingsminuten / 60);
                        Byte minuten = Convert.ToByte(openingsminuten % 60);

                        Console.WriteLine($"De kantine was in totaal open voor: {uren.ToString()} uren en {minuten.ToString()} minuten.");
                        
                    }

                    // Stap 10: Als 5 snoep
                    else if (_keuze == 5)
                    {
                        // Stap 11: Weergeef wie en hoeveel snoep er gegeven werd 
                        Byte snoep = Convert.ToByte(_klanten / 5);

                        Console.WriteLine($"Er werden {snoep.ToString()} snoepjes uitgedeeld, 1 per 5 klanten ({_klanten.ToString()}).");
                    }

                    // Stap 12: Als 6 drankjes
                    else if (_keuze == 6)
                    {
                        Byte rest = Convert.ToByte(_verkochtDrank % 2);

                        // Stap 13: Weergeef even of oneven dranken
                        if (rest == 0)
                        {
                            Console.WriteLine($"Het aantal drankjes ({_verkochtDrank.ToString()}) dat werden verkocht, is even.");
                        }

                        else
                        {
                            Console.WriteLine($"Het aantal drankjes ({_verkochtDrank.ToString()}) dat werden verkocht, is oneven.");
                        }
                    }
                    else if (_keuze == 7)
                    {
                        Console.WriteLine("Tot ziens!");
                        break;
                    }

                    else
                    {
                        Console.WriteLine("Je gaf een getal in dat niet in het keuzemenu stond.");
                    }
                }

                catch
                {
                    Console.Clear();
                    Console.WriteLine("U gaf geen correcte invoer.");
                }

                Console.Write("\nDruk op een toets om terug te keren naar het menu...");
                Console.ReadKey();

            } while (_keuze != 7);

        }
    }
}
