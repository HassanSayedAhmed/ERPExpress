using Erp.Platform.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.Events;

public static class EventRegistration
{
    public static IServiceCollection AddEvent<TData>(this IServiceCollection services, string name, int version = 1) =>
        services.AddSingleton(new EventType(name, version, typeof(TData)));

    public static IServiceCollection AddListener<T>(this IServiceCollection services, string name, params string[] types) where T : class, IEventListener =>
        services.AddScoped<T>().AddSingleton(new ListenerTypes(name, types, typeof(T)));

    internal static IServiceCollection AddEvents(this IServiceCollection services) => services
        .AddCompanyContext<EventContext>()
        .AddSingleton<EventCatalogue>()
        .AddSingleton<EventDispatcher>()
        .AddScoped<IEvents, EventWriter>();
}
