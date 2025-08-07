using Microsoft.AspNetCore.Mvc;
using library_management_system.Models;
using library_management_system.Models.Members;
using library_management_system.Models.Books;
using Microsoft.AspNetCore.Authorization;

namespace library_management_system.Controllers
{
    [Route("admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IMembersRepository membersRepository;
        private readonly IBooksRepository booksRepository;

        public AdminController(IMembersRepository membersRepository, IBooksRepository booksRepository)
        {
            this.membersRepository = membersRepository;
            this.booksRepository = booksRepository;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["role"] = "admin";
            var allBooks = booksRepository.GetAllBooks();
            var allMembers = membersRepository.GetAllMembers();
            var combinedModel = new CombinedViewModel(allMembers, allBooks);
            return View(combinedModel);
        }

        [HttpGet("librarians")]
        public IActionResult Librarians()
        {
            ViewData["role"] = "admin";
            var allMembers = membersRepository.GetAllMembers();
            var combinedModel = new CombinedViewModel(allMembers, null);
            return View(combinedModel);
        }

        [HttpGet("librarians/add")]
        public IActionResult AddLibrarianPage()
        {
            // Redirect to the LibrarianController
            return LocalRedirect("/librarian/add");
        }

        [HttpGet("librarians/detail/{id}")]
        public IActionResult LibrarianDetail(int id)
        {
            ViewData["role"] = "admin";
            var librarian = membersRepository.GetMember(id, ModelState);
            if (librarian == null || librarian.Role?.ToLower() != "librarian")
            {
                return View("LibrarianDetail", null);
            }
            return View("LibrarianDetail", librarian);
        }

        [HttpGet("librarians/edit/{id}")]
        public IActionResult EditLibrarianPage(int id)
        {
            // Redirect to the LibrarianController
            return LocalRedirect($"/librarian/edit/{id}");
        }

        [HttpGet("statistics")]
        public IActionResult Statistics()
        {
            ViewData["role"] = "admin";
            var allBooks = booksRepository.GetAllBooks();
            var allMembers = membersRepository.GetAllMembers();
            var combinedModel = new CombinedViewModel(allMembers, allBooks);
            return View(combinedModel);
        }
    }
}
