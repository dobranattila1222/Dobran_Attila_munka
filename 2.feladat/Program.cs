using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] homerseklet = { 12, 8, -1, 5, 14, 7, 2 };
            int[] kicsiHo = 99;
            int[] nagyHo = -99;
            int osszeg = 0;
            for (int i = 0; i < homerseklet.Length; i++)
            {
                if (homerseklet[i] > kicsiHo)
                {
                    kicsiHo = homerseklet[i]
                }
                if (homerseklet[i] < nagyHo)
                {
                    nagyHo =  homerseklet[i]
                }
                homerseklet.Avg
            }

        }
            
}
}
