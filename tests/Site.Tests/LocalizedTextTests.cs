using Site.Core.Content;

namespace Site.Tests;

public class LocalizedTextTests
{
    [Fact]
    public void Get_WhenLanguageIsEn_ReturnsEnglishText()
    {
        // Arrange
        var text = new LocalizedText("Merhaba", "Hello");

        // Act
        var result = text.Get("en");

        // Assert
        Assert.Equal("Hello", result);
    }

    [Fact]
    public void Get_WhenLanguageIsTr_ReturnsTurkishText()
    {
        // Arrange
        var text = new LocalizedText("Merhaba", "Hello");

        // Act
        var result = text.Get("tr");

        // Assert
        Assert.Equal("Merhaba", result);
    }
}