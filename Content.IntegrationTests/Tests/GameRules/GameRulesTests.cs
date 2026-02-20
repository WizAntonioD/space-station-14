using Content.IntegrationTests.Utility;

namespace Content.IntegrationTests.Tests.GameRules;

public sealed class GameRulesTests
{
    public static string[] GameRules = GameDataScrounger.EntitiesWithComponent("GameRule");

    [Test]
    [TestCaseSource(nameof(GameRules))]
    public async Task StartRoundWithRule(string gameRule)
    {

    }
}
