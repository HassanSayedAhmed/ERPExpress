using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Kernel.Values;

namespace Erp.TestKits;

/// <summary>A small kind of config item for tests: { "text": "..." }. An empty text is refused.</summary>
public sealed class NoteType : StoredItemType
{
    public const string Kind = "test_note";

    public override string Type => Kind;

    public static JsonElement Body(string text) => JsonSerializer.SerializeToElement(new { text });

    public override Task<IReadOnlyList<ItemProblem>> CheckAsync(string key, JsonElement body, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ItemProblem>>(
            body.TryGetProperty("text", out var text) && text.GetString() is { Length: > 0 }
                ? []
                : [new ItemProblem("text", new Text2("اكتب النص", "Write the text"))]);

    public override IReadOnlyList<ItemDifference> Compare(JsonElement? before, JsonElement? after) =>
        [new ItemDifference(new Text2("النص", "Text"), before?.GetProperty("text").GetString(), after?.GetProperty("text").GetString())];

    public override Task<int> UsedByAsync(string key, CancellationToken ct = default) => Task.FromResult(0);
}
