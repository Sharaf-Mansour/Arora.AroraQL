using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Reflection;

namespace Arora.AroraQL;

public static class JsonQueryExtensions
{
    public static object Execute<T>(
        IEnumerable<T> source,
        JsonQuery query)
    {
        IQueryable<T> data = source.AsQueryable();
        data = WhereExecutor.Apply(data, query.Where);
        data = OrderByExecutor.Apply(data, query.OrderBy);
        if (query.Skip.HasValue)
            data = data.Skip(query.Skip.Value);
        if (query.Take.HasValue)
            data = data.Take(query.Take.Value);
        return SelectExecutor.Apply(data, query.Select);
    }

    public static WebApplication MapType<T>(this WebApplication app)
        where T : class
    {
        app.MapPost($"/{typeof(T).Name.ToLower()}",
            (T body) => Results.Ok(body)).WithTags("Scheme");
        return app;
    }

    static void MapReflectedType<T>(WebApplication app)
        where T : class => app.MapPost($"/{typeof(T).Name.ToLower()}",
            (T body) => Results.Ok(body)).WithTags("Scheme");

    public static WebApplication MapJsonQuery(this WebApplication app)
    {
        var models = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => t.GetInterfaces()
                .Any(i => i.IsGenericType &&
                          i.GetGenericTypeDefinition() == typeof(IJsonQueryable<>)));
        foreach (var model in models)
        {
            var method = typeof(JsonQueryExtensions).GetMethod("MapReflectedType", BindingFlags.NonPublic | BindingFlags.Static);
            var genericMethod = method?.MakeGenericMethod(model);
            genericMethod?.Invoke(null, [app]);
        }
        return app;
    }
}
