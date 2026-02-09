using Capstone_dotnet.Entities;
using Capstone_dotnet.Data;
using Microsoft.EntityFrameworkCore;

namespace Capstone_dotnet.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment)
        {
            enrollment.EnrolledAt = DateTime.Now;
            enrollment.Status = "Pending";
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(int userId)
        {
            return await _context.Enrollments
                .Include(e => e.Policy)
                .Where(e => e.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> IsUserEnrolledInPolicyAsync(int userId, int policyId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.PolicyId == policyId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStatusAsync(string status)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .Where(e => e.Status == status)
                .OrderBy(e => e.EnrolledAt)
                .ToListAsync();
        }

        public async Task<Enrollment> GetEnrollmentByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Enrollment> UpdateEnrollmentStatusAsync(int id, string status)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                throw new Exception("Enrollment not found");
            }

            enrollment.Status = status;
            enrollment.ReviewedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return enrollment;
        }
    }
}
