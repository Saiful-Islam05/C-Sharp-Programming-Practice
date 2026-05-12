int t = int.Parse(Console.ReadLine());
while (t > 0)
{
    string[] input = Console.ReadLine().Split(' ');
    int a = int.Parse(input[0]);
    int b = int.Parse(input[1]);
    int c = int.Parse(input[2]);
    int d = int.Parse(input[3]);

    int mx1 = Math.Max(a, b);
    int mn1 = Math.Min(a, b);
    int mx2 = Math.Max(c, d);
    int mn2 = Math.Min(c, d);

    if (mn1 > mx2 || mn2 > mx1)
    {
        Console.WriteLine("NO");
    }
    else
    {
        Console.WriteLine("YES");
    }
    t--;
}