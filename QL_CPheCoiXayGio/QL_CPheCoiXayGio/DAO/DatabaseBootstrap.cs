using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace QL_CaPhe.DAO
{
    internal static class DatabaseBootstrap
    {
        public static void Initialize()
        {
            if (!string.Equals(ConfigurationManager.AppSettings["InitializeEmptyDatabase"], "true", StringComparison.OrdinalIgnoreCase)) return;
            var settings = new SqlConnectionStringBuilder(DBConnect.conStr);
            string name = settings.InitialCatalog;
            if (!Regex.IsMatch(name, "^[A-Za-z][A-Za-z0-9_]{0,100}$") || name == "QuanLyCuaHangCafe")
                throw new InvalidOperationException("Bản trắng cần tên cơ sở dữ liệu riêng trong file cấu hình.");
            settings.InitialCatalog = "master";
            settings.Pooling = false;
            using (var connection = new SqlConnection(settings.ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandTimeout = 90;
                    command.CommandText = "DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource=@name,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=60000; SELECT @result;";
                    command.Parameters.AddWithValue("@name", "CoiXayGio.Initialize." + name);
                    if (Convert.ToInt32(command.ExecuteScalar()) < 0) throw new InvalidOperationException("Cơ sở dữ liệu đang được khởi tạo, hãy mở lại sau.");
                    command.Parameters.Clear();
                    command.CommandText = "SELECT DB_ID(@name)";
                    command.Parameters.AddWithValue("@name", name);
                    if (command.ExecuteScalar() != DBNull.Value) return;
                    command.Parameters.Clear();
                    string sql;
                    using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Database.seed.sql"))
                    {
                        if (stream == null) throw new InvalidOperationException("Thiếu dữ liệu khởi tạo.");
                        using (var reader = new StreamReader(stream)) sql = reader.ReadToEnd();
                    }
                    sql = sql.Replace("QuanLyCuaHangCafe", name);
                    foreach (string batch in Regex.Split(sql, @"(?m)^GO\s*$"))
                    {
                        if (string.IsNullOrWhiteSpace(batch)) continue;
                        command.CommandText = batch;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
