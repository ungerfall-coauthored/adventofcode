using Xunit;

namespace Day06.Tests;

/// <summary>Every variant of each part, as parse-and-solve functions, with failure messages that name the variant.</summary>
internal static class Variants
{
    public static readonly (string Name, Func<string, int> Solve)[] Part1 =
    [
        (nameof(LightGridSolver.Part1HashLayers), LightGridSolver.Part1HashLayers),
        (nameof(LightGridSolver.Part1BoundaryBfs), LightGridSolver.Part1BoundaryBfs),
        (nameof(LightGridSolver.Part1CornerDistances), LightGridSolver.Part1CornerDistances),
    ];

    public static readonly (string Name, Func<string, Anchor[], int, Point> Solve)[] Part2 =
    [
        (nameof(LightGridSolver.Part2HashBfs), (input, anchors, id) => LightGridSolver.Part2HashBfs(input, anchors, id)),
        (nameof(LightGridSolver.Part2CornerBfs), (input, anchors, id) => LightGridSolver.Part2CornerBfs(input, anchors, id)),
        (nameof(LightGridSolver.Part2RowSweep), (input, anchors, id) => LightGridSolver.Part2RowSweep(input, anchors, id)),
    ];

    public static void AssertPart1(int expected, string input)
    {
        foreach ((string name, Func<string, int> solve) in Part1)
        {
            int actual = solve(input);
            Assert.True(expected == actual, $"{name}: expected {expected} but computed {actual}.");
        }
    }

    public static void AssertPart2(Point expected, string input, Anchor[] anchors, int lightId)
    {
        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Part2)
        {
            Point actual = solve(input, anchors, lightId);
            Assert.True(expected == actual, $"{name}: expected {expected} but computed {actual}.");
        }
    }

    public static void AssertThrows<TException>(string variant, Action action, string? messagePart = null)
        where TException : Exception
    {
        Exception? thrown = Record.Exception(action);
        Assert.True(
            thrown is TException,
            $"{variant}: expected {typeof(TException).Name} but got {thrown?.GetType().Name ?? "no exception"}.");
        if (messagePart is not null)
        {
            Assert.True(
                thrown!.Message.Contains(messagePart, StringComparison.Ordinal),
                $"{variant}: expected a message containing \"{messagePart}\" but got \"{thrown.Message}\".");
        }
    }

    public static void AssertAllThrow<TException>(string input, Anchor[] anchors, int lightId)
        where TException : Exception
    {
        foreach ((string name, Func<string, int> solve) in Part1)
        {
            AssertThrows<TException>(name, () => solve(input));
        }

        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Part2)
        {
            AssertThrows<TException>(name, () => solve(input, anchors, lightId));
        }
    }
}
