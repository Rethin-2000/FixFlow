using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using FixFlowApi.Models;

namespace FixFlowApi.Data
{
    public class ManagerData
    {
        private readonly string _connectionString;

        public ManagerData(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("FixFlowConnection")
                ?? throw new InvalidOperationException(
                    "FixFlow connection string is missing.");
        }

        public ManagerDashboard GetDashboard()
        {
            ManagerDashboard dashboard = new ManagerDashboard();

            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("dbo.sp_GetManagerDashboard", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                dashboard = new ManagerDashboard
                {
                    TotalRequests = Convert.ToInt32(dr["TotalRequests"]),

                    PendingAssignment = Convert.ToInt32(dr["PendingAssignment"]),

                    InProgressRequests = Convert.ToInt32(dr["InProgressRequests"]),

                    ResolvedRequests = Convert.ToInt32(dr["ResolvedRequests"]),

                    RejectedRequests = Convert.ToInt32(dr["RejectedRequests"]),

                    TotalTechnicians = Convert.ToInt32(dr["TotalTechnicians"]),

                    PendingExpenseApprovals = Convert.ToInt32(dr["PendingExpenseApprovals"])
                };
            }

            return dashboard;
        }

        public List<ManagerServiceRequest> GetAllServiceRequests(
                 string? status,
                 string? priority,
                 string? dateFilter,
                 string? search)
        {
            List<ManagerServiceRequest> requests =
                new List<ManagerServiceRequest>();

            using SqlConnection conn =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("dbo.sp_GetAllServiceRequests", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                .Value = (object?)status ?? DBNull.Value;

            cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 20)
                .Value = (object?)priority ?? DBNull.Value;

            cmd.Parameters.Add("@DateFilter", SqlDbType.NVarChar, 20)
                .Value = (object?)dateFilter ?? DBNull.Value;

            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                .Value = (object?)search ?? DBNull.Value;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ManagerServiceRequest request = new ManagerServiceRequest
                {
                    RequestId = Convert.ToInt32(dr["RequestId"]),
                    Title = dr["Title"].ToString()!,
                    CategoryName = dr["CategoryName"].ToString()!,
                    RequesterName = dr["RequesterName"].ToString()!,
                    DepartmentName = dr["DepartmentName"].ToString()!,

                    TechnicianName = dr["TechnicianName"] == DBNull.Value
                        ? null
                        : dr["TechnicianName"].ToString(),

                    Priority = dr["Priority"].ToString()!,
                    Status = dr["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                };

                requests.Add(request);
            }

            return requests;
        }

        public List<TechnicianListItem> GetActiveTechnicians()
        {
            List<TechnicianListItem> technicians = new List<TechnicianListItem>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetActiveTechnicians", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TechnicianListItem technician = new TechnicianListItem
                {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    EmployeeId = dr["EmployeeId"].ToString(),
                    FullName = dr["FullName"].ToString(),
                    DepartmentName = dr["DepartmentName"] == DBNull.Value
                        ? null
                        : dr["DepartmentName"].ToString()
                };

                technicians.Add(technician);
            }

            return technicians;
        }

        public (bool Success, string Message) AssignTechnician(
    int requestId, int technicianId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_AssignTechnician", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;
            cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = technicianId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string message = dr["Message"].ToString();

                return (success, message);
            }

            return (false, "Unable to assign technician.");
        }

        public (bool Success, string Message) UpdateRequestPriority(
    int requestId, string priority)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_UpdateRequestPriority", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

            cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = priority;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string message = dr["Message"].ToString();

