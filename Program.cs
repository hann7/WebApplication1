using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;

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
app.MapGet("/items", async (AppDbContext db) =>
{
  return await db.Items.ToListAsync();
}).WithName("GetAllItems");

// Get a specific item by ID
app.MapGet("/items/{id:int}", async (AppDbContext db, int id) =>
{
  var item = await db.Items.FindAsync(id);
  return item is not null ? Results.Ok(item) : Results.NotFound();
}).WithName("GetItemById");

// Add a new item
app.MapPost("/items", async (AppDbContext db, Item item) =>
{
  db.Items.Add(item);
  await db.SaveChangesAsync();
  return Results.Created($"/items/{item.ItemId}", item);
}).WithName("AddItem");

// Update an existing item
app.MapPut("/items/{id:int}", async (AppDbContext db, int id, Item updatedItem) =>
{
  var item = await db.Items.FindAsync(id);
  if (item == null) return Results.NotFound();

  item.ItemName = updatedItem.ItemName;
  await db.SaveChangesAsync();
  return Results.Ok(item);
}).WithName("UpdateItem");

// Delete an item
app.MapDelete("/items/{id:int}", async (AppDbContext db, int id) =>
{
  var item = await db.Items.FindAsync(id);
  if (item == null) return Results.NotFound();

  db.Items.Remove(item);
  await db.SaveChangesAsync();
  return Results.Ok(item);
}).WithName("DeleteItem");


app.Run();