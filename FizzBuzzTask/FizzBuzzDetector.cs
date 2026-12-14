
using System;
using System.Text;

namespace FizzBuzzTask
{
    /// <summary>
    /// Replaces every third, fifth and fifteenth alphanumeric word.
    /// </summary>
    public class FizzBuzzDetector
    {
        private const int _minimumInputLength = 7;
        private const int _maximumInputLength = 100;
        private const int _fizzNumber = 3;
        private const int _buzzNumber = 5;
        private const int _fizzBuzzNumber = 15;

        /// <summary>
        /// Processes the input and returns the modified text and replacement counts.
        /// </summary>
        public FizzBuzzResult GetOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < _minimumInputLength ||
                input.Length > _maximumInputLength)
            {
                throw new ArgumentException(
                  "Input length must be between 7 and 100 characters.",
                  nameof(input));
            }

            StringBuilder output = new StringBuilder();

            int wordCount = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int fizzBuzzCount = 0;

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

                while (i < input.Length &&
                       !char.IsWhiteSpace(input[i]))
                {
                    i++;
                }

                string word = input.Substring(start, i - start);

                bool isWord = false;

                foreach (char c in word)
                {
                    if (char.IsLetterOrDigit(c))
                    {
                        isWord = true;
                        break;
                    }
                }

                if (!isWord)
                {
                    output.Append(word);
                    continue;
                }

                wordCount++;

                if (wordCount % _fizzBuzzNumber == 0)
                {
                    output.Append("FizzBuzz");
                    fizzBuzzCount++;
                }
                else if (wordCount % _fizzNumber == 0)
                {
                    output.Append("Fizz");
                    fizzCount++;
                }
                else if (wordCount % _buzzNumber == 0)
                {
                    output.Append("Buzz");
                    buzzCount++;
                }
                else
                {
                    output.Append(word);
                }
            }

            return new FizzBuzzResult
            {
                OutputString = output.ToString(),
                FizzCount = fizzCount,
                BuzzCount = buzzCount,
                FizzBuzzCount = fizzBuzzCount
            };
        }
    }
}
