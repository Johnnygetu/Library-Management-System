using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace library_management_system.Models.Members
{
    public interface IMembersRepository
    {
        bool AddMember(Member member, ModelStateDictionary modelState);
        bool DeleteMember(int id, ModelStateDictionary modelState);
        bool EditMember(Member member, ModelStateDictionary modelState);
        List<Member> GetAllMembers();
        Member GetMember(int? id, ModelStateDictionary modelState);
        Member GetMemberByEmail(string email);
        List<Member> GetMemberByName(string name);
    }
}