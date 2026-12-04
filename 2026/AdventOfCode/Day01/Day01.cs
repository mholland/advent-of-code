namespace AdventOfCode.Day01;

public sealed class Day01(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2026, 12, 01);

    private readonly string[] _example =
    [
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76",
    ];

    [Fact]
    public void ExampleOne() => IdChecks(_example).MostCommon.Should().Be(186276);

    [Fact]
    public async Task PartOne() => WriteOutput(IdChecks(await ReadInputLines()).MostCommon);

    [Fact]
    public void ExampleTwo() => IdChecks(_example).LeastCommon.Should().Be(193050);

    [Fact]
    public async Task PartTwo() => WriteOutput(IdChecks(await ReadInputLines()).LeastCommon);

    private static (int MostCommon, int LeastCommon) IdChecks(string[] input)
    {
        var grouped = input.Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(x => x.Count());

        var mostCommon = Checksum(grouped.TakeLast(3));
        var leastCommon = Checksum(grouped.Take(3));

        return (mostCommon, leastCommon);

        static int Checksum(IEnumerable<IGrouping<int, int>> grp) =>
            grp.Aggregate(1, (agg, cur) => agg * cur.Key);
    }
}
