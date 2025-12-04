using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Dtos;
using MyProject.Feedbacks;
using System;
using System.Threading.Tasks;

namespace MyProject.Web.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;

        public FeedbackController(IFeedbackService service)
        {
            _service = service;
        }


        [HttpGet]
     
        public Task<PagedResult<FeedbackDto>> GetListAsync([FromQuery] int skipCount = 0, [FromQuery] int maxResultCount = 10, [FromQuery] string sorting = null)
            => _service.GetListAsync(skipCount, maxResultCount, sorting);

        [HttpGet("{id}")]
      
        public async Task<IActionResult> GetAsync(int id)
        {
            var dto = await _service.GetAsync(id);
            return Ok(dto);
        }

        [HttpPost]
       
        public Task<FeedbackDto> CreateAsync([FromForm] CreateFeedbackDto input) => _service.CreateAsync(input);

        [HttpPut("{id}")]
       
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] UpdateFeedbackDto input)
        {
            var dto = await _service.UpdateAsync(id, input);
            return Ok(dto);
        }

        [HttpDelete("{id}")]
      
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (ok)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }

        }

        [HttpGet("count")]
        [Authorize(Policy = "Pages.Feedbacks")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _service.GetCountAsync();
            return Ok(new { totalFeedbacks = count });
        }

    }
}
