using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;

namespace Erp.Configuration.Access;

/// <summary>The settings that this module itself reads.</summary>
internal static class ConfigurationSettings
{
    /// <summary>ST-002: how a closed service looks.</summary>
    public static readonly SettingKey<ClosedStyle> ClosedStyle = new("feature.closed_style");

    /// <summary>ST-140: how long a form that was open can still be saved.</summary>
    public static readonly SettingKey<Limit> LateSaveMinutes = new("feature.late_save_minutes");
}
