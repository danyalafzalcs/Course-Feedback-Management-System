using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? ProofFileName { get; set; }
        public string? ProofFileUrl { get; set; }

        // Navigation property
        public Course Course { get; set; } = null!;
    }


}
