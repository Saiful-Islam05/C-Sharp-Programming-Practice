int q = int.Parse(Console.ReadLine());

for(int i = 0; i< q;i++)
{
    ulong n;
    int cnt1 = 0, cnt2 = 0, cnt3 = 0, cnt = 0;
    n = ulong.Parse((Console.ReadLine()));

    while(n%2==0)
    {
        n /= 2;
        cnt1++;
    }
    while(n%3==0)
    {
        n /= 3;
        cnt2++;
    }
    while(n%5==0)
    {
        n /= 5;
        cnt3++;
    }
    if(n!=1)
    {
        Console.WriteLine(-1);
    }
    else
    {
        cnt = cnt1 + cnt2 * 2 + cnt3 * 3;
        Console.WriteLine(cnt);
    }

}