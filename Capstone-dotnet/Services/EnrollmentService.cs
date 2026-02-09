using Capstone_dotnet.Entities;
using Capstone_dotnet.Repository;

namespace Capstone_dotnet.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<Enrollment> EnrollUserInPolicyAsync(int userId, int policyId)
        {
            // Check if user is already enrolled in this policy
            if (await _enrollmentRepository.IsUserEnrolledInPolicyAsync(userId, policyId))
            {
                throw new Exception("User is already enrolled in this policy");
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                PolicyId = policyId
            };

            return await _enrollmentRepository.CreateEnrollmentAsync(enrollment);
        }

        public async Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(int userId)
        {
            return await _enrollmentRepository.GetUserEnrollmentsAsync(userId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStatusAsync(string status)
        {
            return await _enrollmentRepository.GetEnrollmentsByStatusAsync(status);
        }

        public async Task<Enrollment> ApproveEnrollmentAsync(int enrollmentId)
        {
            return await _enrollmentRepository.UpdateEnrollmentStatusAsync(enrollmentId, "Approved");
        }

        public async Task<Enrollment> RejectEnrollmentAsync(int enrollmentId)
        {
            return await _enrollmentRepository.UpdateEnrollmentStatusAsync(enrollmentId, "Rejected");
        }
    }
}
