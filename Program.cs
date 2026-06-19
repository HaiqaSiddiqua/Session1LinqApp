// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using Session1LinqApp.Data;
using Session1LinqApp.Models;

var books = InMemoryStore.Books;
var authors = InMemoryStore.Authors;

Console.WriteLine("program starts:");

// 1. Filter by author
var byAuthor1 = books.Where(b => b.AuthorId == 1);

// 2. Select titles sorted
var titlesSorted = books.OrderBy(b => b.Title).Select(b => b.Title);

// 3. Group by author
var groupByAuthor = books.GroupBy(b => b.AuthorId);

// 4. Average pages
var avgPages = books.Average(b => b.PageCount);

// 5. Any > 500 pages
var hasBigBook = books.Any(b => b.PageCount > 500);

// 6. FirstOrDefault by Id
var bookById = books.FirstOrDefault(b => b.Id == 3);

// 7. Join books + authors
var joinResult =
    from b in books
    join a in authors on b.AuthorId equals a.Id
    select new { b.Title, AuthorName = a.Name };

// 8. Top 3 longest books
var top3 = books.OrderByDescending(b => b.PageCount).Take(3);

Console.WriteLine(avgPages);
Console.WriteLine(hasBigBook);