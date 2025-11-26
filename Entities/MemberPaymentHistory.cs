namespace Backend.Entities
{
    public class MemberPaymentHistory
    {
        public Guid Id { get; set; }
        public Guid MemberId { get; set; }

        public string Month { get; set; } = "";
        public string Status { get; set; } = "unpaid"; // paid / pending / unpaid

        public Members Member { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
