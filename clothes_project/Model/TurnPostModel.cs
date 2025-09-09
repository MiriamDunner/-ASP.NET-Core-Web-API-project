using clothes_project.Core.model;
using System.ComponentModel.DataAnnotations;

namespace clothes_project.Model
{
    public class TurnPostModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public int status { get; set; }
        public string hour { get; set; }
        public DateTime date { get; set; }
    }
}
