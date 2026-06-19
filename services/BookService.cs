using Session1LinqApp.Data;
using Session1LinqApp.Models;

namespace Session1LinqApp.Services;

public class BookService : IBookService
{
    public List<Book> GetAll()
    {
        return InMemoryStore.Books;
    }

    public Book GetById(int id)
    {
        return InMemoryStore.Books.FirstOrDefault(b => b.Id == id)!;
    }

    public void Create(Book book)
    {
        book.Id = InMemoryStore.Books.Max(b => b.Id) + 1;
        InMemoryStore.Books.Add(book);
    }

    public void Update(Book book)
    {
        var existing = GetById(book.Id);
        if (existing == null) return;

        existing.Title = book.Title;
        existing.Year = book.Year;
        existing.PageCount = book.PageCount;
        existing.AuthorId = book.AuthorId;
    }

    public void Delete(int id)
    {
        var book = GetById(id);
        if (book != null)
            InMemoryStore.Books.Remove(book);
    }
}