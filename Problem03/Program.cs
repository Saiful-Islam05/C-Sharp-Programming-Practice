int t = int.Parse(Console.ReadLine());

while(t>0)
{
    int n = int.Parse(Console.ReadLine());
    string s = Console.ReadLine();

    HashSet<char> even = new HashSet<char>();
    HashSet<char> odd = new HashSet<char>();

    bool bol = false;

    for(int i=0;i< n;i++)
    {
        if(i%2==1)
        {
            odd.Add(s[i]);
        }
        else
        {
            even.Add(s[i]);
       
        }
    }

    foreach(char u in odd)
    {
        if(even.Contains(u))
        {
            bol = true;
            break;
        }
    }

    if(bol)
    {
        Console.WriteLine("NO");
    }
    else
    {
        Console.WriteLine("YES");
    }

    t--;
}