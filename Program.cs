using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 2, 11, 8, 20, 3, 12 };

            
            for (int i = 0; i < numbers.Length; i++) 
            {
                int currentNumber = numbers[i];

                if (currentNumber % 2 == 0)
                {
                    int doubled = currentNumber * 2;
                    Console.WriteLine($"Index {i}: {currentNumber} is even. Doubled value: {doubled}");
                }
                else
                {
                    Console.WriteLine($"Index {i}: {currentNumber} is odd.");
                }
            }    
        }
    }
}