using Abp.Zero.EntityFrameworkCore;
using MyProject.Authorization.Roles;
using MyProject.Authorization.Users;
using MyProject.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using JetBrains.Annotations;
using MyProject.Entities;
using System.Threading.Tasks;
using System;

namespace MyProject.EntityFrameworkCore;

public class MyProjectDbContext : AbpZeroDbContext<Tenant, Role, User, MyProjectDbContext>
{
    /* Define a DbSet for each entity of the application */

    public MyProjectDbContext(DbContextOptions<MyProjectDbContext> options)
        : base(options)
    {
       
    }


    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

   

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // 👈 Mandatory for ABP Zero

        builder.Entity<User>(b =>
        {
            b.Ignore(u => u.CreatorUser);
            b.Ignore(u => u.DeleterUser);
            b.Ignore(u => u.LastModifierUser);
        });

        builder.Entity<Course>(b =>
        {
            b.Property(x => x.CourseName).IsRequired().HasMaxLength(128);
            b.Property(x => x.InstructorName).IsRequired().HasMaxLength(128);
        });

        builder.Entity<Feedback>(b =>
        {
            b.Property(x => x.StudentName).IsRequired().HasMaxLength(128);
            b.Property(x => x.Comment).IsRequired().HasMaxLength(2048);
            b.Property(x => x.Rating).IsRequired();
            b.HasIndex(x => x.CourseId);

            // ✅ Define one-to-many relationship
            b.HasOne(f => f.Course)
             .WithMany(c => c.Feedbacks)
             .HasForeignKey(f => f.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
        });


    }
}
