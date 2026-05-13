using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
// add service to the controller 
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapControllers();
app.Run();



// User---
// Category -> product
// Order