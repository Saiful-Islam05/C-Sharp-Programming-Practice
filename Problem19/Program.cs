int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    int a, b, n;
    int sum = 0;
    int cnt = 0;
    string[] input = Console.ReadLine().Split(' ');

    a = int.Parse(input[0]);
    b = int.Parse(input[1]);
    n = int.Parse(input[2]);

    while(sum<=n)
    {
        if(a>b)
        {
            b += a;
            sum = b;
            cnt++;
        }
        else
        {
            a += b;
            sum = a;
            cnt++;
        }

        if(sum>n)
        {
            break;
        }
    }

    Console.WriteLine(cnt);

    t--;
}