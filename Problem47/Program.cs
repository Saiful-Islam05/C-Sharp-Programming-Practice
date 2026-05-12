int n = int.Parse(Console.ReadLine());

int[] a = new int[n];

string[] input = Console.ReadLine().Split(' ');

for(int i = 0; i< n;i++)
{
    a[i] = int.Parse(input[i]);
}

Array.Sort(a);
int curr = 1, maxi = 1;

for(int i=0;i<n-1;i++)
{
    if (a[i] == a[i+1])
    {
        curr++;
    }
    else
    {
        maxi= Math.Max(maxi, curr);
        curr = 1;
    }
}

maxi = Math.Max(maxi, curr);
Console.WriteLine(maxi);

