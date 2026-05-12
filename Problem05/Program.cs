int t = int.Parse(Console.ReadLine());
while(t > 0)
{
    int n = int.Parse(Console.ReadLine());
    string s = Console.ReadLine();
    bool bol = false;
    Dictionary<char, int> mp = new Dictionary<char, int>();
    for(int i=0;i< n;i++)
    {
        if (!mp.ContainsKey(s[i]))
        {
            mp[s[i]] = 0;

        }

        mp[s[i]]++;
        char c = s[i];
        
        while (i<n && s[i]==c)
        {
            i++;
        }
        i--;
        if (mp[c]>1)
        {
            bol = true;
        }

    }
    if (bol)
    {
        Console.WriteLine("NO");
    }
    else
    {
        Console.WriteLine("YES");
    }


    t--;
}    