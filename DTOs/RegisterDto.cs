using Backend.Entities;
using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class RegisterDto
    {
     
            [Required]
            public string fullName { get; set; } = string.Empty;
            [EmailAddress, Required]
            public string email { get; set; } = string.Empty;
            [Required]
            public string password { get; set; } = string.Empty;

        public string? phoneNumber { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public UserType UserType { get; set; } = UserType.Athelete;
        public DateTime createdAt { get; set; }
        public bool isApproved { get; set; }= false;


    }
}
