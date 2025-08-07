namespace library_management_system.Models.Books
{
    public class BooksRepository : IBooksRepository
    {
        private List<Book> books = new List<Book>()
        {
            new Book(1,"Sherlock Holmes","Johnny","Action",1000),
            new Book(2,"Sherlock Holmes","Johnny","Action",1000),
            new Book(3,"Sherlock Holmes","Johnny","Action",1000),
            new Book(4,"Sherlock Holmes","Johnny","Action",1000)
        };

        public List<Book> GetAllBooks() => books;

        public async Task<List<Book>> GetAllBooksFromDb()
        {
            // For in-memory repository, return the same data as sync version
            return await Task.FromResult(books);
        }

        public Book GetBook(int? id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            return book;
        }

        public async Task<Book> GetBookFromDb(int? id)
        {
            // For in-memory repository, return the same data as sync version
            var book = books.FirstOrDefault(x => x.Id == id);
            return await Task.FromResult(book);
        }

        public List<Book> GetBooksAuthor(string author)
        {
            var booksAuthor = books.Where(x => x.Author.Contains(author,StringComparison.OrdinalIgnoreCase)).ToList();
            return booksAuthor;
        }
        
        public List<Book> GetBooksName(string name)
        {
            var booksAuthor = books.Where(x => x.Name.Contains(name,StringComparison.OrdinalIgnoreCase)).ToList();
            return booksAuthor;
        }

        public List<Book> GetBooksGenre(string genre)
        {
            var booksAuthor = books.Where(x => x.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase)).ToList();
            return booksAuthor;
        }

        public bool AddBook(Book? book)
        {
            if (book is not null && book.Id==-1)
            {
                int id;
                if (books.Count > 1)
                {
                    int max_id = books.Max(x => x.Id);
                    id = max_id + 1;
                }
                else id = 1;
                book.Id = id;
                books.Add(book);
                return true;
            }
            return false;
        }

        public async Task<bool> AddBookToDB(Book? book)
        {
            // For in-memory repository, use the same logic as sync version
            bool result = AddBook(book);
            return await Task.FromResult(result);
        }

        public bool UpdateBook(Book? Updatebook)
        {
            var book = books.FirstOrDefault(x=>x.Id==Updatebook.Id);
            if(book is not null && book.Id > 0)
            {
                book.Name=Updatebook.Name;
                book.Author=Updatebook.Author;
                book.Genre=Updatebook.Genre;
                book.Pages=Updatebook.Pages;
                book.Description = Updatebook.Description;
                return true;
            }
            return false;
        }

        public bool DeleteBook(int? id)
        {
            var book = books.FirstOrDefault(x=>x.Id==id);
            if(book is not null && book.Id > 0)
            {
                books.Remove(book);
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteBookFromDb(int? id)
        {
            // For in-memory repository, use the same logic as sync version
            bool result = DeleteBook(id);
            return await Task.FromResult(result);
        }

        public bool RentBook(int memberId, int bookId)
        {
            var wantedBook = books.FirstOrDefault(x => x.Id == bookId);
            if (wantedBook != null)
            {
                wantedBook.rentedby = memberId;
                return true;
            }
            return false;
        }

        public bool ReturnBook(int bookId)
        {
            throw new NotImplementedException();
        }
    }
}
