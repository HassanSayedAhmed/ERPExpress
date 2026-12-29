using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erp.Configuration.Contracts.Manifest;

/// <summary>
/// The file <c>settings.json</c> of a module (module-manifest §1): everything that settings can open, close or change.
/// It is data. At each release the loader brings it to the catalogue.
/// The descriptions here also go to <c>manifest.schema.json</c>, which an editor shows while a person types.
/// </summary>
public sealed record ModuleManifest
{
    [JsonPropertyName("$schema")]
    public string? Schema { get; init; }

    public required ModuleItem Module { get; init; }

    [Description("What can be open or closed. Everything below belongs to one of these.")]
    public IReadOnlyList<FeatureItem> Features { get; init; } = [];

    [Description("Only settings that code of this release reads, so that no switch does nothing (C-01).")]
    public IReadOnlyList<SettingItem> Settings { get; init; } = [];

    public IReadOnlyList<ListItem> Lists { get; init; } = [];

    public IReadOnlyList<PermissionItem> Permissions { get; init; } = [];

    [Description("Menu items and actions, for the menus and for Ctrl+K.")]
    public IReadOnlyList<MenuItem> Menu { get; init; } = [];

    public IReadOnlyList<RecordKindItem> RecordKinds { get; init; } = [];

    public IReadOnlyList<NotificationItem> Notifications { get; init; } = [];

    [Description("Reports and data sources.")]
    public IReadOnlyList<ReportItem> Reports { get; init; } = [];

    [Description("Business events that the module publishes.")]
    public IReadOnlyList<EventItem> Events { get; init; } = [];

    public IReadOnlyList<RouteItem> Routes { get; init; } = [];

    public IReadOnlyList<JobItem> Jobs { get; init; } = [];

    /// <summary>Every part that must belong to a feature, with its kind and name for a message.</summary>
    [JsonIgnore]
    public IEnumerable<(string Kind, string Name, FeaturePart Part)> Parts =>
        Permissions.Select(p => ("permission", p.Code, (FeaturePart)p))
            .Concat(Menu.Select(m => ("menu item", m.Key, (FeaturePart)m)))
            .Concat(RecordKinds.Select(r => ("record kind", r.Code, (FeaturePart)r)))
            .Concat(Notifications.Select(n => ("notification", n.Code, (FeaturePart)n)))
            .Concat(Reports.Select(r => ("report", r.Code, (FeaturePart)r)))
            .Concat(Routes.Select(r => ("route", $"{r.Method} {r.Path}", (FeaturePart)r)))
            .Concat(Jobs.Select(j => ("job", j.Name, (FeaturePart)j)));

    public static ModuleManifest Read(string json) =>
        JsonSerializer.Deserialize<ModuleManifest>(json, SettingJson.Options) ?? throw new JsonException("The manifest is empty.");
}

public sealed record ModuleItem
{
    public required string Code { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }

    [Description("One line: what the module is for.")]
    public required string PurposeAr { get; init; }

    public required string PurposeEn { get; init; }

    [Description("Codes of the modules that must be on with it.")]
    public IReadOnlyList<string> Needs { get; init; } = [];

    [Description("Keys of the roles that a new company gets with it.")]
    public IReadOnlyList<string> DefaultRoles { get; init; } = [];

    [Description("Steps of the setup checklist.")]
    public IReadOnlyList<SetupStep> Setup { get; init; } = [];
}

public sealed record SetupStep
{
    public required string Key { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
}

public enum FeatureLevel
{
    Module,
    Feature,
    Screen,
    Step,
    Field,
}

public sealed record FeatureItem
{
    public required string Key { get; init; }

    [Description("The feature above it. If that one is off, this one is off.")]
    public string? Parent { get; init; }

    public required FeatureLevel Level { get; init; }

    [Description("The key of the setting that turns it on. Without one, it follows its parent.")]
    public string? Switch { get; init; }

    [Description("Features that must be on with it (R-03).")]
    public IReadOnlyList<string> Needs { get; init; } = [];

    [Description("It has no switch and is always on: the settings screens of the platform admin and the four fixed rules.")]
    public bool Protected { get; init; }
}

/// <summary>What a setting and a list both have in the catalogue (FR-002).</summary>
public abstract record CatalogueItem
{
    [Description("Never changes, for example wallet.debt_floor.")]
    public required string Key { get; init; }

    [Description("The number in settings-catalog.md. Several keys can share one.")]
    public required string CatalogueId { get; init; }

    [Description("The group of the catalogue that it shows under.")]
    public required string Group { get; init; }

    public required string NameAr { get; init; }
    public required string NameEn { get; init; }

    [Description("What happens when a person changes it. For a switch: what stops when it is off.")]
    public required string EffectAr { get; init; }

    public required string EffectEn { get; init; }
    public required string ExampleAr { get; init; }
    public required string ExampleEn { get; init; }

    [Description("From the most general to the most specific. The levels between them are allowed too. legal_entity is allowed only when it is written.")]
    public required IReadOnlyList<SettingLevel> Levels { get; init; }

    public required SettingOwner ChangeableBy { get; init; }

    [Description("Keys that this one needs.")]
    public IReadOnlyList<string> DependsOn { get; init; } = [];

    [Description("The screens get the value. Leave it out for anything that a company should not see.")]
    public bool ForScreens { get; init; }
}

/// <summary>Who may change it. The platform admin always may.</summary>
public enum SettingOwner
{
    Admin,
    AdminImplementer,
    AdminAccount,
}

public enum ChangeRule
{
    None,

