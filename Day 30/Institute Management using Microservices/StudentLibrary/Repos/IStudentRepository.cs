using System;
using System.Collections.Generic;
using System.Text;
using StudentLibrary.Models;

namespace StudentLibrary.Repos
{
    public interface IStudentRepository
    {
        Task AddStudentAsync(Student student);
        Task UpdateStudentAsync(int rno, Student student);
        Task DeleteStudentAsync(int rno);
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentAsync(int rno);
        Task<List<Student>> GetStudentsByBatchAsync(string bid);
        Task AddBatchAsync(Batch batch);
    }
}
