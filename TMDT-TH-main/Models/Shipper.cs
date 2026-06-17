namespace webbandoan.Models
{
    public class Shipper
    {
        public int ShipperID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string? UsedAdminCode { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
