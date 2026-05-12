int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    int n, zero1 = 0, zero2 = 0, one1 = 0, one2 = 0;
    n = int.Parse(Console.ReadLine());

    int[] a = new int[n];
    int[] b = new int[n];

    string[] input = Console.ReadLine().Split(' ');
    string[] input1 = Console.ReadLine().Split(' ');

    for(int i = 0; i < n;i++)
    {
        a[i] = int.Parse(input[i]);
        if (a[i]==0)
        {
            zero1++;
        }
        else
        {
            one1++;
        }    
    }

    for(int i=0;i< n;i++)
    {
        b[i] = int.Parse(input1[i]);
        if (b[i]==0)
        {
            zero2++;
        }
        else
        {
            one2++;
        }
    }

    int cnt = 0, ans2 = 0;

    for(int i = 0; i< n;i++)
    {
        if (a[i] != b[i])
        {
            cnt++;
        }
    }

    ans2 = Math.Abs(zero1 - zero2) + Math.Abs(one1 - one2);
    ans2 /= 2;
    ans2++;
    Console.WriteLine(Math.Min(ans2,cnt));

    t--;
}