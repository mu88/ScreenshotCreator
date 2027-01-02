using FluentAssertions;
using ScreenshotCreator.Logic;

namespace Tests.Integration.Logic;

[TestFixture]
[Category("Integration")]
public class PlaywrightFacadeTests : PlaywrightTests
{
    [Test]
    public async Task GetPlaywrightPage_ShouldInitializePlaywrightAndCreateNewPage()
    {
        // Arrange
        var testee = new PlaywrightFacade();

        // Act
        var result = await testee.GetPlaywrightPageAsync();

        // Assert
        result.Context.Browser.Should().NotBeNull();
    }

    [Test]
    public async Task Dispose_ShouldDisposeUnderlyingPlaywrightSession()
    {
        // Arrange
        var testee = new PlaywrightFacade();
        var result = await testee.GetPlaywrightPageAsync();
        var browser = result.Context.Browser ?? throw new InvalidOperationException("Expected the page to belong to a browser.");

        // Act
        await testee.DisposeAsync();

        // Assert
        browser.IsConnected.Should().BeFalse();
    }
}
