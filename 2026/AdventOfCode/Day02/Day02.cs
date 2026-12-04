namespace AdventOfCode.Day02;

public sealed class Day02(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2026, 12, 02);

    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void ExampleOne(string input, int expectedDistance) => TravelDistance(input).Should().Be(expectedDistance);

    [Fact]
    public async Task PartOne() => WriteOutput(TravelDistance(await ReadInputFile()));

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo",  55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void ExampleTwo(string input, int expectedDistance) => MaxDistance(input).Should().Be(expectedDistance);

    [Fact]
    public async Task PartTwo() => WriteOutput(MaxDistance(await ReadInputFile()));

    private static int MaxDistance(string input)
    {
        var newInput = string.Empty;
        char[] colours = ['r', 'o', 'y', 'g', 'b', 'v'];
        HashSet<char> seen = [];

        var idx = 0;
        var colourGroups = input.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        while (seen.Count != colourGroups.Count)
        {
            idx = NextColour();
            var c = colours[idx];
            newInput += new string(c, colourGroups[c]);
            seen.Add(c);
        }

        return TravelDistance(newInput);

        int NextColour()
        {
            var len = colours.Length;
            while (!colourGroups.ContainsKey(colours[idx]) || seen.Contains(colours[idx]))
                idx = (((idx - 1) % len) + len) % len;
            return idx;
        }
    }

    private static int TravelDistance(string input)
    {
        char[] colours = ['r', 'o', 'y', 'g', 'b', 'v'];
        var dist = 0;

        foreach (var targetColour in input)
        {
            do dist += 1;
            while (colours[dist % colours.Length] != targetColour);
        }

        return dist;
    }
}
