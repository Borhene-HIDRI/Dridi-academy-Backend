using Backend.Data;
using Backend.DTOs;
using Backend.Entities;
using Backend.Repositories.Contracts;
using Backend.Responses;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;


namespace Backend.Repositories.Implementations
{
    public class MemberRepository(ApplicationDbContext _db) : IMemberInterface
    {
   

        // -------------------------------------------------------------
        // GET ALL APPROVED MEMBERS (User + Member + MemberPayments)
        // -------------------------------------------------------------
        public async Task<List<MemberFullDTO>> GetAllMembersAsync()
        {
            return await _db.Users
                .Where(u => u.IsApproved == true)
                .Select(u => new MemberFullDTO
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    ImageUrl = u.ImageUrl,
                    IsApproved = u.IsApproved,
                    CreatedAt = u.CreatedAt,

                    Member = _db.Members
                        .Where(m => m.UserId == u.Id)
                        .Select(m => new MemberSubDTO
                        {
                            Id = m.Id,
                            UserId = m.UserId,
                            TrainingCredits = m.TrainingCredits,
                            IsMembershipActive = m.IsMembershipActive,
                            TotalClassesAttended = m.TotalClassesAttended,
                            TotalBookings = m.TotalBookings,
                            TrainingPeriodStart = m.TrainingPeriodStart,
                            TrainingPeriodEnd = m.TrainingPeriodEnd,

                            Payments = m.PaymentHistory
                                .Select(p => new MemberPaymentDTO
                                {
                                    Month = p.Month,
                                    Status = p.Status
                                })
                                .ToList()
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        // -------------------------------------------------------------
        // GET USERS THAT ARE NOT APPROVED YET
        // -------------------------------------------------------------
        public async Task<List<Users>> GetPendingUsersAsync()
        {
            return await _db.Users
                .Where(u => u.IsApproved == false)
                .ToListAsync();
        }

        // -------------------------------------------------------------
        // APPROVE USER → CREATE MEMBER ROW
        // -------------------------------------------------------------
        private async Task CreatePaymentScheduleAsync(Guid memberId)
        {
            var payments = new List<MemberPaymentHistory>();
            var start = DateTime.UtcNow;

            for (int i = 0; i < 12; i++)
            {
                var date = start.AddMonths(i);

                payments.Add(new MemberPaymentHistory
                {
                    Id = Guid.NewGuid(),
                    MemberId = memberId,
                    Month = date.ToString("yyyy-MM"),
                    Status = "unpaid",
                    CreatedAt = DateTime.UtcNow
                });
            }
            Console.WriteLine($"Generating 12 payments for member {memberId}");
            Debug.WriteLine(memberId);
            await _db.MemberPayments.AddRangeAsync(payments);
            await _db.SaveChangesAsync();
        }
        public async Task<GeneralResponse> ApproveUserAsync(Guid userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
                return new GeneralResponse(false, "User not found");

            if (user.IsApproved)
                return new GeneralResponse(false, "User already approved");

            // Approve user
            user.IsApproved = true;

            // Create member record
            var member = new Members
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                DateOfBirth = null,
                TrainingCredits = 0,
                IsMembershipActive = false,
                TotalClassesAttended = 0,
                TotalBookings = 0,
                TrainingPeriodStart = null,
                TrainingPeriodEnd = null,
                CreatedAt = DateTime.UtcNow
            };
            await _db.Members.AddAsync(member);
            await _db.SaveChangesAsync();
            await CreatePaymentScheduleAsync(member.Id);

  

            // Generate 12 months of payment rows

            return new GeneralResponse(true, "User approved and member created with payment schedule");
        }


        // -------------------------------------------------------------
        // GET A SINGLE MEMBER BY USER ID (for modal edit)
        // -------------------------------------------------------------
        public async Task<MemberFullDTO?> GetMemberByUserIdAsync(Guid userId)
        {
            return await _db.Users
                .Where(u => u.Id == userId)
                .Select(u => new MemberFullDTO
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    ImageUrl = u.ImageUrl,
                    IsApproved = u.IsApproved,
                    CreatedAt = u.CreatedAt,

                    Member = _db.Members
                        .Where(m => m.UserId == u.Id)
                        .Select(m => new MemberSubDTO
                        {
                            Id = m.Id,
                            UserId = m.UserId,
                            //DateOfBirth = m.DateOfBirth,
                            TrainingCredits = m.TrainingCredits,
                            IsMembershipActive = m.IsMembershipActive,
                            TotalClassesAttended = m.TotalClassesAttended,
                            TotalBookings = m.TotalBookings,
                            TrainingPeriodStart = m.TrainingPeriodStart,
                            TrainingPeriodEnd = m.TrainingPeriodEnd,

                            Payments = m.PaymentHistory
                                .Select(p => new MemberPaymentDTO
                                {
                                    Month = p.Month,
                                    Status = p.Status
                                })
                                .ToList()
                        })
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
        }

        // -------------------------------------------------------------
        // UPDATE MEMBER
        // -------------------------------------------------------------
        public async Task<GeneralResponse> UpdateMemberAsync(Guid userId, UpdateMemberDTO dto)
        {
            var member = await _db.Members.FirstOrDefaultAsync(m => m.UserId == userId);
            if (member == null)
                return new GeneralResponse(false, "Member not found");

            member.DateOfBirth = dto.DateOfBirth;
            member.TrainingCredits = dto.TrainingCredits;
            member.IsMembershipActive = dto.IsMembershipActive;
            member.TotalClassesAttended = dto.TotalClassesAttended;
            member.TotalBookings = dto.TotalBookings;
            member.TrainingPeriodStart = dto.TrainingPeriodStart;
            member.TrainingPeriodEnd = dto.TrainingPeriodEnd;

            await _db.SaveChangesAsync();

            return new GeneralResponse(true, "Member updated");
        }

        // -------------------------------------------------------------
        // DELETE MEMBER + USER
        // -------------------------------------------------------------
        public async Task<GeneralResponse> DeleteMemberAsync(Guid userId)
        {
            var member = await _db.Members.FirstOrDefaultAsync(m => m.UserId == userId);
            var user = await _db.Users.FindAsync(userId);

            if (user == null)
                return new GeneralResponse(false, "User not found");

            if (member != null)
                _db.Members.Remove(member);

            _db.Users.Remove(user);

            await _db.SaveChangesAsync();

            return new GeneralResponse(true, "Member and user deleted");
        }

        public async Task<bool> UpdatePaymentStatusAsync(Guid memberId, UpdatePaymentDTO dto)
        {
            var member = await _db.Members
                .Include(m => m.PaymentHistory)
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null)
                return false;

            var payment = member.PaymentHistory.FirstOrDefault(p => p.Month == dto.Month);

            if (payment == null)
            {
                // Create new payment month if missing
                payment = new MemberPaymentHistory
                {
                    Id = Guid.NewGuid(),
                    MemberId = memberId,
                    Month = dto.Month,
                    Status = dto.Status,
                    CreatedAt = DateTime.UtcNow
                };

                member.PaymentHistory.Add(payment);
            }
            else
            {
                // Update existing
                payment.Status = dto.Status;
            }

            await _db.SaveChangesAsync();
            return true;
        }

    }
}
