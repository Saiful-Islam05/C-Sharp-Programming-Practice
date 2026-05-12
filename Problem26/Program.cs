int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    int n, even = 0, odd = 0, swapcount = 0;
    n = int.Parse(Console.ReadLine());
    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');
    for(int i = 0; i < n; i++)
    {
        a[i] = int.Parse(input[i]);
    }

    for(int i=0;i< n;i++)
    {
        if (i % 2 != a[i]%2)
        {
            if (a[i]%2==0)
            {
                even++;
            }
            else
            {
                odd++;
            }
        }
      
    }

    if(even!=odd)
    {
        Console.WriteLine(-1);
    }
    else
    {
        Console.WriteLine(even);
    }
    t--;
}