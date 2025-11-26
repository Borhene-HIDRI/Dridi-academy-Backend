namespace Backend.DTOs
{
    public class MemberFullDTO
    {
        // USER fields
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }

        // MEMBER block
        public MemberSubDTO? Member { get; set; }
    }

    public class MemberSubDTO
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? DateOfBirth { get; set; }
        public int TrainingCredits { get; set; }
        public bool IsMembershipActive { get; set; }
        public int TotalClassesAttended { get; set; }
        public int TotalBookings { get; set; }
        public DateTime? TrainingPeriodStart { get; set; }
        public DateTime? TrainingPeriodEnd { get; set; }
        public List<MemberPaymentDTO> Payments { get; set; }


    }
    public class MemberPaymentDTO
    {
        public string Month { get; set; }
        public string Status { get; set; }
    }

    public class UpdatePaymentDTO
    {
        public string Month { get; set; } = string.Empty; // "2024-07"
        public string Status { get; set; } = string.Empty; // "paid" | "pending" | "unpaid"
    }

    public class UpdateMemberDTO
    {
        public DateTime? DateOfBirth { get; set; }
        public int TrainingCredits { get; set; }
        public bool IsMembershipActive { get; set; }
        public int TotalClassesAttended { get; set; }
        public int TotalBookings { get; set; }
        public DateTime? TrainingPeriodStart { get; set; }
        public DateTime? TrainingPeriodEnd { get; set; }
    }

}
