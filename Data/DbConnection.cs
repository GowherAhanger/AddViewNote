using MySql.Data.MySqlClient;

namespace AddViewNote.Data;

public class DbConnection
{
    private string connectionString =
        "server=localhost;user=gowher;password=gowher@95;database=NotesDB";

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}