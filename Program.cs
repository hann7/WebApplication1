using Microsoft.EntityFrameworkCore;
using MyApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();


// Get all items
app.MapGet("/items", () =>
{
  string message = "Hello World!";
  return message;
}).WithName("GetAllItems");

// Get a specific item by ID
app.MapGet("/items/{id:int}", (int id) =>
{
  return $"You requested item with ID: {id}";
}).WithName("GetItemById");

// Add a new item
app.MapPost("/items", (string message) =>
{
  return message;
}).WithName("AddItem");

// Update an existing item
app.MapPut("/items/{id:int}", (int id, string newValue) =>
{
  return $"Updated item with ID: {id} to new value: {newValue}";
}).WithName("UpdateItem");

// Delete an item
app.MapDelete("/items/{id:int}", (int id) =>
{
  return $"Deleted item with ID: {id}";
}).WithName("DeleteItem");


app.Run();

