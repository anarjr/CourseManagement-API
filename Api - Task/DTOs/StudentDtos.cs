namespace Api___Task.DTOs
{
    public class StudentCreateDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public int GroupId { get; set; }
    }

    public class StudentGetDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public int GroupId { get; set; }
    }
}