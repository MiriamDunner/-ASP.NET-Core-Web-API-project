using clothes_project.Core.model;
using System.ComponentModel.DataAnnotations;

namespace clothes_project.Model
{
    public class CoustomerPostModel 
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

    }
}
