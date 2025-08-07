using library_management_system.Models.Members;
using library_management_system.Models.Books;
namespace library_management_system.Models
{
    public class CombinedViewModel
    {
        public List<Member> members { set; get; }
        public List<Book> books { set; get; }

        public CombinedViewModel(List<Member> members, List<Book> books)
        {
            this.members = members;
            this.books = books;
        }
    }
}
