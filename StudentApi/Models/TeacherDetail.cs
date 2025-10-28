namespace StudentApi.Models
{
    public class TeacherDetail
    {
        public int Id { get; set; }  // Primary Key
        public string? Name { get; set; }
        public string? Subject { get; set; }
        public string? Email { get; set; }
        public int Experience { get; set; } // in years
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
