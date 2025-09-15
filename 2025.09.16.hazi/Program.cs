using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2025._09._16.hazi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            F1();
            F2();
            F3();
            F4();
            F5();
            F6();
            F7();
            F8();
            F9();
            F10();
            F11();
            F12(); 
            F13();
            F14();
        }
        static void F1() 
        {
            Console.WriteLine("Hello world!");
        }
        static void F2()
        {
            Console.Write("Add meg a neved: ");
            string nev = Console.ReadLine();
            Console.WriteLine($"Szia {nev}");
        }
        static void F3() 
        {
            Console.Write("Szám: ");
            int szam = int.Parse(Console.ReadLine());
            Console.WriteLine(szam * 2);
        }
        static void F4()
        {
            Console.Write("Első szám: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Második szám: ");
            double b = double.Parse(Console.ReadLine());

            Console.WriteLine("Összeg: " + (a + b));
            Console.WriteLine("Különbség: " + (a - b));
            Console.WriteLine("Szorzat: " + (a * b));
            if (b != 0)
                Console.WriteLine("Hányados: " + (a / b));
            else
                Console.WriteLine("Nullával nem lehet osztani");
        }
        static void F5()
        {
            Console.WriteLine("Első szám: ");
            int elso=int.Parse(Console.ReadLine());
            Console.WriteLine("Második szám: ");
            int masodik = int.Parse(Console.ReadLine());

            if(elso > masodik)
            {
                Console.WriteLine($"A(z) {elso} a nagyobb");
            }
            else if (elso < masodik)
            {
                Console.WriteLine($"A(z) {masodik} a nagyobb");
            }
            else
            {
                Console.WriteLine("Egyenlőek");
            }
        }
        static void F6()
        {
            Console.WriteLine("Első szám: ");
            int elso = int.Parse(Console.ReadLine());
            Console.WriteLine("Második szám: ");
            int masodik = int.Parse(Console.ReadLine());
            Console.WriteLine("Harmadik szám: ");
            int harmadik = int.Parse(Console.ReadLine());

            if(elso<masodik && elso < harmadik)
            {
                Console.WriteLine($"{elso} a legkisebb");
            }
            if (elso > masodik && masodik < harmadik)
            {
                Console.WriteLine($"{masodik} a legkisebb");
            }
            if(elso > harmadik && harmadik < masodik)
            {
                Console.WriteLine($"{harmadik} a legkisebb");
            }
        }
        static void F7()
        {
            Console.Write("elso oldal: ");
            int a1 = int.Parse(Console.ReadLine());
            Console.WriteLine("masodik oldal: ");
            int a2 = int.Parse(Console.ReadLine());
            Console.WriteLine("harmadik oldal: ");
            int a3 = int.Parse(Console.ReadLine());

            if (a1 + a2 > a3 && a1 + a3 > a2 && a2 + a3 > a1)
            {
                Console.WriteLine("Szerkeszthető háromszög");
            }
            else
            {
                Console.WriteLine("Nem szerkeszthető háromszög");
            }
                
        }
        static void F8()
        {
            Console.Write("Elso szám: ");
            int s1 = int.Parse(Console.ReadLine());
            Console.Write("Második szám: ");
            int s2 = int.Parse(Console.ReadLine());
            double szamtani = (s1 + s2) / 2.0;
            double mertani = Math.Sqrt(s1 * s2);
            Console.WriteLine($"Számtani közép: {szamtani}");
            Console.WriteLine($"Mértani közép: {mertani}");
        }
        static void F9()
        {
            Console.Write("a: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("b: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("c: ");
            double c = double.Parse(Console.ReadLine());

            double diszkr = b * b - 4 * a * c;
            if (diszkr < 0)
            {
                Console.WriteLine("Nincs megoldás");
            }
            else if (diszkr == 0)
            {
                Console.WriteLine("Egy megoldás van");
            }
            else
            {
                Console.WriteLine("Két megoldás van");
            }
               
        }
        static void F10()
        {
            Console.Write("a: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("b: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("c: ");
            double c = double.Parse(Console.ReadLine());

            double diszkr = b * b - 4 * a * c;
            if (diszkr < 0)
            {
                Console.WriteLine("Nincs megoldás");
            }
            else if (diszkr == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Megoldás: {x}");
            }
            else
            {
                double x1 = (-b + Math.Sqrt(diszkr)) / (2 * a);
                double x2 = (-b - Math.Sqrt(diszkr)) / (2 * a);
                Console.WriteLine($"Megoldások: {x1} és {x2}");
            }
                
        }
        static void F11()
        {
            Console.WriteLine("a: ");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("b: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine($"c={Math.Sqrt(a*a+b*b)}");
        }
        static void F12()
        {
            Console.Write("a: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("b: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("c: ");
            double c = double.Parse(Console.ReadLine());

            Console.WriteLine($"Felszín = {2*(a*b+a*c+b*c)}");
            Console.WriteLine($"Térfogat = {a*b*c}");
        }
        static void F13()
        {
            Console.WriteLine("Átmérő: ");
            double atmero=double.Parse(Console.ReadLine());

            Console.WriteLine($"kerület: {2*(atmero/2)*Math.PI}");
            Console.WriteLine($"terület: {(atmero/2)*(atmero/2)*Math.PI}");
        }
        static void F14() 
        {
            Console.WriteLine("sugár: ");
            int sugar = int.Parse(Console.ReadLine());
            Console.WriteLine("szög: ");
            int szog = int.Parse(Console.ReadLine());

            Console.WriteLine($"Határoló ív: {(2 * sugar * Math.PI * szog) / 360}");
            Console.WriteLine($"Terület: {(sugar*sugar * szog) / 360}");
        }
    }
}
