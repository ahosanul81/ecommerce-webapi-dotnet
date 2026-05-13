public class CategoryReadDTO
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; } = string.Empty;
    // public DateTime createdAt { get; set; }
}