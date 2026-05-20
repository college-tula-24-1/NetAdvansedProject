using NetAdvansedProject;
using System.Transactions;

string str = "Hello world";
Console.WriteLine(str.IndexOf('l'));
Console.WriteLine(str.CharCount('l'));


Transport transport = new Transport();
transport.Move();
transport.Stop();


var document = new { Series = "AX45", Number = 345698 };
var timer = new { Hour = 17, Minute = 52, Second = 22 };
var passport = new { Series = "1234", Number = 456456 };

Console.WriteLine(document.GetType().Name);
Console.WriteLine(timer.GetType().Name);
Console.WriteLine(passport.GetType().Name);


var tupple = (id: 123, name: "Bobby");

int a = 20;
int b = 30;
(a, b) = (b, a);


public static class StringExtension
{
    public static int CharCount(this string s, char symbol)
    {
        int count = 0;
        foreach (char c in s)
            if (c == symbol)
                count++;
        return count;
    }
}