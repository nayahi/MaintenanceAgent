using Xunit;
using static SoftwareFactory.Tests.Workshop;

namespace SoftwareFactory.Tests;

public class DecisionDeskTests
{
    private static readonly Question Which = new("Which one?", ["A", "B"]);

    [Theory]
    [InlineData(0.9, true, "A")]
    [InlineData(0.5, true, "B")]
    [InlineData(0.9, false, "B")]
    public async Task Unsure_or_irreversible_rulings_go_to_the_second_judge(double confidence, bool reversible, string expected)
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", new Rulings([Rule("A", confidence, reversible)]));
        var ledger = new Ledger(Item, _ => { });

        await shop.Desk(ledger).RuleAsync(Which, "", default);

        Assert.Equal(expected, Assert.Single(ledger.Decisions).Choice);
    }

    [Fact]
    public async Task One_judge_alone_cannot_stop_the_line()
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", new Rulings([Rule("stop", hardStop: "legal")]));

        var ruling = await shop.Desk(new Ledger(Item, _ => { })).RuleAsync(Which, "", default);

        Assert.Equal("B", ruling.Choice);
    }

    [Fact]
    public async Task Two_judges_agreeing_on_a_hard_stop_park_the_item()
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", new Rulings([Rule("stop", hardStop: "credential")])).On("appeal", Rule("stop", hardStop: "credential"));

        await Assert.ThrowsAsync<ParkException>(() => shop.Desk(new Ledger(Item, _ => { })).RuleAsync(Which, "", default));
    }

    [Fact]
    public async Task Questions_are_ruled_on_together_and_a_forgotten_one_is_asked_again()
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", r => r.Prompt.Contains("Question 1:")
            ? new Rulings([Rule("third") with { Question = 3 }, Rule("first")])
            : new Rulings([Rule("second") with { Question = 2 }]));
        var ledger = new Ledger(Item, _ => { });

        await shop.Desk(ledger).ResolveAsync([new("Q1", []), new("Q2", []), new("Q3", [])], "", default);

        Assert.Equal(["Q1=first", "Q3=third", "Q2=second"], ledger.Decisions.Select(d => $"{d.Question}={d.Choice}"));
        Assert.Equal(2, shop.Agent.Calls.Count);
    }
}
