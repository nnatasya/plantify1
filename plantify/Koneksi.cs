using Npgsql;

class Koneksi
{
    public static NpgsqlConnection GetConn()
    {
        NpgsqlConnection conn = new NpgsqlConnection(
            "Host=localhost;Port=5432;Username=postgres;Password=230207;Database=plantifydb");

        return conn;
    }
}