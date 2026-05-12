int t = int.Parse(Console.ReadLine());

while( t > 0)
{
    int n, cnt = 0, tt = 0;
    n = int.Parse(Console.ReadLine());

    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');

    for(int i= 0; i < n; i++)
    {
        a[i] = int.Parse(input[i]);
    }

    for(int i = n-2; i>=0; i--)
    {
        while (a[i] >= a[i + 1] && a[i]!=0)
        {
            a[i] /= 2;
            cnt++;
        }

        if (a[i] == a[i+1])
        {
            Console.WriteLine(-1);
            tt = 1;
            break;
        }
    }

    if(tt!=1)
    {
        Console.WriteLine(cnt);
    }

    t--;
}