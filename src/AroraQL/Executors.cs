using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
namespace Arora.AroraQL;
internal static class WhereExecutor
{
    public static IQueryable<T> Apply<T>(
        IQueryable<T> query,
        IEnumerable<WhereClause> clauses)
    {
        foreach (var clause in clauses)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression left = parameter;
            foreach (var part in clause.Field.Split('.'))
                left = Expression.PropertyOrField(left, part);
            object? value = clause.Value is JsonElement je
                ? je.Deserialize(left.Type)
                : clause.Value;
            var right = Expression.Constant(value, left.Type);
            Expression body = clause.Op switch
            {
                "=" => Expression.Equal(left, right),
                "!=" => Expression.NotEqual(left, right),
                ">" => Expression.GreaterThan(left, right),
                ">=" => Expression.GreaterThanOrEqual(left, right),
                "<" => Expression.LessThan(left, right),
                "<=" => Expression.LessThanOrEqual(left, right),
                _ => throw new NotSupportedException(clause.Op)
            };
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
            query = query.Where(lambda);
        }
        return query;
    }
}
internal static class OrderByExecutor
{
    public static IQueryable<T> Apply<T>(
        IQueryable<T> query,
        IEnumerable<OrderByClause> orders)
    {
        foreach (var order in orders)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression body = parameter;
            foreach (var part in order.Field.Split('.'))
                body = Expression.PropertyOrField(body, part);
            var lambda = Expression.Lambda(body, parameter);
            var method = typeof(Queryable)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(x =>
                    x.Name == (order.Dir is "desc"
                        ? "OrderByDescending"
                        : "OrderBy")
                    && x.GetParameters().Length is 2);
            var generic = method.MakeGenericMethod(
                typeof(T),
                body.Type);
            query = (IQueryable<T>)generic.Invoke(
                null,
                [query, lambda]
              )!;
        }
        return query;
    }
}

internal static class SelectExecutor
{
    public static object Apply<T>(
        IQueryable<T> query,
        IEnumerable<string> fields)
    {
        if (!fields.Any()) return query.ToArray();
        return query
            .AsEnumerable()
            .Select(item =>
            {
                var dict = new Dictionary<string, object?>();
                foreach (var field in fields)
                {
                    object? current = item;
                    foreach (var part in field.Split('.'))
                    {
                        if (current == null)
                            break;
                        var prop = current.GetType().GetProperty(part);
                        current = prop?.GetValue(current);
                    }
                    dict[field] = current;
                }
                return dict;
            }).ToArray();
    }
}
