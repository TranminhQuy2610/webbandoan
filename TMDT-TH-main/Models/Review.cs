namespace webbandoan.Models
{
    public class Review
    {
        public int ReviewID { get; set; }
        public int FoodID { get; set; }
        public int UserID { get; set; }
        public string? Content { get; set; }
        public int Rating { get; set; } // Số sao (1-5)
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        
        public virtual User? User { get; set; }
    }
}
