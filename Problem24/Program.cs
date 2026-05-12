using System.Runtime.Intrinsics.X86;

string s;
s = Console.ReadLine();
int cnt = 0;

for(int i=0; i<s.Length; i++)
{
    if (char.IsUpper(s[i]))
    {
        cnt++;
    }
}

if (char.IsLower(s[0]) && cnt==s.Length-1)
{
    for(int i=0;i<s.Length; i++)
    {
        s = char.ToUpper(s[0]) + s.Substring(1).ToLower();

    }
}

if (cnt == s.Length)
{
    s = s.ToLower();
}

Console.WriteLine(s);
    