#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;

class Task2
{
    static void Main()
    {
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("NULL");
            return;
        }

        string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var stack = new Stack<double>();

        try
        {
            foreach (string t in tokens)
            {
                switch (t)
                {
                    case "+":
                    case "-":
                    case "*":
                    case "/":
                    case "^":
                        if (stack.Count < 2)
                        {
                            Console.WriteLine("NULL");
                            return;
                        }

                        double b = stack.Pop();
                        double a = stack.Pop();

                        if (t == "+") stack.Push(a + b);
                        else if (t == "-") stack.Push(a - b);
                        else if (t == "*") stack.Push(a * b);
                        else if (t == "/")
                        {
                            if (Math.Abs(b) < 1e-12)
                            {
                                Console.WriteLine("NULL");
                                return;
                            }
                            stack.Push(a / b);
                        }
                        else if (t == "^")
                        {
                            stack.Push(Math.Pow(a, b));
                        }
                        break;

                    default:
                        double val;
                        if (!double.TryParse(t, NumberStyles.Any,
                            CultureInfo.InvariantCulture, out val))
                        {
                            Console.WriteLine("NULL");
                            return;
                        }
                        stack.Push(val);
                        break;
                }
            }

            if (stack.Count != 1)
            {
                Console.WriteLine("NULL");
                return;
            }

            double res = stack.Pop();

            if (double.IsNaN(res) || double.IsInfinity(res))
            {
                Console.WriteLine("NULL");
                return;
            }

            if (Math.Abs(res - Math.Round(res)) < 1e-9)
                Console.WriteLine((long)Math.Round(res));
            else
                Console.WriteLine(res.ToString("0.############", CultureInfo.InvariantCulture));
        }
        catch
        {
            Console.WriteLine("NULL");
        }
    }
}