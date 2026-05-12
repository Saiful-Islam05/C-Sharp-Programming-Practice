int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    int n, x;
    int tt = -1;
    int sum = 0;
    string[] input = Console.ReadLine().Split(' ');

    n = int.Parse(input[0]);
    x = int.Parse(input[1]);

    string[] input1 = Console.ReadLine().Split(' ');
    int[] a = new int[n];

    for(int i= 0; i< n;i++)
    {
        a[i] = int.Parse(input1[i]);
        sum += a[i];
    }

    if(sum==x)
    {
        Console.WriteLine("NO");
    }
    else
    {
        Console.WriteLine("YES");
        for(int i= 0; i< n; i++)
        {
            if (a[i]==x)
            {
              ///  if (i + 1 < n)
              ///  {
                    int temp = a[i];
                    a[i] = a[i + 1];
                    a[i + 1] = temp;
               /// }
                
           }
            Console.Write(a[i]+" ");
            x -= a[i];

        }
        Console.WriteLine();
    }


    t--;
}