using Backend.DTOs;
using Backend.Entities;
using Backend.Responses;
using Microsoft.AspNetCore.Identity.Data;

namespace Backend.Repositories.Contracts
{
    public interface IUserInterface
    {
        Task<GeneralResponse> RegisterAsync(RegisterDto user);
        Task<LoginResponse> LoginAsync(LoginDto user);
        Task<CurrentUserResponse> GetCurrentUserAsync(Guid userId);
        Task<List<UserSummaryResponse>> UsersListAsync();
        Task<List<Users>> GetPendingUsersAsync();
        Task<GeneralResponse> ApproveUserAsync(Guid userId);
        Task<GeneralResponse> DeleteUserAsync(Guid userId);
    }
}
