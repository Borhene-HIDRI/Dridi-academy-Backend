using Backend.Entities;

namespace Backend.Responses
{
    public class UserSummaryResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
 
        public class CurrentUserResponse
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; } = string.Empty;

            public Guid Id { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? ImageUrl { get; set; }
        public UserType UserType { get; set; }

        public CurrentUserResponse() { }

            public CurrentUserResponse(bool success, string message)
            {
                IsSuccess = success;
                Message = message;
            }

            public CurrentUserResponse(bool success, string message, Guid id, string? fullName, string? email, string? imageUrl ,UserType userType)
            {
                IsSuccess = success;
                Message = message;
                Id = id;
                FullName = fullName;
                Email = email;
                ImageUrl = imageUrl;
            UserType = userType;
            }
        }
    }
