int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int cnt = 0;
    string[] input = Console.ReadLine().Split(' ');

    int n = int.Parse(input[0]);
    int x = int.Parse(input[1]);
    if (n == 1|| n== 2)
    {
        Console.WriteLine(1);
    }

    else
    {
        cnt = ((n - 3) / x) + 2;
        Console.WriteLine(cnt);
    }



    t--;
}