                return (success, message);
            }

            return (false, "Unable to update request priority.");
        }

        public (bool Success, string Message) RejectServiceRequest(
                 int requestId, string rejectionReason)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_RejectServiceRequest", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

            cmd.Parameters.Add("@RejectionReason", SqlDbType.NVarChar, 1000)
                .Value = rejectionReason;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string message = dr["Message"].ToString();

                return (success, message);
            }

            return (false, "Unable to reject service request.");
        }

        public List<PendingExpenseRequest> GetPendingExpenseRequests()
        {
            List<PendingExpenseRequest> expenses = new List<PendingExpenseRequest>();

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetPendingExpenseRequests", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                PendingExpenseRequest expense = new PendingExpenseRequest
                {
                    ExpenseRequestId = Convert.ToInt32(dr["ExpenseRequestId"]),
                    RequestId = Convert.ToInt32(dr["RequestId"]),
                    RequestTitle = dr["RequestTitle"].ToString(),
                    TechnicianName = dr["TechnicianName"].ToString(),
                    Description = dr["Description"].ToString(),
                    EstimatedAmount = Convert.ToDecimal(dr["EstimatedAmount"]),
                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                };

                expenses.Add(expense);
            }

            return expenses;
        }

        public (bool Success, string Message) ApproveExpense(
    int expenseRequestId,
    int approvedByUserId,
    string? approvalNotes)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_ApproveExpense", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ExpenseRequestId", SqlDbType.Int)
                .Value = expenseRequestId;

            cmd.Parameters.Add("@ApprovedByUserId", SqlDbType.Int)
                .Value = approvedByUserId;

            cmd.Parameters.Add("@ApprovalNotes", SqlDbType.NVarChar, 1000)
                .Value = (object?)approvalNotes ?? DBNull.Value;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string message = dr["Message"].ToString();

                return (success, message);
            }

            return (false, "Unable to approve expense request.");
        }

        public (bool Success, string Message) RejectExpense(
    int expenseRequestId,
    int rejectedByUserId,
    string rejectionReason)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_RejectExpense", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ExpenseRequestId", SqlDbType.Int)
                .Value = expenseRequestId;

            cmd.Parameters.Add("@RejectedByUserId", SqlDbType.Int)
                .Value = rejectedByUserId;

            cmd.Parameters.Add("@RejectionReason", SqlDbType.NVarChar, 1000)
                .Value = rejectionReason;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string message = dr["Message"].ToString();

                return (success, message);
            }

            return (false, "Unable to reject expense request.");
        }

        public List<ManagerExpenseRequest> GetAllExpenseRequests()
        {
            List<ManagerExpenseRequest> expenses = new List<ManagerExpenseRequest>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetAllExpenseRequests", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ManagerExpenseRequest expense = new ManagerExpenseRequest
                {
                    ExpenseRequestId = Convert.ToInt32(dr["ExpenseRequestId"]),
                    RequestId = Convert.ToInt32(dr["RequestId"]),
                    RequestTitle = dr["RequestTitle"].ToString(),
                    TechnicianName = dr["TechnicianName"].ToString(),
                    Description = dr["Description"].ToString(),
                    EstimatedAmount = Convert.ToDecimal(dr["EstimatedAmount"]),

                    ActualAmount = dr["ActualAmount"] == DBNull.Value
                        ? null
                        : Convert.ToDecimal(dr["ActualAmount"]),

                    Status = dr["Status"].ToString(),

                    ReviewedBy = dr["ReviewedBy"] == DBNull.Value
                        ? null
                        : dr["ReviewedBy"].ToString(),

                    ApprovalDate = dr["ApprovalDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["ApprovalDate"]),

                    ApprovalNotes = dr["ApprovalNotes"] == DBNull.Value
                        ? null
                        : dr["ApprovalNotes"].ToString(),

                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                };

                expenses.Add(expense);
            }

            return expenses;
        }

        public (bool Success, string Message) CreateAnnouncement(
    string title,
    string message,
    int createdByUserId,
    DateTime? expiryDate)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_CreateAnnouncement", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = title;

            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 2000).Value = message;

            cmd.Parameters.Add("@CreatedByUserId", SqlDbType.Int).Value = createdByUserId;

            cmd.Parameters.Add("@ExpiryDate", SqlDbType.DateTime2).Value =
                (object?)expiryDate ?? DBNull.Value;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string resultMessage = dr["Message"].ToString();

                return (success, resultMessage);
            }

            return (false, "Unable to create announcement.");
        }

        public List<ManagerAnnouncement> GetAllAnnouncements()
        {
            List<ManagerAnnouncement> announcements = new List<ManagerAnnouncement>();

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetAllAnnouncements", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ManagerAnnouncement announcement = new ManagerAnnouncement
                {
                    AnnouncementId = Convert.ToInt32(dr["AnnouncementId"]),
                    Title = dr["Title"].ToString(),
                    Message = dr["Message"].ToString(),
                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),

                    ExpiryDate = dr["ExpiryDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["ExpiryDate"]),

                    CreatedBy = dr["CreatedBy"].ToString()
                };

                announcements.Add(announcement);
            }

            return announcements;
        }

        public (bool Success, string Message) UpdateAnnouncement(
    int announcementId,
    string title,
    string message,
    DateTime? expiryDate)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_UpdateAnnouncement", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@AnnouncementId", SqlDbType.Int)
                .Value = announcementId;

            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150)
                .Value = title;

            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 2000)
                .Value = message;

            cmd.Parameters.Add("@ExpiryDate", SqlDbType.DateTime2)
                .Value = (object?)expiryDate ?? DBNull.Value;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string resultMessage = dr["Message"].ToString();

                return (success, resultMessage);
            }

            return (false, "Unable to update announcement.");
        }

        public (bool Success, string Message) DeleteAnnouncement(
    int announcementId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(
                "dbo.sp_DeleteAnnouncement", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@AnnouncementId", SqlDbType.Int)
                .Value = announcementId;

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool success = Convert.ToInt32(dr["Success"]) == 1;
                string resultMessage = dr["Message"].ToString();

                return (success, resultMessage);
            }

            return (false, "Unable to delete announcement.");
        }
    }
}