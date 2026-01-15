using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;
using NbaCardGame.Server.Components.Shared;
using NbaCardGame.Server.Shared.Models;
using Xunit;

namespace NbaCardGame.Tests.Components;

public class RemainingChangesIndicatorTests : Bunit.TestContext
{
    private readonly Mock<IStringLocalizer<NbaCardGame.Server.Resources.SharedResources>> _localizerMock;

    public RemainingChangesIndicatorTests()
    {
        _localizerMock = new Mock<IStringLocalizer<NbaCardGame.Server.Resources.SharedResources>>();
        _localizerMock.Setup(l => l["ChangesRemaining"]).Returns(new LocalizedString("ChangesRemaining", "Changes Remaining"));
        
        Services.AddSingleton(_localizerMock.Object);
    }

    [Fact]
    public void RendersChangesRemainingIndicator_With3Changes()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 3)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("3/3", indicator.TextContent);
    }

    [Fact]
    public void AppliesGreenClass_When3ChangesRemaining()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 3)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("changes-green", indicator.ClassList);
    }

    [Fact]
    public void AppliesYellowClass_When2ChangesRemaining()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 2)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("changes-yellow", indicator.ClassList);
    }

    [Fact]
    public void AppliesOrangeClass_When1ChangeRemaining()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 1)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("changes-orange", indicator.ClassList);
    }

    [Fact]
    public void AppliesGrayClass_When0ChangesRemaining()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 0)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("changes-gray", indicator.ClassList);
    }

    [Fact]
    public void DisplaysNoChangesLeftMessage_When0ChangesRemaining()
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 0)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("0/3", indicator.TextContent);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(2)]
    [InlineData(1)]
    [InlineData(0)]
    public void RendersCorrectRatio_ForAllPossibleValues(int remaining)
    {
        // Arrange & Act
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, remaining)
            .Add(p => p.MaxChanges, 3));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains($"{remaining}/3", indicator.TextContent);
    }

    [Fact]
    public void UpdatesIndicator_WhenRemainingChangesParameterChanges()
    {
        // Arrange
        var cut = RenderComponent<RemainingChangesIndicator>(parameters => parameters
            .Add(p => p.RemainingChanges, 3)
            .Add(p => p.MaxChanges, 3));

        // Act - Update parameter
        cut.SetParametersAndRender(parameters => parameters
            .Add(p => p.RemainingChanges, 2));

        // Assert
        var indicator = cut.Find(".remaining-changes-indicator");
        Assert.Contains("2/3", indicator.TextContent);
        Assert.Contains("changes-yellow", indicator.ClassList);
        Assert.DoesNotContain("changes-green", indicator.ClassList);
    }
}
