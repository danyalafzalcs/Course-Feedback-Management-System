using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Dtos
{
   

    public class FeedbackDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ProofFileUrl { get; set; }
    }

    public class CreateFeedbackDto
    {
        [Required]
        [StringLength(128)]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(2048)]
        public string Comment { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        public IFormFile? Proof { get; set; }
    }

    public class UpdateFeedbackDto
    {
        [Required]
        [StringLength(128)]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [StringLength(2048)]
        public string Comment { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        public IFormFile? Proof { get; set; }
    }

    public class PagedResult<T>
    {
        public T[] Items { get; set; } = Array.Empty<T>();
        public int TotalCount { get; set; }
    }
}
