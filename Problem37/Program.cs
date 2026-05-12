int t = int.Parse(Console.ReadLine());

while( t > 0)
{
    int n;
    n = int.Parse(Console.ReadLine());

    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');

    for(int i=0;i < n;i++)
    {
        a[i] = int.Parse(input[i]);
    }

    Array.Sort(a);
    int cnt = n / 2;
    for(int i = 1; i<=cnt;i++)
    {
        Console.WriteLine(a[i] + " " + a[0]);
    }

    t--;
}