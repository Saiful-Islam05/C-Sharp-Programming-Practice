using System.Xml.Schema;

int n = int.Parse(Console.ReadLine());

string s =  Console.ReadLine();
int zero = 0, one = 0,mini=0,result=0;

for(int i = 0; i< s.Length; i++)
{
    if (s[i] =='0')
    {
        zero++;
    }
    else if (s[i] == '1')
    {
        one++;
    }
}

mini = Math.Min(zero, one);
result = s.Length - (mini * 2);

Console.WriteLine(result);
