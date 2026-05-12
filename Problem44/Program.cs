int t = int.Parse(Console.ReadLine());

while( t> 0)
{
    int zero = 0, start = 0, endd = 0, cnt = 0, tt = 0;
    string s;
    s= Console.ReadLine();
    for(int i=0;i< s.Length;i++)
    {
        if (s[i]=='0')
        {
            zero++;
        }

        if (s[i]=='1')
        {
            endd = i;
        }
        if(cnt==0)
        {
            if (s[i]=='1')
            {
                start = i;
                cnt = 1;
            }
        }
    }

    for(int i=start;i<=endd;i++)
    {
        if (s[i]=='0')
        {
            tt++;
        }
        else
        {
            continue;
        }
    }

    if(zero==s.Length)
    {
        Console.WriteLine(0);
    }
    else
    {
        Console.WriteLine(tt);
    }


    t--;
}