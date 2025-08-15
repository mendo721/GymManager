using System;
using System.Data.SQLite;

class Program
{
    static void Main()
    {
        using var conn = new SQLiteConnection("Data Source=gym.db;Version=3;");
        conn.Open();
        Console.WriteLine("Conexión a SQLite OK!");
    }
}
