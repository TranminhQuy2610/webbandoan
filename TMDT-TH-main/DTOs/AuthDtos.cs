namespace webbandoan.DTOs
{
    /// <summary>
    /// DTO nhận username và password từ body request khi đăng nhập.
    /// Tránh truyền thông tin nhạy cảm qua query string.
    /// </summary>
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO trả về thông tin user sau khi đăng nhập - KHÔNG chứa Password.
    /// </summary>
    public class UserResponseDto
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string Role { get; set; } = "Customer";
    }

    /// <summary>
    /// DTO dùng khi đăng nhập shipper kèm mã nội bộ.
    /// </summary>
    public class ShipperLoginDto
    {
        public string AdminCode { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
