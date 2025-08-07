using library_management_system.Models.Members;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace library_management_system.Controllers
{
    [Route("/auth")]
    public class AuthController : Controller
    {
        private readonly IMembersRepository membersRepository;

        public AuthController(IMembersRepository membersRepository)
        {
            this.membersRepository = membersRepository;
        }

        [HttpGet("login")]
        public IActionResult SignIn()
        {
            //SignUp Form
            return View();
        }
        [HttpPost("signup")]
        public IActionResult SignUpUser(Member member, string password)
        {
            List<string> errorMessages = new List<string>();
            if(member is null)
            {
                errorMessages.Add("Invalid Member Data Provided");
                return View();
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessages.Add("Invalid Password");
                return View();
            }
            if (!ModelState.IsValid)
            {
                errorMessages.Add("Invalid Member Data Provided");
                return View();
            }
            var passwordHashed = BCrypt.Net.BCrypt.HashPassword(password,"Iamyishak");
            member.PasswordHash = passwordHashed;
            var added = membersRepository.AddMember(member, ModelState);
            if (!added)
            {
                errorMessages.Add("Invalid Member Data Provided");
                return View();
            }

            return LocalRedirect("/auth/login");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromForm] string email, [FromForm] string password)
        {
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "You must fill all the required fields");
                return View("SignIn");
            }
            
            var member = membersRepository.GetMemberByEmail(email);
            if(member is null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View("SignIn");
            }
            
            // Check if password is hashed or plain text (for testing)
            bool isCorrectPassword;
            if (member.PasswordHash.StartsWith("$2a$") || member.PasswordHash.StartsWith("$2b$") || member.PasswordHash.StartsWith("$2y$"))
            {
                // Password is hashed with BCrypt
                isCorrectPassword = BCrypt.Net.BCrypt.Verify(password, member.PasswordHash);
            }
            else
            {
                // Password is plain text (for testing)
                isCorrectPassword = password == member.PasswordHash;
            }
            
            if (!isCorrectPassword)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View("SignIn");
            }

            List<Claim> claims = new List<Claim> 
            {
                new Claim(ClaimTypes.Name, member.Name),
                new Claim(ClaimTypes.Role, member.Role),
                new Claim(ClaimTypes.Email, member.Email),
                new Claim(ClaimTypes.MobilePhone, member.PhoneNumber),
                new Claim("UserId", member.Id.ToString()),
            };
            var claimIdentity = new ClaimsIdentity(claims, "BookNestAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimIdentity);

            await HttpContext.SignInAsync("BookNestAuth", claimsPrincipal);
            
            // Route based on role
            return member.Role?.ToLower() switch
            {
                "admin" => LocalRedirect("/admin"),
                "librarian" => LocalRedirect("/books"),
                _ => LocalRedirect("/books") // Default to books page for members
            };
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("BookNestAuth");
            return LocalRedirect("/auth/login");
        }

        [HttpGet("logout")]
        public async Task<IActionResult> LogoutGet()
        {
            await HttpContext.SignOutAsync("BookNestAuth");
            return LocalRedirect("/auth/login");
        }
    }
}
