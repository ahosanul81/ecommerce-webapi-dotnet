var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/hello", () =>
{
    var html = @"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Colorful Page</title>
        <style>
            body{
                margin:0;
                height:100vh;
                display:flex;
                justify-content:center;
                align-items:center;
                font-family:Arial, sans-serif;
                background: linear-gradient(135deg, #ff6b6b, #6c5ce7, #00cec9);
                overflow:hidden;
            }

            .card{
                background: rgba(255,255,255,0.15);
                backdrop-filter: blur(10px);
                padding:40px;
                border-radius:25px;
                text-align:center;
                color:white;
                box-shadow:0 8px 25px rgba(0,0,0,0.3);
                animation: float 3s ease-in-out infinite;
            }

            h1{
                font-size:60px;
                margin-bottom:10px;
            }

            p{
                font-size:20px;
                opacity:0.9;
            }

            button{
                margin-top:20px;
                padding:12px 25px;
                border:none;
                border-radius:30px;
                background:white;
                color:#6c5ce7;
                font-size:18px;
                cursor:pointer;
                transition:0.3s;
            }

            button:hover{
                transform:scale(1.1);
                background:#ffeaa7;
            }

            @keyframes float{
                0%{
                    transform:translateY(0px);
                }
                50%{
                    transform:translateY(-10px);
                }
                100%{
                    transform:translateY(0px);
                }
            }
        </style>
    </head>

    <body>
        <div class='card'>
            <h1>🌈 Hello World</h1>
            <p>Welcome to ASP.NET Core Minimal API</p>
            <button onclick='showMessage()'>Click Me</button>
        </div>

        <script>
            function showMessage(){
                alert('Welcome Ahosanul 🚀');
            }
        </script>
    </body>
    </html>";

    return Results.Content(html, "text/html");
});

List<Category> categories = new List<Category>();
app.MapGet("/api/categories", () =>
{
    return Results.Ok(categories);
});
app.MapPost("/api/categories", () =>
{
    var newCategory = new Category
    {
        // CategoryId = Guid.NewGuid(),
        CategoryId = Guid.Parse("8a7a533b-72ab-4465-bc2f-8804e3632355"),
        Name = "Electronics",
        Description = "All electronic products",
        createdAt = DateTime.UtcNow
    };
    categories.Add(newCategory);
    return Results.Created($"/api/categories/{newCategory.CategoryId}", newCategory);
});
app.MapDelete("/api/categories", () =>
{
    var isExistCategory = categories.FirstOrDefault(c => c.CategoryId == Guid.Parse("8a7a533b-72ab-4465-bc2f-8804e3632355"));
    if (isExistCategory == null)
    {
        return Results.NotFound("No product found");
    }
    categories.Remove(isExistCategory);
    return Results.NoContent();
});
app.Run();

public record Category
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime createdAt { get; set; }
    // public Decimal Price{get; set;}
    // public int StockQuantity{get; set;}
    // public string CategoryName{get; set;}
    // public string Name{get; set;}
};

// User---
// Category -> product
// Order