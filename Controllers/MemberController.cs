using Backend.DTOs;
using Backend.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MemberController(IMemberInterface _repo) : ControllerBase
    {
       
        [HttpPatch("{memberId}/payments")]
        public async Task<IActionResult> UpdatePayment(Guid memberId, [FromBody] UpdatePaymentDTO dto)
        {
            var result = await _repo.UpdatePaymentStatusAsync(memberId, dto);

            if (!result)
                return NotFound(new { message = "Member or payment not found" });

            return Ok(new { message = "Payment updated successfully" });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllMembers()
        {
            var members = await _repo.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetMember(Guid userId)
        {
            var member = await _repo.GetMemberByUserIdAsync(userId);
            if (member == null) return NotFound("Member not found");
            return Ok(member);
        }

        [HttpPatch("{userId}")]
        public async Task<IActionResult> UpdateMember(Guid userId, [FromBody] UpdateMemberDTO dto)
        {
            var result = await _repo.UpdateMemberAsync(userId, dto);
            return Ok(result);
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteMember(Guid userId)
        {
            var result = await _repo.DeleteMemberAsync(userId);
            return Ok(result);
        }
    }
}
