namespace Erp.Kernel.Values;

/// <summary>
/// On a text of an event, or of an answer that is saved for a repeated call: it is a code or a number of a document, and
/// never something about a person. Both stay for a long time outside the marked fields, so a text without it is refused (T-14).
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotPersonalAttribute : Attribute;
