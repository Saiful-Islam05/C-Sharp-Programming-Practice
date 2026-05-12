int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    int n  = int.Parse(Console.ReadLine());
    int cnt = n - 2;
    if(n==2||n==3||n==4)
    {
        Console.WriteLine("Bob");
    }
    else if (cnt>1)
    {
        Console.WriteLine("Alice");
    }
    else if(cnt<=1)
    {
        Console.WriteLine("Bob");
    }


    t--;
}