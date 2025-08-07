using library_management_system.Models.Members;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace library_management_system.Models.Books
{
    public class Book
    {
        public int Id { set; get; }
        [Required, MaxLength(50), MinLength(2)]
        public string Name { set; get; }
        [Required, MaxLength(50),MinLength(2)]
        public string Author { set; get; }
        [Required, MaxLength(50), MinLength(2)]
        public string Genre { set; get; }
        [Range(0,int.MaxValue)]
        public int Pages { set; get; }
        [Required, MaxLength(300)]
        public string Description { set; get; }

        [ForeignKey("Member")]
        public int? rentedby { set; get; }

        // Navigation property for Entity Framework
        public virtual Member Member { get; set; }

        public Book(int id, string name, string author, string genre, int pages)
        {
            this.Id = id;
            this.Name = name;
            this.Author = author;
            this.Genre = genre;
            this.Pages = pages;
            this.rentedby = null;
        }
        public Book() { }

    }

   
}
