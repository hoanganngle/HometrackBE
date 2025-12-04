using BusinessObject.DTO.RoomItem;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using Service.Exceptions;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomItemController : ControllerBase
    {
        private readonly IRoomItemService _roomItemService;

        public RoomItemController(IRoomItemService roomItemService)
        {
            _roomItemService = roomItemService;
        }

        // GET api/roomitems
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _roomItemService.GetAllAsync();
            return Ok(list);
        }

        // GET api/roomitems/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _roomItemService.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST api/roomitems
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomItemRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var item = await _roomItemService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = item.RoomItemId }, item);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> CreateList([FromBody] List<CreateRoomItemRequest> reqs)
        {
            if (reqs == null || reqs.Count == 0)
                return BadRequest("Danh sách item không được rỗng.");

            var created = await _roomItemService.CreateManyAsync(reqs);

            return Ok(created);
        }

        // PUT api/roomitems/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomItemRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _roomItemService.UpdateAsync(id, request);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        // DELETE api/roomitems/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var ok = await _roomItemService.DeleteAsync(id);
                if (!ok) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }


}
