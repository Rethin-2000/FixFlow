using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using FixFlowApi.Models;
using System.Collections.Generic;

namespace FixFlowApi.Data
{
    public class ServiceRequestData
    {
        private readonly string _connectionString;

        public ServiceRequestData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("FixFlowConnection")
                                ?? throw new InvalidOperationException(
                                    "FixFlow connection string is misssing");
        }

        public int CreateServiceRequest(string title,string description, int categoryId, int requesterId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_CreateServiceRequest",conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = title;
            cmd.Parameters.Add("Description", SqlDbType.NVarChar,2000).Value = description;
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
            cmd.Parameters.Add("@RequesterId", SqlDbType.Int).Value = requesterId;

            conn.Open();

            int requestId = Convert.ToInt32(cmd.ExecuteScalar());

            return requestId;
        }

        public List<EmployeeRequestListItem> GetEmployeeRequests(
                 int requesterId,
                 string? status)
        {
            List<EmployeeRequestListItem> requests = new List<EmployeeRequestListItem>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetEmployeeRequests", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequesterId", SqlDbType.Int)
                .Value = requesterId;

            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                .Value = (object?)status ?? DBNull.Value;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                EmployeeRequestListItem request =
                    new EmployeeRequestListItem
                    {
                        RequestId = Convert.ToInt32(dr["RequestId"]),
                        Title = dr["Title"].ToString()!,
                        CategoryName = dr["CategoryName"].ToString()!,

                        Priority = dr["Priority"] == DBNull.Value
                            ? string.Empty
                            : dr["Priority"].ToString()!,

                        Status = dr["Status"].ToString()!,

                        CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                    };


                requests.Add(request);
            }

            return requests;
        }

        public EmployeeRequestDetails? GetEmployeeRequestDetails(int requestId, int requesterId)
        {

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetEmployeeRequestDetails", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@RequestId",SqlDbType.Int).Value = requestId;
            cmd.Parameters.Add("@RequesterId", SqlDbType.Int).Value = requesterId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                return null;
            }

            EmployeeRequestDetails request = new EmployeeRequestDetails
            {
                RequestId = Convert.ToInt32(dr["RequestId"]),
                Title = dr["Title"].ToString()!,
                Description = dr["Description"].ToString()!,
                CategoryName = dr["CategoryName"].ToString()!,
                Priority = dr["Priority"] == DBNull.Value
            ? string.Empty
            : dr["Priority"].ToString()!,
                Status = dr["Status"].ToString()!,
                CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),

                AssignedAt = dr["AssignedAt"] == DBNull.Value
            ? null
            : Convert.ToDateTime(dr["AssignedAt"]),

                ResolvedAt = dr["ResolvedAt"] == DBNull.Value
            ? null
            : Convert.ToDateTime(dr["ResolvedAt"]),

                ResolutionSummary = dr["ResolutionSummary"] == DBNull.Value
            ? null
            : dr["ResolutionSummary"].ToString(),

                TechnicianName = dr["TechnicianName"] == DBNull.Value
            ? null
            : dr["TechnicianName"].ToString()
            };

            return request;
        }

        public List<EmployeeRequestComment> GetEmployeeRequestComments(
                 int requestId,
                 int requesterId)
        {
            List<EmployeeRequestComment> comments =
                new List<EmployeeRequestComment>();

            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "dbo.sp_GetEmployeeRequestComments", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestId", SqlDbType.Int)
                .Value = requestId;

            cmd.Parameters.Add("@RequesterId", SqlDbType.Int)
                .Value = requesterId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                EmployeeRequestComment comment =
                    new EmployeeRequestComment
                    {
                        CommentId = Convert.ToInt32(dr["CommentId"]),
                        RequestId = Convert.ToInt32(dr["RequestId"]),
                        UserId = Convert.ToInt32(dr["UserId"]),
                        CommentedBy = dr["CommentedBy"].ToString()!,
                        CommenterRole = dr["CommenterRole"].ToString()!,
                        CommentText = dr["CommentText"].ToString()!,
                        CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                    };

                comments.Add(comment);
            }

            return comments;
        }

        public bool AddEmployeeRequestComment(int requestId, int userId, string commentText)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_AddEmployeeRequestComment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;
            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@CommentText", SqlDbType.NVarChar, 2000).Value = commentText;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if(dr.Read())
            {
                return Convert.ToBoolean(dr["Success"]);
            }

            return false;
        }

        public List<Announcement> GetActiveAnnouncements()
        {
            List<Announcement> announcements = new List<Announcement>();

            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("dbo.sp_GetActiveAnnouncements", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Announcement announcement = new Announcement
                {
                    AnnouncementId = Convert.ToInt32(dr["AnnouncementId"]),

                    Title = dr["Title"].ToString()!,

                    Message = dr["Message"].ToString()!,

                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),

                    ExpiryDate = dr["ExpiryDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["ExpiryDate"])
                };

                announcements.Add(announcement);
            }

            return announcements;
        }

        public List<RequestCategory> GetRequestCategories()
        {
            List<RequestCategory> categories = new List<RequestCategory>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "SELECT CategoryId, CategoryName FROM RequestCategories ORDER BY CategoryName",
                conn);

            cmd.CommandType = CommandType.Text;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                RequestCategory category = new RequestCategory
                {
                    CategoryId = Convert.ToInt32(dr["CategoryId"]),
                    CategoryName = dr["CategoryName"].ToString()!
                };

                categories.Add(category);
            }

            return categories;
        }
    }
}
