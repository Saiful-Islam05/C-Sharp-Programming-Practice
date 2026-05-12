int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    int result = 0, zero = 0, one = 0;
    string s = Console.ReadLine();
    int cnt = s.Length;
    for (int i = 0; i < cnt; i++)
    {
        if (s[i] == '0')
        {
            zero++;
        }
        else
        {
            one++;
        }
    }

    if(cnt < 3)
    {
        Console.WriteLine(0);
    }
    else if (cnt>=3&&zero==one)
    {
        result = Math.Min(zero, one);
        Console.WriteLine(result-1);
    }

    else
    {
        result = Math.Min(zero, one);
        Console.WriteLine(result);
    }


    t--;
}