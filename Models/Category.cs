public class Category
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; } = string.Empty;
    public DateTime createdAt { get; set; }
    // public Decimal Price{get; set;}
    // public int StockQuantity{get; set;}
    // public string CategoryName{get; set;}
    // public string Name{get; set;}
};