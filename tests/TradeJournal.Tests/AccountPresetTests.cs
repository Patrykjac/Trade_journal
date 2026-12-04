using TradeJournal.Core;
using TradeJournal.Core.Exceptions;
using TradeJournal.Core.Rules;

namespace TradeJournal.Tests;

public class AccountPresetTests
{
    [Fact]
    public void Account_WithoutPreset_HasNullPreset()
    {
        Assert.Null(new Account("Zwykłe konto", 1000m).Preset);
    }

    [Theory]
    [InlineData(TopstepSize.Size50K, 50000)]
    [InlineData(TopstepSize.Size100K, 100000)]
    [InlineData(TopstepSize.Size150K, 150000)]
    public void Account_WithPreset_KeepsPresetWhenBalanceMatches(TopstepSize size, decimal balance)
    {
        var account = new Account("Konto Topstep", balance, size);

        Assert.Equal(size, account.Preset);
    }

    [Theory]
    [InlineData(TopstepSize.Size50K, 40000)]
    [InlineData(TopstepSize.Size100K, 50000)]
    [InlineData(TopstepSize.Size150K, 149999)]
    public void Constructor_ThrowsWhenBalanceDoesNotMatchPreset(TopstepSize size, decimal balance)
    {
        Assert.Throws<InvalidAccountException>(() => new Account("Konto Topstep", balance, size));
    }

    [Fact]
    public void Constructor_WithId_KeepsIdAndPreset()
    {
        var id = Guid.NewGuid();

        var account = new Account(id, "Konto Topstep", 50000m, TopstepSize.Size50K);

        Assert.Equal(id, account.Id);
        Assert.Equal(TopstepSize.Size50K, account.Preset);
    }
}