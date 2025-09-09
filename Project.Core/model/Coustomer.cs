using System.ComponentModel.DataAnnotations;
using clothes_project.Model;
namespace clothes_project.Core.model
{
    public class Coustomer
    {
        [Key]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public List<Clothes> clothes { get; set; }
        public int UserId { get; set; }
        public User user { get; set; } 

    }
}
