using AroraQL;
using AroraQL.Sample;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var appVersion = builder.Configuration.GetValue<string>("AppVersion") ?? "1.0.0";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var tolkien = new Author { Id = 1, Name = "J.R.R. Tolkien", Country = "UK" };
var orwell = new Author { Id = 2, Name = "George Orwell", Country = "UK" };
var herbert = new Author { Id = 3, Name = "Frank Herbert", Country = "US" };

var authors = new List<Author> { tolkien, orwell, herbert };

var books = new List<Book>
{
    new() { Id = 1, Title = "The Hobbit", Genre = "Fantasy", Year = 1937, Pages = 310, Author = tolkien },
    new() { Id = 2, Title = "1984", Genre = "Dystopian", Year = 1949, Pages = 328, Author = orwell },
    new() { Id = 3, Title = "The Lord of the Rings", Genre = "Fantasy", Year = 1954, Pages = 1178, Author = tolkien },
    new() { Id = 4, Title = "Animal Farm", Genre = "Satire", Year = 1945, Pages = 112, Author = orwell },
    new() { Id = 5, Title = "Dune", Genre = "Science Fiction", Year = 1965, Pages = 412, Author = herbert },
};

var engineering = new Department { Id = 1, Name = "Engineering" };
var hr = new Department { Id = 2, Name = "HR" };
var sales = new Department { Id = 3, Name = "Sales" };

var employees = new List<Employee>
{
    new() { Id = 1, Name = "Ahmed", Age = 30, Country = "Egypt", Department = engineering },
    new() { Id = 2, Name = "Mona", Age = 25, Country = "Egypt", Department = hr },
    new() { Id = 3, Name = "Youssef", Age = 17, Country = "Egypt", Department = sales },
    new() { Id = 4, Name = "Sara", Age = 28, Country = "Egypt", Department = engineering },
    new() { Id = 5, Name = "John", Age = 35, Country = "UK", Department = sales },
    new() { Id = 6, Name = "Maria", Age = 22, Country = "Spain", Department = hr },
};

var app = builder.Build();

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options
        .WithTitle("AroraQL Sample API")
        .WithTheme(ScalarTheme.DeepSpace)
        .HideDarkModeToggle()
        .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Axios)
        .WithCustomCss($$"""
            .open-api-client-button { display: none !important; }
            a[target="_blank"].no-underline { display: none !important; }
            .darklight-reference { display: flex;flex-flow: row;}
            .darklight-reference::before {
                content: "AroraQL" !important;
                font-size: 22px !important;
                }
            .darklight-reference::after {
                content: "{{appVersion}}" !important;
                font-size: 20px !important;
            }
        """);
});

// Auto-maps POST /{typename} scheme endpoints for every IJsonQueryable<T> model.

//app.MapType<Book>();
//app.MapType<Author>();
app.MapPost("/query/books",
    (JsonQuery query) => JsonQueryExtensions.Execute(books, query))
    .WithTags("AroraQL");

app.MapJsonQuery();
app.MapPost("/query",
    (JsonQuery query) => query.From?.ToLowerInvariant() switch
    {
        "books" => Results.Ok(JsonQueryExtensions.Execute(books, query)),
        "authors" => Results.Ok(JsonQueryExtensions.Execute(authors, query)),
        "employees" => Results.Ok(JsonQueryExtensions.Execute(employees, query)),
        _ => Results.BadRequest($"Unknown source '{query.From}'.")
    })
    .WithTags("AroraQL");

//app.MapPost("/query/authors",
//    (JsonQuery query) => JsonQueryExtensions.Execute(authors, query))
//    .WithTags("AroraQL");

app.UseHttpsRedirection();

app.MapGet("/v", () => appVersion);
app.MapGet("/datetime", () => DateTime.UtcNow.ToString("yyyy-MM-dd"));
app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.Run();
