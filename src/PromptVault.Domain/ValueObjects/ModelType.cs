namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Represents an AI model type (gpt-4, claude-3-opus, etc.).
/// Provides common model constants and auto-infers provider from model name.
/// </summary>
public readonly record struct ModelType
{
    /// <summary>
    /// The model identifier (e.g., "gpt-4", "claude-3-opus").
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// The provider/company that makes this model (e.g., "openai", "anthropic").
    /// </summary>
    public string Provider { get; }

    // Common models as static instances
    public static readonly ModelType Gpt4 = new("gpt-4", "openai");
    public static readonly ModelType Gpt4Turbo = new("gpt-4-turbo", "openai");
    public static readonly ModelType Gpt4o = new("gpt-4o", "openai");
    public static readonly ModelType Claude3Opus = new("claude-3-opus", "anthropic");
    public static readonly ModelType Claude3Sonnet = new("claude-3-sonnet", "anthropic");
    public static readonly ModelType Claude35Sonnet = new("claude-3.5-sonnet", "anthropic");
    public static readonly ModelType Gemini15Pro = new("gemini-1.5-pro", "google");

    public ModelType(string value, string? provider = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Model type is required", nameof(value));

        Value = value.Trim().ToLowerInvariant();
        Provider = provider?.ToLowerInvariant() ?? InferProvider(Value);
    }

    /// <summary>
    /// Attempts to determine the provider from the model name.
    /// </summary>
    private static string InferProvider(string model)
    {
        if (model.StartsWith("gpt") || model.StartsWith("o1") || model.StartsWith("o3"))
            return "openai";
        if (model.StartsWith("claude"))
            return "anthropic";
        if (model.StartsWith("gemini"))
            return "google";
        if (model.StartsWith("llama"))
            return "meta";
        if (model.StartsWith("mistral") || model.StartsWith("mixtral"))
            return "mistral";
        return "unknown";
    }

    public static implicit operator string(ModelType m) => m.Value;
    public override string ToString() => Value;
}
