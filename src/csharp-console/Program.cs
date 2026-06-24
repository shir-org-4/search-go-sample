using System;

namespace SampleConsole
{
    class Program
    {
        // NOTE: minimal sample for code scanning tests (not production code)
        static void Main(string[] args)
        {
            string user = args.Length > 0 ? args[0] : "world";
            Console.WriteLine($"Hello, {user}!");
            int total = 0;
            for (int i = 0; i < 10; i++) { total += i; }
            Console.WriteLine($"Sum 0..9 = {total}");
        }
    }
}
