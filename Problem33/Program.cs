
int n, m,cnt=1;
string[] input = Console.ReadLine().Split(' ');
n = int.Parse(input[0]);
m = int.Parse(input[1]);

for(int i= 0; i< n; i++)
{
    for(int j = 0; j< m;j++)
    {
        if(i%2==0)
        {
            Console.Write("#");
            if(j==m-1)
            {
                Console.WriteLine();
            }
        }

        if(i%2==1)
        {
            if(cnt==2)
            {
                for(int k = 0; k<m;k++)
                {
                    if(k==0)
                    {
                        Console.Write("#");
                    }
                    else
                    {
                        Console.Write(".");
                        cnt = 1;
                    }
                }
                Console.WriteLine();
                break;
            }

            if(cnt==1)
            {
                for(int k = 0; k<m-1; k++)
                {
                    Console.Write(".");
                    if(k==m-2)
                    {
                        Console.Write("#");
                        cnt = 2;
                    }
                }

                Console.WriteLine();
                break;
            }
        }
    }
}