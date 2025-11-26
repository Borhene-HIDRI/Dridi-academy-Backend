namespace Backend.DTOs
{
    public class ContactMessageRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Interest { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
