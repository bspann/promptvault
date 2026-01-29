using FluentAssertions;
using Moq;
using PromptVault.Application;
using PromptVault.Application.Commands.CreatePrompt;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;

namespace PromptVault.UnitTests.Application;

public class CreatePromptCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidData_ReturnsSuccessWithId()
    {
        // Arrange
        var mockRepo = new Mock<IPromptRepository>();
        mockRepo.Setup(r => r.TitleExistsAsync(It.IsAny<string>(), null, default))
            .ReturnsAsync(false);

        var handler = new CreatePromptCommandHandler(mockRepo.Object);
        var command = new CreatePromptCommand("Test", "Content", "gpt-4");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
    }

    [Fact]
    public async Task Handle_WithDuplicateTitle_ReturnsConflict()
    {
        var mockRepo = new Mock<IPromptRepository>();
        mockRepo.Setup(r => r.TitleExistsAsync("Existing", null, default))
            .ReturnsAsync(true);

        var handler = new CreatePromptCommandHandler(mockRepo.Object);
        var command = new CreatePromptCommand("Existing", "Content", "gpt-4");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }
}