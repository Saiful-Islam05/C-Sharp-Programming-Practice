
        int t = int.Parse(Console.ReadLine());
        while (t > 0)
        {
            int a = 0, cnt1 = 0, b = 0, cnt = 0;
            string s = Console.ReadLine();
            HashSet<char> s1 = new HashSet<char>();

    for (int i = 0; i < 4; i++)
            {
                s1.Add(s[i]);
            }

            int Sz = s1.Count;

            if (Sz == 4 || Sz == 3)
            {
                Console.WriteLine(4);
            }
            else if (Sz == 1)
            {
                Console.WriteLine(-1);
            }
            else if (Sz == 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    cnt = s[0];
                    if (cnt == s[i])
                    {
                        a++;
                    }
                    cnt1 = s[1];
                    if (cnt1 == s[i])
                    {
                        b++;
                    }
                }

                a = Math.Max(a, b);
                if (a == 3)
                {
                    Console.WriteLine(6);
                }
                else
                {
                    Console.WriteLine(4);
                }
            }

            t--;
        }
