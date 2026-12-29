using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Ids;

namespace Erp.Configuration.Access;

/// <summary>
/// What a change of this module's own settings does. They say how a closed service looks and how long a form can wait, so they
/// stop no order and no person. The settings screens cannot be closed, so nothing here can be open work.
/// </summary>
internal sealed class ConfigurationAnswers : IModuleAnswers
{
    public string Module => "configuration";

    public Task<Impact> ImpactAsync(ImpactQuestion question, CancellationToken ct) => Task.FromResult(Impact.None);

    public Task<IReadOnlyList<OpenWork>> OpenWorkAsync(string feature, IReadOnlyCollection<int> tenantIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<OpenWork>>([]);

    /// <summary>It has no list.</summary>
    public Task<int> OptionUseAsync(string listKey, RecordId optionId, CancellationToken ct) => Task.FromResult(0);
}
