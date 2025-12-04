using Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyProject.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Feedbacks
{
    public class FeedbackCheckJob
    {
        private readonly MyProjectDbContext _db;
        public FeedbackCheckJob(MyProjectDbContext db)
        {
            _db = db;
        }

        public async Task Run()
        {
            var tenDaysAgo = DateTime.UtcNow.AddDays(-10);
            var courses = await _db.Courses.Where(c => c.IsActive).ToListAsync();
            foreach (var c in courses)
            {
                var hasRecent = await _db.Feedbacks.AnyAsync(f => f.CourseId == c.Id && f.CreatedDate >= tenDaysAgo);
                if (!hasRecent)
                {
                    Console.WriteLine($"No feedback received for Course {c.CourseName} in last 10 days.");
                }
            }
        }
    }
}