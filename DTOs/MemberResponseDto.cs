namespace Backend.DTOs
{
    public class MemberResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public int TrainingCredits { get; set; }
        public bool IsMembershipActive { get; set; }
        public DateTime? MembershipExpiresOn { get; set; }
    }

}
