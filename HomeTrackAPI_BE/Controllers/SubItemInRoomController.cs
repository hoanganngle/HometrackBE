using BusinessObject.DTO.SubItemInRoom;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubItemInRoomController : ControllerBase
    {
        private readonly ISubItemInRoomService _service;

        public SubItemInRoomController(ISubItemInRoomService service)
        {
            _service = service;
        }

        [HttpGet("by-part/{roomItemPartInRoomId:guid}")]
        public async Task<IActionResult> GetByPart(Guid roomItemPartInRoomId)
        {
            var list = await _service.GetByPartAsync(roomItemPartInRoomId);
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
        public async Task<IActionResult> Create([FromBody] CreateSubItemInRoomRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var dto = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { id = dto.SubItemInRoomId }, dto);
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

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubItemInRoomRequest request)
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
