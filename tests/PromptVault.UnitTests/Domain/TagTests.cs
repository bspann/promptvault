using FluentAssertions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.UnitTests.Domain;

public class TagTests
{
    [Theory]
    [InlineData("Machine Learning", "machine-learning")]
    [InlineData("AI_Tools", "ai-tools")]
    [InlineData("  spaces  ", "spaces")]
    [InlineData("UPPERCASE", "uppercase")]
    [InlineData("Simple", "simple")]
    public void Constructor_NormalizesToSlug(string input, string expectedSlug)
    {
        // Act
        var tag = new Tag(input);

        // Assert
        tag.Slug.Should().Be(expectedSlug);
    }

    [Fact]
    public void Constructor_PreservesOriginalValueTrimmed()
    {
        // Act
        var tag = new Tag("  My Tag  ");

        // Assert
        tag.Value.Should().Be("My Tag");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyValue_Throws(string? value)
    {
        // Act
        var act = () => new Tag(value!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithTooLongValue_Throws()
    {
        // Arrange
        var longTag = new string('a', 51);

        // Act
        var act = () => new Tag(longTag);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*50 characters*");
    }

    [Fact]
    public void ImplicitConversion_ReturnsValue()
    {
        // Arrange
        var tag = new Tag("test");

        // Act
        string value = tag; // Implicit conversion

        // Assert
        value.Should().Be("test");
    }

    [Fact]
    public void Equality_TagsWithSameValue_AreEqual()
    {
        // Arrange
        var tag1 = new Tag("test");
        var tag2 = new Tag("test");

        // Assert
        tag1.Should().Be(tag2);
    }

    [Fact]
    public void Equality_TagsWithDifferentValue_AreNotEqual()
    {
        // Arrange
        var tag1 = new Tag("test1");
        var tag2 = new Tag("test2");

        // Assert
        tag1.Should().NotBe(tag2);
    }
}
