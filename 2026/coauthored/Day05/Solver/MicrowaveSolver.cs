using System.Globalization;
using System.Numerics;

namespace Day05;

public static class MicrowaveSolver
{
    private const int ScreenMaximum = 9_999;

    public static BigInteger Part1HashSet(string input) =>
        Part1HashSet(ParseButtons(input));

    public static BigInteger Part1Queue(string input)
    {
        Button[] buttons = ParseButtons(input);
        HashSet<BigInteger> visited = [BigInteger.Zero];
        Queue<(BigInteger State, int Depth)> queue = new();
        queue.Enqueue((BigInteger.Zero, 0));
        BigInteger sum = BigInteger.Zero;
        while (queue.TryDequeue(out var current))
        {
            if (current.Depth == 3)
            {
                continue;
            }

            foreach (Button button in buttons)
            {
                BigInteger next = ApplyUnbounded(button, current.State);
                if (visited.Add(next))
                {
                    queue.Enqueue((next, current.Depth + 1));
                    sum += next;
                }
            }
        }

        return sum;
    }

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

    private static BigInteger Part1HashSet(Button[] buttons)
    {
        HashSet<BigInteger> reached = [BigInteger.Zero];
        HashSet<BigInteger> frontier = [BigInteger.Zero];
        BigInteger sum = BigInteger.Zero;

        for (int presses = 0; presses < 3; presses++)
        {
            HashSet<BigInteger> nextFrontier = [];
            foreach (BigInteger state in frontier)
            {
                foreach (Button button in buttons)
                {
                    BigInteger next = ApplyUnbounded(button, state);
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
                BigInteger divisor = ParseNonNegative(label[1..], token);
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

                    string from = ParseReplacement(label[..arrow], token);
                    string to = ParseReplacement(label[(arrow + 2)..], token);
                    buttons[index] = new Button(
                        ButtonKind.Replace,
                        from.Length == 1 ? from[0] - '0' : 0,
                        to.Length == 1 ? to[0] - '0' : 0,
                        from: from,
                        to: to);
                }
                else
                {
                    buttons[index] = new Button(ButtonKind.Append, ParseNonNegative(label, token), 0, label.Length);
                }
            }
        }

        return buttons;
    }

    private static BigInteger ParseNonNegative(ReadOnlySpan<char> value, string token) =>
        BigInteger.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger parsed)
            ? parsed
            : throw new FormatException($"Invalid number in button '{token}'.");

    private static string ParseReplacement(ReadOnlySpan<char> value, string token)
    {
        if (value.IsEmpty)
        {
            throw new FormatException($"Invalid replacement button '{token}'.");
        }

        foreach (char digit in value)
        {
            if (digit is < '0' or > '9')
            {
                throw new FormatException($"Invalid replacement button '{token}'.");
            }
        }

        return value.ToString();
    }

    private static int Apply(Button button, int state) =>
        button.Kind switch
        {
            ButtonKind.Append => Append(state, button.First, button.Digits),
            ButtonKind.Multiply => KeepWithinScreen((long)state * button.First, state),
            ButtonKind.Divide => state / button.First,
            ButtonKind.Replace => button.From.Length == 1 && button.To.Length == 1
                ? ReplaceDigits(state, button.First, button.Second)
                : ReplaceCapped(state, button.From, button.To),
            ButtonKind.Octal => ToOctalDigits(state),
            ButtonKind.Backspace => state / 10,
            _ => throw new InvalidOperationException("Unknown button kind."),
        };

    private static int Append(int state, int value, int digits)
    {
        int scale = digits >= 4 ? 10_000 : (int)Math.Pow(10, digits);
        long appended = state == 0 ? value : (state * scale) + value;
        return KeepWithinScreen(appended, state);
    }

    private static BigInteger ApplyUnbounded(Button button, BigInteger state) =>
        button.Kind switch
        {
            ButtonKind.Append => state.IsZero
                ? button.Operand
                : (state * BigInteger.Pow(10, button.Digits)) + button.Operand,
            ButtonKind.Multiply => state * button.Operand,
            ButtonKind.Divide => state / button.Operand,
            ButtonKind.Replace => BigInteger.Parse(
                state.ToString(CultureInfo.InvariantCulture).Replace(
                    button.From, button.To, StringComparison.Ordinal),
                CultureInfo.InvariantCulture),
            ButtonKind.Octal => ToOctalDigitsUnbounded(state),
            ButtonKind.Backspace => state / 10,
            _ => throw new InvalidOperationException("Unknown button kind."),
        };

    private static BigInteger ToOctalDigitsUnbounded(BigInteger state)
    {
        BigInteger result = BigInteger.Zero;
        BigInteger place = BigInteger.One;
        while (state > 0)
        {
            result += (state % 8) * place;
            state /= 8;
            place *= 10;
        }

        return result;
    }

    private static int ReplaceCapped(int state, string from, string to)
    {
        string replaced = state.ToString(CultureInfo.InvariantCulture)
            .Replace(from, to, StringComparison.Ordinal);
        BigInteger result = BigInteger.Parse(replaced, CultureInfo.InvariantCulture);
        return result <= ScreenMaximum ? (int)result : state;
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

    private readonly record struct Button
    {
        public Button(ButtonKind kind, BigInteger operand, int second, int digits = 0, string from = "", string to = "")
        {
            Kind = kind;
            Operand = operand;
            First = (int)BigInteger.Min(operand, ScreenMaximum + 1);
            Second = second;
            Digits = digits;
            From = from;
            To = to;
        }

        public ButtonKind Kind { get; }
        public BigInteger Operand { get; }
        public int First { get; }
        public int Second { get; }
        public int Digits { get; }
        public string From { get; }
        public string To { get; }
    }
}
