using System;

namespace A510
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 20, 50, 123, 20, 20, 20, 20, 70, 80, 2023 };
            int upprepad = 0;
            int förUpprepad = 0;
            int mestUpprepad = 0;
            int mestUpprepadGånger = 0;

            for(int i  = 0; i < tal.GetLength(0); i++)
            {

                förUpprepad = upprepad;
                upprepad = 0;
                for(int j = 0;  j < tal.GetLength(0); j++)
                {
                    if (tal[i] == tal[j])
                    {
                        upprepad++;
                    }
                }
                if (upprepad > förUpprepad)
                {
                    mestUpprepad = tal[i];
                    mestUpprepadGånger = upprepad;
                }
            }
            Console.WriteLine($"talet som upprepades mest var tal {mestUpprepad} som upprepades {mestUpprepadGånger} gånger");
        }
    }
}