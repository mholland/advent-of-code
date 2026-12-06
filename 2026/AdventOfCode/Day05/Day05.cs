using System.Diagnostics;

namespace AdventOfCode.Day05;

public sealed class Day05(ITestOutputHelper output) : TestBase(output)
{
    protected override DateOnly Date => new(2026, 12, 05);

    private readonly string _example = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Fact]
    public void ExampleOne() => CalculateOutputs(_example).Should().Be(4268);

    [Fact]
    public void ButtonsCorrect()
    {
        var appendBtn = ParseBtns("[3]");
        appendBtn.Invoke(0).Should().Be(3);
        appendBtn.Invoke(3).Should().Be(33);
        var multBtn = ParseBtns("[*11]");
        multBtn.Invoke(0).Should().Be(0);
        multBtn.Invoke(123).Should().Be(1353);
        var divBtn = ParseBtns("[/7]");
        divBtn.Invoke(118).Should().Be(16);
        divBtn.Invoke(16).Should().Be(2);
        var replBtn = ParseBtns("[1->8]");
        replBtn.Invoke(101).Should().Be(808);
        var octBtn = ParseBtns("[oct]");
        octBtn.Invoke(123).Should().Be(173);
        octBtn.Invoke(173).Should().Be(255);
        var bkspBtn = ParseBtns("[bksp]");
        bkspBtn.Invoke(26).Should().Be(2);
        bkspBtn.Invoke(2).Should().Be(0);
    }

    [Fact]
    public async Task PartOne() => WriteOutput(CalculateOutputs(await ReadInputFile()));

    [Fact]
    public void ExampleTwo() => CalculateOutputs(_example, int.MaxValue).Should().Be(35332647);

    [Fact]
    public async Task PartTwo() => WriteOutput(CalculateOutputs(await ReadInputFile(), int.MaxValue));

    private static int CalculateOutputs(string input, int buttonPresses = 3)
    {
        var btns = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(ParseBtns).ToArray();
        var calculated = new HashSet<int>();
        var queue = new Queue<(int Value, int Ops)>([(Value: 0, Ops: 0)]);
        var seen = new HashSet<int>();
        while (queue.TryDequeue(out var current))
        {
            calculated.Add(current.Value);
            if (current.Ops == buttonPresses)
                continue;
            if (!seen.Add(current.Value))
                continue;
            foreach (var btn in btns)
            {
                var newValue = btn.Invoke(current.Value);
                if (newValue >= 10000)
                    continue;
                queue.Enqueue((newValue, current.Ops + 1));
            }
        }

        return calculated.Sum();
    }

    private static Func<int, int> ParseBtns(string inp)
    {
        var cmd = inp[1..^1];
        if (cmd.StartsWith('/'))
            return (x) => x / int.Parse(cmd[1..]);
        if (cmd.StartsWith('*'))
            return (x) => x * int.Parse(cmd[1..]);
        if (cmd is "bksp")
            return (x) => x / 10;
        if (cmd is "oct")
            return (x) => int.Parse(Convert.ToString(x, 8));
        if (cmd.Contains("->"))
        {
            var spl = cmd.Split("->");
            return (x) => int.Parse(x.ToString().Replace(spl[0], spl[1]));
        }
        return (x) => x * 10 + int.Parse(cmd);
    }
}
