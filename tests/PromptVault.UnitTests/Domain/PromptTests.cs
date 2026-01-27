using FluentAssertions;
using PromptVault.Domain.Entities;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.UnitTests.Domain;

public class PromptTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesPromptWithInitialVersion()
    {
        // Arrange & Act
        var prompt = new Prompt("My Prompt", "Do something useful", ModelType.Gpt4);

        // Assert
        prompt.Title.Should().Be("My Prompt");
        prompt.Content.Should().Be("Do something useful");
        prompt.ModelType.Should().Be(ModelType.Gpt4);
        prompt.Versions.Should().HaveCount(1);
        prompt.Versions.First().VersionNumber.Should().Be(1);
        prompt.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyTitle_ThrowsArgumentException(string? title)
    {
        // Act
        var act = () => new Prompt(title!, "Content", ModelType.Gpt4);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Title*required*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyContent_ThrowsArgumentException(string? content)
    {
        // Act
        var act = () => new Prompt("Title", content!, ModelType.Gpt4);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Content*required*");
    }

    [Fact]
    public void UpdateContent_WithNewContent_CreatesNewVersion()
    {
        // Arrange
        var prompt = new Prompt("Test", "Original content", ModelType.Gpt4);

        // Act
        prompt.UpdateContent("Updated content", "user@example.com");

        // Assert
        prompt.Content.Should().Be("Updated content");
        prompt.Versions.Should().HaveCount(2);

        var latestVersion = prompt.Versions.OrderByDescending(v => v.VersionNumber).First();
        latestVersion.VersionNumber.Should().Be(2);
        latestVersion.Content.Should().Be("Updated content");
        latestVersion.CreatedBy.Should().Be("user@example.com");
    }

    [Fact]
    public void UpdateContent_WithSameContent_DoesNotCreateVersion()
    {
        // Arrange
        var prompt = new Prompt("Test", "Same content", ModelType.Gpt4);

        // Act
        prompt.UpdateContent("Same content");

        // Assert
        prompt.Versions.Should().HaveCount(1); // Only initial version
    }

    [Fact]
    public void UpdateContent_MultipleTimes_IncrementsVersionCorrectly()
    {
        // Arrange
        var prompt = new Prompt("Test", "v1", ModelType.Gpt4);

        // Act
        prompt.UpdateContent("v2");
        prompt.UpdateContent("v3");
        prompt.UpdateContent("v4");

        // Assert
        prompt.Versions.Should().HaveCount(4);
        prompt.Versions.Select(v => v.VersionNumber).Should().BeEquivalentTo([1, 2, 3, 4]);
    }

    [Fact]
    public void UpdateTitle_UpdatesTitleAndTimestamp()
    {
        // Arrange
        var prompt = new Prompt("Original", "Content", ModelType.Gpt4);
        var originalUpdatedAt = prompt.UpdatedAt;

        // Act
        prompt.UpdateTitle("New Title");

        // Assert
        prompt.Title.Should().Be("New Title");
        prompt.UpdatedAt.Should().NotBeNull();
        prompt.UpdatedAt.Should().BeAfter(prompt.CreatedAt);
    }

    [Fact]
    public void AddTag_NormalizesAndDeduplicates()
    {
        // Arrange
        var prompt = new Prompt("Test", "Content", ModelType.Gpt4);

        // Act
        prompt.AddTag("Machine Learning");
        prompt.AddTag("machine-learning"); // Same when slugified
        prompt.AddTag("MACHINE LEARNING"); // Same when slugified

        // Assert
        prompt.Tags.Should().HaveCount(1);
    }

    [Fact]
    public void AddTag_WithMultipleUniqueTags_AddsAll()
    {
        // Arrange
        var prompt = new Prompt("Test", "Content", ModelType.Gpt4);

        // Act
        prompt.AddTag("ai");
        prompt.AddTag("coding");
        prompt.AddTag("productivity");

        // Assert
        prompt.Tags.Should().HaveCount(3);
    }

    [Fact]
    public void RemoveTag_RemovesMatchingTag()
    {
        // Arrange
        var prompt = new Prompt("Test", "Content", ModelType.Gpt4);
        prompt.AddTag("ai");
        prompt.AddTag("coding");

        // Act
        prompt.RemoveTag("AI"); // Should match by slug

        // Assert
        prompt.Tags.Should().HaveCount(1);
        prompt.Tags.Select(t => t.Value).Should().Contain("coding");
    }

    [Fact]
    public void ClearTags_RemovesAllTags()
    {
        // Arrange
        var prompt = new Prompt("Test", "Content", ModelType.Gpt4);
        prompt.AddTag("one");
        prompt.AddTag("two");
        prompt.AddTag("three");

        // Act
        prompt.ClearTags();

        // Assert
        prompt.Tags.Should().BeEmpty();
    }
}
