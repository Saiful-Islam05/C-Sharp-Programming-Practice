

int t = Convert.ToInt32(Console.ReadLine());
while( t> 0)
{
    int Cnt = 0;
    string[] input = Console.ReadLine().Split(' ');

    int n = Convert.ToInt32(input[0]);
    int k = Convert.ToInt32(input[1]);

    int[] a = new int[n];
    int[] b = new int[n];

    string[] input1 = Console.ReadLine().Split(' ');
    for (int i = 0; i < n; i++)
    {
        a[i] = Convert.ToInt32(input1[i]);
    }
    Array.Sort(a);

    string[] input2 = Console.ReadLine().Split(' ');

    for (int i = 0; i < n; i++)
    {
        b[i] = Convert.ToInt32(input2[i]);
    }

    Array.Sort(b);

    for(int i= 0; i <=k-1;i++)
    {
        if (a[i] < b[n-1-i])
        {
            a[i] = b[n - 1 - i];
        }
    }

    for(int i = 0; i < n; i++)
    {
        Cnt += a[i];
    }

    Console.WriteLine(Cnt);

    t--;
}