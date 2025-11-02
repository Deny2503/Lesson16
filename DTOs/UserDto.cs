namespace Lesson16.DTOs
{
    public class UserDto
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public AddressDto? Address { get; set; }
        public List<string>? Roles { get; set; }
    }
}
