using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22.Aufgabe_Primzahlpruefung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Primzahlprüfung");
            Console.WriteLine("---------------");
            Console.Write("gib die gewünschte Zahl ein:");
            string eingabe = Console.ReadLine();
            int zahl = int.Parse(eingabe);
            bool istPrimzahl = true;

            for (int i = 2; i < zahl; i++)
            {
                if (zahl % i == 0)
                { 
                    istPrimzahl = false; 
                    break;               
                }
            }
            if (istPrimzahl && zahl >= 2)
            {
                Console.WriteLine("Die eingegebene Zahl ist eine Primzahl");
            }
            else
            {
                Console.WriteLine("Die eingegebene Zahl ist KEINE Primzahl");
            }
        }
    }
}