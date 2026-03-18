namespace TeamTaskManagementSystem.DTOs
{
    public class LoginDto
    {
        public string Email { get; set; } // Додали Email замість UserName
        public string Password { get; set; }
    }
}