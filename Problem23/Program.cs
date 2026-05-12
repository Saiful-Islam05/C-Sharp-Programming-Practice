int t = int.Parse(Console.ReadLine());

while(t > 0)
{
    string s;
    s = Console.ReadLine();
    string s1 = "";
    s1 = s[0].ToString();
    for(int i=0;i< s.Length; i++)
    {
        if(i%2==1)
        {
            s1 += s[i];
        }
    }

    Console.WriteLine(s1);

    t--;
}