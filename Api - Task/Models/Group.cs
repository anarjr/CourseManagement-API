namespace Api___Task.Models
{

    public class Group
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime StartDate { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }

        public ICollection<Student> Students { get; set; }

    }

}
//test w,wn