using System.Runtime.Intrinsics.X86;

int n = int.Parse(Console.ReadLine());

int cnt = 0, cnt1 = 0;

int[] a = new int[20];
string[] input = Console.ReadLine().Split(' ');

for(int i=0;i<12;i++)
{
    a[i] = int.Parse(input[i]);
}

Array.Sort(a, 0, 12);
Array.Reverse(a, 0, 12);

for(int i=0;i<12;i++)
{
    cnt += a[i];
    cnt1++;
    if(cnt>=n)
    {
        break;
    }
}

if (a[0]==0 && n==0 || a[0]>n && n==0)
{
    Console.WriteLine(0);
}

else if(cnt<n)
{
    Console.WriteLine(-1);
}

else
{
    Console.WriteLine(cnt1);
}