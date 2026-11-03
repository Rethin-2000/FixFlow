using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using FixFlowApi.Models;

namespace FixFlowApi.Data
{
    public class TechnicianData
    {
        private readonly string _connectionString;

        public TechnicianData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("FixFlowConnection")
                ?? throw new InvalidOperationException(
                    "FixFlow connection string is missing.");
        }

        public List<TechnicianAssignedRequest> GetAssignedRequests(int technicianId)
        {
            List<TechnicianAssignedRequest> requests = new List<TechnicianAssignedRequest>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetAssignedRequests", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TechnicianAssignedRequest request = new TechnicianAssignedRequest
                {
                    RequestId = Convert.ToInt32(dr["RequestId"]),
                    Title = dr["Title"].ToString(),
                    Description = dr["Description"].ToString(),
                    CategoryName = dr["CategoryName"].ToString(),
                    RequesterName = dr["RequesterName"].ToString(),

                    DepartmentName = dr["DepartmentName"] == DBNull.Value
                        ? null
                        : dr["DepartmentName"].ToString(),

                    Priority = dr["Priority"].ToString(),
                    Status = dr["Status"].ToString(),
                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),

                    AssignedAt = dr["AssignedAt"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["AssignedAt"])
                };

                requests.Add(request);
            }

            return requests;
        }

        public TechnicianRequestDetails GetRequestDetails(int requestId, int technicianId)
        {
            TechnicianRequestDetails request = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetTechnicianRequestDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    cmd.Parameters.AddWithValue("@TechnicianId", technicianId);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            request = new TechnicianRequestDetails
                            {
                                RequestId = Convert.ToInt32(dr["RequestId"]),
                                Title = dr["Title"].ToString(),
                                Description = dr["Description"].ToString(),
                                CategoryName = dr["CategoryName"].ToString(),
                                RequesterName = dr["RequesterName"].ToString(),
                                DepartmentName = dr["DepartmentName"] == DBNull.Value
                                    ? null : dr["DepartmentName"].ToString(),
                                Priority = dr["Priority"].ToString(),
                                Status = dr["Status"].ToString(),
                                CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                                AssignedAt = dr["AssignedAt"] == DBNull.Value
                                    ? null : Convert.ToDateTime(dr["AssignedAt"]),
                                ResolutionSummary = dr["ResolutionSummary"] == DBNull.Value
                                    ? null : dr["ResolutionSummary"].ToString()
                            };
                        }
                    }
                }
            }

            return request;
        }

        public (bool Success, string Message) StartServiceRequest(
    int requestId, int technicianId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_StartServiceRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    cmd.Parameters.AddWithValue("@TechnicianId", technicianId);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            bool success = Convert.ToInt32(dr["Success"]) == 1;
                            string message = dr["Message"].ToString();

                            return (success, message);
                        }
                    }
                }
            }

            return (false, "Unable to start the request.");
        }

        public (bool Success, string Message) ResolveServiceRequest(
    int requestId,
    int technicianId,
    string resolutionSummary)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ResolveServiceRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    cmd.Parameters.AddWithValue("@TechnicianId", technicianId);
                    cmd.Parameters.AddWithValue("@ResolutionSummary", resolutionSummary);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            bool success = Convert.ToInt32(dr["Success"]) == 1;
                            string message = dr["Message"].ToString();

                            return (success, message);
                        }
                    }
                }
            }

            return (false, "Unable to resolve the request.");
        }

        public (bool Success, string Message) CreateExpenseRequest(
    int requestId,
    int technicianId,
    string description,
    decimal estimatedAmount)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CreateExpenseRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

                    cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = description;

                    cmd.Parameters.Add("@EstimatedAmount", SqlDbType.Decimal).Value = estimatedAmount;
                    cmd.Parameters["@EstimatedAmount"].Precision = 12;
                    cmd.Parameters["@EstimatedAmount"].Scale = 2;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            bool success = Convert.ToInt32(dr["Success"]) == 1;
                            string message = dr["Message"].ToString();

                            return (success, message);
                        }
                    }
                }
            }

            return (false, "Unable to submit expense request.");
        }

        public List<TechnicianExpenseRequest> GetExpenseRequests(int technicianId)
        {
            List<TechnicianExpenseRequest> expenses = new List<TechnicianExpenseRequest>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetTechnicianExpenseRequests", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            TechnicianExpenseRequest expense = new TechnicianExpenseRequest
                            {
                                ExpenseRequestId = Convert.ToInt32(dr["ExpenseRequestId"]),
                                RequestId = Convert.ToInt32(dr["RequestId"]),
                                RequestTitle = dr["RequestTitle"].ToString(),
                                Description = dr["Description"].ToString(),
                                EstimatedAmount = Convert.ToDecimal(dr["EstimatedAmount"]),
                                ActualAmount = dr["ActualAmount"] == DBNull.Value
                                    ? null : Convert.ToDecimal(dr["ActualAmount"]),
                                Status = dr["Status"].ToString(),
                                ApprovalDate = dr["ApprovalDate"] == DBNull.Value
                                    ? null : Convert.ToDateTime(dr["ApprovalDate"]),
                                ApprovalNotes = dr["ApprovalNotes"] == DBNull.Value
                                    ? null : dr["ApprovalNotes"].ToString(),
                                CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                            };

                            expenses.Add(expense);
                        }
                    }
                }
            }

            return expenses;
        }

        public (bool Success, string Message) AddTechnicianComment(
    int requestId,
    int technicianId,
    string commentText,
    string visibility)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_AddTechnicianComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

                    cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

                    cmd.Parameters.Add("@CommentText", SqlDbType.NVarChar, 2000).Value = commentText;

                    cmd.Parameters.Add("@Visibility", SqlDbType.NVarChar, 20).Value = visibility;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            bool success = Convert.ToInt32(dr["Success"]) == 1;
                            string message = dr["Message"].ToString();

                            return (success, message);
                        }
                    }
                }
            }

            return (false, "Unable to add comment.");
        }

        public List<TechnicianRequestComment> GetRequestComments(
    int requestId, int technicianId)
        {
            List<TechnicianRequestComment> comments =
                new List<TechnicianRequestComment>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "sp_GetTechnicianRequestComments", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

                    cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            TechnicianRequestComment comment =
                                new TechnicianRequestComment
                                {
                                    CommentId = Convert.ToInt32(dr["CommentId"]),
                                    RequestId = Convert.ToInt32(dr["RequestId"]),
                                    UserId = Convert.ToInt32(dr["UserId"]),
                                    CommentedBy = dr["CommentedBy"].ToString(),
                                    CommenterRole = dr["CommenterRole"].ToString(),
                                    CommentText = dr["CommentText"].ToString(),
                                    Visibility = dr["Visibility"].ToString(),
                                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                                };

                            comments.Add(comment);
                        }
                    }
                }
            }

            return comments;
        }
    }
}