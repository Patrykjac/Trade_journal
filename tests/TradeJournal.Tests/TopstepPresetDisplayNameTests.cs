using TradeJournal.Core.Rules;

namespace TradeJournal.Tests;

public class TopstepPresetDisplayNameTests
{
    [Theory]
    [InlineData(TopstepSize.Size50K, "Topstep 50K")]
    [InlineData(TopstepSize.Size100K, "Topstep 100K")]
    [InlineData(TopstepSize.Size150K, "Topstep 150K")]
    public void DisplayName_ReturnsReadableName(TopstepSize size, string expected)
    {
        Assert.Equal(expected, TopstepPreset.DisplayName(size));
    }

    [Fact]
    public void DisplayName_ThrowsForUnknownSize()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TopstepPreset.DisplayName((TopstepSize)99));
    }
}