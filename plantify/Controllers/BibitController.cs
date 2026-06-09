using Npgsql;
using System.Data;

namespace plantify.Controllers
{
    public class BibitController
    {
        public DataTable GetAllBibit()
        {
            NpgsqlConnection conn = Koneksi.GetConn();

            conn.Open();

            string query =
                "SELECT * FROM bibit ORDER BY id_bibit ASC";

            NpgsqlDataAdapter da =
                new NpgsqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            conn.Close();

            return dt;
        }
        public void TambahBibit(
            string nama,
            string jenis,
            int harga,
            int stok,
            string deskripsi,
            string gambar,
            string status)
            {
                NpgsqlConnection conn = Koneksi.GetConn();

                conn.Open();

                string query = @"INSERT INTO bibit
                                (nama_bibit, jenis_bibit, harga, stok, deskripsi, gambar, status_stok)
                                VALUES
                                (@nama, @jenis, @harga, @stok, @desk, @gambar, @status)";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@jenis", jenis);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);
                cmd.Parameters.AddWithValue("@desk", deskripsi);
                cmd.Parameters.AddWithValue("@gambar", gambar);
                cmd.Parameters.AddWithValue("@status", status);

                cmd.ExecuteNonQuery();

                conn.Close();
            }
        public void EditBibit(
            int id,
            string nama,
            string jenis,
            int harga,
            int stok,
            string deskripsi,
            string gambar)
            {
                NpgsqlConnection conn = Koneksi.GetConn();

                conn.Open();

                string query = @"UPDATE bibit
                                SET
                                nama_bibit=@nama,
                                jenis_bibit=@jenis,
                                harga=@harga,
                                stok=@stok,
                                deskripsi=@desk,
                                gambar=@gambar
                                WHERE id_bibit=@id";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@jenis", jenis);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);
                cmd.Parameters.AddWithValue("@desk", deskripsi);
                cmd.Parameters.AddWithValue("@gambar", gambar);

                cmd.ExecuteNonQuery();

                conn.Close();
            }
        public void HapusBibit(int id)
        {
            NpgsqlConnection conn = Koneksi.GetConn();

            conn.Open();

            string query =
                "DELETE FROM bibit WHERE id_bibit=@id";

            NpgsqlCommand cmd =
                new NpgsqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public DataTable SearchBibit(string keyword)
        {
            NpgsqlConnection conn = Koneksi.GetConn();

            conn.Open();

            string query = @"SELECT * FROM bibit
                     WHERE nama_bibit ILIKE @search
                     OR jenis_bibit ILIKE @search
                     OR CAST(harga AS TEXT) ILIKE @search";

            NpgsqlDataAdapter da =
                new NpgsqlDataAdapter(query, conn);

            da.SelectCommand.Parameters.AddWithValue(
                "@search",
                "%" + keyword + "%");

            DataTable dt = new DataTable();

            da.Fill(dt);

            conn.Close();

            return dt;
        }
    }
}