using library_management_system.Models;
using library_management_system.Models.Members;
using Microsoft.AspNetCore.Mvc;

namespace library_management_system.Controllers
{
    [Route("/members")]
    public class MembersController : Controller
    {
        private readonly IMembersRepository membersRepository;

        public MembersController(IMembersRepository membersRepository)
        {
            this.membersRepository = membersRepository;
        }
        [HttpGet("")]
        public IActionResult Members()
        {
            var all_members = membersRepository.GetAllMembers();
            all_members = all_members.ToList().Where(x => x.Role.Equals("member", StringComparison.OrdinalIgnoreCase)).ToList();
            if (all_members is not null)
            {
                Console.WriteLine("Members is not null");
                Console.WriteLine(all_members);
            }
            else
            {
                Console.WriteLine("Members is null");
            }
            CombinedViewModel combined_model = new CombinedViewModel(all_members,null);
            ViewData["page_title"]= "Members";
            return View(combined_model);
        }

        [HttpGet("new")]
        public IActionResult AddMemberPage()
        {
            ViewData["action"] = "add";
            return View();
        }
        [HttpPost("new")]
        public IActionResult CreateNewMember(Member member)
        {
            if(member is null)
            {
                ModelState.AddModelError("", "Invalid Member Data");
                return View("AddMemberPage");
            }
            
            // Check if email already exists
            var existingMember = membersRepository.GetMemberByEmail(member.Email);
            if (existingMember != null)
            {
                ModelState.AddModelError("", "A member with this email already exists.");
                return View("AddMemberPage");
            }
            
            // Set a default password hash for members (they don't log in)
            member.PasswordHash = "member_no_login";
            
            // Ensure role is saved in capital letters
            member.Role = "Member";
            
            var addedMember = membersRepository.AddMember(member, ModelState);
            if (!addedMember)
            {
                //Extract error from modelState
                return View("AddMemberPage");
            }
            return LocalRedirect("/members");
        }
        [HttpGet("detail/{id?}")]
        public IActionResult DetailMemberPage(int? id)
        {
            if(id.HasValue && id>0)
            {
                var member = membersRepository.GetMember(id,ModelState);
                ViewData["action"] = "detail";
                return View(member);
            }
                //ERROR VIEW
            return View("ErrorView");
        }

        [HttpPost("edit")]
        public IActionResult EditMemberData(Member member)
        {
            
            if(member is null || member.Id<=0)
            {
                //Get error
                return View("DetailMemberPage", member);
            }

            // Check if email already exists for another user
            var existingMemberWithEmail = membersRepository.GetMemberByEmail(member.Email);
            if (existingMemberWithEmail != null && existingMemberWithEmail.Id != member.Id)
            {
                ModelState.AddModelError("", "A member with this email already exists.");
                return View("DetailMemberPage", member);
            }

            // Keep the existing password hash for members
            var existingMember = membersRepository.GetMember(member.Id, ModelState);
            if (existingMember != null)
            {
                member.PasswordHash = existingMember.PasswordHash;
                // Ensure role remains capitalized
                member.Role = "Member";
            }

            var memberEdited = membersRepository.EditMember(member, ModelState);
            if (!memberEdited)
            {
                //Get Error
                return View("DetailMemberPage", member);
            }
            return LocalRedirect("/members");
        }
        [HttpPost("delete/{id}")]
        public IActionResult DeleteMember([FromRoute] int id)
        {
            bool deleted = membersRepository.DeleteMember(id, ModelState);
            if (!deleted)
            {
                //Get Error
                return View("ErrorView", GetModelStateErrors());
            }
            return LocalRedirect("/members");
        }

        [HttpGet("search")]
        public IActionResult SearchMember(string? search)
        {
            if (search.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                List<Member> members = membersRepository.GetAllMembers();
                members = members.Where(x => x.Role.Equals("member", StringComparison.OrdinalIgnoreCase)).ToList();
                CombinedViewModel combinedModel = new CombinedViewModel(members, null);
                return PartialView("_TableContent", combinedModel);
            }
            else if (!search.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                List<Member> members = membersRepository.GetMemberByName(search);
                members = members.Where(x => x.Role.Equals("member", StringComparison.OrdinalIgnoreCase)).ToList();

                CombinedViewModel combinedModel = new CombinedViewModel(members, null);
                return PartialView("_TableContent", combinedModel);
            }
            //ERROR VIEW
            return View("ErrorView");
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
