namespace AdventOfCode;

public static class PosExtensions
{
    extension(Pos p)
    {
        public Pos Add(Pos other) => (p.X + other.X, p.Y + other.Y);
        public Pos[] Adjacent() => 
        [
            p.Add((-1, -1)), p.Add((0, -1)), p.Add((1, -1)),
            p.Add((-1, 0)), p.Add((1, 0)),
            p.Add((-1, 1)), p.Add((0, 1)), p.Add((1, 1))
        ];

        public static Pos Parse(string input)
        {
            var spl = input.Split(',');
            return (int.Parse(spl[0]), int.Parse(spl[1]));
        }
    }
}
