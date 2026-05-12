using System.Net.Security;
using System.Runtime.InteropServices;

int t = int.Parse(Console.ReadLine());

while( t > 0)
{
    int n;
    int neg = 0;
    int pos = 0;
    int ans = 0;
    n = int.Parse(Console.ReadLine());
    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');

    for(int i=0; i< n; i++)
    {
        a[i] = int.Parse(input[i]);
        if (a[i]==-1)
        {
            neg++;
        }
        if (a[i]==1)
        {
            pos++;
        }
    }

    while(neg>pos)
    {
        neg--;
        pos++;
        ans++;
    }

    if(neg%2==1)
    {
        ans++;
    }

    Console.WriteLine(ans);

    t--;
}