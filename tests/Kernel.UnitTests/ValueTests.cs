using System.Text.Json;
using Erp.Kernel.Rules;
using Erp.Kernel.Values;

namespace Erp.Kernel.UnitTests;

public sealed class ValueTests
{
    private sealed class Words : IRuleWords
    {
        public Text2 FieldName(string field) => field switch
        {
            "amount" => new("المبلغ", "Amount"),
            "branch" => new("الفرع", "Branch"),
            _ => new(field, field),
        };

        public Text2 ValueName(string field, string value) => new(value, value);
    }

    private static readonly RuleFacts Facts = new(new Dictionary<string, object?>
    {
        ["amount"] = 72_000m, ["branch"] = "maadi", ["cost"] = 100m, ["empty"] = null, ["zero"] = 0m,
        ["date"] = new DateOnly(2026, 12, 23), ["tags"] = new List<string> { "vip" }, ["flag"] = true,
    });

    [Fact]
    public void Money_never_mixes_currencies_or_hides_decimals()
    {
        Assert.Equal(new Money(749.5m, "EGP"), new Money(700, "EGP") + new Money(49.5m, "EGP"));
        Assert.Throws<InvalidOperationException>(() => new Money(1, "EGP") + new Money(1, "SAR"));
        Assert.Throws<ArgumentException>(() => new Money(0.00001m, "EGP"));
        Assert.Throws<ArgumentException>(() => new Money(1, "egp"));
        Assert.Equal(new Money(0.3333m, "EGP"), new Money(1, "EGP").Times(1m / 3));
    }

    [Fact]
    public void Json_carries_an_amount_as_text()
    {
        Assert.Equal("""{"amount":"749.00","currency":"EGP"}""", JsonSerializer.Serialize(new Money(749, "EGP")));
        Assert.Equal(new Money(-5.25m, "SAR"), JsonSerializer.Deserialize<Money>("""{"currency":"SAR","amount":"-5.25"}"""));
        Assert.All(["""{"amount":749,"currency":"EGP"}""", """{"amount":"1"}""", "5"], json => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Money>(json)));
    }

    [Theory]
    [InlineData("amount", Comparison.More, "50000", true)]
    [InlineData("amount", Comparison.More, "72000", false)]
    [InlineData("amount", Comparison.MoreOrEqual, "72000", true)]
    [InlineData("amount", Comparison.Equal, "72000.00", true)]
    [InlineData("branch", Comparison.Equal, "Maadi", true)]
    [InlineData("branch", Comparison.NotEqual, "maadi", false)]
    [InlineData("date", Comparison.Less, "2027-01-01", true)]
    [InlineData("tags", Comparison.Equal, "vip", true)]
    [InlineData("flag", Comparison.Equal, "true", true)]
    [InlineData("empty", Comparison.More, "1", false)]
    [InlineData("empty", Comparison.Less, "1", false)]
    [InlineData("empty", Comparison.NotEqual, "1", true)]
    public void A_comparison_reads_the_type_of_the_field(string field, Comparison comparison, string value, bool holds) =>
        Assert.Equal(holds, new CompareCondition(field, comparison, [value]).Holds(Facts));

    [Fact]
    public void A_condition_travels_as_json_and_reads_as_a_sentence()
    {
        const string Json = """{"kind":"all","of":[{"kind":"compare","field":"amount","is":"gt","values":["50000"]},{"kind":"any","of":[{"kind":"compare","field":"branch","is":"eq","values":["maadi"]},{"kind":"compare","field":"empty","is":"empty"}]}]}""";
        var condition = JsonSerializer.Deserialize<Condition>(Json, JsonSerializerOptions.Web)!;
        Assert.True(condition.Holds(Facts));
        Assert.Equal("المبلغ أكتر من 50000 و(الفرع = maadi أو empty فاضي)", condition.Say(new Words()).Ar);
        Assert.Equal("Amount is more than 50000 and (Branch is maadi or empty is empty)", condition.Say(new Words()).En);
        Assert.Equal(condition.Say(new Words()), JsonSerializer.Deserialize<Condition>(JsonSerializer.Serialize(condition, JsonSerializerOptions.Web), JsonSerializerOptions.Web)!.Say(new Words()));
    }

    [Fact]
    public void A_wrong_rule_is_refused_when_it_is_checked()
    {
        var known = new HashSet<string> { "amount" };
        Assert.Throws<RuleException>(() => new CompareCondition("salary", Comparison.Filled).Check(known));
        Condition deep = new CompareCondition("amount", Comparison.Filled);
        for (var i = 0; i < Condition.MaxDepth; i++)
        {
            deep = new AllCondition([deep]);
        }

        Assert.Throws<RuleException>(() => deep.Check(known));
        Assert.Throws<RuleException>(() => new CompareCondition("amount", Comparison.More, ["كتير"]).Holds(Facts));
        Assert.Throws<RuleException>(() => new CompareCondition("amount", Comparison.More, ["1", "2"]).Holds(Facts));
    }

    [Fact]
    public void A_formula_works_and_gives_nothing_instead_of_a_wrong_number()
    {
        var third = new RoundFormula(new MathFormula(MathStep.Divide, new FieldFormula("cost"), new NumberFormula(3)), 2);
        Assert.Equal(33.33m, third.Work(Facts));
        Assert.Null(new MathFormula(MathStep.Divide, new FieldFormula("cost"), new FieldFormula("zero")).Work(Facts));
        Assert.Null(new MathFormula(MathStep.Add, new FieldFormula("cost"), new FieldFormula("empty")).Work(Facts));
        Assert.Null(new MathFormula(MathStep.Multiply, new NumberFormula(decimal.MaxValue), new FieldFormula("cost")).Work(Facts));
        Assert.Equal(100m, new MathFormula(MathStep.Smallest, new FieldFormula("cost"), new FieldFormula("amount")).Work(Facts));
        Assert.Throws<RuleException>(() => new FieldFormula("branch").Work(Facts));
        Assert.Equal("(Amount × 0.14)", new MathFormula(MathStep.Multiply, new FieldFormula("amount"), new NumberFormula(0.14m)).Say(new Words()).En);
    }
}
