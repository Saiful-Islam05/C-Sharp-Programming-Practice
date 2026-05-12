int t = int.Parse(Console.ReadLine());

while (t-- > 0)
{
    int n = int.Parse(Console.ReadLine());
    int[] a = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

    int c = 0;
    for (int i = 0; i < n; i++)
    {
        if (a[i] != i + 1)
        {
            c = i + 1;
            break;
        }
    }

    for (int i = 0; i < n; i++)
    {
        if (a[i] == c)
        {
            Array.Reverse(a, c - 1, i - (c - 1) + 1);
            break;
        }
    }

    Console.WriteLine(string.Join(" ", a));
}