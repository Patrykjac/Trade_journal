using TradeJournal.Core.Rules;

namespace TradeJournal.Tests;

public class TopstepScenarioTests
{
    // Konto testowe ma saldo 50 000, czyli rozmiar 50K (Maximum Loss Limit 2 000).
    private static IReadOnlyList<RuleResult> Evaluate(params decimal[] dailyPnls)
    {
        var engine = TopstepPreset.CreateCombineRules(TopstepSize.Size50K);
        return engine.Evaluate(TestHelpers.AccountWith(dailyPnls));
    }

    [Fact]
    public void LosingStreak_MovesMaximumLossLimitFromOkToWarningToViolated()
    {
        Assert.Equal(RuleStatus.Ok, Evaluate(-1000m)[0].Status);
        Assert.Equal(RuleStatus.Warning, Evaluate(-1000m, -700m)[0].Status);
        Assert.Equal(RuleStatus.Violated, Evaluate(-1000m, -700m, -300m)[0].Status);
    }

    [Fact]
    public void MaximumLossLimit_LocksAtStartingBalanceAfterBigWin()
    {
        Assert.Equal(RuleStatus.Ok, Evaluate(3000m, -2500m)[0].Status);
        Assert.Equal(RuleStatus.Warning, Evaluate(3000m, -2900m)[0].Status);
        Assert.Equal(RuleStatus.Violated, Evaluate(3000m, -3000m)[0].Status);
    }

    [Fact]
    public void Consistency_WarnsWhenOneDayDominatesTheProfit()
    {
        // 3000 z 4000 = 75% (limit 55%)
        Assert.Equal(RuleStatus.Warning, Evaluate(3000m, 500m, 500m)[1].Status);
    }

    [Fact]
    public void Consistency_IsOkWhenProfitIsSpreadEvenly()
    {
        // 1000 z 3000 = 33%
        Assert.Equal(RuleStatus.Ok, Evaluate(1000m, 1000m, 1000m)[1].Status);
    }

    [Fact]
    public void Results_AreInOrderMaximumLossThenConsistency()
    {
        var results = Evaluate(100m);

        Assert.Equal(2, results.Count);
        Assert.Contains("Maximum Loss Limit", results[0].RuleName);
        Assert.Contains("konsystencji", results[1].RuleName);
    }
}