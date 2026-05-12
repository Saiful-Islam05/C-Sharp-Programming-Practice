
int t = int.Parse(Console.ReadLine());
while(t> 0)
{
    int cnt = 0;
    int n = int.Parse(Console.ReadLine());
    string s = Console.ReadLine();
    for(int i = 0;i< n; i++)
    {
        if (s[i]=='(')
        {
            cnt++;
        }
        if (s[i]==')' && cnt>0)
        {
            cnt -= 1;
        }
    }
    Console.WriteLine(cnt);
    t--;
}