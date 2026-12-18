#nullable disable
using System;
using System.Linq;

class Task3
{
    public static void Run()
    {
        string S = Console.ReadLine();
        string L = Console.ReadLine();

        if (S == null || L == null)
        {
            Console.WriteLine("NO");
            return;
        }

        if (S.Length != L.Length)
        {
            Console.WriteLine("NO");
            return;
        }

        char[] a = S.ToCharArray();
        char[] b = L.ToCharArray();
        Array.Sort(a);
        Array.Sort(b);

        Console.WriteLine(new string(a) == new string(b) ? "YES" : "NO");
    }
}