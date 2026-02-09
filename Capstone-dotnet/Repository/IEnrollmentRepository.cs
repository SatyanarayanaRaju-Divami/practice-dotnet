using Capstone_dotnet.Entities;

namespace Capstone_dotnet.Repository
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment);
        Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(int userId);
        Task<bool> IsUserEnrolledInPolicyAsync(int userId, int policyId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStatusAsync(string status);
        Task<Enrollment> GetEnrollmentByIdAsync(int id);
        Task<Enrollment> UpdateEnrollmentStatusAsync(int id, string status);
    }
}
