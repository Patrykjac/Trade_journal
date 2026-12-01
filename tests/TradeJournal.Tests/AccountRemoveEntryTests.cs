using TradeJournal.Core;

namespace TradeJournal.Tests;

public class AccountRemoveEntryTests
{
    private static readonly DateOnly Day1 = new(2025, 1, 10);
    private static readonly DateOnly Day2 = new(2025, 1, 11);

    private static Account NewAccount() => new("Topstep 50K", 50000m);

    [Fact]
    public void RemoveEntry_RemovesEntryAndUpdatesStatistics()
    {
        var account = NewAccount();
        account.AddEntry(new DayEntry(Day1, 100m));
        account.AddEntry(new DayEntry(Day2, -50m));

        var removed = account.RemoveEntry(Day1);

        Assert.True(removed);
        Assert.Equal(1, account.TradingDays);
        Assert.Equal(-50m, account.TotalPnl);
    }

    [Fact]
    public void RemoveEntry_ReturnsFalseForUnknownDate()
    {
        var account = NewAccount();
        account.AddEntry(new DayEntry(Day1, 100m));

        var removed = account.RemoveEntry(Day2);

        Assert.False(removed);
        Assert.Equal(1, account.TradingDays);
    }

    [Fact]
    public void RemoveEntry_ReturnsFalseForEmptyAccount()
    {
        Assert.False(NewAccount().RemoveEntry(Day1));
    }

    [Fact]
    public void RemoveEntry_AllowsAddingTheSameDateAgain()
    {
        var account = NewAccount();
        account.AddEntry(new DayEntry(Day1, 100m));
        account.RemoveEntry(Day1);

        account.AddEntry(new DayEntry(Day1, 300m));

        Assert.Equal(300m, account.TotalPnl);
    }
}