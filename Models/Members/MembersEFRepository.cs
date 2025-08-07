using library_management_system.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace library_management_system.Models.Members
{
    public class MembersEFRepository : IMembersRepository
    {
        private readonly ApplicationDbContext _context;

        public MembersEFRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool AddMember(Member member, ModelStateDictionary modelState)
        {
            if (member is null)
            {
                modelState.AddModelError("", "Invalid Member Data");
                return false;
            }

            try
            {
                // Don't set the ID manually - let the database handle it
                member.Id = 0; // Reset to 0 so EF will generate a new ID
                _context.members.Add(member);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                modelState.AddModelError("", $"Failed to add member: {ex.Message}");
                return false;
            }
        }

        public List<Member> GetAllMembers()
        {
            try
            {
                List<Member> filteredMembers = _context.members.ToList();
                return filteredMembers;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllMembers: {ex.Message}");
                return new List<Member>();
            }
        }

        public Member GetMember(int? id, ModelStateDictionary modelState)
        {
            if (!id.HasValue)
            {
                modelState.AddModelError("", "Invalid Id");
                return null;
            }

            try
            {
                Member member = _context.members.FirstOrDefault(x => x.Id == id);
                if (member is null)
                {
                    modelState.AddModelError("", $"No Member with the ID {id}");
                }
                return member;
            }
            catch (Exception ex)
            {
                modelState.AddModelError("", $"Error retrieving member: {ex.Message}");
                return null;
            }
        }

        public Member GetMemberByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            try
            {
                return _context.members.FirstOrDefault(x => x.Email == email);
            }
            catch
            {
                return null;
            }
        }

        public List<Member> GetMemberByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Member>();

            try
            {
                return GetAllMembers()
                    .Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch
            {
                return new List<Member>();
            }
        }

        public bool EditMember(Member member, ModelStateDictionary modelState)
        {
            if (member is null)
            {
                modelState.AddModelError("", "Invalid member data provided");
                return false;
            }

            try
            {
                Member wantedMember = _context.members.FirstOrDefault(x => x.Id == member.Id);
                if (wantedMember is null)
                {
                    modelState.AddModelError("", "Failed to get member");
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(member.PasswordHash))
                {
                    string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(member.PasswordHash);
                    wantedMember.PasswordHash = newHashedPassword;
                }

                wantedMember.Name = string.IsNullOrWhiteSpace(member.Name) ? wantedMember.Name : member.Name;
                wantedMember.Email = string.IsNullOrWhiteSpace(member.Email) ? wantedMember.Email : member.Email;
                wantedMember.PhoneNumber = string.IsNullOrWhiteSpace(member.PhoneNumber) ? wantedMember.PhoneNumber : member.PhoneNumber;
                //wantedMember.PasswordHash = string.IsNullOrWhiteSpace(member.PasswordHash) ? wantedMember.PasswordHash : member.PasswordHash;
                wantedMember.Role = string.IsNullOrWhiteSpace(member.Role) ? wantedMember.Role : member.Role;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                modelState.AddModelError("", $"Failed to update member: {ex.Message}");
                return false;
            }
        }

        public bool DeleteMember(int id, ModelStateDictionary modelState)
        {
            try
            {
                Member wantedMember = _context.members.FirstOrDefault(x => x.Id == id);
                
                if (wantedMember is null)
                {
                    modelState.AddModelError("", "Invalid Id Provided");
                    return false;
                }
                bool checkRentedBooks = _context.books.Any(x => x.rentedby == wantedMember.Id);
                if (checkRentedBooks)
                {
                    modelState.AddModelError("", "You have to return all books rented by this member in order to cancel their membership");
                    return false;
                }

                _context.members.Remove(wantedMember);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                modelState.AddModelError("", $"Failed to delete member: {ex.Message}");
                return false;
            }
        }
    }
} 