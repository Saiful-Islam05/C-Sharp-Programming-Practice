int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    int n, cnt1=0,result=0;
    n = int.Parse(Console.ReadLine());
    int ss = n;
    int[] a  = new int[n];
    string[] input = Console.ReadLine().Split(' ');
    for(int i= 0; i < n; i++)
    {
        a[i] = int.Parse(input[i]);
    }
    Array.Sort(a);
    if (n >= 3)
    {
        for(int i= 0; i<n/2;i++)
        {
            cnt1 += a[ss - 1] - a[i];
            ss--;
        }
        result = cnt1;
    }

    else if(n==1)
    {
        result = 0;
    }

    else if(n==2)
    {
        result = a[1] - a[0];
    }

    Console.WriteLine(result);
    t--;
}
