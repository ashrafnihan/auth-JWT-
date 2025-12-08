namespace JwtAuthDemo.Models
{
    public class User
    {
        public int Id { set; get; }
        public string Username { set; get; } = "";
        public string PasswordHash { set; get; } = "";
        public string Role { set; get; } = "User";


    }
}
