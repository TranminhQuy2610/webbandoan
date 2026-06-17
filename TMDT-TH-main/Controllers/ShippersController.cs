using Microsoft.AspNetCore.Mvc;
using webbandoan.Repositories;

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippersController : ControllerBase
    {
        private readonly IShipperRepository _shipperRepo;

        public ShippersController(IShipperRepository shipperRepo)
        {
            _shipperRepo = shipperRepo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] ShipperLoginDto dto)
        {
            var shipper = await _shipperRepo.LoginAsync(dto.Phone, dto.Password);
            if (shipper == null) return Unauthorized(new { message = "Sai SĐT hoặc mật khẩu, hoặc tài khoản đã khóa!" });

            return Ok(new
            {
                message = "Đăng nhập thành công",
                shipperId = shipper.ShipperID,
                fullName = shipper.FullName,
                role = "Shipper"
            });
        }
    }

    public class ShipperLoginDto
    {
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
