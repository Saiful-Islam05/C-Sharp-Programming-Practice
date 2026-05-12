int t = int.Parse(Console.ReadLine());

while( t> 0)
{
    int n;
    n = int.Parse(Console.ReadLine());
    int[] a = new int[n];
    string[] input = Console.ReadLine().Split(' ');
    HashSet<int> s = new HashSet<int>();

    for(int i=0; i< n; i++)
    {
        a[i] = int.Parse(input[i]);
        s.Add(a[i]);

    }
    Console.WriteLine(s.Count);
    t--;
}