using BusinessObject.DTO.RoomItemPart;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomItemPartController : ControllerBase
    {
        private readonly IRoomItemPartService _service;

        public RoomItemPartController(IRoomItemPartService service)
        {
            _service = service;
        }

        // GET api/roomitemparts/by-roomitem/{roomItemId}
        [HttpGet("by-roomitem/{roomItemId:guid}")]
        public async Task<IActionResult> GetByRoomItem(Guid roomItemId)
        {
            var list = await _service.GetByRoomItemAsync(roomItemId);
            return Ok(list);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomItemPartRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var dto = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { id = dto.RoomItemPartId }, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomItemPartRequest request)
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
    }

}
