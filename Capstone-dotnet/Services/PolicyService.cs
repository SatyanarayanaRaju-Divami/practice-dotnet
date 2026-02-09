using Capstone_dotnet.Entities;
using Capstone_dotnet.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Capstone_dotnet.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepository;

        public PolicyService(IPolicyRepository policyRepository)
        {
            _policyRepository = policyRepository;
        }

        public Task<IEnumerable<Policy>> GetPoliciesAsync()
        {
            return _policyRepository.GetPoliciesAsync();
        }

        public Task<Policy> GetPolicyByIdAsync(int id)
        {
            return _policyRepository.GetPolicyByIdAsync(id);
        }

        public Task<IEnumerable<Policy>> GetPoliciesByAmountAsync(decimal minAmount, decimal maxAmount)
        {
            return _policyRepository.GetPoliciesByAmountAsync(minAmount, maxAmount);
        }

        public Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string isActive)
        {
            return _policyRepository.GetPoliciesByStatusAsync(isActive);
        }

        public Task<Policy> CreatePolicyAsync(Policy policy)
        {
            return _policyRepository.CreatePolicyAsync(policy);
        }

        public Task<Policy> UpdatePolicyAsync(Policy policy)
        {
            return _policyRepository.UpdatePolicyAsync(policy);
        }

        public Task<Policy> UpdatePolicyStatusAsync(int id, bool isActive)
        {
            return _policyRepository.UpdatePolicyStatusAsync(id, isActive);
        }
    }
}