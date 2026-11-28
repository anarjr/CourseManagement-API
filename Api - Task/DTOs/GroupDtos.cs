namespace Api___Task.DTOs
{
    public class GroupCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
    }

    public class GroupGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
    }
}