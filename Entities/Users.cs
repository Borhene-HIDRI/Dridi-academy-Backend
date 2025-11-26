using System.ComponentModel.DataAnnotations;

namespace Backend.Entities
{
    public enum UserType
    {
        Admin = 1,
        Coach = 2,
        Athelete = 3,
    }
    public class Users
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string? FullName { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }
        [Required]

        public string? PhoneNumber { get; set; }

        [Required]
        public string? Password { get; set; }

        // NEW FIELDS ⬇️
        public string? ImageUrl { get; set; } 

        public UserType UserType { get; set; }
        public bool IsApproved { get; set; } = false!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Members Member { get; set; }
    }
}
