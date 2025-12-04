using Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyProject.Dtos;
using MyProject.Entities;
using MyProject.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Courses
{
    public class CourseService : ICourseService
    {
        private readonly MyProjectDbContext _db;

        public CourseService(MyProjectDbContext db)
        {
            _db = db;
        }

        public async Task<CourseDto> CreateAsync(CreateUpdateCourseDto input)
        {
            try
            {
                var entity = new Course
                {
                    CourseName = input.CourseName,
                    InstructorName = input.InstructorName,
                    IsActive = input.IsActive
                };

                _db.Courses.Add(entity);
                await _db.SaveChangesAsync();

                return new CourseDto
                {
                    Id = entity.Id,
                    CourseName = entity.CourseName,
                    InstructorName = entity.InstructorName,
                    IsActive = entity.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new Exception("CreateAsync Error: " + ex.Message, ex);
            }
        }

        public async Task<CourseDto?> GetAsync(int id)
        {
            try
            {
                var x = await _db.Courses.FindAsync(id);
                return x == null ? null : new CourseDto
                {
                    Id = x.Id,
                    CourseName = x.CourseName,
                    InstructorName = x.InstructorName,
                    IsActive = x.IsActive,
                };
            }
            catch (Exception ex)
            {
                throw new Exception("GetAsync Error: " + ex.Message, ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _db.Courses.FindAsync(id);
                if (entity == null) return false;

                _db.Courses.Remove(entity);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("DeleteAsync Error: " + ex.Message, ex);
            }
        }

        public async Task<PagedResult<CourseDto>> GetListAsync(int skip, int take, string? sorting)
        {
            try
            {
                IQueryable<Course> q = _db.Courses.AsQueryable();

                q = sorting switch
                {
                    "CourseName ASC" => q.OrderBy(x => x.CourseName),
                    "CourseName DESC" => q.OrderByDescending(x => x.CourseName),
                    "InstructorName ASC" => q.OrderBy(x => x.InstructorName),
                    "InstructorName DESC" => q.OrderByDescending(x => x.InstructorName),
                    _ => q.OrderBy(x => x.CourseName)
                };

                var total = await q.CountAsync();

                var items = await q.Skip(skip).Take(take).Select(x => new CourseDto
                {
                    Id = x.Id,
                    CourseName = x.CourseName,
                    InstructorName = x.InstructorName,
                    IsActive = x.IsActive
                }).ToArrayAsync();

                return new PagedResult<CourseDto> { Items = items, TotalCount = total };
            }
            catch (Exception ex)
            {
                throw new Exception("GetListAsync Error: " + ex.Message, ex);
            }
        }

        public async Task<CourseDto?> UpdateAsync(int id, CreateUpdateCourseDto input)
        {
            try
            {
                var entity = await _db.Courses.FindAsync(id);
                if (entity == null) return null;

                entity.CourseName = input.CourseName;
                entity.InstructorName = input.InstructorName;
                entity.IsActive = input.IsActive;

                await _db.SaveChangesAsync();

                return new CourseDto
                {
                    Id = entity.Id,
                    CourseName = entity.CourseName,
                    InstructorName = entity.InstructorName,
                    IsActive = entity.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new Exception("UpdateAsync Error: " + ex.Message, ex);
            }
        }

        public async Task<int> GetCountAsync()
        {
            return await _db.Courses.CountAsync();
        }

    }
 }
