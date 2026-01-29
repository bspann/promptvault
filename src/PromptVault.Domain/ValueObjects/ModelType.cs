namespace PromptVault.Domain.ValueObjects;

public readonly record struct ModelType
{
    public string Value { get; }
    public string Provider { get; }

    // Well-known models
    public static readonly ModelType Gpt4 = new("gpt-4", "openai");
    public static readonly ModelType Claude3Opus = new("claude-3-opus", "anthropic");

    public ModelType(string value, string? provider = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Model type is required", nameof(value));

        Value = value.Trim().ToLowerInvariant();
        Provider = provider?.ToLowerInvariant() ?? InferProvider(Value);
    }

    private static string InferProvider(string model)
    {
        if (model.StartsWith("gpt")) return "openai";
        if (model.StartsWith("claude")) return "anthropic";
        if (model.StartsWith("gemini")) return "google";
        return "unknown";
    }
}