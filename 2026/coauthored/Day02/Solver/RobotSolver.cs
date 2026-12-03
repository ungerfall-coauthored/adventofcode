namespace Day02;

public static class RobotSolver
{
    private const int ColorCount = 6;
    private static readonly byte[] TransitionDistances = CreateTransitionDistances();

    public static long Part1Direct(string input)
    {
        ReadOnlySpan<char> instructions = Validate(input);
        int position = 0;
        long distance = 0;

        foreach (char instruction in instructions)
        {
            int target = ColorIndex(instruction);
            distance = checked(distance + Distance(position, target));
            position = target;
        }

        return distance;
    }

    public static long Part1Lookup(string input)
    {
        ReadOnlySpan<char> instructions = Validate(input);
        int position = 0;
        long distance = 0;

        foreach (char instruction in instructions)
        {
            int target = ColorIndex(instruction);
            distance = checked(distance + TransitionDistances[position * ColorCount + target]);
            position = target;
        }

        return distance;
    }

    public static long Part2GreedyScan(string input)
    {
        ReadOnlySpan<char> instructions = Validate(input);
        int[] remaining = CountColors(instructions);
        int position = 0;
        long distance = 0;

        for (int step = 0; step < instructions.Length; step++)
        {
            int bestTarget = -1;
            int bestDistance = -1;
            for (int target = 0; target < ColorCount; target++)
            {
                if (remaining[target] == 0)
                {
                    continue;
                }

                int candidateDistance = Distance(position, target);
                if (candidateDistance > bestDistance)
                {
                    bestTarget = target;
                    bestDistance = candidateDistance;
                }
            }

            remaining[bestTarget]--;
            distance = checked(distance + bestDistance);
            position = bestTarget;
        }

        return distance;
    }

    public static long Part2CyclicMask(string input)
    {
        ReadOnlySpan<char> instructions = Validate(input);
        int[] remaining = CountColors(instructions);
        int occupied = 0;
        for (int color = 0; color < ColorCount; color++)
        {
            if (remaining[color] > 0)
            {
                occupied |= 1 << color;
            }
        }

        int position = 0;
        long distance = 0;
        for (int step = 0; step < instructions.Length; step++)
        {
            int target = -1;
            int movement = 0;
            for (int offset = 0; offset < ColorCount; offset++)
            {
                int candidate = (position - offset + ColorCount) % ColorCount;
                if ((occupied & (1 << candidate)) != 0)
                {
                    target = candidate;
                    movement = ColorCount - offset;
                    break;
                }
            }

            if (--remaining[target] == 0)
            {
                occupied &= ~(1 << target);
            }

            distance = checked(distance + movement);
            position = target;
        }

        return distance;
    }

    private static ReadOnlySpan<char> Validate(string input)
    {
        ReadOnlySpan<char> instructions = input.AsSpan().Trim();
        if (instructions.IsEmpty)
        {
            throw new FormatException("The program must contain at least one color instruction.");
        }

        foreach (char instruction in instructions)
        {
            _ = ColorIndex(instruction);
        }

        return instructions;
    }

    private static int[] CountColors(ReadOnlySpan<char> instructions)
    {
        int[] counts = new int[ColorCount];
        foreach (char instruction in instructions)
        {
            int color = ColorIndex(instruction);
            counts[color] = checked(counts[color] + 1);
        }

        return counts;
    }

    private static int ColorIndex(char color) => color switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new FormatException($"Unknown color instruction: '{color}'.")
    };

    private static int Distance(int from, int to)
    {
        int distance = (to - from + ColorCount) % ColorCount;
        return distance == 0 ? ColorCount : distance;
    }

    private static byte[] CreateTransitionDistances()
    {
        byte[] distances = new byte[ColorCount * ColorCount];
        for (int from = 0; from < ColorCount; from++)
        {
            for (int to = 0; to < ColorCount; to++)
            {
                distances[from * ColorCount + to] = (byte)Distance(from, to);
            }
        }

        return distances;
    }
}
