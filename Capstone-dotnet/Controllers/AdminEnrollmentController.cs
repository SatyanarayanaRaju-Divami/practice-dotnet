using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Capstone_dotnet.Services;
using Capstone_dotnet.Models;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api/admin/enrollments")]
    [Authorize(Roles = "Admin")]
    public class AdminEnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public AdminEnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEnrollmentsByStatus([FromQuery] string status = "Pending")
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var enrollments = await _enrollmentService.GetEnrollmentsByStatusAsync(status);
                
                var enrollmentData = enrollments.Select(e => new
                {
                    enrollmentId = e.Id,
                    userId = e.UserId,
                    userName = e.User?.Name,
                    userEmail = e.User?.Email,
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

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> ApproveEnrollment(int id)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var enrollment = await _enrollmentService.ApproveEnrollmentAsync(id);
                
                var response = new ApiResponse<object>(traceId, new
                {
                    enrollmentId = enrollment.Id,
                    userId = enrollment.UserId,
                    policyId = enrollment.PolicyId,
                    status = enrollment.Status,
                    reviewedAt = enrollment.ReviewedAt,
                    message = "Enrollment approved successfully"
                });

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> RejectEnrollment(int id)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var enrollment = await _enrollmentService.RejectEnrollmentAsync(id);
                
                var response = new ApiResponse<object>(traceId, new
                {
                    enrollmentId = enrollment.Id,
                    userId = enrollment.UserId,
                    policyId = enrollment.PolicyId,
                    status = enrollment.Status,
                    reviewedAt = enrollment.ReviewedAt,
                    message = "Enrollment rejected successfully"
                });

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
