namespace webbandoan.DTOs
{
    public class ExternalLoginDto
    {
        public string Provider { get; set; } = string.Empty; // "Google" hoặc "Facebook"
        public string Token { get; set; } = string.Empty;    // Chuỗi mã bảo mật từ bên thứ 3 cấp
    }
}