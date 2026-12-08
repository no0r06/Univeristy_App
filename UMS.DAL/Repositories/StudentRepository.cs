using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UMS.DAL.Data;
using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> AddStudent(Student student)
        {
            _context.Add(student);
            try
            {
                await _context.SaveChangesAsync();
            } catch(Exception ex)
            {

            }
            return student;

        }

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            return await _context.students.Where(x => x.TenantId == 1).ToListAsync();
        }

        public async Task<Student> GetStudentById(int id)
        {
            return await _context.students.FindAsync(id);
        }
    }
}
