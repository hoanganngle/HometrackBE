using BusinessObject.DTO.RoomItemInRoom;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomItemInRoomController : ControllerBase
    {
        private readonly IRoomItemInRoomService _service;

        public RoomItemInRoomController(IRoomItemInRoomService service)
        {
            _service = service;
        }

        // GET api/RoomItemInRoom/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // GET api/RoomItemInRoom/by-room/{roomId}
        [HttpGet("by-room/{roomId:guid}")]
        public async Task<IActionResult> GetByRoom(Guid roomId)
        {
            var list = await _service.GetByRoomAsync(roomId);
            return Ok(list);
        }

        // POST api/RoomItemInRoom
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomItemInRoomRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var dto = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { id = dto.RoomItemInRoomId }, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT api/RoomItemInRoom/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateRoomItemInRoomRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dto = await _service.UpdateAsync(id, request);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // DELETE api/RoomItemInRoom/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }

}
