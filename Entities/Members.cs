namespace Backend.Entities
{
    public class Members
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Users User { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public int TrainingCredits { get; set; }

        public bool IsMembershipActive { get; set; }
        public DateTime? MembershipExpiresOn { get; set; }
        public int TotalClassesAttended { get; set; }
        public int TotalBookings { get; set; }
        public DateTime? TrainingPeriodStart { get; set; }
        public DateTime? TrainingPeriodEnd { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<MemberPaymentHistory> PaymentHistory { get; set; } = new();
    }

}
