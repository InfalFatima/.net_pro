using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using WebApplication1.Model;
using WebApplication1.DAL;

namespace TodoMiddlewareApi.Controllers;

[ApiController]
[Route("api/todo")]
public class TodoController : ControllerBase
{
  [HttpGet]
  public ActionResult<List<TodoItem>> GetTodoItems()
  {
    List<TodoItem> items = new();

    using var conn = Database.GetConnection();
    string query = "SELECT Id, Name, IsComplete, Secret FROM TodoItems";
    using var cmd = new SqliteCommand(query, conn);
    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
      items.Add(new TodoItem
      {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        IsComplete = reader.GetInt32(2) == 1,
        Secret = reader.IsDBNull(3) ? null : reader.GetString(3)
      });
    }

    return items;
  }

  [HttpGet("{id}")]
  public ActionResult<TodoItem> GetTodoItem(int id)
  {
    using var conn = Database.GetConnection();
    using var cmd = conn.CreateCommand();

    cmd.CommandText =
    @"SELECT Id, Name, IsComplete, Secret FROM TodoItems WHERE Id = $id";

    cmd.Parameters.AddWithValue("$id", id);

    using var reader = cmd.ExecuteReader();

    if (!reader.Read())
      return NotFound();

    return new TodoItem
    {
      Id = reader.GetInt32(0),
      Name = reader.GetString(1),
      IsComplete = reader.GetBoolean(2),
      Secret = reader.IsDBNull(3) ? null : reader.GetString(3)
    };
  }

  [HttpPost]
  public ActionResult<int> PostTodoItem(TodoItem item)
  {
    using var conn = Database.GetConnection();
    using var cmd = conn.CreateCommand();

    cmd.CommandText =
    @"INSERT INTO TodoItems (Name, IsComplete, Secret)
          VALUES ($name, $isComplete, $secret)";

    cmd.Parameters.AddWithValue("$name", item.Name);
    cmd.Parameters.AddWithValue("$isComplete", item.IsComplete ? 1 : 0);
    cmd.Parameters.AddWithValue("$secret", item.Secret);

    int result = cmd.ExecuteNonQuery();
    return result;
  }

  [HttpPut("{id}")]
  public IActionResult PutTodoItem(int id, TodoItem item)
  {
    if (id != item.Id)
      return BadRequest();

    using var conn = Database.GetConnection();
    using var cmd = conn.CreateCommand();

    cmd.CommandText =
    @"UPDATE TodoItems
          SET Name=$name, IsComplete=$isComplete, Secret=$secret
          WHERE Id=$id";

    cmd.Parameters.AddWithValue("$id", item.Id);
    cmd.Parameters.AddWithValue("$name", item.Name);
    cmd.Parameters.AddWithValue("$isComplete", item.IsComplete ? 1 : 0);
    cmd.Parameters.AddWithValue("$secret", item.Secret);

    int rows = cmd.ExecuteNonQuery();

    if (rows == 0)
      return NotFound();

    return NoContent();
  }
}
