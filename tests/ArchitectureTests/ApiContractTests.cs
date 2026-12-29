using System.Text.RegularExpressions;
using Erp.Api;
using Erp.Platform;
using Erp.Platform.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using YamlDotNet.RepresentationModel;

namespace Erp.ArchitectureTests;

/// <summary>
/// T037: the running API and the contracts say the same. A route that is not in a contract fails. A route of a contract
/// that is not built yet is in not-built-yet.txt, and must leave that file when it is built.
/// </summary>
public sealed partial class ApiContractTests
{
    private const string NotBuiltYet = "tests/ArchitectureTests/not-built-yet.txt";

    private static readonly string[] Contracts =
        ["specs/002-erp-foundation/contracts/foundation-api.yaml", "specs/010-configuration-engine/contracts/settings-api.yaml"];

    private sealed record Route(string Method, string Path, bool IsOpen, bool NeedsKey)
    {
        public string Name => $"{Method} {Path}";
    }

    [Fact]
    public void Every_running_route_is_in_a_contract_with_the_same_rules()
    {
        var written = Written().ToDictionary(r => r.Name);
        Assert.Contains(written.Values, r => r.NeedsKey); // Else this test reads the contract wrongly.
        foreach (var route in Running())
        {
            Assert.True(written.TryGetValue(route.Name, out var contract), $"{route.Name} is not in a contract.");
            Assert.True(route.IsOpen == contract.IsOpen, $"{route.Name}: open without sign-in is {route.IsOpen}, the contract says {contract.IsOpen}.");
            Assert.True(route.NeedsKey == contract.NeedsKey, $"{route.Name}: Idempotency-Key is {route.NeedsKey}, the contract says {contract.NeedsKey}.");
        }
    }

    [Fact]
    public void Every_route_of_a_contract_runs_or_is_in_the_list_of_what_is_not_built()
    {
        var running = Running().Select(r => r.Name).ToHashSet();
        var waiting = Written().Select(r => r.Name).Where(n => !running.Contains(n)).Order(StringComparer.Ordinal).ToList();
        var file = Path.Combine(Source.Root, NotBuiltYet);
        var listed = File.ReadAllLines(file).Where(l => l.Length > 0 && !l.StartsWith('#')).ToList();
        Assert.True(waiting.SequenceEqual(listed), $"Correct {NotBuiltYet}. Built or gone: {string.Join(", ", listed.Except(waiting))}. Missing: {string.Join(", ", waiting.Except(listed))}.");
    }

    private static List<Route> Running()
    {
        var app = ApiHost.Create([], b => b.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ServerNumber"] = "1", [SecretKeys.Folder] = Path.Combine(Path.GetTempPath(), "erp-contract-test"),
        }));
        return [.. ((IEndpointRouteBuilder)app).DataSources.SelectMany(s => s.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.StartsWith("/api/", StringComparison.Ordinal))
            // A push connection has no method. ConfigHub is in settings-resolution §6.
            .Where(e => e.Metadata.GetMetadata<IHttpMethodMetadata>() is not null)
            .SelectMany(e => e.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Select(m => new Route(
                m, Constraint().Replace(e.RoutePattern.RawText!, "{$1}"), e.Metadata.GetMetadata<IAllowAnonymous>() is not null, e.Metadata.GetMetadata<IdempotencyKeyNeeded>() is not null)))];
    }

    private static List<Route> Written()
    {
        var routes = new List<Route>();
        foreach (var contract in Contracts)
        {
            using var reader = new StreamReader(Path.Combine(Source.Root, contract));
            var yaml = new YamlStream();
            yaml.Load(reader);
            var paths = (YamlMappingNode)yaml.Documents[0].RootNode["paths"];
            foreach (var (path, value) in paths)
            {
                foreach (var (method, operation) in ((YamlMappingNode)value).Where(o => o.Key.ToString() is "get" or "post" or "put" or "patch" or "delete"))
                {
                    var parts = ((YamlMappingNode)operation).Children;
                    var isOpen = parts.TryGetValue(new YamlScalarNode("security"), out var security) && ((YamlSequenceNode)security).Children.Count == 0;
                    var needsKey = parts.TryGetValue(new YamlScalarNode("parameters"), out var parameters) && parameters.ToString().Contains("IdempotencyKey", StringComparison.Ordinal);
                    routes.Add(new Route(method.ToString().ToUpperInvariant(), path.ToString(), isOpen, needsKey));
                }
            }
        }

        return routes;
    }

    [GeneratedRegex(@"\{(\w+)(:[^}]*)?\}")]
    private static partial Regex Constraint();
}
