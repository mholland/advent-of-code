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

    private readonly string[] _exampleTwo =
    [
        "#.###",
        ".##.#",
        "##.##",
        ".#.#.",
        ".##.#",
    ];

    [Fact]
    public async Task PartOne() => WriteOutput(CountSquares(await ReadInputLines()));

    [Fact]
    public void ExampleTwo() => CountSquares(_exampleTwo, true).Should().Be(5);

    [Fact]
    public async Task PartTwo() => WriteOutput(CountSquares(await ReadInputLines(), true));

    private static int CountSquares(string[] input, bool includeRotated = false)
    {
        Grid grid = [];
        var maxY = input.Length;
        var maxX = input.Max(x => x.Length);
        for (var y = 0; y < input.Length; y++)
        {
            var line = input[y];
            for (var x = 0; x < line.Length; x++)
                grid[(x, y)] = line[x];
        }

        var squares = 0;

        for (var y = 0; y < maxY; y++)
            for (var x = 0; x < maxX; x++)
            {
                for (Pos p = (x + 1, y + 1); p.X < maxX && p.Y < maxY; p = p.Add((1, 1)))
                {
                    for (var i = 0; i < (includeRotated ? p.X - x : 1); i++)
                    {
                        if (grid[(x + i, y)] != '#') continue;
                        if (grid[(p.X, y + i)] != '#') continue;
                        if (grid[(p.X - i, p.Y)] != '#') continue;
                        if (grid[(x, p.Y - i)] != '#') continue;
                        squares += 1;
                    }
                }
            }

        return squares;
    }
}
