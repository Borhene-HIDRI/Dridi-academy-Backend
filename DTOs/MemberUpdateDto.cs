namespace Backend.DTOs
{
    public class MemberUpdateDto
    {
        public DateTime? DateOfBirth { get; set; }
        public int? TrainingCredits { get; set; }
        public bool? IsMembershipActive { get; set; }
        public DateTime? MembershipExpiresOn { get; set; }
        public int? TotalClassesAttended { get; set; }
        public int? TotalBookings { get; set; }
        public DateTime? TrainingPeriodStart { get; set; }
        public DateTime? TrainingPeriodEnd { get; set; }
    }
}
