using Backend.Data;
using Backend.Entities;
using Backend.Hubs;
using Backend.Repositories.Contracts;
using Backend.Responses;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories.Implementations
{
    public class ContactMessageRepository(ApplicationDbContext _db , IHubContext<NotificationHub> hub) : IContactMessage
    {
        public async Task<ContactMessage> CreateAsync(ContactMessage message)
        {

            await _db.ContactMessages.AddAsync(message);
            await _db.SaveChangesAsync();
            await hub.Clients.All.SendAsync("NewMessage", new
            {
                id = message.Id,
                firstName = message.FirstName,
                lastName = message.LastName,
                phoneNumber = message.PhoneNumber,
                message = message.Message,
                interest = message.Interest,
                createdAt = message.CreatedAt,
                isRead = false
            });
            return message;
        }

        public async Task<GeneralResponse> DeleteMessageAsync(int id)
        {
            var deleted = await _db.ContactMessages
                .Where(m => m.Id == id)
                .ExecuteDeleteAsync();

            if (deleted == 0)
                return new GeneralResponse(false, "Message not found");

            return new GeneralResponse(true, "Message deleted successfully");
        }

        public async Task<IEnumerable<ContactMessage>> GetAllAsync()
        {
            return await _db.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

        }

        public async Task<ContactMessage?> GetByIdAsync(int id)
        {
            return await _db.ContactMessages.FindAsync(id);
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg is null) return false;
            msg.IsRead= true;
            await _db.SaveChangesAsync();
            return true;

        }
    }
}
