using System.Xml;

int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n;
    int cnt=0;
    int mini = int.MaxValue;
    int maxi = int.MinValue;

    n = int.Parse(Console.ReadLine());
    int[] a = new int[n];

    string[] input = Console.ReadLine().Split(' ');

    for(int i = 0; i < n; i++)
    {
        a[i] = Convert.ToInt32(input[i]);
        if (a[i] < mini)
        {
            mini = a[i];
        }
        if (a[i] > maxi)
        {
            maxi = a[i];
        }
        if (a[i] < 0)
        {
            cnt = 1;
        }
    }

    if(cnt==1)
    {
        Console.WriteLine(mini);
    }
    else
    {
        Console.WriteLine(maxi);
    }




    t--;



}