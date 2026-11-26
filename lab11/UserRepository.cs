using System;
using Npgsql;
using NpgsqlTypes;

namespace Lab11
{
    public class UserRepository
    {
        public User Authenticate(string login, string password)
        {
            const string sql = "SELECT Id, Login, PasswordHash, Salt, Role, FullName, IsActive FROM Users WHERE Login = @Login";
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Login", NpgsqlDbType.Varchar, 50).Value = login;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    if (!r.GetBoolean(6)) return null;
                    string salt = r.GetString(3);
                    string hash = r.GetString(2);
                    if (!PasswordHelper.Verify(password, salt, hash)) return null;
                    return new User
                    {
                        Id = r.GetInt32(0),
                        Login = r.GetString(1),
                        Role = (UserRole)Enum.Parse(typeof(UserRole), r.GetString(4)),
                        FullName = r.IsDBNull(5) ? null : r.GetString(5)
                    };
                }
            }
        }

        public void EnsureSeedUsers()
        {
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM Users", conn))
                {
                    if (Convert.ToInt64(cmd.ExecuteScalar()) > 0) return;
                }
                AddUser(conn, "admin", "Admin#2026", "Admin", "Администратор");
                AddUser(conn, "manager", "Manager#2026", "Manager", "Менеджер");
                AddUser(conn, "operator", "Operator#2026", "Operator", "Оператор");
            }
        }

        private void AddUser(NpgsqlConnection conn, string login, string password, string role, string fullName)
        {
            string salt = PasswordHelper.CreateSalt();
            string hash = PasswordHelper.Hash(password, salt);
            const string sql = "INSERT INTO Users (Login, PasswordHash, Salt, Role, FullName, IsActive) VALUES (@Login, @Hash, @Salt, @Role, @FullName, TRUE)";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Login", NpgsqlDbType.Varchar).Value = login;
                cmd.Parameters.Add("@Hash", NpgsqlDbType.Varchar).Value = hash;
                cmd.Parameters.Add("@Salt", NpgsqlDbType.Varchar).Value = salt;
                cmd.Parameters.Add("@Role", NpgsqlDbType.Varchar).Value = role;
                cmd.Parameters.Add("@FullName", NpgsqlDbType.Varchar).Value = fullName;
                cmd.ExecuteNonQuery();
            }
        }
    }
}