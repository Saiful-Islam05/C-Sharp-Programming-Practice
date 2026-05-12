using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());

        while (t > 0)
        {
            string[] nk = Console.ReadLine().Split(' ');
            int n = int.Parse(nk[0]);
            int k = int.Parse(nk[1]);

            List<Tuple<int, int>> p = new List<Tuple<int, int>>();
            List<int> b = new List<int>();

            string[] pValues = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                int pValue = int.Parse(pValues[i]);
                Tuple<int, int> pair = new Tuple<int, int>(pValue, i);
                p.Add(pair);
            }

            p.Sort();

            string[] bValues = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                int bValue = int.Parse(bValues[i]);
                b.Add(bValue);
            }

            b.Sort();

            int[] ans = new int[n];

            for (int i = 0; i < n; i++)
            {
                ans[p[i].Item2] = b[i];
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write(ans[i] + " ");
            }
            Console.WriteLine();

            t--;
        }
    }
}