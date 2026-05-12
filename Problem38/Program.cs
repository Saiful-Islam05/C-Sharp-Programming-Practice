int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    long sum = 0, cnt = 0;
    int n, tt = 0;
    n = int.Parse(Console.ReadLine());
    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');
    for(int i=0; i< n; i++)
    {
        a[i] = int.Parse(input[i]);
        cnt += i;
        sum += a[i];
        if(sum<cnt)
        {
            tt = 1;
        }
    }

    if(tt==1)
    {
        Console.WriteLine("NO");
    }
    else
    {
        Console.WriteLine("YES");
    }
    t--;
}