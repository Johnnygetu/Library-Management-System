using Microsoft.AspNetCore.Mvc;
using library_management_system.Models;
using library_management_system.Models.Members;
using library_management_system.Models.Books;
using library_management_system.Models.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace library_management_system.Controllers
{
    [Route("librarians")]
    [Authorize(Roles = "Admin")]
    public class LibrariansController : Controller
    {
        private readonly IMembersRepository membersRepository;
        private readonly IBooksRepository booksRepository;

        public LibrariansController(IMembersRepository membersRepository, IBooksRepository booksRepository)
        {
            this.membersRepository = membersRepository;
            this.booksRepository = booksRepository;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["role"] = "librarian";
            var allBooks = booksRepository.GetAllBooks();
            List<Member> allMembers = membersRepository.GetAllMembers();
            foreach(var member in allMembers)
            {
                Console.WriteLine(member.Role);
            }
            List<Member> librarians = allMembers.ToList().Where(x => x.Role.Equals("Librarian")).ToList();
            var combinedModel = new CombinedViewModel(librarians, allBooks);
            return View(combinedModel);
        }

        [HttpGet("add")]
        public IActionResult AddLibrarian()
        {
            ViewData["role"] = "librarian";
            ViewData["page_title"] = "Add New Librarian";
            return View();
        }

        [HttpPost("add")]
        public IActionResult AddLibrarian(AddLibrarianViewModel model)
        {
            ViewData["role"] = "librarian";
            ViewData["page_title"] = "Add New Librarian";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if email already exists
            var existingMember = membersRepository.GetMemberByEmail(model.Email);
            if (existingMember != null)
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                return View(model);
            }

            // Create new librarian
            var librarian = new Member
            {
                Name = model.Name?.Trim(),
                Email = model.Email?.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                PasswordHash = HashPassword(model.Password),
                Role = "Librarian"
            };

            // Additional validation
            if (string.IsNullOrWhiteSpace(librarian.Name))
            {
                ModelState.AddModelError("Name", "Name is required.");
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(librarian.Email))
            {
                ModelState.AddModelError("Email", "Email is required.");
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(librarian.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Phone number is required.");
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(librarian.PasswordHash))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return View(model);
            }

            var addedLibrarian = membersRepository.AddMember(librarian, ModelState);
            if (!addedLibrarian)
            {
                ModelState.AddModelError("", "Failed to add librarian. Please try again.");
                return View(model);
            }

            TempData["SuccessMessage"] = $"Librarian '{model.Name}' has been successfully added.";
            return LocalRedirect("/admin");
        }
        [HttpGet("detail/{id}")]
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

        [HttpGet("edit/{id}")]
        public IActionResult EditLibrarian(int id)
        {
            ViewData["role"] = "librarian";
            
            var librarian = membersRepository.GetMember(id, ModelState);
            if (librarian == null || librarian.Role?.ToLower() != "librarian")
            {
                TempData["ErrorMessage"] = "Librarian not found.";
                return LocalRedirect("/librarians");
            }

            var editModel = new EditLibrarianViewModel
            {
                Id = librarian.Id,
                Name = librarian.Name,
                Email = librarian.Email,
                PhoneNumber = librarian.PhoneNumber
            };

            ViewData["page_title"] = "Edit Librarian";
            return View(editModel);
        }

        [HttpPost("edit")]
        public IActionResult EditLibrarian([FromForm] EditLibrarianViewModel model)
        {
            ViewData["role"] = "librarian";
            ViewData["page_title"] = "Edit Librarian";
            Member member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Id = model.Id,
                PasswordHash =  model.NewPassword
            };
            var result = membersRepository.EditMember(member, ModelState);
            if (!result)
            {
                ViewBag.ModelState = ModelState;
                return View("ErrorView", GetModelStateErrors());
            }

            return LocalRedirect("/librarians");
        }

        [HttpPost("delete/{id}")]
        public IActionResult DeleteLibrarian(int id)
        {
            var librarian = membersRepository.GetMember(id, ModelState);
            if (librarian == null || librarian.Role?.ToLower() != "librarian")
            {
                TempData["ErrorMessage"] = "Librarian not found.";
                return LocalRedirect("/admin/librarians");
            }

            bool deleted = membersRepository.DeleteMember(id, ModelState);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Failed to delete librarian.";
                return LocalRedirect("/admin/librarians");
            }

            TempData["SuccessMessage"] = $"Librarian '{librarian.Name}' has been successfully deleted.";
            return LocalRedirect("/admin/librarians");
        }

        [HttpGet("search")]
        public IActionResult SearchLibrarians(string searchTerm, string filterBy = "name")
        {
            var allMembers = membersRepository.GetAllMembers();
            var librarians = allMembers.Where(m => m.Role?.ToLower() == "librarian").ToList();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                librarians = filterBy.ToLower() switch
                {
                    "name" => librarians.Where(l => l.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList(),
                    "email" => librarians.Where(l => l.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList(),
                    "phone" => librarians.Where(l => l.PhoneNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList(),
                    _ => librarians.Where(l => l.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList()
                };
            }

            var combinedModel = new CombinedViewModel(librarians, null);
            return PartialView("_LibrarianTableContent", combinedModel);
        }

        private string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return null;
            }
            
            return BCrypt.Net.BCrypt.HashPassword(password);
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
