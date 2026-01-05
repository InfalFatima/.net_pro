using Microsoft.Data.Sqlite;
namespace WebApplication1.DAL;

public class Database
{

  public static SqliteConnection GetConnection()
  {
    var conn = new SqliteConnection("Data Source = todo.db");
    conn.Open();
    return conn;
  }
}
