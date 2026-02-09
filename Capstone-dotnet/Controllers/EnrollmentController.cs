using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Capstone_dotnet.Services;
using Capstone_dotnet.Models;
using System.Security.Claims;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost("policies/{policyId}/enroll")]
        public async Task<IActionResult> EnrollInPolicy(int policyId)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                // Get user ID from JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized(new ApiResponse<string>(traceId, "User not authenticated"));
                }

                var userId = int.Parse(userIdClaim);
                var enrollment = await _enrollmentService.EnrollUserInPolicyAsync(userId, policyId);
                var response = new ApiResponse<object>(traceId, new
                {
                    enrollmentId = enrollment.Id,
                    policyId = enrollment.PolicyId,
                    status = enrollment.Status,
                    enrolledAt = enrollment.EnrolledAt,
                    message = "Enrollment request submitted successfully"
                });
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpGet("my/enrollments")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                // Get user ID from JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized(new ApiResponse<string>(traceId, "User not authenticated"));
                }

                var userId = int.Parse(userIdClaim);
                var enrollments = await _enrollmentService.GetUserEnrollmentsAsync(userId);
                
                var enrollmentData = enrollments.Select(e => new
                {
                    enrollmentId = e.Id,
                    policyId = e.PolicyId,
                    policyName = e.Policy?.PolicyName,
                    premiumAmount = e.Policy?.PremiumAmount,
                    status = e.Status,
                    enrolledAt = e.EnrolledAt,
                    reviewedAt = e.ReviewedAt
                });

                var response = new ApiResponse<object>(traceId, enrollmentData);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }
    }
}
