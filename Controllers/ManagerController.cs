using FixFlowApi.Data;
using FixFlowApi.DTOs;
using FixFlowApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FixFlowApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class ManagerController : ControllerBase
    {
        private readonly ManagerData _managerData;

        public ManagerController(ManagerData managerData)
        {
            _managerData = managerData;
        }

        [HttpGet("Dashboard")]
        public IActionResult GetDashboard()
        {
            var dashboard = _managerData.GetDashboard();
            return Ok(new
            {
                success = true,
                data = dashboard
            });
        }

        [HttpGet("ServiceRequests")]
        public IActionResult GetAllRequests(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? dateFilter,
            [FromQuery] string? search)
        {
            var requests = _managerData.GetAllServiceRequests(
                status,
                priority,
                dateFilter,
                search);

            if(requests == null || requests.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No service requests found."
                });
            }

            return Ok(new
            {
                success = true,
                count = requests.Count,
                data = requests
            });
        }

        [HttpGet("Technicians")]
        public IActionResult GetActiveTechnicians()
        {
            var technicians = _managerData.GetActiveTechnicians();

            if(technicians == null || technicians.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No active technicians found."
                });
            }

            return Ok(new
            {
                success = true,
                count = technicians.Count,
                data = technicians
            });
        }

        [HttpPut("ServiceRequests/{requestId}/AssignTechnician")]
        public IActionResult assignTechnician(int requestId, [FromBody] AssignTechnicianDTO model)
        {
            if(requestId <=0 || model.TechnicianId <= 0){
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request or technician ID."
                });
            }

            var result = _managerData.AssignTechnician(
                             requestId, model.TechnicianId);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpPut("ServiceRequests/{requestId}/priority")]
        public IActionResult UpdateRequestPriority(int requestId, [FromBody] UpdateRequestPriorityDTO model)
        {
            if(requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            if(string.IsNullOrEmpty(model.Priority))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid priority."
                });
            }

            var result = _managerData.UpdateRequestPriority(requestId, model.Priority);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpPut("ServiceRequests/{requestId:int}/reject")] 

        public IActionResult RejectServiceRequest(int requestId, [FromBody] RejectServiceRequestDTO model)
        {
            if(requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            if (string.IsNullOrWhiteSpace(model.RejectionReason))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Rejection reason cannot be empty."
                });
            }

            if(model.RejectionReason.Length > 1000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Rejection reason cannot exceed 1000 characters."
                });
            }

            var result = _managerData.RejectServiceRequest(requestId, model.RejectionReason);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpGet("expenses/pending")]
        public IActionResult GetPendingExpenseRequests()
        {
            var expenses = _managerData.GetPendingExpenseRequests();

            if(expenses == null || expenses.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No pending expense requests found."
                });
            }

            return Ok(new
            {
                success = true,
                count = expenses.Count,
                data = expenses
            });
        }

        [HttpPut("expenses/{expenseRequestId:int}/approve")]
        public IActionResult ApproveExpense(
    int expenseRequestId,
    [FromBody] ApproveExpenseDTO model)
        {
            if (expenseRequestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid expense request ID."
                });
            }

            if (model.ApprovalNotes?.Length > 1000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Approval notes cannot exceed 1000 characters."
                });
            }

            
            int managerId = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            var result = _managerData.ApproveExpense(
                expenseRequestId,
                managerId,
                model.ApprovalNotes);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpPut("expenses/{expenseRequestId:int}/reject")]
        public IActionResult RejectExpense(
    int expenseRequestId,
    [FromBody] RejectExpenseDTO model)
        {
            if (expenseRequestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid expense request ID."
                });
            }

            if (string.IsNullOrWhiteSpace(model.RejectionReason))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Rejection reason is required."
                });
            }

            if (model.RejectionReason.Length > 1000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Rejection reason cannot exceed 1000 characters."
                });
            }

            int managerId = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            var result = _managerData.RejectExpense(
                expenseRequestId,
                managerId,
                model.RejectionReason);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpGet("expenses")]
        public IActionResult GetAllExpenseRequests()
        {
            var expenses = _managerData.GetAllExpenseRequests();

            if(expenses == null || expenses.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No expense requests found."
                });
            }

            return Ok(new
            {
                success = true,
                count = expenses.Count,
                data = expenses
            });
        }

        [HttpPost("announcements")]
        public IActionResult CreateAnnouncement([FromBody] CreateAnnouncementDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Announcement title is required."
                });
            }

            if (model.Title.Length > 150)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Title cannot exceed 150 characters."
                });
            }

            if (string.IsNullOrWhiteSpace(model.Message))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Announcement message is required."
                });
            }

            if (model.Message.Length > 2000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Message cannot exceed 2000 characters."
                });
            }

           
            int managerId = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            var result = _managerData.CreateAnnouncement(
                model.Title,
                model.Message,
                managerId,
                model.ExpiryDate);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpGet("announcements")]
        public IActionResult GetAllAnnouncements()
        {
            var announcements = _managerData.GetAllAnnouncements();

            if(announcements == null || announcements.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No announcements found."
                });
            }

            return Ok(new
            {
                success = true,
                count = announcements.Count,
                data = announcements
            });
        }

        [HttpPut("announcements/{announcementId:int}")]
        public IActionResult UpdateAnnouncement(
              int announcementId,
              [FromBody] UpdateAnnouncementDTO model)
        {
            if (announcementId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid announcement ID."
                });
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Announcement title is required."
                });
            }

            if (model.Title.Length > 150)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Title cannot exceed 150 characters."
                });
            }

            if (string.IsNullOrWhiteSpace(model.Message))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Announcement message is required."
                });
            }

            if (model.Message.Length > 2000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Message cannot exceed 2000 characters."
                });
            }

            var result = _managerData.UpdateAnnouncement(
                announcementId,
                model.Title,
                model.Message,
                model.ExpiryDate);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }

        [HttpDelete("announcements/{announcementId:int}")]
        public IActionResult DeleteAnnouncement(int announcementId)
        {
            if (announcementId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid announcement ID."
                });
            }

            var result = _managerData.DeleteAnnouncement(announcementId);

            if (!result.Success)
            {
                return NotFound(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }
    }
}
