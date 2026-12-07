using System.Globalization;
using System.Numerics;

namespace Day05;

public static class MicrowaveSolver
{
    private const int ScreenMaximum = 9_999;

    public static long Part1HashSet(string input) =>
        Part1HashSet(ParseButtons(input));

    public static long Part1DenseQueue(string input) =>
        DenseBreadthFirstSearch(ParseButtons(input), maximumPresses: 3);

    public static long Part2DenseQueue(string input) =>
        DenseBreadthFirstSearch(ParseButtons(input), maximumPresses: -1);

    public static long Part2BitsetFrontier(string input)
    {
        Button[] buttons = ParseButtons(input);
        ulong[] visited = new ulong[(ScreenMaximum + 1 + 63) / 64];
        ulong[] frontier = new ulong[visited.Length];
        ulong[] nextFrontier = new ulong[visited.Length];
        visited[0] = 1;
        frontier[0] = 1;
        long sum = 0;

        while (ContainsSetBit(frontier))
        {
            Array.Clear(nextFrontier);
            for (int wordIndex = 0; wordIndex < frontier.Length; wordIndex++)
            {
                ulong word = frontier[wordIndex];
                while (word != 0)
                {
                    int bit = BitOperations.TrailingZeroCount(word);
                    int state = (wordIndex * 64) + bit;
                    word &= word - 1;

                    foreach (Button button in buttons)
                    {
                        int next = Apply(button, state);
                        int nextWord = next >> 6;
                        ulong mask = 1UL << (next & 63);
                        if ((visited[nextWord] & mask) == 0)
                        {
                            visited[nextWord] |= mask;
                            nextFrontier[nextWord] |= mask;
                            sum += next;
                        }
                    }
                }
            }

            (frontier, nextFrontier) = (nextFrontier, frontier);
        }

        return sum;
    }

    private static long Part1HashSet(Button[] buttons)
    {
        HashSet<int> reached = [0];
        HashSet<int> frontier = [0];
        long sum = 0;

        for (int presses = 0; presses < 3; presses++)
        {
            HashSet<int> nextFrontier = [];
            foreach (int state in frontier)
            {
                foreach (Button button in buttons)
                {
                    int next = Apply(button, state);
                    if (reached.Add(next))
                    {
                        nextFrontier.Add(next);
                        sum += next;
                    }
                }
            }

            frontier = nextFrontier;
        }

        return sum;
    }

    private static long DenseBreadthFirstSearch(Button[] buttons, int maximumPresses)
    {
        bool[] visited = new bool[ScreenMaximum + 1];
        byte[] depth = new byte[ScreenMaximum + 1];
        int[] queue = new int[ScreenMaximum + 1];
        int head = 0;
        int tail = 1;
        queue[0] = 0;
        visited[0] = true;
        long sum = 0;

        while (head < tail)
        {
            int state = queue[head++];
            if (maximumPresses >= 0 && depth[state] == maximumPresses)
            {
                continue;
            }

            foreach (Button button in buttons)
            {
                int next = Apply(button, state);
                if (!visited[next])
                {
                    visited[next] = true;
                    if (maximumPresses >= 0)
                    {
                        depth[next] = (byte)(depth[state] + 1);
                    }
                    queue[tail++] = next;
                    sum += next;
                }
            }
        }

        return sum;
    }

    private static Button[] ParseButtons(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        string[] tokens = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
        {
            throw new FormatException("Input must contain at least one button.");
        }

        Button[] buttons = new Button[tokens.Length];
        for (int index = 0; index < tokens.Length; index++)
        {
            string token = tokens[index];
            if (token.Length < 3 || token[0] != '[' || token[^1] != ']')
            {
                throw new FormatException($"Invalid button '{token}'.");
            }

            ReadOnlySpan<char> label = token.AsSpan(1, token.Length - 2);
            if (label.SequenceEqual("oct"))
            {
                buttons[index] = new Button(ButtonKind.Octal, 0, 0);
            }
            else if (label.SequenceEqual("bksp"))
            {
                buttons[index] = new Button(ButtonKind.Backspace, 0, 0);
            }
            else if (label[0] == '*')
            {
                buttons[index] = new Button(ButtonKind.Multiply, ParseNonNegative(label[1..], token), 0);
            }
            else if (label[0] == '/')
            {
                int divisor = ParseNonNegative(label[1..], token);
                if (divisor == 0)
                {
                    throw new FormatException($"Button '{token}' cannot divide by zero.");
                }

                buttons[index] = new Button(ButtonKind.Divide, divisor, 0);
            }
            else
            {
                int arrow = label.IndexOf("->", StringComparison.Ordinal);
                if (arrow >= 0)
                {
                    if (label[(arrow + 2)..].IndexOf("->", StringComparison.Ordinal) >= 0)
                    {
                        throw new FormatException($"Invalid replacement button '{token}'.");
                    }

                    buttons[index] = new Button(
                        ButtonKind.Replace,
                        ParseDigit(label[..arrow], token),
                        ParseDigit(label[(arrow + 2)..], token));
                }
                else
                {
                    buttons[index] = new Button(ButtonKind.Append, ParseNonNegative(label, token), 0);
                }
            }
        }

        return buttons;
    }

    private static int ParseNonNegative(ReadOnlySpan<char> value, string token) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed)
            ? parsed
            : throw new FormatException($"Invalid number in button '{token}'.");

    private static int ParseDigit(ReadOnlySpan<char> value, string token)
    {
        int digit = ParseNonNegative(value, token);
        return digit <= 9
            ? digit
            : throw new FormatException($"Replacement digits in button '{token}' must be between 0 and 9.");
    }

    private static int Apply(Button button, int state) =>
        button.Kind switch
        {
            ButtonKind.Append => Append(state, button.First),
            ButtonKind.Multiply => KeepWithinScreen((long)state * button.First, state),
            ButtonKind.Divide => state / button.First,
            ButtonKind.Replace => ReplaceDigits(state, button.First, button.Second),
            ButtonKind.Octal => ToOctalDigits(state),
            ButtonKind.Backspace => state / 10,
            _ => throw new InvalidOperationException("Unknown button kind."),
        };

    private static int Append(int state, int value)
    {
        long scale = 10;
        for (int remaining = value; remaining >= 10; remaining /= 10)
        {
            scale *= 10;
        }

        long appended = state == 0 ? value : (state * scale) + value;
        return KeepWithinScreen(appended, state);
    }

    private static int ReplaceDigits(int state, int from, int to)
    {
        int result = 0;
        int place = 1;
        do
        {
            int digit = state % 10;
            result += (digit == from ? to : digit) * place;
            state /= 10;
            place *= 10;
        }
        while (state != 0);

        return result;
    }

    private static int ToOctalDigits(int state)
    {
        int original = state;
        int result = 0;
        int place = 1;
        do
        {
            result += (state & 7) * place;
            state >>= 3;
            place *= 10;
        }
        while (state != 0);

        return KeepWithinScreen(result, original);
    }

    private static int KeepWithinScreen(long value, int unchanged) =>
        value <= ScreenMaximum ? (int)value : unchanged;

    private static bool ContainsSetBit(ReadOnlySpan<ulong> words)
    {
        foreach (ulong word in words)
        {
            if (word != 0)
            {
                return true;
            }
        }

        return false;
    }

    private enum ButtonKind : byte
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace,
    }

    private readonly record struct Button(ButtonKind Kind, int First, int Second);
}
