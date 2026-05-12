
int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    ulong cnt = 0;
    int n = int.Parse(Console.ReadLine());
    string[] input = Console.ReadLine().Split(' ');

    ulong[] a = new ulong[n];
    ulong[] b = new ulong[n];

    ulong minA = (ulong)(2e9 + 123);
    ulong minB = (ulong)(2e9 + 123);

    string[] Values = Console.ReadLine().Split(' ');
    for(int i = 0;i < n;i++)
    {
        a[i] = (ulong)long.Parse(input[i]);

        if (a[i]<minA)
        {
            minA = a[i];
        }
    }

    for(int i = 0;i < n; i++)
    {
        b[i] = (ulong)long.Parse(Values[i]);
        if (b[i]<minB)
        {
            minB = b[i];
        }
    }

    for(int i = 0; i< n;i++)
    {
        if (a[i] - minA > b[i]-minB)
        {
            cnt += a[i] - minA;
        }
        else
        {
            cnt += b[i] - minB;
        }
    }

    Console.WriteLine(cnt);
    t--;
}