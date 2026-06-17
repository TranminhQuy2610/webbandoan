namespace webbandoan.Models
{
    public class Food
    {
        public int FoodId { get; set; } 
        public string FoodName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string? Ingredients { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
    }
}
