namespace Api___Task.Models
{

    public class Teacher
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

}
