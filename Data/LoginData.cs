
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using FixFlowApi.Models;

namespace FixFlowApi.Data
{
    public class LoginData
    {
        private readonly string _connectionString;

        public LoginData(IConfiguration configuration)
        {
            string? connectionString =
                configuration.GetConnectionString("FixFlowConnection");

            if (connectionString == null)
            {
                throw new InvalidOperationException(
                    "FixFlow connection string is missing.");
            }

            _connectionString = connectionString;
        }

        public LoginUser? Login(string employeeId)
        {
            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("dbo.sp_login", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@EmployeeId",
                SqlDbType.NVarChar,
                20
            ).Value = employeeId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                return null;
            }

            LoginUser user = new LoginUser
            {
                UserId = Convert.ToInt32(dr["UserId"]),
                EmployeeId = dr["EmployeeId"].ToString()!,
                PasswordHash = dr["PasswordHash"].ToString()!,
                FullName = dr["FullName"].ToString()!,
                Role = dr["Role"].ToString()!,
                IsActive = Convert.ToBoolean(dr["IsActive"]),
                FirstLogin = Convert.ToBoolean(dr["FirstLogin"])
            };

            return user;
        }

        public bool ChangePassword(int userId, string PasswordHash)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_ChangePassword", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = PasswordHash;

            conn.Open();

            int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());
            return rowsAffected > 0;
        }


        public LoginUser? GetUserById(int userId)
        {
            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("dbo.sp_GetUserById", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserId", SqlDbType.Int)
                .Value = userId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                return null;
            }

            LoginUser user = new LoginUser
            {
                UserId = Convert.ToInt32(dr["UserId"]),
                EmployeeId = dr["EmployeeId"].ToString()!,
                PasswordHash = dr["PasswordHash"].ToString()!,
                FullName = dr["FullName"].ToString()!,
                Role = dr["Role"].ToString()!,
                IsActive = Convert.ToBoolean(dr["IsActive"]),
                FirstLogin = Convert.ToBoolean(dr["FirstLogin"])
            };

            return user;
        }

    }
}
