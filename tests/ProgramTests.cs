namespace ChatterinoNightlyUpdateChecker.Tests;

public class ProgramTests
{
    // Newest first, like GitHub returns them. The timestamps are 300, 200 and 100.
    private static readonly List<CommitOverview> Commits = [Commit("c", 300), Commit("b", 200), Commit("a", 100)];

    private static CommitOverview Commit(string sha, long timestamp) => new()
    {
        Sha = sha,
        Commit = new CommitDetails
        {
            Committer = new CommitCommitter { Date = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime }
        }
    };

    [Theory]
    [InlineData("c", "")]
    [InlineData("b", "c")]
    [InlineData("a", "b,c")]
    [InlineData("300", "")] // Timestamps were stored by older versions
    [InlineData("100", "b,c")]
    [InlineData("unknown", "c")]
    public void GetNewCommits_ReturnsUnannouncedCommitsOldestFirst(string lastValue, string expected)
    {
        Assert.Equal(expected, string.Join(',', Program.GetNewCommits(Commits, lastValue).Select(c => c.Sha)));
    }

    [Theory]
    [InlineData("https://example.com/hook", "https://example.com/hook?wait=true")]
    [InlineData("https://example.com/hook?thread_id=5", "https://example.com/hook?thread_id=5&wait=true")]
    public void BuildWebhookUrl_AppendsWait(string webhookUrl, string expected)
    {
        Assert.Equal(expected, Program.BuildWebhookUrl(webhookUrl));
    }

    [Fact]
    public void BuildContent_LinksPullRequest()
    {
        var content = Program.BuildContent("100", "[``Fix (#12)``](<https://example.com>)", "author", "Text");

        Assert.Contains("Pull Request: [#12](<https://github.com/Chatterino/chatterino2/pull/12>)", content);
        Assert.Contains("<t:100:F>", content);
        Assert.EndsWith("\nDescription:\n```\nText\n```", content);
    }

    [Fact]
    public void BuildContent_WithoutPullRequestOrDescription()
    {
        Assert.EndsWith("Pull Request: `N/A`", Program.BuildContent("100", "``Fix``", "author", ""));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void BuildContent_DescriptionCannotCloseCodeBlock(int backticks)
    {
        var fence = new string('`', backticks);
        var content = Program.BuildContent("100", "``Fix``", "author", $"Before\n{fence}\ncode\n{fence}\nAfter");

        // Only the opening and closing fence of the description itself
        Assert.Equal(3, content.Split("```").Length);
    }

    [Fact]
    public void BuildContent_TruncatesToDiscordLimit()
    {
        var content = Program.BuildContent("100", "``Fix``", "author", new string('x', 5000));

        Assert.Equal(2000, content.Length);
        Assert.EndsWith("\n[...]\n```", content);
    }
}
