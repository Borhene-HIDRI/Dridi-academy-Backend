using Backend.DTOs;
using Backend.Entities;
using Backend.Responses;


namespace Backend.Repositories.Contracts
{
    public interface IMemberInterface
    {
        Task<List<MemberFullDTO>> GetAllMembersAsync();
        Task<List<Users>> GetPendingUsersAsync();
        Task<MemberFullDTO?> GetMemberByUserIdAsync(Guid userId);

        Task<GeneralResponse> UpdateMemberAsync(Guid userId, UpdateMemberDTO dto);
        Task<GeneralResponse> DeleteMemberAsync(Guid userId);
        Task<bool> UpdatePaymentStatusAsync(Guid memberId, UpdatePaymentDTO dto);

    }
}
