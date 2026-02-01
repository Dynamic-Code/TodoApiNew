using Microsoft.EntityFrameworkCore;
using TodoApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDb>(opt => opt.UseInMemoryDatabase("TodoList"));


var app = builder.Build();

app.MapGet("/todoitems/", async(TodoDb db) =>
    await db.Todos.ToListAsync() );

app.MapGet("/todoitems/{id}", async (int id, TodoDb db) => 
    await db.Todos.FindAsync(id));

app.MapPost("/todoitems", async (Todoitem todo, TodoDb db) =>
{
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todoiteams/{todo.Id}", todo);
});

app.MapPut("/todoitems/{id}", async(int id, Todoitem inputTodo ,TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if(todo == null) return Results.NotFound();
    todo.Name = inputTodo.Name;
    todo.isComplete = inputTodo.isComplete;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/todoitems/{id}", async (int id, TodoDb db) =>
{
    if(await db.Todos.FindAsync(id) is Todoitem todo)
    {
        db.Todos.Remove(todo);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
    return Results.NotFound();
});


app.Run();
