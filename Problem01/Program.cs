int t;
t = int.Parse(Console.ReadLine());
while (t > 0)
{
    int n;
    n = int.Parse(Console.ReadLine());
    if (n % 2 == 1)
    {
        Console.Write(7);
        n -= 3;
    }

    while (n > 0)
    {
        Console.Write(1);
        n -= 2;
    }

    Console.WriteLine();
    t--;
}
