int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    string[] input = Console.ReadLine().Split();
    int x = int.Parse(input[0]);
    int k = int.Parse(input[1]); 
    if(x%k==0)
    {
        Console.WriteLine(2);
        Console.WriteLine((x-1)+" "+(x-x+1));
    }
    else
    {
        Console.WriteLine(1);
        Console.WriteLine(x);
    }

    t--;
}