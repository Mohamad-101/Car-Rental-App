namespace CarRentalApp
{
    public class User
    {
        public User(string v1, string v2)
        {
        }

        public string Username { get; set; }
        public string Password { get; set; }  // Consider hashing for security
        public string Email { get; set; }
    }
}
