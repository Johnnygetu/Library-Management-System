

namespace library_management_system.Models.Books
{
    public interface IBooksRepository
    {
        bool AddBook(Book? book);
        Task<bool> AddBookToDB(Book? book);
        bool DeleteBook(int? id);
        Task<bool> DeleteBookFromDb(int? id);
        List<Book> GetAllBooks();
        Task<List<Book>> GetAllBooksFromDb();
        Book GetBook(int? id);
        Task<Book> GetBookFromDb(int? id);
        List<Book> GetBooksAuthor(string author);
        List<Book> GetBooksGenre(string genre);
        List<Book> GetBooksName(string name);
        bool RentBook(int memberId, int bookId);
        bool ReturnBook(int bookId);
        bool UpdateBook(Book? Updatebook);
    }
}