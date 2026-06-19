using Session1LinqApp.Models;

namespace Session1LinqApp.Services;

public interface IBookService
{
    List<Book> GetAll();
    Book GetById(int id);
    void Create(Book book);
    void Update(Book book);
    void Delete(int id);
}