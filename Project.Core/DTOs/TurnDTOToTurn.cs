using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.DTOs
{
    public class TurnDTOToTurn
    {
        public int id { get; set; }
        public string name { get; set; }
        public int status { get; set; }
        public string hour { get; set; }
        public DateTime date { get; set; }
        public List<ClothesDTOToCoustomer> clothes { get; set; }

    }
}
