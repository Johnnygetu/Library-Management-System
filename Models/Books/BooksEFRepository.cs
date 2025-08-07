
using library_management_system.Data;
using Microsoft.EntityFrameworkCore;

namespace library_management_system.Models.Books
{
    public class BooksEFRepository : IBooksRepository
    {
        private readonly ApplicationDbContext _context;

        public BooksEFRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Book> GetAllBooks()
        {
            return _context.books.Include(b => b.Member).ToList();
        }

        public async Task<List<Book>> GetAllBooksFromDb()
        {
            return await _context.books.Include(b => b.Member).ToListAsync();
        }

        public Book GetBook(int? id)
        {
            if (!id.HasValue) return null;
            return _context.books.Include(b => b.Member).FirstOrDefault(x => x.Id == id);
        }

        public async Task<Book> GetBookFromDb(int? id)
        {
            if (!id.HasValue) return null;
            return await _context.books.Include(b => b.Member).FirstOrDefaultAsync(x => x.Id == id);
        }

        public List<Book> GetBooksAuthor(string author)
        {
            return _context.books.Include(b => b.Member)
                .Where(x => x.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        
        public List<Book> GetBooksName(string name)
        {
            return _context.books.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Book> GetBooksGenre(string genre)
        {
            return _context.books.Include(b => b.Member)
                .Where(x => x.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool AddBook(Book? book)
        {
            if (book is null) return false;

            try
            {
                // Don't set the ID manually - let the database handle it
                book.Id = 0; // Reset to 0 so EF will generate a new ID
                _context.books.Add(book);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddBookToDB(Book? book)
        {
            if (book is null) return false;

            try
            {
                _context.books.Add(book);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateBook(Book? updateBook)
        {
            if (updateBook is null) return false;

            try
            {
                var book = _context.books.FirstOrDefault(x => x.Id == updateBook.Id);
                if (book is null) return false;

                book.Name = updateBook.Name;
                book.Author = updateBook.Author;
                book.Genre = updateBook.Genre;
                book.Pages = updateBook.Pages;
                book.Description = updateBook.Description;
                book.rentedby = updateBook.rentedby;

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteBook(int? id)
        {
            if (!id.HasValue) return false;

            try
            {
                var book = _context.books.FirstOrDefault(x => x.Id == id);
                if (book is null) return false;

                _context.books.Remove(book);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteBookFromDb(int? id)
        {
            if (!id.HasValue) return false;

            try
            {
                var book = await _context.books.FirstOrDefaultAsync(x => x.Id == id);
                if (book is null) return false;

                _context.books.Remove(book);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool RentBook(int memberId, int bookId)
        {
            try
            {
                var book = _context.books.FirstOrDefault(x => x.Id == bookId);
                if (book is null) return false;

                book.rentedby = memberId;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReturnBook(int bookId)
        {
            try
            {
                var book = _context.books.FirstOrDefault(x => x.Id == bookId);
                if (book is null) return false;

                book.rentedby = null;
                _context.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
            
        }
    }
}
