namespace Arora.AroraQL;
public sealed class JsonQuery
{
    public string? From { get; set; }
    public string[] Select { get; set; } = [];
    public List<WhereClause> Where { get; set; } = [];
    public List<OrderByClause> OrderBy { get; set; } = [];
    public int? Skip { get; set; }
    public int? Take { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
    public bool Distinct { get; set; }
    public string[] GroupBy { get; set; } = [];
    public List<IncludeClause> Include { get; set; } = [];
}
public sealed class WhereClause
{
    public string Field { get; set; } = string.Empty;
    public string Op { get; set; } = "=";
    public object? Value { get; set; }
    public string Logic { get; set; } = "and";
}
public sealed class OrderByClause
{
    public string Field { get; set; } = string.Empty;
    public string Dir { get; set; } = "asc";
}
public sealed class IncludeClause
{
    public string Path { get; set; } = string.Empty;
    public JsonQuery? Query { get; set; }
}

