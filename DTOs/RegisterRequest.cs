namespace JwtAuthDemo.DTOs
{
    public class RegisterRequest
    {
        public string Username { set; get; } = "";
        public string Password { set; get; } = "";
        public string Role { set; get; } = "User";
    }
}
