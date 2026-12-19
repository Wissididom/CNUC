namespace ChatterinoNightlyUpdateChecker.Tests;

public class DotEnvTests
{
    [Theory]
    [InlineData("=value", "value")]
    [InlineData("=https://example.com/hook?thread_id=5", "https://example.com/hook?thread_id=5")]
    [InlineData("=", null)]
    [InlineData("", null)]
    public void Load_ParsesLine(string suffix, string? expected)
    {
        var key = $"CNUC_TEST_{Guid.NewGuid():N}";
        var file = Path.GetTempFileName();
        try
        {
            File.WriteAllText(file, key + suffix);
            DotEnv.Load(file);
            Assert.Equal(expected, Environment.GetEnvironmentVariable(key));
        }
        finally
        {
            File.Delete(file);
            Environment.SetEnvironmentVariable(key, null);
        }
    }

    [Fact]
    public void Load_IgnoresMissingFile()
    {
        DotEnv.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
    }
}
