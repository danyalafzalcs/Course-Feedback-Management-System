using MyProject.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Courses
{
    public interface ICourseService
    {
        Task<Dtos.PagedResult<CourseDto>> GetListAsync(int skip, int take, string? sorting);

        Task<CourseDto?> GetAsync(int id);
        Task<CourseDto> CreateAsync(CreateUpdateCourseDto input);
        Task<CourseDto> UpdateAsync(int id, CreateUpdateCourseDto input);

        Task<bool> DeleteAsync(int id);
        Task<int> GetCountAsync();


    }
}
