using FluentAssertions;
using PromptVault.Domain.Entities;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.UnitTests.Domain;

public class PromptTests
{
    [Fact]
    public void AddTag_NormalizesDuplicates()
    {
        var prompt = new Prompt("Test", "Content", ModelType.Gpt4);

        prompt.AddTag("Machine Learning");
        prompt.AddTag("machine-learning"); // Same slug
        prompt.AddTag("MACHINE_LEARNING"); // Same slug again

        Assert.Single(prompt.Tags);
    }
}

public class TagTests
{
    [Theory]
    [InlineData("Machine Learning", "machine-learning")]
    [InlineData("AI_Tools", "ai-tools")]
    public void Constructor_NormalizesToSlug(string input, string expected)
    {
        var tag = new Tag(input);
        Assert.Equal(expected, tag.Slug);
    }

    [Fact]
    public void Constructor_WithEmptyValue_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Tag(""));
    }
}