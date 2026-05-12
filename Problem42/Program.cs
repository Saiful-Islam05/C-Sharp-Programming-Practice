using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int n, m;
        string s1, s2;
        string[] input = Console.ReadLine().Split(' ');

        n = int.Parse(input[0]);
        m = int.Parse(input[1]);

        Dictionary<string, string> m1 = new Dictionary<string, string>();

        while (m > 0)
        {
            string[] line = Console.ReadLine().Split(' ');
            s1 = line[0];
            s2 = line[1];

            if (s1.Length > s2.Length)
            {
                m1[s1] = s2;
            }
            else
            {
                m1[s1] = s1;
            }

            m--;
        }

        while (n > 0)
        {
            s1 = Console.ReadLine();
            Console.Write(m1[s1] + " ");
            n--;
        }

        Console.WriteLine();
    }
}
