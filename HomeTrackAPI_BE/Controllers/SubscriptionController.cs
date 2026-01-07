using BusinessObject.DTO.Order;
using BusinessObject.DTO.SubScription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.IService;
using System.Security.Claims;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/Subcription")]
    public class SubscriptionController : Controller
    {
        private readonly ISubscriptionService _subService;
        public SubscriptionController(ISubscriptionService subService) => _subService = subService;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddSubscriptionRequest req)
        {
            var (created, subscriptionId) = await _subService.AddSubscriptionAsync(req);

            if (!created)
            {

                return Ok(new
                {
                    message = "User đã có subscription, bỏ qua tạo mới",
                    created = false
                });
            }

            return Ok(new
            {
                message = "Tạo subscription thành công",
                created = true,
                subscriptionId
            });
        }


        [Authorize]
        [HttpPost("subcription-cancel")]
        public async Task<IActionResult> Cancel()
        {
            // Thử lấy từ các claim phổ biến
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                     ?? User.FindFirst("sub")
                     ?? User.FindFirst("user_id")
                     ?? User.FindFirst("uid");

            if (claim is null || !Guid.TryParse(claim.Value, out var userId))
                return Unauthorized(new { message = "Missing/invalid user id claim." });

            var result = await _subService.CancelByUserAsync(userId);
            if (!result.Success)
                return NotFound(new { message = result.Message });

            return Ok(new { message = result.Message, userId });
        }
        [HttpPost("invite/{userId:guid}")]
        public async Task<IActionResult> Invite([FromBody] SendSubscriptionInviteRequest request, Guid userId)
        {
            var ok = await _subService.SendInviteAsync(request, userId);

            if (!ok)
            {
                return BadRequest(new
                {
                    message = "Gửi email thất bại: bạn không có gói premium hoặc đã quá số lần mời.",
                    success = false
                });
            }

            return Ok(new
            {
                message = "Đã gửi email mời subscription thành công",
                success = true
            });
        }

    }
}
