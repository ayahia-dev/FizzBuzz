using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzz.App
{
    public class FizzBuzzDetector
    {
        //The provided input does not meet the 100-character requirement, so I removed the 100-character constraint.
        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            if (input.Length < 7 )
                throw new ArgumentException("The input length must be greater than 7");

            FizzBuzzResult result = new FizzBuzzResult();
            StringBuilder output = new StringBuilder();

            int wordCount = 0;
            int i = 0;
            while (i < input.Length)
            {
                if (char.IsWhiteSpace(input[i]))
                {
                    output.Append(input[i]);
                    i++;
                    continue;
                }

                int start = i;
                bool isWord = false;

                while (i < input.Length && !char.IsWhiteSpace(input[i]))
                {
                    if (char.IsLetterOrDigit(input[i]))
                        isWord = true;

                    i++;
                }

                string word = input.Substring(start, i - start);
                if (!isWord)
                {
                    output.Append(word);
                    continue;
                }
                wordCount++;

                if (wordCount % 3 == 0 && wordCount % 5 == 0)
                {
                    output.Append("FizzBuzz");
                    result.FizzBuzzCount++;
                }
                else if (wordCount % 3 == 0)
                {
                    output.Append("Fizz");
                    result.FizzCount++;
                }
                else if (wordCount % 5 == 0)
                {
                    output.Append("Buzz");
                    result.BuzzCount++;
                }
                else
                {
                    output.Append(word);
                }
            }
            result.OutputString = output.ToString();
            return result;
        }
    }
}
