int t = int.Parse(Console.ReadLine());
while(t> 0)
{
    int n, m, i, j;
    string[] input = Console.ReadLine().Split(' ');

    n = int.Parse(input[0]);
    m = int.Parse(input[1]);
    i = int.Parse(input[2]);
    j = int.Parse(input[3]);

    Console.WriteLine("1 1 {0} {1}",n,m);
    t--;
  
}