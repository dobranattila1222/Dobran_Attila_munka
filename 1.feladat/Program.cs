using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int[10] ;
            Random random = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = random.Next(1,101);
            }
            Console.WriteLine(string.Join(" ",szamok));

            int parosSzamok = 0;
            int paratlanSzamok = 0;
            if(szamok%2==0)
            {
                parosSzamok++;
            }
            else if(szamok%2==1)
            {
                paratlanSzamok++;
            }
            Console.WriteLine($"Páros számok: {parosSzamok}");
            Console.WriteLine($"Páros számok: {paratlanSzamok}");


            Console.ReadKey();
        }
    }
}
