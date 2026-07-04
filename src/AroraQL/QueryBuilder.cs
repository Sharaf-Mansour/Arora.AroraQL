using System.Text.Json;

namespace Arora.AroraQL;

public sealed class QueryBuilder
{
    private readonly JsonQuery _query = new();    public QueryBuilder From(string table)
    {
        _query.From = table;
        return this;
    }
    public QueryBuilder Select(params string[] fields)
    {
        _query.Select = fields;
        return this;
    }
    public WhereBuilder Where(string field)
        => new(this, field);

    public OrderByBuilder OrderBy(string field)
        => new(this, field);

    public QueryBuilder Take(int count)
    {
        _query.Take = count;
        return this;
    }

    public QueryBuilder Skip(int count)
    {
        _query.Skip = count;
        return this;
    }

    public QueryBuilder Distinct()
    {
        _query.Distinct = true;
        return this;
    }

    public QueryBuilder Include(string path)
    {
        _query.Include.Add(new() { Path = path });
        return this;
    }

    internal QueryBuilder AddWhere(WhereClause clause)
    {
        _query.Where.Add(clause);
        return this;
    }

    internal QueryBuilder AddOrderBy(OrderByClause clause)
    {
        _query.OrderBy.Add(clause);
        return this;
    }

    public JsonQuery Build() => _query;
}

public sealed class WhereBuilder(QueryBuilder query, string field)
{

    private QueryBuilder Add(string op, object? value)
    => query.AddWhere(new() { Field = field, Op = op, Value = JsonSerializer.SerializeToElement(value) });

    public QueryBuilder Eq(object? value) => Add("=", value);
    public QueryBuilder Ne(object? value) => Add("!=", value);
    public QueryBuilder Gt(object? value) => Add(">", value);
    public QueryBuilder Gte(object? value) => Add(">=", value);
    public QueryBuilder Lt(object? value) => Add("<", value);
    public QueryBuilder Lte(object? value) => Add("<=", value);
    public QueryBuilder Like(string value) => Add("like", value);
    public QueryBuilder In(params object[] values) => Add("in", values);
    public QueryBuilder NotIn(params object[] values) => Add("not in", values);
    public QueryBuilder Between(object from, object to) => Add("between", new[] { from, to });
}

public sealed class OrderByBuilder(QueryBuilder query, string field)
{
    public QueryBuilder Asc() => query.AddOrderBy(new() { Field = field, Dir = "asc" });
    public QueryBuilder Desc() => query.AddOrderBy(new() { Field = field, Dir = "desc" });
}