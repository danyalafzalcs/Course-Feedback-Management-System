using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyProject.Dtos;
using MyProject.Entities;
using MyProject.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Feedbacks
{
    public class FeedbackService : IFeedbackService
    {
        private readonly MyProjectDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _cfg;

        public FeedbackService(MyProjectDbContext db, IWebHostEnvironment env , IConfiguration cfg)
        {
            _db = db;
            _env = env;
            _cfg = cfg;
        }

        public async Task<FeedbackDto> CreateAsync(CreateFeedbackDto input)
        {
            if (input.Rating < 1 || input.Rating > 5) throw new ArgumentOutOfRangeException(nameof(input.Rating));

            string? fileUrl = null;
            string? fileName = null;
            if (input.Proof != null)
            {
                var ext = Path.GetExtension(input.Proof.FileName).ToLowerInvariant();
                var allowed = new[] { ".pdf", ".jpg", ".png" };
                if (!allowed.Contains(ext)) throw new InvalidOperationException("Invalid file type");
                var newName = Guid.NewGuid().ToString() + ext;
                var path = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", newName);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var fs = File.Create(path);
                await input.Proof.CopyToAsync(fs);
                fileName = newName;
                fileUrl = $"/uploads/{newName}";
            }

            var maxPerCourse = _cfg.GetValue<int>("App:Feedback:MaxFeedbackPerCourse", 100);
            var currentCount = await _db.Feedbacks.CountAsync(f => f.CourseId == input.CourseId);
            if (currentCount >= maxPerCourse) throw new InvalidOperationException("Feedback limit reached");


            var entity = new Feedback
            {
               
                StudentName = input.StudentName,
                CourseId = input.CourseId,
                Comment = input.Comment,
                Rating = input.Rating,
                CreatedDate = DateTime.UtcNow,
                ProofFileName = fileName,
                ProofFileUrl = fileUrl
            };
            _db.Feedbacks.Add(entity);
            await _db.SaveChangesAsync();
            return new FeedbackDto
            {
                Id = entity.Id,
                StudentName = entity.StudentName,
                CourseId = entity.CourseId,
                Comment = entity.Comment,
                Rating = entity.Rating,
                CreatedDate = entity.CreatedDate,
                ProofFileUrl = entity.ProofFileUrl
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Feedbacks.FindAsync(id);
            if (entity == null) return false;
            _db.Feedbacks.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<FeedbackDto?> GetAsync(int id)
        {
            var x = await _db.Feedbacks.FindAsync(id);
            return x == null ? null : new FeedbackDto
            {
                Id = x.Id,
                StudentName = x.StudentName,
                CourseId = x.CourseId,
                Comment = x.Comment,
                Rating = x.Rating,
                CreatedDate = x.CreatedDate,
                ProofFileUrl = x.ProofFileUrl
            };
        }

        public async Task<PagedResult<FeedbackDto>> GetListAsync(int skip, int take, string? sorting)
        {
            IQueryable<Feedback> q = _db.Feedbacks.AsQueryable();
            q = sorting switch
            {
                "StudentName ASC" => q.OrderBy(x => x.StudentName),
                "StudentName DESC" => q.OrderByDescending(x => x.StudentName),
                "Rating ASC" => q.OrderBy(x => x.Rating),
                "Rating DESC" => q.OrderByDescending(x => x.Rating),
                "CreatedDate ASC" => q.OrderBy(x => x.CreatedDate),
                "CreatedDate DESC" => q.OrderByDescending(x => x.CreatedDate),
                _ => q.OrderByDescending(x => x.CreatedDate)
            };
            var total = await q.CountAsync();
            var items = await q.Skip(skip).Take(take).Select(x => new FeedbackDto
            {
                Id = x.Id,
                StudentName = x.StudentName,
                CourseId = x.CourseId,
                Comment = x.Comment,
                Rating = x.Rating,
                CreatedDate = x.CreatedDate,
                ProofFileUrl = x.ProofFileUrl
            }).ToArrayAsync();
            return new PagedResult<FeedbackDto> { Items = items, TotalCount = total };
        }



        public async Task<FeedbackDto?> UpdateAsync(int id, UpdateFeedbackDto input)
        {
            var entity = await _db.Feedbacks.FindAsync(id);
            if (entity == null) return null;
            if (input.Rating < 1 || input.Rating > 5) throw new ArgumentOutOfRangeException(nameof(input.Rating));
            entity.StudentName = input.StudentName;
            entity.Comment = input.Comment;
            entity.Rating = input.Rating;
            if (input.Proof != null)
            {
                var ext = Path.GetExtension(input.Proof.FileName).ToLowerInvariant();
                var allowed = new[] { ".pdf", ".jpg", ".png" };
                if (!allowed.Contains(ext)) throw new InvalidOperationException("Invalid file type");
                var newName = Guid.NewGuid().ToString() + ext;
                var path = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", newName);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var fs = File.Create(path);
                await input.Proof.CopyToAsync(fs);
                entity.ProofFileName = newName;
                entity.ProofFileUrl = $"/uploads/{newName}";
            }
            await _db.SaveChangesAsync();
            return new FeedbackDto
            {
                Id = entity.Id,
                StudentName = entity.StudentName,
                CourseId = entity.CourseId,
                Comment = entity.Comment,
                Rating = entity.Rating,
                CreatedDate = entity.CreatedDate,
                ProofFileUrl = entity.ProofFileUrl
            };
        }

        public async Task<int> GetCountAsync()
        {
            return await _db.Feedbacks.CountAsync();

        }

    }
}
