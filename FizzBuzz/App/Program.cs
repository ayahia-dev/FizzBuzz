using FizzBuzz.App;

FizzBuzzDetector detector = new FizzBuzzDetector();

string input = @"Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow";

FizzBuzzResult result = detector.getOverlappings(input);

Console.WriteLine("Output string:");
Console.WriteLine(result.OutputString);

Console.WriteLine("\nCount: " + result.Count);