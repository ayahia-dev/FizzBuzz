using FizzBuzz.App;
using Xunit;

public class FizzBuzzDetectorTests
{
    FizzBuzzDetector detector = new FizzBuzzDetector();

    [Fact]
    public void TestFizz()
    {
        var result = detector.getOverlappings("one two three four six seven");

        Assert.Equal("one two Fizz four Buzz Fizz", result.OutputString);

        Assert.Equal(2, result.FizzCount);
    }

    [Fact]
    public void TestBuzz()
    {
        var result = detector.getOverlappings("one two three four five six seven");

        Assert.Equal("one two Fizz four Buzz Fizz seven",result.OutputString);

        Assert.Equal(1, result.BuzzCount);
    }

    [Fact]
    public void TestFizzBuzz()
    {
        string input ="one two three four five six seven eight nine ten " +
            "eleven twelve thirteen fourteen fifteen";

        var result = detector.getOverlappings(input);

        Assert.Contains("FizzBuzz", result.OutputString);
        Assert.Equal(1, result.FizzBuzzCount);
    }

    [Fact]
    public void TestPunctuation()
    {
        var result = detector.getOverlappings("one, two three four five!");

        Assert.Equal("one, two Fizz four Buzz",result.OutputString);
    }

    [Fact]
    public void TestSymbols()
    {
        var result = detector.getOverlappings("one !!! two three four");

        Assert.Equal("one !!! two Fizz four",result.OutputString);
    }

    [Fact]
    public void TestSpaces()
    {
        var result = detector.getOverlappings("one   two three four five");

        Assert.Equal("one   two Fizz four Buzz",result.OutputString);
    }

    [Fact]
    public void TestNull()
    {
        Assert.Throws<ArgumentNullException>(() => detector.getOverlappings(null!));
    }
}