int t = int.Parse(Console.ReadLine());

while (t > 0)
{
    int n, cont = 0, cont1 = 0, cnt = 0, tcont = 0, tcont1 = 0;

    n = int.Parse(Console.ReadLine());
    string s;
    s = Console.ReadLine();
    for (int i = 0; i < s.Length; i++)
    {
        if (s[i]=='<')
        {
            cont++;
            tcont = Math.Max(tcont, cont);
            cont1 = 0;
        }
        else
        {
            cont1++;
            tcont1 = Math.Max(cont1, tcont1);
            cont = 0;
        }
    }

    cnt = Math.Max(tcont, tcont1);
    Console.WriteLine(cnt+1);

    t--;
}