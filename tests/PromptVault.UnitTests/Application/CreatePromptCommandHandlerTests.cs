using FluentAssertions;
using Moq;
using PromptVault.Application;
using PromptVault.Application.Commands.CreatePrompt;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;

namespace PromptVault.UnitTests.Application;

public class CreatePromptCommandHandlerTests
{
    private readonly Mock<IPromptRepository> _repositoryMock;
    private readonly CreatePromptCommandHandler _handler;

    public CreatePromptCommandHandlerTests()
    {
        _repositoryMock = new Mock<IPromptRepository>();
        _handler = new CreatePromptCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_CreatesPromptAndReturnsId()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.TitleExistsAsync(It.IsAny<string>(), null, default))
            .ReturnsAsync(false);

        var command = new CreatePromptCommand(
            Title: "Test Prompt",
            Content: "Test content for the prompt",
            ModelType: "gpt-4",
            Tags: new List<string> { "test", "example" }
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        _repositoryMock.Verify(
            r => r.AddAsync(It.Is<Prompt>(p =>
                p.Title == "Test Prompt" &&
                p.Tags.Count == 2),
                default),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithDuplicateTitle_ReturnsConflictError()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.TitleExistsAsync("Existing Title", null, default))
            .ReturnsAsync(true);

        var command = new CreatePromptCommand(
            Title: "Existing Title",
            Content: "Content",
            ModelType: "gpt-4"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Conflict);
        result.Error.Should().Contain("already exists");

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Prompt>(), default),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithNoTags_CreatesPromptWithoutTags()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.TitleExistsAsync(It.IsAny<string>(), null, default))
            .ReturnsAsync(false);

        var command = new CreatePromptCommand(
            Title: "No Tags Prompt",
            Content: "Content",
            ModelType: "gpt-4",
            Tags: null
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        _repositoryMock.Verify(
            r => r.AddAsync(It.Is<Prompt>(p => p.Tags.Count == 0), default),
            Times.Once);
    }
}
