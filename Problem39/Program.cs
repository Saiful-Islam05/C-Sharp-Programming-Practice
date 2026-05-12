int t = int.Parse(Console.ReadLine());

while(t> 0)
{
    int n;
    n = int.Parse(Console.ReadLine());

    string s = Console.ReadLine();

    string s1 = "";
    

    for(int l = 0, r = l + 1; r < n;)
    {
        if (s[l] == s[r])
        {
            s1 += s[l];
            l = r + 1;
            r = r + 2;
        }
        else
        {
            r++;
        }
    }

    foreach(char u in s1)
    {
        Console.Write(u);
    }
    Console.WriteLine();




    t--;
}