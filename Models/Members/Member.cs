using System.ComponentModel.DataAnnotations;
using System.Data;
using library_management_system.Models.Books;

namespace library_management_system.Models.Members
{
    public class Member
    {
        public int Id { get; set; }
        [Required, MinLength(2)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, Phone]
        public string PhoneNumber { get; set; }        
        public string PasswordHash { get; set; } = "member_no_login";
        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }

        // Navigation property for Entity Framework
        public virtual ICollection<Book> RentedBooks { get; set; } = new List<Book>();

        public Member(){}
        
        public Member(int id, string name, string email, string phone)
        {
            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phone;
            Role = "Member";
        }
        public Member(string name, string email, string phone, string role)
        {
            Id = 0;
            Name = name;
            Email = email;
            PhoneNumber = phone;
            Role = role;
        }
        public Member(int id, string name, string email, string phone, string role)
        {
            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phone;
            Role = role;
        }
    }
}
