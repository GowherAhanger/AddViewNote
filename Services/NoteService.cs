using AddViewNote.Data;
using MySql.Data.MySqlClient;

namespace AddViewNote.Services;

public class NoteService
{
    DbConnection db = new DbConnection();

    public void AddNote(string text)
    {
        using MySqlConnection con = db.GetConnection();

        con.Open();

        string query = "INSERT INTO notes(text) VALUES(@text)";

        MySqlCommand cmd = new MySqlCommand(query, con);

        cmd.Parameters.AddWithValue("@text", text);

        cmd.ExecuteNonQuery();

        Console.WriteLine("Note added successfully");
    }

    public void ViewNotes()
    {
        using MySqlConnection con = db.GetConnection();

        con.Open();

        string query = "SELECT * FROM notes";

        MySqlCommand cmd = new MySqlCommand(query, con);

        MySqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"{reader["id"]} - {reader["text"]}");
        }
    }
}