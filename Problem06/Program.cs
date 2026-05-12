int t;
t = Convert.ToInt32(Console.ReadLine());
while(t > 0)
{
    int cnt = 1001;
    int n = Convert.ToInt32(Console.ReadLine());

    int[] a = new int[n];

    string[] input = Console.ReadLine().Split(' ');

    for(int i = 0; i < n; i++)
    {
        a[i] = Convert.ToInt32(input[i]);
    }

    Array.Sort(a);

    for(int i = 0; i< n-1;i++)
    {
        cnt = Math.Min(cnt, (a[i + 1] - a[i]));
    }
    Console.WriteLine(cnt);
    t--;

}