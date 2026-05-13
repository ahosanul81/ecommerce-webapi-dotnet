using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private static List<Category> categories = new List<Category>();
    // GET : api/categories => Read categories
    [HttpGet]
    public IActionResult GetCategories([FromQuery] string? searchValue)
    {
        // if (searchValue != null)
        // {
        //     var searchCat = categories.Where(c => !String.IsNullOrEmpty(c.Name) && c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase)).ToList();
        //     return Ok(searchCat);
        // }
        var categoryList = categories.Select(c => new CategoryReadDTO
        {
            CategoryId = c.CategoryId,
            Description = c.Description,
            Name = c.Name,
            // createdAt = c.createdAt
        });
        return Ok(categoryList);
    }
    // POST : api/categories => POST categories
    [HttpPost]
    public IActionResult CreateCategory([FromBody] CategoryCreateDTO categoryData)
    {
        if (string.IsNullOrEmpty(categoryData.Name))
        {
            return BadRequest("Name field is required, can not be empty");
        }
        var newCategory = new Category
        {
            CategoryId = Guid.NewGuid(),
            // CategoryId = Guid.Parse("8a7a533b-72ab-4465-bc2f-8804e3632355"),
            Name = categoryData.Name,
            Description = categoryData.Description,
            createdAt = DateTime.UtcNow
        };
        categories.Add(newCategory);
        return Created($"api/categories/{newCategory.CategoryId}", newCategory);
    }

    // PUT : api/categories => PUT categories
    [HttpPut("{categoryId:guid}")]
    public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDTO categoryData)
    {
        if (categoryData == null)
        {
            return BadRequest("Category data not found");
        }
        var foundCategory = categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (foundCategory == null)
        {
            return NotFound("No category found");
        }
        foundCategory.Name = categoryData.Name ?? foundCategory.Name;
        foundCategory.Description = categoryData.Description ?? foundCategory.Description;
        return Created($"api/categories/{categoryId}", foundCategory);
    }
    // DELETE : api/categories => DELETE categories
    [HttpDelete("{categoryId:guid}")]
    public IActionResult DeleteCategoryById(Guid categoryId)
    {
        var isExistCategory = categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (isExistCategory == null)
        {
            return NotFound("No product found");
        }
        categories.Remove(isExistCategory);
        return NoContent();
    }
}