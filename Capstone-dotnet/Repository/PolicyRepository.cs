using Capstone_dotnet.Entities;
using Capstone_dotnet.Data;
using Microsoft.EntityFrameworkCore;

namespace Capstone_dotnet.Repository
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly ApplicationDbContext _context;

        public PolicyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Policy>> GetPoliciesAsync()
        {
            return await _context.Policies.ToListAsync();
        }

        public async Task<Policy> GetPolicyByIdAsync(int id)
        {
            return await _context.Policies.FindAsync(id);
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByAmountAsync(decimal minAmount, decimal maxAmount)
        {
            return await _context.Policies
                .Where(p => p.PremiumAmount >= minAmount && p.PremiumAmount <= maxAmount)
                .ToListAsync();
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status)
        {
            bool isActive = status.Equals("true", StringComparison.OrdinalIgnoreCase);
            return await _context.Policies
                .Where(p => p.IsActive == isActive)
                .ToListAsync();
        }

        public async Task<Policy> CreatePolicyAsync(Policy policy)
        {
            policy.CreatedAt = DateTime.Now;
            policy.UpdatedAt = DateTime.Now;
            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> UpdatePolicyAsync(Policy policy)
        {
            var existingPolicy = await _context.Policies.FindAsync(policy.Id);
            if (existingPolicy == null)
            {
                throw new Exception("Policy not found");
            }

            existingPolicy.PolicyName = policy.PolicyName;
            existingPolicy.Description = policy.Description;
            existingPolicy.PremiumAmount = policy.PremiumAmount;
            existingPolicy.IsActive = policy.IsActive;
            existingPolicy.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return existingPolicy;
        }

        public async Task<Policy> UpdatePolicyStatusAsync(int id, bool isActive)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null)
            {
                throw new Exception("Policy not found");
            }

            policy.IsActive = isActive;
            policy.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return policy;
        }
    }

}