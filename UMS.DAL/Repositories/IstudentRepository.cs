using System;
using System.Collections.Generic;
using System.Text;
using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public interface IStudentRepository
    {
        public Task<IEnumerable<Student>> GetAllStudents();
        public Task<Student> GetStudentById(int id);
        public Task<Student> AddStudent(Student student);
    }
}
