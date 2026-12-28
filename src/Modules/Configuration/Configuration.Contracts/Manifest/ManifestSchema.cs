using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;

namespace Erp.Configuration.Contracts.Manifest;

/// <summary>
/// Makes <c>manifest.schema.json</c> from the shapes, so the file and the loader never say two things. A test compares them.
/// </summary>
public static class ManifestSchema
{
    public const string FileName = "manifest.schema.json";

    private static readonly JsonSerializerOptions Indented = new(SettingJson.Options) { WriteIndented = true, NewLine = "\n" };

    public static string Make()
    {
        var schema = SettingJson.Options.GetJsonSchemaAsNode(typeof(ModuleManifest), new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = Describe,
        }).AsObject();
        schema.Insert(0, "$schema", "https://json-schema.org/draft/2020-12/schema");
        schema.Insert(1, "title", "settings.json of a module (contracts/module-manifest.md)");
        return schema.ToJsonString(Indented) + "\n";
    }

    private static JsonNode Describe(JsonSchemaExporterContext context, JsonNode schema)
    {
        var source = context.PropertyInfo?.AttributeProvider ?? context.TypeInfo.Type;
        if (schema is JsonObject shape && source.GetCustomAttributes(typeof(DescriptionAttribute), inherit: true) is [DescriptionAttribute text, ..])
        {
            shape.Insert(0, "description", text.Description);
        }

        return schema;
    }
}
