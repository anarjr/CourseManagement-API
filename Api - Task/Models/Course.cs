using System.Text.RegularExpressions;

namespace Api___Task.Models
{

    public class Course
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public int TeacherId { get; set; }

        public Teacher Teacher { get; set; }

        public ICollection<Group> Groups { get; set; }
    }

}
