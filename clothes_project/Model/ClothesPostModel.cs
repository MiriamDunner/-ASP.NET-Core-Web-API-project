using clothes_project.Core.model;
using System.ComponentModel.DataAnnotations;

namespace clothes_project.Model
{
    public class ClothesPostModel
    {
        public int code { get; set; }
        public int statusCloth { get; set; }
        public string nameCloth { get; set; }
    }
}