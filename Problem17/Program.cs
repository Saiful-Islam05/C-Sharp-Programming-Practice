int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    string[] input = Console.ReadLine().Split(' ');
    int n = int.Parse(input[0]);
    int m = int.Parse(input[1]);

    int result = 0, cnt = 0;
    int[] a = new int[n];

    input = Console.ReadLine().Split(' ');

    for(int i = 0; i< n; i++)
    {
        a[i] = int.Parse(input[i]);
        cnt += a[i];
    }

    result = cnt - m;

    if(result< 0)
    {
        Console.WriteLine(0);
    }
    else
    {
        Console.WriteLine(result);
    }

    t--;
}