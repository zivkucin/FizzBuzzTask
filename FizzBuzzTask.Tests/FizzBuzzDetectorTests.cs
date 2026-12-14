
using System;
using FizzBuzzTask;
using Xunit;

namespace FizzBuzzTask.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector =
          new FizzBuzzDetector();

        [Fact]
        public void ThirdWord_ShouldBeFizz()
        {
            var result = _detector.GetOverlappings("one two three");

            Assert.Equal("one two Fizz", result.OutputString);
            Assert.Equal(1, result.FizzCount);
        }

        [Fact]
        public void FifthWord_ShouldBeBuzz()
        {
            var result = _detector.GetOverlappings(
              "one two three four five");

            Assert.Equal("one two Fizz four Buzz", result.OutputString);
            Assert.Equal(1, result.BuzzCount);
        }

        [Fact]
        public void FifteenthWord_ShouldBeFizzBuzz()
        {
            var result = _detector.GetOverlappings(
              "a b c d e f g h i j k l m n o");

            Assert.Equal(
              "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz",
              result.OutputString);

            // FizzBuzz is counted separately from Fizz and Buzz.
            Assert.Equal(4, result.FizzCount);
            Assert.Equal(2, result.BuzzCount);
            Assert.Equal(1, result.FizzBuzzCount);
        }

        [Fact]
        public void Counting_ShouldContinueAcrossLines()
        {
            var result = _detector.GetOverlappings(
              "one two three\nfour five six");

            Assert.Equal(
              "one two Fizz\nfour Buzz Fizz",
              result.OutputString);
        }

        [Fact]
        public void PunctuationOnlyToken_ShouldNotBeCounted()
        {
            // A punctuation-only token does not increase the word count.
            var result = _detector.GetOverlappings(
              "one two !!! four five");

            Assert.Equal(
              "one two !!! Fizz five",
              result.OutputString);
        }

        [Fact]
        public void NullInput_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(
              () => _detector.GetOverlappings(null!));
        }

        [Fact]
        public void InputBelowMinimumLength_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(
              () => _detector.GetOverlappings("abc"));
        }

        [Fact]
        public void MaximumLengthInput_ShouldBeAccepted()
        {
            string input = new string('a', 100);

            var result = _detector.GetOverlappings(input);

            Assert.Equal(input, result.OutputString);
        }

        [Fact]
        public void InputLongerThan100Characters_ShouldThrowException()
        {
            string input = new string('a', 101);

            Assert.Throws<ArgumentException>(
              () => _detector.GetOverlappings(input));
        }
    }
}
