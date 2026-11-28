namespace Api___Task.DTOs
{
    public class CourseCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TeacherId { get; set; }
    }

    public class CourseGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TeacherId { get; set; }
    }
}