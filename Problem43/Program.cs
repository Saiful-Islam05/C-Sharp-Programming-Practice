int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n, h1 = 0, h2 = 0, h3 = 0;

    n = int.Parse(Console.ReadLine());

    for(int i=3;i< n;i++)
    {
        int c = (n - i) / 2;
        int b = n - i - c;
        if(c>1&&b+1<i)
        {
            c--;
            b++;
        }
        if(i>b&&b>c)
        {
            Console.WriteLine(b + " "+i + " "+ c);
            break;
        }
    }



    t--;
}