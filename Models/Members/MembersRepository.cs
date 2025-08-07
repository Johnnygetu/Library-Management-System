using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace library_management_system.Models.Members
{
    public class MembersRepository : IMembersRepository
    {
        public List<Member> members = new List<Member>
        {
            new Member(1,"Yishak Hailu", "yishak.110402@gmail.com", "0956023021", "Admin"),
            new Member(2,"Yohannes Hailu", "johnny@gmail.com", "0906744603", "Member"),
            new Member(3,"Tsinat Getahun", "tsinat@gmail.com", "0977452590", "Member"),
        };

        public bool AddMember(Member member, ModelStateDictionary modelState)
        {
            if (member is null)
            {
                modelState.AddModelError("", "Invalid Member Data");
                return false;
            }
            int maxId;
            if (members.Count == 0)
            {
                maxId = 1;
            }
            else
            {
                maxId = members.Max(x => x.Id);
            }
            member.Id = maxId + 1;
            members.Add(member);
            return true;
        }
        public List<Member> GetAllMembers()
        {
            var memberWithoutAdmin = members.Where(x => !x.Role.Equals("admin", StringComparison.OrdinalIgnoreCase)).ToList();
            return memberWithoutAdmin;
        }
        public Member GetMember(int? id, ModelStateDictionary modelState)
        {
            if (!id.HasValue)
            {
                modelState.AddModelError("", "Invalid Id");
                return null;
            }
            Member member = members.FirstOrDefault(x => x.Id == id);
            if (member is null)
            {
                modelState.AddModelError("", $"No Member with the ID {id}");
            }
            return member;
        }
        public Member GetMemberByEmail(string email)
        {
            var member = members.FirstOrDefault(x => x.Email == email);
            return member;
        }

        public List<Member> GetMemberByName(string name)
        {
            var member = GetAllMembers().Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            return member;
        }

        public bool EditMember(Member member, ModelStateDictionary modelState)
        {
            if (member is null)
            {
                modelState.AddModelError("", "Invalid member data provided");
                return false;
            }
            Member wantedMember = members.FirstOrDefault(x => x.Id == member.Id);
            if (wantedMember is null)
            {
                modelState.AddModelError("", "Failed to get member");
                return false;
            }
            wantedMember.Name = string.IsNullOrWhiteSpace(member.Name) ? wantedMember.Name : member.Name;
            wantedMember.Email = string.IsNullOrWhiteSpace(member.Email) ? wantedMember.Email : member.Email;
            wantedMember.PhoneNumber = string.IsNullOrWhiteSpace(member.PhoneNumber) ? wantedMember.PhoneNumber : member.PhoneNumber;

            return true;
        }
        public bool DeleteMember(int id, ModelStateDictionary modelState)
        {
            Member wantedMember = members.FirstOrDefault(x => x.Id == id);
            if (wantedMember is null)
            {
                modelState.AddModelError("", "Invalid Id Provided");
                return false;
            }
            members.Remove(wantedMember);
            return true;
        }
    }
}
