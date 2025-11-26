using Backend.DTOs;
using Backend.Entities;
using Backend.Repositories.Contracts;
using Backend.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController(IContactMessage _repo) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("send")]
        public async Task<IActionResult> Send(ContactMessageRequest request)
        {
            var message = new ContactMessage
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                Interest = request.Interest,
                Message = request.Message
            };

            var created = await _repo.CreateAsync(message);

            var response = new ContactMessageResponse
            {
                Id = created.Id,
                FirstName = created.FirstName,
                LastName = created.LastName,
                PhoneNumber = created.PhoneNumber,
                Interest = created.Interest,
                Message = created.Message,
                CreatedAt = created.CreatedAt,
                IsRead = created.IsRead
            };

            return Ok(response);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var messages = await _repo.GetAllAsync();

            var result = messages.Select(m => new ContactMessageResponse
            {
                Id = m.Id,
                FirstName = m.FirstName,
                LastName = m.LastName,
                PhoneNumber = m.PhoneNumber,
                Interest = m.Interest,
                Message = m.Message,
                CreatedAt = m.CreatedAt,
                IsRead = m.IsRead
            });

            return Ok(result);
        }

        [HttpPatch("mark-read/{id}")]
        public async Task<IActionResult> MarkRead(int id)
        {
            var success = await _repo.MarkAsReadAsync(id);
            if (!success) return NotFound("Message not found");

            return Ok(new { message = "Marked as read" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var response = await _repo.DeleteMessageAsync(id);
            return Ok(response);
        }
    

}
}
