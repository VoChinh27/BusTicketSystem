namespace BusTicket.Services.CustomerService.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }

        // Thêm cột Role (Mặc định là User)
        public string Role { get; set; } = "User";
    }
}