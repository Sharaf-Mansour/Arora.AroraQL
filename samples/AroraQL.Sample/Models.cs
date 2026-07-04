using AroraQL;

namespace AroraQL.Sample;

public sealed class Book : IJsonQueryable<Book>
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Pages { get; set; }
    public Author Author { get; set; } = new();
}

public sealed class Author : IJsonQueryable<Author>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}

public sealed class Employee : IJsonQueryable<Employee>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Country { get; set; } = string.Empty;
    public Department Department { get; set; } = new();
}

public sealed class Department : IJsonQueryable<Department>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
