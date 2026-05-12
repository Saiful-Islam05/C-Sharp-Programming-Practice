int t = Convert.ToInt32(Console.ReadLine());

while (t > 0)
{
    int n;
    int cnt = 0;
    int result = 0;
    n = Convert.ToInt32(Console.ReadLine());

    int temp = n;

    while (temp > 0)
    {
        temp /= 10;
        cnt++;
    }

    if (cnt == 1)
    {
        result = (((n % 10) * 10) - 10) + 1;
        Console.WriteLine(result);
    }
    else if (cnt == 2)
    {
        result = (((n % 10) * 10) - 10) + 3;
        Console.WriteLine(result);
    }
    else if (cnt == 3)
    {
        result = (((n % 10) * 10) - 10) + 6;
        Console.WriteLine(result);
    }
    else if (cnt == 4)
    {
        result = (((n % 10) * 10) - 10) + 10;
        Console.WriteLine(result);
    }

    t--;
}
