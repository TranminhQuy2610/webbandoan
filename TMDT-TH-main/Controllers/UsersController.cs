using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webbandoan.Models;
using webbandoan.Repositories;
using webbandoan.DTOs;

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // POST /api/Users  (Đăng ký tài khoản mới)
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length < 3)
                return BadRequest(new { message = "Tên đăng nhập tối thiểu 3 ký tự!" });

            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
                return BadRequest(new { message = "Mật khẩu tối thiểu 6 ký tự!" });

            if (await _userRepository.UsernameExistsAsync(user.Username))
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại!" });

            // Hash password trước khi lưu
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            return Ok(new { message = "Đăng ký thành công! Hãy đăng nhập." });
        }

        // POST /api/Users/login  (Đăng nhập - nhận body JSON, không query string)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!" });

            // Tìm user theo username
            var user = await _userRepository.GetUserByUsernameAsync(dto.Username);
            if (user == null)
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });

            // Verify password với BCrypt
            bool passwordValid;
            try
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            }
            catch
            {
                // Fallback: so sánh plain text (tương thích ngược nếu DB cũ chưa hash)
                passwordValid = user.Password == dto.Password;
            }

            if (!passwordValid)
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });

            // Trả về DTO - KHÔNG bao gồm password
            var response = new UserResponseDto
            {
                UserID = user.UserID,
                Username = user.Username,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Username == "Admin" ? "Admin" : "Customer"
            };

            return Ok(response);
        }
        // POST /api/Users/ExternalLogin (Đăng ký/Đăng nhập nhanh qua MXH)
        [HttpPost("ExternalLogin")]
        public async Task<IActionResult> ExternalLogin([FromBody] ExternalLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token) || string.IsNullOrWhiteSpace(dto.Provider))
                return BadRequest(new { message = "Dữ liệu xác thực không hợp lệ!" });

            string tempUsername = "";
            
            // ==========================================================================
            // LUỒNG XỬ LÝ NHANH PHÙ HỢP CHO DỰ ÁN LAB/ĐỒ ÁN:
            // Lấy tạm 8 ký tự đầu của Token để tạo Tên đăng nhập duy nhất không trùng lặp.
            // (Nếu làm dự án thực tế, bạn sẽ dùng HttpClient để gọi lên Google/Facebook API giải mã Token lấy Email thực tế).
            // ==========================================================================
            string uniqueSuffix = dto.Token.Length > 8 ? dto.Token.Substring(0, 8) : dto.Token;
            tempUsername = $"{dto.Provider}_{uniqueSuffix}";

            // Kiểm tra xem tài khoản MXH này đã từng "Đăng ký tự động" trong DB máy bạn chưa
            var user = await _userRepository.GetUserByUsernameAsync(tempUsername);

            if (user == null)
            {
                // Nếu CHƯA CÓ: Tự động tạo mới một tài khoản (Đăng ký tự động)
                user = new User
                {
                    Username = tempUsername,
                    Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()), // Mật khẩu ngẫu nhiên bảo mật
                    Phone = "Chưa cập nhật",
                    Address = "Chưa cập nhật"
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();
            }

            // Trả về thông tin đăng nhập thành công cho Front-end (Khớp cấu hình hiển thị trên Navbar)
            return Ok(new
            {
                username = user.Username,
                message = "Xác thực tài khoản xã hội thành công!"
            });
        }
        // GET /api/Users/{id}  (Lấy hồ sơ cá nhân)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng!" });

            // Trả về DTO - KHÔNG chứa password
            return Ok(new UserResponseDto
            {
                UserID = user.UserID,
                Username = user.Username,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Username == "Admin" ? "Admin" : "Customer"
            });
        }

        // PUT /api/Users/{id}  (Cập nhật thông tin cá nhân)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] UserUpdateDto updateInfo)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng!" });

            if (!string.IsNullOrWhiteSpace(updateInfo.Phone))
                user.Phone = updateInfo.Phone;
            if (!string.IsNullOrWhiteSpace(updateInfo.Address))
                user.Address = updateInfo.Address;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            return Ok(new { message = "Cập nhật thông tin thành công!" });
        }
    }

    public class UserUpdateDto
    {
        public string? Address { get; set; }
        public string? Phone { get; set; }
    }
}