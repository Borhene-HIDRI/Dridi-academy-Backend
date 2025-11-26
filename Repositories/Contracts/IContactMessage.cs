using Backend.Entities;
using Backend.Responses;

namespace Backend.Repositories.Contracts
{
    public interface IContactMessage
    {
        Task<ContactMessage> CreateAsync(ContactMessage message);
        Task<IEnumerable<ContactMessage>> GetAllAsync();
        Task<ContactMessage?> GetByIdAsync(int id);
        Task<bool> MarkAsReadAsync(int id);
        Task<GeneralResponse> DeleteMessageAsync(int id);
    }
}