    /// <summary>It can grow and never shrink (R-06).</summary>
    IncreaseOnly,
}

public enum ClosedStyle
{
    Hidden,
    ShownLocked,
}

public sealed record SettingItem : CatalogueItem
{
    public required SettingKind Kind { get; init; }

    [Description("A real value. «unlimited» is one, and an empty one is not.")]
    public required JsonElement Default { get; init; }

    public ValueShape? Value { get; init; }

    public ValueRange? Range { get; init; }

    [Description("Record kinds that can have their own value: product, warehouse, storefront, connection, customer, channel.")]
    public IReadOnlyList<string> RecordTypes { get; init; } = [];

    public ChangeRule ChangeRule { get; init; }
}

/// <summary>The form of a value (<c>SettingDefinition.ValueSchema</c>).</summary>
public sealed record ValueShape
{
    [Description("For a number: minutes, days, percent ...")]
    public string? Unit { get; init; }

    public IReadOnlyList<ChoiceItem> Choices { get; init; } = [];

    [Description("For an object: a few values that are changed as one.")]
    public IReadOnlyList<FieldItem> Fields { get; init; } = [];

    [Description("An empty text or an empty list is a real value here.")]
    public bool MayBeEmpty { get; init; }
}

public sealed record ChoiceItem
{
    public required string Value { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
}

public enum FieldType
{
    Switch,
    Number,

    /// <summary>A number or «من غير حد».</summary>
    Limit,

    Amount,
    Text,
    Choice,
}

public sealed record FieldItem
{
    public required string Name { get; init; }
    public required FieldType Type { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }

    [Description("Without it, the value is not complete.")]
    public bool Needed { get; init; }

    public IReadOnlyList<ChoiceItem> Choices { get; init; } = [];
}

/// <summary>What is allowed. A lower level can only make it narrower (FR-040).</summary>
public sealed record ValueRange
{
    [Description("The lowest number, or the shortest text.")]
    public decimal? Min { get; init; }

    [Description("The highest number, or the longest text.")]
    public decimal? Max { get; init; }

    public decimal? Step { get; init; }

    [Description("«من غير حد» is allowed.")]
    public bool AllowUnlimited { get; init; }

    [Description("Only these choices are allowed. Without it, all of them.")]
    public IReadOnlyList<string>? Choices { get; init; }
}

public sealed record ListItem : CatalogueItem
{
    [Description("The last active item cannot be turned off (R-04).")]
    public bool MustHaveActive { get; init; }

    [Description("The admin can add items.")]
    public bool AllowsAdding { get; init; }

    [Description("How an item behaves. Code reads these and never the name of an item (C-07).")]
    public IReadOnlyList<FieldItem> ItemFields { get; init; } = [];

    [Description("The items that a new server starts with.")]
    public IReadOnlyList<StartingOption> Items { get; init; } = [];
}

public sealed record StartingOption
{
    public required string Code { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }

    [Description("The values of the fields of the list.")]
    public JsonElement? Fields { get; init; }

    [Description("It starts off, and the admin turns it on.")]
    public bool StartsOff { get; init; }
}

/// <summary>A part that shows or works only while its feature is open. It names one, or it says that it is always on.</summary>
public abstract record FeaturePart
{
    [Description("The key of the feature that it belongs to.")]
    public string? Feature { get; init; }

    [Description("Only for the settings screens of the platform admin, sign-in, and the audit log.")]
    public bool AlwaysOn { get; init; }
}

public sealed record PermissionItem : FeaturePart
{
    public required string Code { get; init; }
    public required string Action { get; init; }
}

public sealed record MenuItem : FeaturePart
{
    public required string Key { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
    public IReadOnlyList<string> WordsAr { get; init; } = [];
    public IReadOnlyList<string> WordsEn { get; init; } = [];
    public required string Route { get; init; }

    [Description("The code of a permission.")]
    public string? Permission { get; init; }
}

public sealed record RecordKindItem : FeaturePart
{
    public required string Code { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
    public IReadOnlyList<string> SearchFields { get; init; } = [];
    public IReadOnlyList<string> PersonalFields { get; init; } = [];
    public bool AllowsCustomFields { get; init; }
}

public sealed record NotificationItem : FeaturePart
{
    public required string Code { get; init; }
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
    public IReadOnlyList<string> Receivers { get; init; } = [];
    public IReadOnlyList<string> Channels { get; init; } = [];
    public IReadOnlyList<string> MessageFields { get; init; } = [];
}

public sealed record ReportItem : FeaturePart
{
    public required string Code { get; init; }
}

public sealed record EventItem
{
    public required string Name { get; init; }
    public required int Version { get; init; }
    public IReadOnlyList<string> Fields { get; init; } = [];

    [Description("It moves money, so accounting reads it.")]
    public bool IsMoney { get; init; }
}

public sealed record RouteItem : FeaturePart
{
    [Description("GET, POST, PUT, PATCH or DELETE.")]
    public required string Method { get; init; }

    [Description("As in the API contract, for example /api/app/orders/{id}.")]
    public required string Path { get; init; }

    [Description("The code of a permission.")]
    public string? Permission { get; init; }
}

[Description("A job with alwaysOn runs for every company.")]
public sealed record JobItem : FeaturePart
{
    public required string Name { get; init; }
}
