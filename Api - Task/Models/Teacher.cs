namespace Api___Task.Models
{

    public class Teacher
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public ICollection<Course> Courses { get; set; }
    }

}
