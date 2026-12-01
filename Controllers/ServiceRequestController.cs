using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FixFlowApi.DTOs;
using FixFlowApi.Data;
using FixFlowApi.Models;
using Microsoft.Data.SqlClient;


namespace FixFlowApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestController : ControllerBase
    {
        private readonly ServiceRequestData _requestData;

        public ServiceRequestController(ServiceRequestData requestData)
        {
            _requestData = requestData;
        }

        [Authorize(Roles = "Employee")]
        [HttpPost("Create")]
        public IActionResult CreateServiceRequest([FromBody] CreateServiceRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Title) ||
                string.IsNullOrWhiteSpace(request.Description) ||
                request.CategoryId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data. Please provide a valid title, description, and category ID."
                });
            }
                string UserIdValue = User.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value;

                if(!int.TryParse(UserIdValue, out int requesterId))
                {
                    return Unauthorized();
                }

                int requestId = _requestData.CreateServiceRequest(
                    request.Title,
                    request.Description,
                    request.CategoryId,
                    requesterId);

                return Ok(new
                {
                    success = true,
                    message = "Service request created successfully.",
                    requestId = requestId
                });
            
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("my-requests")]
        public IActionResult GetMyRequests([FromQuery] string? status)
        {
            string userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if(!int.TryParse(userIdValue, out int requesterId))
            {
                return Unauthorized();
            }

            var requests = _requestData.GetEmployeeRequests(
                requesterId,
                status);

            return Ok(new
            {
                success = true,
                count = requests.Count,
                data = requests
            });
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("request-details/{requestId}")]
        public IActionResult GetRequestDetails(int requestId)
        {
            if(requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID"
                });

            }

            string UserIdValue = User.FindFirst(
                   ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(UserIdValue, out int requesterId))
            {
                return Unauthorized();
            }

            var request = _requestData.GetEmployeeRequestDetails(requestId, requesterId);

            if (request == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Request not found"
                });
            }

            return Ok(new
            {
                success = true,
                data = request
            });
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("{requestId:int}/comments")]
        public IActionResult GetRequestComments(int requestId)
        {
            if(requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "invalid request ID"
                });
            }

            string userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if(!int.TryParse(userIdValue, out int requesterId))
            {
                return Unauthorized();
            }

            var comments = _requestData.GetEmployeeRequestComments(
                   requestId, requesterId);

            return Ok(new
            {
                success = true,
                count = comments.Count,
                data = comments
            });

        }

        [Authorize(Roles = "Employee")]
        [HttpPost("{requestId:int}/comments")]
        public IActionResult AddRequestComment(int requestId, [FromBody] AddRequestCommentDTO request)
        {
            if(requestId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request ID"
                });
            }

            if(request.CommentText.Length > 2000)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Comment text exceeds the maximum length of 2000 characters."
                });
            }

            string userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if(!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized();
            }

            bool result = _requestData.AddEmployeeRequestComment(requestId, userId, request.CommentText);
            if(!result)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Failed to add comment"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Comment added successfully"
            });
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            var categories = _requestData.GetRequestCategories();

            return Ok(new
            {
                success = true,
                count = categories.Count,
                data = categories
            });
        }
        [Authorize(Roles = "Employee,Technician")]
        [HttpGet("announcements")]
        public IActionResult GetAnnouncements()
        {
            var announcements = _requestData.GetActiveAnnouncements();

            return Ok(new
            {
                success = true,
                count = announcements.Count,
                data = announcements
            });
        }
    }
}
