using System.Collections.Generic;
using  Capstone_dotnet.Entities;

namespace Capstone_dotnet.Services
{
    public interface IPolicyService
    {
        Task<IEnumerable<Policy>> GetPoliciesAsync();
        Task<Policy> GetPolicyByIdAsync(int id);
        Task<IEnumerable<Policy>> GetPoliciesByAmountAsync(decimal minAmount, decimal maxAmount);
        Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status);
        Task<Policy> CreatePolicyAsync(Policy policy);
        Task<Policy> UpdatePolicyAsync(Policy policy);
        Task<Policy> UpdatePolicyStatusAsync(int id, bool isActive);
    }
}