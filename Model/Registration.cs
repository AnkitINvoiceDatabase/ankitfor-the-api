namespace MyFlutterAPI.Model
{
    public class Registration
    {
        public int? Id { get; set; } = 0;
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string PasswordHash { get; set; }
        public string? OTP { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
