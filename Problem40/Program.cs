int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    int n, sum = 0, cnt = 0, tt = 0;
    n = int.Parse(Console.ReadLine());

    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');
    for(int i=0;i < n;i++)
    {
        a[i] = int.Parse(input[i]);
        sum += a[i];
    }

    if(sum%n==0)
    {
        cnt = sum / n;
        for(int i = 0; i < n; i++)
        {
            if (a[i]>cnt)
            {
                tt++;
            }
        }
        Console.WriteLine(tt);
    }
    else
    {
        Console.WriteLine(-1);
    }
    t--;
}