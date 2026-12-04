using System.Runtime.CompilerServices;

namespace AdventOfCode.Day03;

public sealed class Day03(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2026, 12, 03);

    private readonly string[] _example =
    [
        "#...#",
        ".....",
        ".....",
        ".....",
        "#...#"
    ];

    [Fact]
    public void ExampleOne() => CountSquares(_example).Should().Be(1);

    [Fact]
    public async Task PartOne() => WriteOutput(CountSquares(await ReadInputLines()));

    private static int CountSquares(string[] input)
    {
        Grid grid = [];
        var maxY = input.Length;
        var maxX = input.Max(x => x.Length);
        for (var y = 0; y < input.Length; y++)
        {
            var line = input[y];
            for (var x = 0; x < line.Length; x++)
            {
                grid[(x, y)] = line[x];
            }
        }

        var squares = 0;

        for (var y = 0; y < maxY - 1; y++)
            for (var x = 0; x < maxX - 1; x++)
            {
                if (grid[(x, y)] != '#') continue;
                for (Pos p = (x + 1, y + 1); p.X < maxX && p.Y < maxY; p = p.Add((1, 1)))
                {
                    if (grid[(p.X, y)] != '#') continue;
                    if (grid[(p.X, p.Y)] != '#') continue;
                    if (grid[(x, p.Y)] != '#') continue;
                    squares += 1;
                }
            }

        return squares;
    }
}
