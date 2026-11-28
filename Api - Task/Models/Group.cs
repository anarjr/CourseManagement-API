namespace Api___Task.Models
{

    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }

}
//test w,wn