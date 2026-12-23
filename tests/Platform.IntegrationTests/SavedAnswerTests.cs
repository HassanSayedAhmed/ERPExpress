using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Http;

namespace Erp.Platform.IntegrationTests;

/// <summary>What may stay in <see cref="IdempotentCall.Answer"/> (T-14).</summary>
public sealed class SavedAnswerTests
{
    private sealed record Line(RecordId Id, Money Amount);

    private sealed record Good(RecordId Id, [property: NotPersonal] string Number, Money Total, DateTime? At, IReadOnlyList<Line> Lines, DayOfWeek State);

    private sealed record WithText(RecordId Id, string Name);

    private sealed record Deep(RecordId Id, IReadOnlyList<WithText> People);

    private sealed record Marked([property: Personal] DateOnly BirthDate);

    private sealed record TwoTexts([property: NotPersonal] string Code, string Phone);

    private sealed record Anything(object Value);

    [Fact]
    public void Ids_amounts_times_and_marked_codes_may_stay() => Assert.Null(SavedAnswer.FirstRefused(typeof(Good)));

    [Theory]
    [InlineData(typeof(WithText), "WithText.Name")]
    [InlineData(typeof(Deep), "Deep.People.Name")]
    [InlineData(typeof(Marked), "Marked.BirthDate")]
    [InlineData(typeof(TwoTexts), "TwoTexts.Phone")]
    [InlineData(typeof(Anything), "Anything.Value")]
    [InlineData(typeof(string), "String")]
    [InlineData(typeof(Dictionary<string, int>), "Dictionary`2")]
    [InlineData(typeof(JsonElement), "JsonElement")]
    public void What_can_hold_personal_data_is_refused(Type answer, string field) => Assert.Equal(field, SavedAnswer.FirstRefused(answer));
}
