namespace Backend.DTOs
{
    public class MemberRequestDto
    {
        public Guid UserId { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public int TrainingCredits { get; set; }
    }

}
