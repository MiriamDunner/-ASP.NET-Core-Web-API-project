using clothes_project.Model;
using System.ComponentModel.DataAnnotations;

namespace clothes_project.Core.model
{
    public class Turn
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public int status { get; set; }
        public string hour { get; set; }
        public DateTime date { get; set; }
        public List<Clothes> clothes { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
        
       
    }
}
