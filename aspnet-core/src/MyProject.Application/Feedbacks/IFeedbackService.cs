using MyProject.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Feedbacks
{
    public interface IFeedbackService   // <-- LAST ME 'e'
    {
        Task<PagedResult<FeedbackDto>> GetListAsync(int skip, int take, string? sorting);
        Task<FeedbackDto?> GetAsync(int id);
        Task<FeedbackDto> CreateAsync(CreateFeedbackDto input);
        Task<FeedbackDto?> UpdateAsync(int id, UpdateFeedbackDto input);
        Task<bool> DeleteAsync(int id);
        Task<int> GetCountAsync();
    }

}
