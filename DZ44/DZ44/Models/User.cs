using System.ComponentModel.DataAnnotations;

namespace UserListSite.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Position { get; set; }

        public int Age { get; set; }

        public decimal Salary { get; set; }
    }
}
