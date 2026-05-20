using System;
using System.Collections.Generic;
using System.Text;
using CourseLibrary.Models;
using Microsoft.EntityFrameworkCore;
namespace CourseLibrary.Repos
{
    public class EFCourseRepository : ICourseRepository
    {
        CourseDBContext context = new CourseDBContext();
        public async Task AddCourseAsync(Course course)
        {
            try
            {
                await context.Courses.AddAsync(course);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new CourseException(ex.Message);
            }
        }
        public async Task DeleteCourseAsync(string ccode)
        {
            Course course2del = await GetCourseAsync(ccode);
            try
            {
                context.Courses.Remove(course2del);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new CourseException(ex.Message);
            }
        }
        public async Task<List<Course>> GetAllCoursesAsync()
        {
            List<Course> courses = await context.Courses.ToListAsync();
            return courses;
        }
        public async Task<Course> GetCourseAsync(string ccode)
        {
            try
            {
                Course course = await (from crs in context.Courses where crs.CourseId == ccode select crs).FirstAsync();
                return course;
            }
            catch
            {
                throw new CourseException("No such course id");
            }
        }
        public async Task UpdateCourseAsync(string ccode, Course course)
        {
            Course course2edit = await GetCourseAsync(ccode);
            try
            {
                course2edit.CourseTitle = course.CourseTitle;
                course2edit.Duration = course.Duration;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new CourseException(ex.Message);
            }
        }
    }

}
