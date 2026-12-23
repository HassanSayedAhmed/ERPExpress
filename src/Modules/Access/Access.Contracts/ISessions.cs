using Erp.Kernel.Ids;

namespace Erp.Access.Contracts;

public interface ISessions
{
    /// <summary>Ends every session of a person at once: a disabled courier, a stopped implementer.</summary>
    Task EndAllAsync(RecordId userId, string reason, CancellationToken ct = default);
}
