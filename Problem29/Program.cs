int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n; 
    n = int.Parse(Console.ReadLine());
    int result = 0;
    for(int i =2; i < 2e9+123;i++)
    {
        result = (int)Math.Pow(2, i) - 1;
        if(n%result == 0)
        {
            Console.WriteLine(n/result);
            break;
        }
    }
    t--;
}