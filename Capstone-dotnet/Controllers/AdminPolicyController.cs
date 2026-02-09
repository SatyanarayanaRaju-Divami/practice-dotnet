using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Capstone_dotnet.Services;
using Capstone_dotnet.Entities;
using Capstone_dotnet.Models;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api/admin/policies")]
    [Authorize(Roles = "Admin")]
    public class AdminPolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public AdminPolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpPost]
        public async Task<IActionResult> AddPolicy([FromBody] Policy policy)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                if (policy == null)
                {
                    return BadRequest(new ApiResponse<string>(traceId, "Policy data is required"));
                }

                var createdPolicy = await _policyService.CreatePolicyAsync(policy);
                var response = new ApiResponse<Policy>(traceId, createdPolicy);
                return CreatedAtAction("GetPolicyById", "Policy", new { id = createdPolicy.Id }, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePolicy(int id, [FromBody] Policy policy)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                if (policy == null)
                {
                    return BadRequest(new ApiResponse<string>(traceId, "Policy data is required"));
                }

                if (id != policy.Id)
                {
                    return BadRequest(new ApiResponse<string>(traceId, "Policy ID mismatch"));
                }

                var updatedPolicy = await _policyService.UpdatePolicyAsync(policy);
                var response = new ApiResponse<Policy>(traceId, updatedPolicy);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdatePolicyStatus(int id, [FromBody] PolicyStatusUpdateDto statusUpdate)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                if (statusUpdate == null)
                {
                    return BadRequest(new ApiResponse<string>(traceId, "Status data is required"));
                }

                var updatedPolicy = await _policyService.UpdatePolicyStatusAsync(id, statusUpdate.IsActive);
                var response = new ApiResponse<Policy>(traceId, updatedPolicy);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }
    }

    public class PolicyStatusUpdateDto
    {
        public bool IsActive { get; set; }
    }
}
