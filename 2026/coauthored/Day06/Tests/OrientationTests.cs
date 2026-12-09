using Xunit;

namespace Day06.Tests;

public class OrientationTests
{
    private static readonly Point[] Frame = [new(0, 0), new(2, 1), new(1, 3)];

    [Fact]
    public void MapsEveryRotationAndReflection()
    {
        Point query = new(3, 2);
        foreach (Func<Point, Point> symmetry in GridFixture.Symmetries)
        {
            Func<Point, Point> move = point =>
            {
                Point turned = symmetry(point);
                return new Point(turned.X + 5, turned.Y - 7);
            };
            Anchor[] anchors = [.. Frame.Select((point, position) => new Anchor(position + 1, move(point)))];

            Assert.Equal(move(query), Orientation.Resolve(anchors, Frame, query));
        }
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(1, -1)]
    public void AnchorsOnAMirrorLineAreAmbiguous(int stepX, int stepY)
    {
        Point[] frame = [new(0, 0), new(stepX, stepY), new(2 * stepX, 2 * stepY)];
        Anchor[] anchors = [.. frame.Select((point, position) => new Anchor(position, point))];

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => Orientation.Resolve(anchors, frame, new Point(7, 9)));
        Assert.Contains("unique", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsAnchorsNoSymmetryFits()
    {
        // The frame offset (2,1) is three steps long; the requested offset (2,2) is four.
        Anchor[] anchors = [new(1, new(0, 0)), new(2, new(2, 2)), new(3, new(1, 3))];

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => Orientation.Resolve(anchors, Frame, new Point(3, 2)));
        Assert.Contains("No rotation", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsTooFewOrMismatchedAnchors()
    {
        Anchor[] one = [new(1, new(0, 0))];
        Anchor[] two = [new(1, new(0, 0)), new(2, new(1, 0))];
        Point[] oneFrame = [new(0, 0)];

        Assert.Throws<ArgumentException>(() => Orientation.Resolve(one, oneFrame, new Point(1, 1)));
        Assert.Throws<ArgumentException>(() => Orientation.Resolve(two, oneFrame, new Point(1, 1)));
    }

    [Fact]
    public void ReportsCoordinateOverflowInsteadOfWrapping()
    {
        Point[] frame = [new(-1, 0), new(-2, 0)];
        Anchor[] anchors = [new(1, new(int.MaxValue, 0)), new(2, new(int.MaxValue - 1, 0))];

        Assert.Throws<OverflowException>(() => Orientation.Resolve(anchors, frame, new Point(0, 0)));
    }

    [Theory]
    [InlineData("12,34", 12, 34)]
    [InlineData("-3,+4", -3, 4)]
    [InlineData("0,0", 0, 0)]
    public void ParsesAndFormatsPoints(string text, int x, int y)
    {
        Point point = Point.Parse(text);

        Assert.Equal(new Point(x, y), point);
        Assert.Equal(text.Replace("+", string.Empty, StringComparison.Ordinal), point.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("1;2")]
    [InlineData("a,2")]
    [InlineData("1,")]
    [InlineData(",2")]
    [InlineData("1,2,3")]
    [InlineData("1, 2")]
    [InlineData("2147483648,0")]
    public void RejectsMalformedPoints(string text) => Assert.Throws<FormatException>(() => Point.Parse(text));

    [Fact]
    public void ParsesAnchors()
    {
        Assert.Equal(new Anchor(1, new Point(12, 34)), Anchor.Parse("1=12,34"));
        Assert.Equal(new Anchor(4096, new Point(-5, 0)), Anchor.Parse("4096=-5,0"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("=1,2")]
    [InlineData("1=2")]
    [InlineData("x=1,2")]
    [InlineData("-1=1,2")]
    [InlineData("1:2,3")]
    [InlineData("1=1,2,3")]
    public void RejectsMalformedAnchors(string text) => Assert.Throws<FormatException>(() => Anchor.Parse(text));
}
