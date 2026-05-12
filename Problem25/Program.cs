int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n, cnt = 0;
    n = int.Parse(Console.ReadLine());
    if(n==1||n==2)
    {
        cnt = 0;
    }
    else
    {
        if(n%2==0)
        {
            cnt = (n / 2) - 1;
        }

        if(n%2==1)
        {
            cnt = n / 2;
        }
    }

    Console.WriteLine(cnt);

    t--;
}