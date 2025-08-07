using library_management_system.Models;
using library_management_system.Models.Books;
using library_management_system.Models.Members;
using Microsoft.AspNetCore.Mvc;

namespace library_management_system.Controllers
{
    [Route("/books")]
    public class BooksController : Controller
    {
        private readonly IBooksRepository booksRepository;
        private readonly IMembersRepository membersRepository;

        public BooksController(IBooksRepository booksRepository, IMembersRepository membersRepository)
        {
            this.booksRepository = booksRepository;
            this.membersRepository = membersRepository;
        }
        //[Route("/")]
        public IActionResult Index()
        {
            var all_books = booksRepository.GetAllBooks();
            var combined_model = new CombinedViewModel(null, all_books);
            ViewData["page_title"] = "Books";
            return View(combined_model);
        }
        [HttpGet("add")]
        public IActionResult AddBookPage()
        {
            ViewData["action"] = "add";
            return View();
        }

        [HttpGet("detail/{id?}")]
        public IActionResult DetailBookPage(int? id)
        {
            var book = booksRepository.GetBook(id);
            ViewData["action"] = "detail";
            return View(book);
        }

        [HttpPost("add/id/")]
        public IActionResult AddBook(Book? book)
        {
            if (book is not null && book.Id==-1)
            {
                bool result = booksRepository.AddBook(book);
                if (result) return LocalRedirect("/");
            }
            return View("ErrorView");
        }

        [HttpPost("delete/id/{id?}")]
        public IActionResult DeleteBook(int? id)
        {
            if (id.HasValue && id>0)
            {
                bool result = booksRepository.DeleteBook(id);
                if (result) return LocalRedirect("/");
            }
            return View("ErrorView");
        }

        [HttpPost("update/id/")]
        public IActionResult UpdateBook(Book? book)
        {
            if (book is not null && book.Id>0)
            {
                bool result = booksRepository.UpdateBook(book);
                if (result) return LocalRedirect("/");
            }
            return View("ErrorView");
        }
        [HttpGet("rent/confirm/{bookId}/{memberId}")]
        public async Task<IActionResult> SendConfirmation([FromRoute] int bookId, [FromRoute] int memberId)
        {
            Book book = await booksRepository.GetBookFromDb(bookId);
            Member member = membersRepository.GetMember(memberId, ModelState);
            if(member is not null && !member.Role.Equals("Member", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", $"The member with ID {member.Id} is not a Library Member");
                return PartialView("_ErrorPartialView", GetModelStateErrors());
            }
            if (member is null || book is null)
            {
                return PartialView("_ErrorPartialView", GetModelStateErrors());
            }
            List<Member> dummyMembers = new List<Member>
            {
                member
            };
            List<Book> dummyBooks = new List<Book>
            {
                book
            };
            //Fill the Rent Confirmation Partial View
            CombinedViewModel combinedModel = new CombinedViewModel(dummyMembers, dummyBooks);

            return PartialView("_RentConfirmation", combinedModel);
        }
        [HttpPost("rent/{bookId}/{memberId}")]
        public IActionResult RentBook([FromRoute] int bookId, [FromRoute] int memberId)
        {
            Book book = booksRepository.GetBook(bookId);
            Member member = membersRepository.GetMember(memberId, ModelState);
            if(member is null || book is null)
            {
                ModelState.AddModelError("", "Invalid Data");
                return View("ErrorView", GetModelStateErrors());
            }
            var rented = booksRepository.RentBook(memberId, bookId);
            if (!rented)
            {
                return View("ErrorView", GetModelStateErrors());
            }

            return LocalRedirect("/books");
        }

        [HttpGet("search")]
        public IActionResult SearchResult(string? search, string? filter)
        {
            if (search is not null && filter is not null &&
                search.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                var books = booksRepository.GetAllBooks();
                var combinedModel = new CombinedViewModel(null, books);
                return PartialView("_TableContent", combinedModel);
            }
            else if (search is not null && filter is not null &&
                !search.Equals("all", StringComparison.OrdinalIgnoreCase) &&
                filter.Equals("author", StringComparison.OrdinalIgnoreCase))
            {
                var books = booksRepository.GetBooksAuthor(search);
                var combinedModel = new CombinedViewModel(null, books);
                return PartialView("_TableContent", combinedModel);
            }
            else if (search is not null && filter is not null &&
                !search.Equals("all", StringComparison.OrdinalIgnoreCase) &&
                filter.Equals("name", StringComparison.OrdinalIgnoreCase))
            {
                var books = booksRepository.GetBooksName(search);
                var combinedModel = new CombinedViewModel(null, books);
                return PartialView("_TableContent", combinedModel);
            }
            else if (search is not null && filter is not null &&
                !search.Equals("all", StringComparison.OrdinalIgnoreCase) &&
                filter.Equals("genre", StringComparison.OrdinalIgnoreCase))
            {
                var books = booksRepository.GetBooksGenre(search);
                var combinedModel = new CombinedViewModel(null, books);
                return PartialView("_TableContent", combinedModel);
            }
            //ERROR VIEW
            return View("ErrorView");
        }

        [HttpPost("return/{bookId}")]
        public IActionResult ReturnBook([FromRoute] int bookId)
        {
            Book wantedBook = booksRepository.GetBook(bookId);
            if(wantedBook is null)
            {
                ModelState.AddModelError("", "Unable to find book");
                return View("ErrorView", GetModelStateErrors());
            }
            bool returned = booksRepository.ReturnBook(bookId);
            if (!returned)
            {                
                ModelState.AddModelError("", "Unable to return book");
                return View("ErrorView", GetModelStateErrors());
            }

            return LocalRedirect($"/books/detail/{bookId}");
        }
        private List<string> GetModelStateErrors()
        {
            List<string> errorMessages = new List<string>();

            foreach(var value in ModelState.Values)
            {
                foreach(var error in value.Errors)
                {
                    errorMessages.Add(error.ErrorMessage);
                }
            }

            return errorMessages;
        }
    }

}
