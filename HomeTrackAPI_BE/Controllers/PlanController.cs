using BusinessObject.DTO.Plan;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace HomeTrackAPI_BE.Controllers
{
    [Route("api/plans")]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly IPlanPriceService _service;

        public PlansController(IPlanPriceService service)
        {
            _service = service;
        }

        // GET api/plans?isActive=true
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive, CancellationToken ct)
        {
            var data = await _service.GetAllAsync(isActive, ct);
            return Ok(data);
        }

        // GET api/plans/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var data = await _service.GetByIdAsync(id, ct);
            return data is null
                ? NotFound(new { message = "Plan không tồn tại." })
                : Ok(data);
        }

        // POST api/plans
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlanRequest request, CancellationToken ct)
        {
            try
            {
                var created = await _service.CreateAsync(request, ct);
                return CreatedAtAction(nameof(GetById), new { id = created.PlanId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT api/plans/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdatePlanRequest request, CancellationToken ct)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, request, ct);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE api/plans/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            var ok = await _service.DeleteAsync(id, ct);
            return ok
                ? Ok(new { success = true })
                : NotFound(new { message = "Plan không tồn tại." });
        }
    }
}
