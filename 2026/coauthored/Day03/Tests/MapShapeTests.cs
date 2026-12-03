using Xunit;

namespace Day03.Tests;

public class MapShapeTests
{
    [Theory]
    [InlineData("#", 1, 1)]
    [InlineData("#\n", 1, 1)]
    [InlineData("#.#\n.#.\n", 2, 3)]
    [InlineData("#.#\n.#.", 2, 3)]
    [InlineData("#.#\r\n.#.\r\n", 2, 3)]
    [InlineData("#.#\r\n.#.", 2, 3)]
    [InlineData("..\n..\n..\n", 3, 2)]
    public void MeasuresRowsAndColumns(string text, int rows, int columns)
    {
        MapShape shape = MapShape.Measure(text);

        Assert.Equal(rows, shape.Rows);
        Assert.Equal(columns, shape.Columns);
    }

    [Fact]
    public void RowsExcludeLineBreaks()
    {
        const string text = "#.\r\n.#\r\n";
        MapShape shape = MapShape.Measure(text);

        Assert.Equal("#.", shape.Row(text, 0).ToString());
        Assert.Equal(".#", shape.Row(text, 1).ToString());
    }

    [Fact]
    public void RepresentationsRecordTheSameTrees()
    {
        const string text = "#..#.\n.##..\n.....\n";
        DenseGrid dense = DenseGrid.Parse(text);
        BitGrid bits = BitGrid.Parse(text);
        TreeList list = TreeList.Parse(text);

        Assert.Equal((3, 5), (dense.Rows, dense.Columns));
        Assert.Equal((3, 5), (bits.Rows, bits.Columns));
        Assert.Equal((3, 5), (list.Rows, list.Columns));
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 5; column++)
            {
                bool tree = text.Split('\n')[row][column] == '#';
                Assert.Equal(tree, dense.Cells[row * 5 + column] == 1);
                Assert.Equal(tree, bits.Contains(row, column));
                Assert.Equal(tree, list.Bits.Contains(row, column));
            }
        }

        Assert.Equal(new[] { 0, 3, 1, 2 }, list.TreeColumns.ToArray());
        Assert.Equal(new[] { 0, 2, 4, 4 }, list.RowStarts.ToArray());
    }

    [Fact]
    public void BitGridPacksColumnsIntoSixtyFourBitWords()
    {
        int[] treeColumns = [0, 1, 63, 64, 65, 127, 128, 129];
        char[] first = new string('.', 130).ToCharArray();
        foreach (int column in treeColumns)
        {
            first[column] = '#';
        }

        BitGrid grid = BitGrid.Parse(new string(first) + "\n" + new string('.', 130) + "\n");

        Assert.Equal(3, grid.WordsPerRow);
        for (int column = 0; column < 130; column++)
        {
            Assert.Equal(treeColumns.Contains(column), grid.Contains(0, column));
            Assert.False(grid.Contains(1, column));
        }

        const ulong lowTwoAndHighBit = 0b11UL | (1UL << 63);
        Assert.Equal(lowTwoAndHighBit, grid.Words[0]);
        Assert.Equal(lowTwoAndHighBit, grid.Words[1]);
        Assert.Equal(0b11UL, grid.Words[2]);
        Assert.Equal(0UL, grid.Words[3]);
    }
}
