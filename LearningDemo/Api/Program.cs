var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// In-memory "database" - resets every time the API restarts.
var todos = new List<Todo>
{
    new(1, "Learn Angular components", false),
    new(2, "Learn .NET minimal APIs", false),
};
var nextId = 3;

var api = app.MapGroup("/api/todos");

api.MapGet("/", () => todos);

api.MapPost("/", (CreateTodo input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
        return Results.BadRequest("Title is required.");

    var todo = new Todo(nextId++, input.Title.Trim(), false);
    todos.Add(todo);
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

api.MapPut("/{id:int}/toggle", (int id) =>
{
    var index = todos.FindIndex(t => t.Id == id);
    if (index < 0) return Results.NotFound();

    todos[index] = todos[index] with { Done = !todos[index].Done };
    return Results.Ok(todos[index]);
});

api.MapDelete("/{id:int}", (int id) =>
    todos.RemoveAll(t => t.Id == id) > 0 ? Results.NoContent() : Results.NotFound());

app.Run();

record Todo(int Id, string Title, bool Done);
record CreateTodo(string Title);
