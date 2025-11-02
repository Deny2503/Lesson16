namespace Lesson16.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public Address? Address { get; set; }
        public List<Role> Roles { get; set; } = new();
    }
}
