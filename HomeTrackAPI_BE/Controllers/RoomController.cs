using BusinessObject.DTO.Room;
using BusinessObject.DTO.RoomItem;
using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET api/rooms/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null) return NotFound();
            return Ok(room);
        }

        // GET api/rooms/by-floor/{floorId}
        [HttpGet("by-floor/{floorId:guid}")]
        public async Task<IActionResult> GetByFloor(Guid floorId)
        {
            var rooms = await _roomService.GetByFloorAsync(floorId);
            return Ok(rooms);
        }

        // GET api/rooms/by-house/{houseId}
        [HttpGet("by-house/{houseId:guid}")]
        public async Task<IActionResult> GetByHouse(Guid houseId)
        {
            var rooms = await _roomService.GetByHouseAsync(houseId);
            return Ok(rooms);
        }

        // POST api/rooms
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var room = await _roomService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { id = room.RoomId }, room);
            }
            catch (ArgumentException ex) when (ex.ParamName == "FloorId" || ex.ParamName == "request.FloorId")
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT api/rooms/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var room = await _roomService.UpdateAsync(id, request);
            if (room == null) return NotFound();

            return Ok(room);
        }

        // DELETE api/rooms/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _roomService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }

}
