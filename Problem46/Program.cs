int t = int.Parse(Console.ReadLine());
while( t> 0)
{
    ulong n, mini = 0, maxi = 0, cnt = 0, cnt1 = 0;
    n = ulong.Parse(Console.ReadLine());

    if(n<4||n%2==1)
    {
        Console.WriteLine(-1);
    }
    else
    {
        mini = n / 6;
        cnt = n % 6;
        if(cnt==2||cnt==4)
        {
            mini++;
        }
        maxi = n / 4;
        cnt1 = n % 6;
        if(cnt1==2)
        {
            maxi = maxi;
        }
        Console.WriteLine(mini+" "+maxi);
    }
    t--;
}