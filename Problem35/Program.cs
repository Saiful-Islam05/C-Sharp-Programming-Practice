int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int a, b, c;
    string[] input = Console.ReadLine().Split(' ');
    a = int.Parse(input[0]);
    b = int.Parse(input[1]);
    c = int.Parse(input[2]);

    if((((2*b)-c)%a==0 && (2*b-c)>0) || ((a+c)%(2*b)==0 && a+c>0) || ((2*b-a)%c==0 && (2 * b - a) > 0))
    {
        Console.WriteLine("YES");
    }
    else
    {
        Console.WriteLine("NO");
    }

    t--;
}
