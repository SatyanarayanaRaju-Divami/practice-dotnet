using Capstone_dotnet.Entities;

namespace Capstone_dotnet.Services
{
    public interface IEnrollmentService
    {
        Task<Enrollment> EnrollUserInPolicyAsync(int userId, int policyId);
        Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(int userId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStatusAsync(string status);
        Task<Enrollment> ApproveEnrollmentAsync(int enrollmentId);
        Task<Enrollment> RejectEnrollmentAsync(int enrollmentId);
    }
}
