using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace StockBook
{
    static class DataAccess
    {
        static string connection =
            ConfigurationManager.ConnectionStrings["StockBook"].ConnectionString;

        // SELECT returns rows for the login check or product grid.
        public static DataTable Read(string sql, params SqlParameter[] values)
        {
            using (SqlConnection con = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(values);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // INSERT, UPDATE and DELETE return the number of rows changed.
        public static int Execute(string sql, params SqlParameter[] values)
        {
            using (SqlConnection con = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(values);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        static byte[] Hash(string password, byte[] salt)
        {
            using (var key = new Rfc2898DeriveBytes(password, salt, 600000,
                                                   HashAlgorithmName.SHA256))
            {
                return key.GetBytes(32);
            }
        }

        public static void Register(string name, string password)
        {
            byte[] salt = new byte[16];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }
            Execute("INSERT INTO dbo.Users (Username, Salt, PasswordHash) " +
                    "VALUES (@name, @salt, @hash)",
                    new SqlParameter("@name", name),
                    new SqlParameter("@salt", salt),
                    new SqlParameter("@hash", Hash(password, salt)));
        }

        public static bool LoginValid(string name, string password)
        {
            DataTable users = Read(
                "SELECT Salt, PasswordHash FROM dbo.Users WHERE Username = @name",
                new SqlParameter("@name", name));
            if (users.Rows.Count == 0) return false;

            DataRow user = users.Rows[0];
            byte[] expected = (byte[])user["PasswordHash"];
            byte[] actual = Hash(password, (byte[])user["Salt"]);
            int difference = 0;
            for (int i = 0; i < expected.Length; i++)
                difference |= expected[i] ^ actual[i];
            return difference == 0;
        }
    }
}
