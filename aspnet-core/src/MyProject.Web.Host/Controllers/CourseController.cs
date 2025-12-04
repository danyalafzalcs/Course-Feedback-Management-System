using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Courses;
using MyProject.Dtos;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace MyProject.Web.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public Task<Dtos.PagedResult<CourseDto>> GetListAsync([FromQuery] int skipCount = 0, [FromQuery] int maxResultCount = 10, [FromQuery] string sorting = null)
        {
            return _courseService.GetListAsync(skipCount, maxResultCount, sorting);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var dto = await _courseService.GetAsync(id);
            return Ok(dto);
        }
       
        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateUpdateCourseDto input)
        {
            var dto = await _courseService.CreateAsync(input);
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] CreateUpdateCourseDto input)
        {
            var dto = await _courseService.UpdateAsync(id, input);
            return Ok(dto);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var ok = await _courseService.DeleteAsync(id);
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
        public async Task<IActionResult> GetCount()
        {
            var count = await _courseService.GetCountAsync();
            return Ok(new { totalCourses = count });
        }
    }
}
