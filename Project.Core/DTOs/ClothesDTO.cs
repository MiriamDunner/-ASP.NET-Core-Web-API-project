using clothes_project.Core.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.DTOs
{
    public class ClothesDTO
    {
        public int code { get; set; }
        public int statusCloth { get; set; }
        public string nameCloth { get; set; }
        public ClothesDTO clothes { get; set; }
        public List<ClothesDTO> clothesList { get; set; }

    }
}
