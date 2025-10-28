namespace StudentApi.Models
{
    public class Student
    {
        public int Id { get; set; }           // primary key
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
