using System.Diagnostics;

namespace AdventOfCode.Day04;

public sealed class Day04(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2026, 12, 04);

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void ExampleOne(string barcode, int expected) => InstructionCount([barcode]).Should().Be(expected);

    [Fact]
    public async Task PartOne() => WriteOutput(InstructionCount(await ReadInputLines()));

    private readonly string[] _exampleTwo =
    [
        "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"
    ];

    [Fact]
    public void ExampleTwo() => InstructionCount(_exampleTwo).Should().Be(16);

    [Fact]
    public async Task PartTwo() => WriteOutput(InstructionCount([string.Concat(await ReadInputLines())]));

    private static int InstructionCount(string[] input)
    {
        var instructions = 0;
        foreach (var barcode in input)
        {
            var instr = barcode.Length;
            for (var i = 1; i < barcode.Length; i++)
            {
                var chunked = barcode.Chunk(i);
                if (!IsRepeatable(chunked, i))
                    continue;
                instr = i;
                break;
            }
            instructions += instr;
        }

        return instructions;

        static bool IsRepeatable(IEnumerable<char[]> chunks, int size)
        {
            for (var i = 0; i < size; i++)
            {
                var slot = chunks.Where(c => c.Length > i).Where(c => c[i] != '?').Select(c => c[i]);
                if (slot.Distinct().Count() > 1)
                    return false;
            }

            return true;
        }
    }
}
