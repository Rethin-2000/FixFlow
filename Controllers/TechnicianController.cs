using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FixFlowApi.Data;
using FixFlowApi.DTOs;

namespace FixFlowApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Technician")]
    public class TechnicianController : ControllerBase
    {
        private readonly TechnicianData _technicianData;

        public TechnicianController(TechnicianData technicianData)
        {
            _technicianData = technicianData;
        }

        [HttpGet("assigned-requests")]
        public IActionResult GetAssignedRequests()
        {
            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var requests = _technicianData.GetAssignedRequests(technicianId);

            return Ok(new
            {
                success = true,
                count = requests.Count,
                data = requests
            });
        }

        [HttpGet("requests/{requestId:int}")]
        public IActionResult GetRequestDetails(int requestId)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var request = _technicianData.GetRequestDetails(
                requestId, technicianId
            );

            if (request == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Request not found."
                });
            }

            return Ok(new
            {
                success = true,
                data = request
            });
        }

        [HttpPut("requests/{requestId:int}/start")]
        public IActionResult StartServiceRequest(int requestId)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var result = _technicianData.StartServiceRequest(
                requestId, technicianId
            );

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

        [HttpPut("requests/{requestId:int}/resolve")]
        public IActionResult ResolveServiceRequest(
    int requestId,
    ResolveServiceRequestDTO model)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var result = _technicianData.ResolveServiceRequest(
                requestId,
                technicianId,
                model.ResolutionSummary
            );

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

        [HttpPost("expenses")]
        public IActionResult CreateExpenseRequest(CreateExpenseRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var result = _technicianData.CreateExpenseRequest(
                model.RequestId,
                technicianId,
                model.Description,
                model.EstimatedAmount
            );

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
        public IActionResult GetExpenseRequests()
        {
            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var expenses = _technicianData.GetExpenseRequests(technicianId);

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

        [HttpPost("requests/{requestId:int}/comments")]
        public IActionResult AddTechnicianComment(
    int requestId,
    AddTechnicianCommentDTO model)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate comment visibility
            if (model.Visibility != "Public" &&
                model.Visibility != "Internal")
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Visibility must be Public or Internal."
                });
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var result = _technicianData.AddTechnicianComment(
                requestId,
                technicianId,
                model.CommentText,
                model.Visibility
            );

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

        [HttpGet("requests/{requestId:int}/comments")]
        public IActionResult GetRequestComments(int requestId)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID."
                });
            }

            int technicianId = Convert.ToInt32(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            // Verify that the request belongs to this technician
            var request = _technicianData.GetRequestDetails(
                requestId, technicianId
            );

            if (request == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Request not found."
                });
            }

            var comments = _technicianData.GetRequestComments(
                requestId, technicianId
            );

            if(comments == null || comments.Count == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "No comments found for this request."
                });
            }

            return Ok(new
            {
                success = true,
                count = comments.Count,
                data = comments
            });
        }
    }
}