int t = int.Parse(Console.ReadLine());

while( t> 0)
{
    ulong x, y, n, p = 0, k = 0;
    string[] input = Console.ReadLine().Split(' ');

    x = ulong.Parse(input[0]);
    y = ulong.Parse(input[1]);
    n = ulong.Parse(input[2]);
    p = (n - y) / x;
    k = (p * x) + y;
    Console.WriteLine(k);

    t--;
}