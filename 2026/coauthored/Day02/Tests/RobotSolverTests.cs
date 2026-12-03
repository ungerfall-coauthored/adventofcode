using Xunit;

namespace Day02.Tests;

public class RobotSolverTests
{
    private static readonly Func<string, long>[] Part1Variants =
        [RobotSolver.Part1Direct, RobotSolver.Part1Lookup];
    private static readonly Func<string, long>[] Part2Variants =
        [RobotSolver.Part2GreedyScan, RobotSolver.Part2CyclicMask];

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1MatchesPublicExamples(string input, long expected)
    {
        foreach (Func<string, long> solve in Part1Variants)
        {
            Assert.Equal(expected, solve(input));
        }
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2MatchesPublicExamples(string input, long expected)
    {
        foreach (Func<string, long> solve in Part2Variants)
        {
            Assert.Equal(expected, solve(input));
        }
    }

    [Theory]
    [InlineData("r", 6, 6)]
    [InlineData("o", 1, 1)]
    [InlineData("  roy \r\n", 8, 13)]
    [InlineData("rrrr", 24, 24)]
    public void HandlesWraparoundAndEdgePrograms(string input, long expectedPart1, long expectedPart2)
    {
        foreach (Func<string, long> solve in Part1Variants)
        {
            Assert.Equal(expectedPart1, solve(input));
        }

        foreach (Func<string, long> solve in Part2Variants)
        {
            Assert.Equal(expectedPart2, solve(input));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n")]
    [InlineData("rx")]
    [InlineData("ro y")]
    [InlineData("roygbv\nr")]
    public void RejectsEmptyOrMalformedPrograms(string input)
    {
        foreach (Func<string, long> solve in Part1Variants.Concat(Part2Variants))
        {
            Assert.Throws<FormatException>(() => solve(input));
        }
    }

    [Fact]
    public void GreedyVariantsMatchExhaustiveRearrangementOracle()
    {
        Random random = new(20261202);
        const string colors = "roygbv";
        for (int trial = 0; trial < 40; trial++)
        {
            int length = random.Next(1, 8);
            char[] program = new char[length];
            for (int index = 0; index < program.Length; index++)
            {
                program[index] = colors[random.Next(colors.Length)];
            }

            string input = new(program);
            long expected = ExhaustiveMaximum(program);
            foreach (Func<string, long> solve in Part2Variants)
            {
                Assert.Equal(expected, solve(input));
            }
        }
    }

    private static long ExhaustiveMaximum(char[] program)
    {
        int[] counts = new int[6];
        foreach (char instruction in program)
        {
            counts["roygbv".IndexOf(instruction)]++;
        }

        return Search(counts, program.Length, 0, 0);
    }

    private static long Search(int[] counts, int remaining, int position, long distance)
    {
        if (remaining == 0)
        {
            return distance;
        }

        long maximum = long.MinValue;
        for (int target = 0; target < counts.Length; target++)
        {
            if (counts[target] == 0)
            {
                continue;
            }

            counts[target]--;
            int movement = (target - position + 6) % 6;
            maximum = Math.Max(maximum, Search(
                counts,
                remaining - 1,
                target,
                distance + (movement == 0 ? 6 : movement)));
            counts[target]++;
        }

        return maximum;
    }
}
