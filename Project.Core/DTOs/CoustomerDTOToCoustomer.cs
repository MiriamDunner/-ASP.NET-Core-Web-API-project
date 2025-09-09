using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.DTOs
{
    public class CoustomerDTOToCoustomer
    {
        public string Id { get; set; }
        public string Name { get; set; } 
        public string Address { get; set; }
        public string Phone { get; set; }
        public List<ClothesDTOToCoustomer> clothes { get; set; }

    }
}
