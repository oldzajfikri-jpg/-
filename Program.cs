using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Масиви
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');
            int[] numbers = new int[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                numbers[i] = int.Parse(input[i]);
                
            }
                int mostFrequentNumber = numbers[0];
                int maxCount = 0;
            for (int i = 0; i < numbers.Length; i++)
            {

                int currentCount = 0;
                for (int j = 0; j < numbers.Length; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        currentCount++;
                    }
                    if (currentCount > maxCount)
                    {
                        maxCount = currentCount;
                        mostFrequentNumber = numbers[i];
                    }
                    Console.WriteLine(mostFrequentNumber);
                }

            }
                                       
            





           
        }
    }
}
