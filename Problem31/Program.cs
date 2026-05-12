int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n;
    n = int.Parse(Console.ReadLine());
    int sum = 0, ans = 20000000 + 123, tt = 0, x = 0;

    int[] a = new int[n];

    string[] input = Console.ReadLine().Split();
    for (int i = 0; i < n; i++)
    {
        a[i] = int.Parse(input[i]);
        sum += a[i];
    }

    if (sum % 2 == 0)
    {
        tt = 1;
    }
    else
    {
        for (int i = 0; i < n; i++)
        {
            if (a[i] % 2 == 1)
            {
                x = a[i];
                int operation = 0;
                while (x % 2 == 1)
                {
                    x /= 2;
                    operation++;
                }

                ans = Math.Min(operation, ans);
            }
        }


        for (int i = 0; i < n; i++)
        {
            if (a[i] % 2 == 0)
            {
                x = a[i];
                int operation = 0;
                while (x > 0 && (x % 2 == 0))
                {
                    x /= 2;
                    operation++;
                }

                ans = Math.Min(operation, ans);
            }
        }
    }

    if (tt == 1)
    {
        Console.WriteLine(0);
    }
    else
    {
        Console.WriteLine(ans);
    }

    t--;
}
