using System.ComponentModel.DataAnnotations; // BẮT BUỘC PHẢI CÓ DÒNG NÀY ĐỂ HẾT LỖI CS0246
using System.ComponentModel.DataAnnotations.Schema;

namespace webbandoan.Models
{
    public class FoodVariant
    {
        [Key] // Đã hợp lệ và sạch lỗi biên dịch
        public int VariantID { get; set; }
        
        public int FoodID { get; set; }
        public string VariantGroup { get; set; } = string.Empty;
        public string VariantName { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(10,2)")] // Đảm bảo định dạng tiền tệ đồng bộ với SQL Server
        public decimal ExtraPrice { get; set; }
        
        // Navigation property liên kết ngược về Food
        [ForeignKey("FoodID")]
        public Food? Food { get; set; }
    }
}