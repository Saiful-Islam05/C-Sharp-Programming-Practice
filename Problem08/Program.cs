
int n = int.Parse(Console.ReadLine());
while(n > 0)
{
    int zero = 0, one = 0;
    int[,] a = new int[2,2];
  
    for(int i = 0; i< 2; i++)
    {
        string[] input = Console.ReadLine().Split(' ');

        for (int j = 0; j< 2; j++) 
        {
            a[i,j] = int.Parse(input[j]);

            if (a[i,j] == 0)
            {
                zero++;
            }
            if (a[i,j] == 1)
            {
                one++;
            }

        }
    }

    if(zero == 4)
    {
        Console.WriteLine(0);
    }
    else if(one==4)
    {
        Console.WriteLine(2);
    }
    else
    {
        Console.WriteLine(1);
    }

    n--;
}