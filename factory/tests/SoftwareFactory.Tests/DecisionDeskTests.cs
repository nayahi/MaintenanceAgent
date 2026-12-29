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
        shop.Agent.On("decide", Rule("A", confidence, reversible));
        var ledger = new Ledger(Item, _ => { });

        await shop.Desk(ledger).RuleAsync(Which, "", default);

        Assert.Equal(expected, Assert.Single(ledger.Decisions).Choice);
    }

    [Fact]
    public async Task One_judge_alone_cannot_stop_the_line()
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", Rule("stop", hardStop: "legal"));

        var ruling = await shop.Desk(new Ledger(Item, _ => { })).RuleAsync(Which, "", default);

        Assert.Equal("B", ruling.Choice);
    }

    [Fact]
    public async Task Two_judges_agreeing_on_a_hard_stop_park_the_item()
    {
        using var shop = await OpenAsync();
        shop.Agent.On("decide", Rule("stop", hardStop: "credential")).On("appeal", Rule("stop", hardStop: "credential"));

        await Assert.ThrowsAsync<ParkException>(() => shop.Desk(new Ledger(Item, _ => { })).RuleAsync(Which, "", default));
    }
}
