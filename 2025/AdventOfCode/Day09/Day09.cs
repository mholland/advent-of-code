using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Security;
using AdventOfCode;

namespace AdventOfCode.Day09;

public sealed class Day09(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2025, 12, 09);

    private readonly string[] _example =
    [
        "7,1",
        "11,1",
        "11,7",
        "9,7",
        "9,5",
        "2,5",
        "2,3",
        "7,3"
    ];

    [Fact]
    public void ExampleOne() => LargestRectangleArea(_example).Should().Be(50);

    [Fact]
    public async Task PartOne() => WriteOutput(LargestRectangleArea(await ReadInputLines()));

    [Fact]
    public void ExampleTwo() => LargestRectangleInLoop(_example).Should().Be(24);

    [Fact]
    public async Task PartTwo() => WriteOutput(LargestRectangleInLoop(await ReadInputLines()));

    private static long LargestRectangleInLoop(string[] input)
    {
        var tiles = input.Select(Pos.Parse).ToArray();

        var segments = new List<(Pos From, Pos To)>();
        for (var i = 0; i < tiles.Length; i++)
        {
            var t1 = tiles[i];
            var t2 = tiles[(i + 1) % tiles.Length];
            segments.Add((t1, t2));
        }

        foreach (var (from, to) in segments)
        {
            if (from.X == to.X)
            {
                //vertical
            }
        }

        for (var i = 0; i < tiles.Length; i++)
        {
            var t1 = tiles[i];
            
        }

        return 0;
    }

    private static long LargestRectangleArea(string[] input)
    {
        var tiles = input.Select(Pos.Parse).ToArray();

        var max = 0L;
        for (var i = 0; i < tiles.Length; i++)
        {
            var (t1x, t1y) = tiles[i];
            for (var j = i + 1; j < tiles.Length; j++)
            {
                var (t2x, t2y) = tiles[j];
                var area = Convert.ToInt64(Math.Abs(t2x - t1x) + 1) * Convert.ToInt64(Math.Abs(t2y - t1y) + 1);
                max = Math.Max(max, area);
            }
        }

        return max;
    }
}
