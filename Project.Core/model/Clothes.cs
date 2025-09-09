using System.ComponentModel.DataAnnotations;

namespace clothes_project.Core.model
{
    public class Clothes
    {
        [Key]
        public int code { get; set; } 
        public int statusCloth { get; set; }
        public string nameCloth { get; set; }
        public Clothes clothes { get; set; }
        public List<Clothes> clothesList { get; set; }
        
        

    }
}

