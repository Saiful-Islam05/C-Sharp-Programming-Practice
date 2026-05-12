int n = int.Parse(Console.ReadLine());

while(n> 0)
{
    char c = '9';
    string s;
    s = Console.ReadLine();
    if(s.Length<3)
    {
        Console.WriteLine(s[s.Length-1]);
    }

    else
    {
        for(int i=0;i<s.Length;i++)
        {
            if (s[i]<c)
            {
                c = s[i];
            }
        }
        Console.WriteLine(c);
    }

    n--;
}