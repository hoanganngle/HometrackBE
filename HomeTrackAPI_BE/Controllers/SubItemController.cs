using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubItemsController : ControllerBase
    {
        private readonly ISubItemService _service;

        public SubItemsController(ISubItemService service)
        {
            _service = service;
        }

        // GET api/subitems?type=xxx
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery(Name = "type")] string? subItemType)
        {
            var list = await _service.GetAllAsync(subItemType);
            return Ok(list);
        }

        // GET api/subitems/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // POST api/subitems
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSubItemRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var dto = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { id = dto.SubItemId }, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT api/subitems/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubItemRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dto = await _service.UpdateAsync(id, request);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // DELETE api/subitems/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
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
