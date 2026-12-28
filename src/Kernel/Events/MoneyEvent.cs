using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Kernel.Events;

/// <summary>A link to a customer, vendor, agent or carrier: its kind and its id, never its name (T-29).</summary>
public sealed record PartyRef([property: NotPersonal] string Kind, RecordId Id);

/// <summary>Accounting (005) reads these from the start later, so each one carries all it needs (module-services §3).</summary>
public interface IMoneyEvent
{
    Money Amount { get; }

    PartyRef? OtherParty { get; }
}
