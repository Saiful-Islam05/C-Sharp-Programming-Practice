
        int t = int.Parse(Console.ReadLine());

        while (t > 0)
        {
            long n = long.Parse(Console.ReadLine());
            long[] a = new long[n];
             List<long> v = new List<long>(n);

   

        for(int i=0;i< n; i++)
        {
            v.Add(long.Parse(Console.ReadLine()));
        }

            v.RemoveAll(x => x == 0);

            long cnt = 0;
            long currentCount = 0;
            long tcnt = 0;

            for(int i=0;i<v.Count;i++)
            {
                 if (v[i]< 0)
                  {
                     currentCount++;
                      v[i] = (v[i] * (-1));
                  }
                 else
                 {
                    if(currentCount>0)
                     {
                       cnt++;
                       currentCount = 0;
                     }
                  }

                     tcnt += v[i];
            }

            if(currentCount > 0)
              {
                   cnt++;
              }

            Console.WriteLine(tcnt + " " + cnt);
            t--;
        }