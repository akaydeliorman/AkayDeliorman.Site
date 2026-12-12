using Site.Web.Localization;

namespace Site.Tests;

public class LocalizedRoutesTests
{
    [Theory]
    [InlineData("/hakkimda", "/en/about")]
    [InlineData("/projeler", "/en/projects")]
    [InlineData("/", "/en")]
    [InlineData("/en/projects", "/projeler")]
    [InlineData("/en", "/")]
    [InlineData("/olmayan-sayfa", "/en")]
    [InlineData("/en/olmayan", "/")]
    [InlineData("/enerji", "/en")]
    public void GetAlternatePath_ReturnsPathInOtherLanguage(string path, string expected)
    {
        // Act
        var result = LocalizedRoutes.GetAlternatePath(path);

        // Assert
        Assert.Equal(expected, result);
    }
}