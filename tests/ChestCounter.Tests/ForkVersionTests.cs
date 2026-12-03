using ChestCounter;
using Xunit;

public class ForkVersionTests
{
    [Theory]
    [InlineData("en", "Fork {0} \u00b7 based on LED-N 1.5.1")]
    [InlineData("ru", "\u0424\u043e\u0440\u043a {0} \u00b7 \u043d\u0430 \u0431\u0430\u0437\u0435 LED-N 1.5.1")]
    public void VersionLabelDistinguishesForkAndUpstream(string language, string format)
    {
        L.Set(language);
        Assert.Equal(string.Format(format, AppInfo.VersionText),
            AppInfo.DisplayVersion);
    }
}
