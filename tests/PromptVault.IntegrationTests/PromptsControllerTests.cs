using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using PromptVault.API.Contracts.Requests;
using PromptVault.API.Contracts.Responses;

namespace PromptVault.IntegrationTests;

public class PromptsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PromptsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreatePrompt_WithValidData_ReturnsCreatedWithId()
    {
        // Arrange
        var request = new CreatePromptRequest(
            Title: $"Test Prompt {Guid.NewGuid()}",
            Content: "This is test content for the prompt",
            ModelType: "gpt-4",
            Tags: new List<string> { "test", "integration" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/prompts", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<CreatePromptResponse>();
        created.Should().NotBeNull();
        created!.Id.Should().NotBeEmpty();

        // Verify Location header points to the new resource
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain(created.Id.ToString());
    }

    [Fact]
    public async Task CreatePrompt_WithDuplicateTitle_ReturnsConflict()
    {
        // Arrange
        var title = $"Duplicate Title {Guid.NewGuid()}";
        var request = new CreatePromptRequest(title, "Content", "gpt-4");

        // Create first prompt
        await _client.PostAsJsonAsync("/api/prompts", request);

        // Act - try to create duplicate
        var response = await _client.PostAsJsonAsync("/api/prompts", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreatePrompt_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreatePromptRequest("", "Content", "gpt-4");

        // Act
        var response = await _client.PostAsJsonAsync("/api/prompts", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetPrompt_WhenExists_ReturnsPrompt()
    {
        // Arrange - create a prompt first
        var createRequest = new CreatePromptRequest(
            Title: $"Get Test {Guid.NewGuid()}",
            Content: "Content to retrieve",
            ModelType: "claude-3-opus",
            Tags: new List<string> { "retrieval" }
        );

        var createResponse = await _client.PostAsJsonAsync("/api/prompts", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatePromptResponse>();

        // Act
        var response = await _client.GetAsync($"/api/prompts/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var prompt = await response.Content.ReadFromJsonAsync<PromptResponse>();
        prompt.Should().NotBeNull();
        prompt!.Title.Should().Be(createRequest.Title);
        prompt.Content.Should().Be(createRequest.Content);
        prompt.ModelType.Should().Be("claude-3-opus");
        prompt.Tags.Should().Contain("retrieval");
    }

    [Fact]
    public async Task GetPrompt_WithVersions_ReturnsVersionHistory()
    {
        // Arrange - create and update a prompt
        var createRequest = new CreatePromptRequest(
            Title: $"Version Test {Guid.NewGuid()}",
            Content: "Original content",
            ModelType: "gpt-4"
        );

        var createResponse = await _client.PostAsJsonAsync("/api/prompts", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatePromptResponse>();

        var updateRequest = new UpdatePromptRequest(Content: "Updated content");
        await _client.PutAsJsonAsync($"/api/prompts/{created!.Id}", updateRequest);

        // Act
        var response = await _client.GetAsync($"/api/prompts/{created.Id}?includeVersions=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var prompt = await response.Content.ReadFromJsonAsync<PromptResponse>();
        prompt!.VersionCount.Should().Be(2);
        prompt.Versions.Should().HaveCount(2);
        prompt.Versions!.First().VersionNumber.Should().Be(2); // Most recent first
    }

    [Fact]
    public async Task GetPrompt_WhenNotExists_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/prompts/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdatePrompt_UpdatesContent()
    {
        // Arrange
        var createRequest = new CreatePromptRequest(
            Title: $"Update Test {Guid.NewGuid()}",
            Content: "Original",
            ModelType: "gpt-4"
        );

        var createResponse = await _client.PostAsJsonAsync("/api/prompts", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatePromptResponse>();

        var updateRequest = new UpdatePromptRequest(Content: "Updated content here");

        // Act
        var response = await _client.PutAsJsonAsync($"/api/prompts/{created!.Id}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify the update
        var getResponse = await _client.GetAsync($"/api/prompts/{created.Id}");
        var prompt = await getResponse.Content.ReadFromJsonAsync<PromptResponse>();
        prompt!.Content.Should().Be("Updated content here");
    }

    [Fact]
    public async Task DeletePrompt_RemovesPrompt()
    {
        // Arrange
        var createRequest = new CreatePromptRequest(
            Title: $"Delete Test {Guid.NewGuid()}",
            Content: "To be deleted",
            ModelType: "gpt-4"
        );

        var createResponse = await _client.PostAsJsonAsync("/api/prompts", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatePromptResponse>();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/prompts/{created!.Id}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify deletion
        var getResponse = await _client.GetAsync($"/api/prompts/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchPrompts_ReturnsPagedResults()
    {
        // Arrange - create a few prompts
        for (int i = 0; i < 3; i++)
        {
            var request = new CreatePromptRequest(
                Title: $"Search Test {Guid.NewGuid()}",
                Content: "Searchable content",
                ModelType: "gpt-4"
            );
            await _client.PostAsJsonAsync("/api/prompts", request);
        }

        // Act
        var response = await _client.GetAsync("/api/prompts?pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PagedResponse<PromptResponse>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
        result.Page.Should().Be(1);
    }
}
