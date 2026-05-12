
        int t = int.Parse(Console.ReadLine());
        while (t>0)
        {
            string[] input = Console.ReadLine().Split(' ');
            int n = int.Parse(input[0]);
            int h = int.Parse(input[1]);
            int m = int.Parse(input[2]);

            int time = 60 * h + m;
            int ans = 24 * 60;
            int hi, mi;

            for (int i = 0; i < n; i++)
            {
                input = Console.ReadLine().Split(' ');
                hi = int.Parse(input[0]);
                mi = int.Parse(input[1]);
                int t_diff = 60 * hi + mi - time;

                if (t_diff < 0)
                {
                    t_diff += 24 * 60;
                }

                ans = Math.Min(ans, t_diff);
            }

            Console.WriteLine($"{ans / 60} {ans % 60}");
    t--;
        }
