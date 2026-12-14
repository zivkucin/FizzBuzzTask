
using FizzBuzzTask;

const string input =
  "Mary had a little lamb\n" +
  "Little lamb, little lamb\n" +
  "Mary had a little lamb\n" +
  "It's fleece was white as snow";

var detector = new FizzBuzzDetector();

var result = detector.GetOverlappings(input);

Console.WriteLine("Output string:");
Console.WriteLine(result.OutputString);

Console.WriteLine();

Console.WriteLine($"Fizz count: {result.FizzCount}");
Console.WriteLine($"Buzz count: {result.BuzzCount}");
Console.WriteLine($"FizzBuzz count: {result.FizzBuzzCount}");
