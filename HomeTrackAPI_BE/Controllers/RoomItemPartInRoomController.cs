using BusinessObject.DTO.RoomItemPartInRoom;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomItemPartInRoomController : ControllerBase
    {
        private readonly IRoomItemPartInRoomService _service;

        public RoomItemPartInRoomController(IRoomItemPartInRoomService service)
        {
            _service = service;
        }

        [HttpGet("by-roomiteminroom/{roomItemInRoomId:guid}")]
        public async Task<IActionResult> GetByRoomItemInRoom(Guid roomItemInRoomId)
        {
            var list = await _service.GetByRoomItemInRoomAsync(roomItemInRoomId);
            return Ok(list);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomItemPartInRoomRequest request)
        {
            var dto = await _service.UpdateAsync(id, request);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<RoomItemPartInRoomDto>> Create(
    [FromBody] CreateRoomItemPartInRoomRequest req)
        {
            var dto = await _service.CreateAsync(req);
            return Ok(dto);
        }

    }

}
