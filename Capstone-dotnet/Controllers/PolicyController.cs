using Microsoft.AspNetCore.Mvc;
using Capstone_dotnet.Services;
using Capstone_dotnet.Entities;
using Capstone_dotnet.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api/policies")]
    public class PolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public PolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpGet("policy")]
        public async Task<IActionResult> GetPolicies()
        {
            var traceId = Guid.NewGuid().ToString();
            var policies = await _policyService.GetPoliciesAsync();
            var response = new ApiResponse<IEnumerable<Policy>>(traceId, policies);
            return Ok(response);
        }

        [HttpGet("policy/{id}")]
        public async Task<IActionResult> GetPolicyById(int id)
        {
            var traceId = Guid.NewGuid().ToString();
            var policy = await _policyService.GetPolicyByIdAsync(id);
            var response = new ApiResponse<Policy>(traceId, policy);
            return Ok(response);
        }

        [HttpGet("searchPolicies")]
        public async Task<IActionResult> GetByAmount([FromQuery] decimal minAmount, [FromQuery] decimal maxAmount)
        {
            var traceId = Guid.NewGuid().ToString();
            var policies = await _policyService.GetPoliciesByAmountAsync(minAmount, maxAmount);
            var response = new ApiResponse<IEnumerable<Policy>>(traceId, policies);
            return Ok(response);
        }

        [HttpGet("policyByStatus", Name = "GetByStatus")]
        public async Task<IActionResult> GetByStatus([FromQuery] string isActive)
        {
            var traceId = Guid.NewGuid().ToString();
            var policies = await _policyService.GetPoliciesByStatusAsync(isActive);
            var response = new ApiResponse<IEnumerable<Policy>>(traceId, policies);
            return Ok(response);
        }
    }
}